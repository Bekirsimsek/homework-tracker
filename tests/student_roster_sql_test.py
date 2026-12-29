"""Regression checks for the SQLite statements in the student roster feature.

Run: python tests/student_roster_sql_test.py
Uses only temporary/in-memory SQLite databases; no existing homework.db is opened.
The transaction wrapper mirrors the C# batch loop. These tests exercise SQL and
data integrity, not the Windows Forms runtime or the C# compiler.
"""
from pathlib import Path
import re
import sqlite3
import tempfile

SOURCE = Path(__file__).resolve().parents[1] / "HomeworkTracker" / "HomeworkTracker"


def code(name):
    return (SOURCE / name).read_text(encoding="utf-8-sig")


def sql_blocks(name):
    return re.findall(r'@"([\s\S]*?)"', code(name))


def one_sql(name, text):
    matches = [part for part in sql_blocks(name) if text in part]
    assert len(matches) == 1, (name, text, len(matches))
    return matches[0]


INITIAL = one_sql("Database.cs", "CREATE TABLE IF NOT EXISTS Kullanicilar")
ADD_ACTIVE = one_sql("AccountMigration.cs", "ADD COLUMN IsActive")
ADD_HASH = "ALTER TABLE Kullanicilar ADD COLUMN PasswordHash TEXT;"
ADD_NUMBER = one_sql("AccountMigration.cs", "ADD COLUMN StudentNumber")
NUMBER_INDEX = one_sql("AccountMigration.cs", "CREATE UNIQUE INDEX IF NOT EXISTS UX_Users_StudentNumber")
ADD_ASSIGNMENT_ID = one_sql("Database.cs", "ADD COLUMN OdevTanimId")
ADD_NOTE = one_sql("Database.cs", "ADD COLUMN TeslimAciklamasi")
SUBMISSION_INDEX = one_sql("Database.cs", "CREATE UNIQUE INDEX IF NOT EXISTS UX_OdevTeslim")
CLASS_TABLES = one_sql("ClassMigration.cs", "CREATE TABLE IF NOT EXISTS Classes")
CLASS_ASSIGNMENT = one_sql("ClassMigration.cs", "ADD COLUMN ClassId")
CLASS_TRIGGERS = one_sql("ClassMigration.cs", "TR_Classes_ValidTeacher")
AUTH = one_sql("AccountService.cs", "SELECT Id, KullaniciAdi, AdSoyad, Rol, IsActive, StudentNumber, Sifre, PasswordHash")
MANAGED = one_sql("AccountService.cs", "SELECT Id, KullaniciAdi, AdSoyad, Rol, IsActive, StudentNumber\n")
INSERT_ACCOUNT = one_sql("AccountService.cs", "INSERT INTO Kullanicilar")
UPDATE_ACCOUNT = one_sql("AccountService.cs", "UPDATE Kullanicilar SET AdSoyad")
REQUIRE_ROLE = [s for s in sql_blocks("AccountService.cs") if "WHERE Id = @id AND Rol = @role AND IsActive = 1" in s]
# The role check currently uses a regular, non-verbatim literal.
if not REQUIRE_ROLE:
    REQUIRE_ROLE = re.findall(r'"(SELECT COUNT\(\*\) FROM Kullanicilar WHERE Id = @id AND Rol = @role AND IsActive = 1;)"',
                              code("AccountService.cs"))
assert len(REQUIRE_ROLE) == 1
REQUIRE_ROLE = REQUIRE_ROLE[0]
ENROLL = one_sql("ClassService.cs", "INSERT INTO ClassStudents (ClassId, StudentId)")
AVAILABLE = one_sql("ClassService.cs", "u.StudentNumber AS StudentNumber,\n                    u.AdSoyad AS FullName,\n                    u.KullaniciAdi AS Username\n")
ENROLLED = one_sql("ClassService.cs", "u.StudentNumber AS StudentNumber,\n                    u.AdSoyad AS FullName,\n                    u.KullaniciAdi AS Username,\n                    m.JoinedAt")
ROSTER = one_sql("ClassService.cs", "SELECT student.StudentNumber AS StudentNumber")
REMOVE = one_sql("ClassService.cs", "DELETE FROM ClassStudents")
REPORT = one_sql("ReportService.cs", "a.Baslik AS Title")
SUBMISSIONS = one_sql("TeacherForm.cs", "t.Id AS SubmissionId")


def initialize_existing_schema(conn):
    for sql in (INITIAL, ADD_ACTIVE, ADD_HASH, ADD_ASSIGNMENT_ID, ADD_NOTE,
                SUBMISSION_INDEX, CLASS_TABLES, CLASS_ASSIGNMENT, CLASS_TRIGGERS):
        conn.executescript(sql)


def migrate_number(conn):
    with conn:
        cols = [r[1] for r in conn.execute("PRAGMA table_info(Kullanicilar)")]
        if "StudentNumber" not in cols:
            conn.execute(ADD_NUMBER)
        conn.execute(NUMBER_INDEX)


def snapshot(conn):
    return (
        conn.execute("SELECT Id,KullaniciAdi,Sifre,AdSoyad,Rol,IsActive,PasswordHash FROM Kullanicilar ORDER BY Id").fetchall(),
        conn.execute("SELECT * FROM Classes ORDER BY Id").fetchall(),
        conn.execute("SELECT * FROM ClassStudents ORDER BY ClassId,StudentId").fetchall(),
        conn.execute("SELECT * FROM OdevTanimlari ORDER BY Id").fetchall(),
        conn.execute("SELECT * FROM Odevler ORDER BY Id").fetchall(),
        conn.execute(REPORT, dict(teacherId=2, classId=1, currentTime="2030-01-01 00:00:00")).fetchall(),
    )


def add_account(conn, username, role, number, active=1):
    result = conn.execute(INSERT_ACCOUNT, dict(name=username, username=username, hash="test-hash",
                                              role=role, studentNumber=number))
    user_id = result.lastrowid
    if not active:
        conn.execute("UPDATE Kullanicilar SET IsActive=0 WHERE Id=?", (user_id,))
    return user_id


def bulk_enroll(conn, teacher_id, class_id, ids):
    """Same distinct-id, role-check, transaction and all-or-nothing SQL loop as C#."""
    ids = list(dict.fromkeys(ids))
    with conn:
        conn.execute("BEGIN IMMEDIATE")
        if conn.execute(REQUIRE_ROLE, dict(id=teacher_id, role="Ogretmen")).fetchone()[0] != 1:
            raise ValueError("Teacher authorization failed")
        for student_id in ids:
            changed = conn.execute(ENROLL, dict(teacherId=teacher_id, classId=class_id, studentId=student_id))
            if changed.rowcount != 1:
                raise ValueError("Batch rejected")
    return len(ids)


def expect_rejection(action, exceptions=(sqlite3.IntegrityError, ValueError)):
    try:
        action()
    except exceptions:
        return
    raise AssertionError("Expected rejection")


def main():
    with tempfile.TemporaryDirectory() as tmp:
        db = Path(tmp) / "fixture.db"
        with sqlite3.connect(db) as conn:
            conn.execute("PRAGMA foreign_keys=ON")
            initialize_existing_schema(conn)
            conn.executemany("""INSERT INTO Kullanicilar
                (Id,KullaniciAdi,Sifre,AdSoyad,Rol,PasswordHash,IsActive) VALUES(?,?,?,?,?,?,?)""", [
                (1,"admin","","Admin","Admin","admin-hash",1),
                (2,"teacher","","Teacher","Ogretmen","teacher-hash",1),
                (3,"legacy1","legacy-pw","Legacy One","Ogrenci",None,1),
                (4,"legacy2","","Legacy Two","Ogrenci","student-hash",1),
                (5,"teacher2","","Other Teacher","Ogretmen","teacher-hash",1),
                (6,"inactive","","Inactive Student","Ogrenci","student-hash",0),
                (7,"inactive_teacher","","Inactive Teacher","Ogretmen","teacher-hash",0),
            ])
            conn.executemany("INSERT INTO Classes(Id,TeacherId,Name) VALUES(?,?,?)", [
                (1,2,"Existing"), (2,2,"Bulk"), (3,5,"Other"), (4,7,"Inactive Owner"),
            ])
            conn.execute("INSERT INTO ClassStudents(ClassId,StudentId,JoinedAt) VALUES(1,3,'2024-01-01 00:00:00')")
            conn.execute("""INSERT INTO OdevTanimlari(Id,OgretmenId,Baslik,Aciklama,BaslangicTarihi,BitisTarihi,ClassId)
                VALUES(1,2,'Past','Description','2024-01-01 00:00:00','2024-02-01 00:00:00',1)""")
            conn.execute("""INSERT INTO Odevler(OgrenciId,Baslik,DosyaAdi,Dosya,YuklemeTarihi,Puan,OdevTanimId,TeslimAciklamasi)
                VALUES(3,'Past','past.pdf',X'255044462D','2024-01-05 00:00:00',85,1,'Note')""")
            conn.commit()
            before = snapshot(conn)
            migrate_number(conn)
            migrate_number(conn)
            assert snapshot(conn) == before
            assert conn.execute("SELECT COUNT(*) FROM Kullanicilar WHERE StudentNumber IS NOT NULL").fetchone()[0] == 0
            assert conn.execute(AUTH, {"username":"legacy1"}).fetchone() == (3,"legacy1","Legacy One","Ogrenci",1,None,"legacy-pw",None)
            assert conn.execute(AUTH, {"username":"legacy2"}).fetchone()[7] == "student-hash"
            assert len(conn.execute(MANAGED).fetchall()) == 6
            print("PASS legacy migration is repeatable; credentials, IDs, memberships, PDF, grades and report preserved")

            with conn:
                conn.execute(UPDATE_ACCOUNT, dict(id=3,name="Legacy One",username="legacy1",studentNumber="0000123"))
                valid = add_account(conn,"numbered","Ogrenci","A-001")
                no_number_teacher = add_account(conn,"teacher3","Ogretmen",None)
            assert conn.execute(AUTH, {"username":"legacy1"}).fetchone()[5] == "0000123"
            assert conn.execute("SELECT StudentNumber FROM Kullanicilar WHERE Id=?",(no_number_teacher,)).fetchone()[0] is None
            for number in ("a-001", "0000123", "", " A-002", "-123", "001 23", "a"*33):
                expect_rejection(lambda n=number: add_account(conn,"bad"+str(n),"Ogrenci",n))
                conn.rollback()
            expect_rejection(lambda: add_account(conn,"teacher-number","Ogretmen","T-001"))
            conn.rollback()
            expect_rejection(lambda: conn.execute(UPDATE_ACCOUNT, dict(id=4,name="Legacy Two",username="legacy2",studentNumber="A-001")))
            conn.rollback()
            assert conn.execute("SELECT StudentNumber FROM Kullanicilar WHERE Id=4").fetchone()[0] is None
            print("PASS leading zeros and case-insensitive uniqueness; invalid format and teacher number rejected")

            with conn:
                bulk_ids = [add_account(conn, "student"+str(i), "Ogrenci", "B-"+str(i).zfill(4)) for i in range(500)]
            available = conn.execute(AVAILABLE, dict(teacherId=2,classId=2)).fetchall()
            assert valid in [r[0] for r in available]
            assert 6 not in [r[0] for r in available]
            assert conn.execute(AVAILABLE,dict(teacherId=2,classId=3)).fetchall() == []
            assert conn.execute(ENROLLED,dict(teacherId=2,classId=3)).fetchall() == []
            for wrong_teacher, wrong_class, ids in [
                    (1,2,[valid]),(7,4,[valid]),(2,3,[valid]),(2,2,[valid,6]),
                    (2,2,[valid,5]),(2,2,[valid,9999999])]:
                expect_rejection(lambda: bulk_enroll(conn,wrong_teacher,wrong_class,ids))
                assert conn.execute("SELECT COUNT(*) FROM ClassStudents WHERE ClassId<>1").fetchone()[0] == 0
            assert bulk_enroll(conn,2,2,bulk_ids+[bulk_ids[0]]) == 500
            expect_rejection(lambda: bulk_enroll(conn,2,2,[valid,bulk_ids[0]]))
            assert conn.execute("SELECT COUNT(*) FROM ClassStudents WHERE ClassId=2").fetchone()[0] == 500
            assert valid in [r[0] for r in conn.execute(AVAILABLE,dict(teacherId=2,classId=2))]
            assert bulk_enroll(conn,2,2,[valid,4]) == 2
            rows = conn.execute(ENROLLED,dict(teacherId=2,classId=2)).fetchall()
            assert len(rows) == 502 and len({r[0] for r in rows}) == 502
            assert any(r[0] == 4 and r[1] is None for r in rows)
            conn.execute("UPDATE Kullanicilar SET IsActive=0 WHERE Id=?",(valid,))
            assert any(r[0] == valid for r in conn.execute(ENROLLED,dict(teacherId=2,classId=2)))
            roster = conn.execute(ROSTER,dict(teacherId=2,studentRole="Ogrenci")).fetchall()
            assert len(roster) == 503
            assert any(row[0] == "A-001" and row[4] == 0 for row in roster)
            assert conn.execute(REMOVE,dict(teacherId=2,classId=1,studentId=3)).rowcount == 0
            assert conn.execute("PRAGMA foreign_key_check").fetchall() == []
            assert conn.execute("PRAGMA integrity_check").fetchall() == [("ok",)]
            print("PASS 500-row batch, deduplication, rollback on invalid/duplicate/unauthorized enrollment, inactive filtering, historical submission protection and integrity")

            # A mixed list uses a LEFT JOIN: several missing submissions have
            # the same NULL ID and all their submission-specific values are NULL.
            # Include duplicate student names and a second assignment.
            with conn:
                conn.execute("UPDATE Kullanicilar SET AdSoyad='Same Name' WHERE Id IN (?,?)", (bulk_ids[0], bulk_ids[1]))
                conn.executemany("""INSERT INTO OdevTanimlari
                    (Id,OgretmenId,Baslik,BaslangicTarihi,BitisTarihi,ClassId)
                    VALUES(?,?,?,?,?,?)""", [
                        (2,2,"Current","2024-01-01 00:00:00","2099-01-01 00:00:00",2),
                        (3,2,"Current 2","2024-01-01 00:00:00","2099-01-01 00:00:00",2),
                        (4,5,"Other teacher","2024-01-01 00:00:00","2099-01-01 00:00:00",3),
                    ])
                conn.executemany("""INSERT INTO Odevler
                    (OgrenciId,Baslik,DosyaAdi,Dosya,YuklemeTarihi,Puan,OdevTanimId,TeslimAciklamasi)
                    VALUES(?, 'Current', 'file.pdf', X'255044462D', '2026-01-01 00:00:00', ?, 2, 'Note')""",
                    [(bulk_ids[0], 90), (bulk_ids[1], None)])
            results = conn.execute(SUBMISSIONS, dict(ogretmenId=2,classId=2))
            assert [column[0] for column in results.description] == [
                "SubmissionId", "ClassName", "Öğrenci", "Ödev", "Durum",
                "PDF Dosyası", "Teslim Tarihi", "SubmissionDescription", "Puan"]
            rows = results.fetchall()
            assert len(rows) == 1004
            missing = [row for row in rows if row[0] is None]
            submitted = [row for row in rows if row[0] is not None]
            assert len(missing) == 1002 and len(submitted) == 2
            assert all(row[4] == "Teslim Edilmedi" and row[5:] == (None,) * 4 for row in missing)
            assert all(row[2] == "Same Name" and row[4] == "Teslim Edildi" for row in submitted)
            assert {row[8] for row in submitted} == {90, None}
            assert len(conn.execute(SUBMISSIONS, dict(ogretmenId=2,classId=0)).fetchall()) == 1005
            assert conn.execute(SUBMISSIONS, dict(ogretmenId=2,classId=3)).fetchall() == []
            assert conn.execute("PRAGMA foreign_key_check").fetchall() == []
            print("PASS submission query preserves missing, ungraded and graded rows, repeated student names, filters and teacher isolation")



if __name__ == "__main__":
    main()
