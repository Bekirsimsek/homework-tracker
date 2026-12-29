using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace HomeworkTracker
{
    public partial class TeacherForm
    {
        private TabPage tabClasses;

        private DataGridView classesGrid;
        private DataGridView enrolledStudentsGrid;
        private DataGridView availableStudentsGrid;

        private MaterialTextBox2 classNameInput;
        private MaterialMultiLineTextBox2 classDescriptionInput;

        private MaterialLabel classListTitle;
        private MaterialLabel classDetailsTitle;
        private MaterialLabel enrolledStudentsTitle;
        private MaterialLabel availableStudentsTitle;

        private MaterialButton createClassButton;
        private MaterialButton updateClassButton;
        private MaterialButton deleteClassButton;
        private MaterialButton clearClassButton;
        private MaterialButton enrollStudentButton;
        private MaterialButton removeStudentButton;

        private long? selectedClassId;

        private bool bindingClassLists;

        // Builds the classes tab: class list, class details and student lists.
        private void InitializeClassManagementTab()
        {
            tabClasses = new TabPage
            {
                Name = "tabClasses",
                Text = "Classes"
            };

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };

            mainLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 46));

            mainLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 54));

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            var leftLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0)
            };

            leftLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            leftLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 250));

            var rightLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0)
            };

            rightLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            rightLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            classesGrid = CreateClassGrid();
            enrolledStudentsGrid = CreateClassGrid();
            availableStudentsGrid = CreateClassGrid();

            classListTitle = CreateClassLabel();
            classDetailsTitle = CreateClassLabel();
            enrolledStudentsTitle = CreateClassLabel();
            availableStudentsTitle = CreateClassLabel();

            classNameInput = new MaterialTextBox2
            {
                Dock = DockStyle.Fill,
                MaxLength = 100
            };

            classDescriptionInput =
                new MaterialMultiLineTextBox2
                {
                    Dock = DockStyle.Fill
                };

            createClassButton =
                CreateClassButton(HandleCreateClass);

            updateClassButton =
                CreateClassButton(HandleUpdateClass);

            deleteClassButton =
                CreateClassButton(HandleDeleteClass);

            clearClassButton =
                CreateClassButton(ClearClassEditor);

            enrollStudentButton =
                CreateClassButton(HandleEnrollStudent);

            removeStudentButton =
                CreateClassButton(HandleRemoveStudent);

            var classListCard = CreateClassCard();

            classListCard.Controls.Add(classesGrid);
            classListCard.Controls.Add(classListTitle);

            leftLayout.Controls.Add(classListCard, 0, 0);

            var detailsCard = CreateClassDetailsCard();

            leftLayout.Controls.Add(detailsCard, 0, 1);

            var enrolledCard = CreateMembershipCard(
                enrolledStudentsTitle,
                enrolledStudentsGrid,
                removeStudentButton);

            var availableCard = CreateMembershipCard(
                availableStudentsTitle,
                availableStudentsGrid,
                enrollStudentButton);

            rightLayout.Controls.Add(enrolledCard, 0, 0);

            rightLayout.Controls.Add(availableCard, 0, 1);

            mainLayout.Controls.Add(leftLayout, 0, 0);

            mainLayout.Controls.Add(rightLayout, 1, 0);

            tabClasses.Controls.Add(mainLayout);

            tabOgretmen.TabPages.Add(tabClasses);

            classesGrid.SelectionChanged += (sender, e) =>
            {
                if (!bindingClassLists)
                {
                    RunClassAction(UpdateClassSelection);
                }
            };

            enrolledStudentsGrid.SelectionChanged +=
                (sender, e) => UpdateMembershipButtons();

            availableStudentsGrid.SelectionChanged +=
                (sender, e) => UpdateMembershipButtons();

            tabOgretmen.SelectedIndexChanged +=
                (sender, e) =>
                {
                    if (tabOgretmen.SelectedTab == tabClasses)
                    {
                        RunClassAction(() =>
                            RefreshClassList(selectedClassId));
                    }
                };

            UpdateClassSelection();
        }

        // Creates the card with the class name, description and buttons.
        private MaterialCard CreateClassDetailsCard()
        {
            var card = CreateClassCard();

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4
            };

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 28));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 82));

            var buttonsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2
            };

            buttonsLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            buttonsLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            buttonsLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            buttonsLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            buttonsLayout.Controls.Add(
                createClassButton, 0, 0);

            buttonsLayout.Controls.Add(
                updateClassButton, 1, 0);

            buttonsLayout.Controls.Add(
                deleteClassButton, 0, 1);

            buttonsLayout.Controls.Add(
                clearClassButton, 1, 1);

            layout.Controls.Add(classDetailsTitle, 0, 0);

            layout.Controls.Add(classNameInput, 0, 1);

            layout.Controls.Add(
                classDescriptionInput, 0, 2);

            layout.Controls.Add(buttonsLayout, 0, 3);

            card.Controls.Add(layout);

            return card;
        }

        // Creates a card with a title and a student table.
        private MaterialCard CreateMembershipCard(
            MaterialLabel title,
            DataGridView grid,
            MaterialButton button)
        {
            var card = CreateClassCard();

            button.Dock = DockStyle.Bottom;
            button.Height = 38;

            card.Controls.Add(grid);
            card.Controls.Add(button);
            card.Controls.Add(title);

            return card;
        }

        // Creates an empty card with the shared style.
        private MaterialCard CreateClassCard()
        {
            return new MaterialCard
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(8),
                Padding = new Padding(12, 8, 12, 8)
            };
        }

        // Creates a title label with the shared style.
        private MaterialLabel CreateClassLabel()
        {
            return new MaterialLabel
            {
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = 28,

                FontType =
                    MaterialSkinManager.fontType.Subtitle1
            };
        }

        // Creates a button with the shared style and click action.
        private MaterialButton CreateClassButton(
            Action action)
        {
            var button = new MaterialButton
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                Margin = new Padding(3)
            };

            button.Click += (sender, e) =>
                RunClassAction(action);

            return button;
        }

        // Creates a read-only table with the shared style.
        private DataGridView CreateClassGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,

                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,

                AutoGenerateColumns = true,

                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,

                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,

                RowHeadersVisible = false,
                MultiSelect = false
            };

            // Reuse the existing teacher grid style.
            ConfigureGrid(grid);

            return grid;
        }

        // Writes all texts of the classes tab in the selected language.
        private void ApplyClassManagementLanguage()
        {
            if (tabClasses == null)
                return;

            tabClasses.Text =
                Localization.SelectText("Sınıflar", "Classes");

            classListTitle.Text =
                Localization.SelectText("Sınıf Listesi", "Class List");

            classDetailsTitle.Text =
                Localization.SelectText("Sınıf Bilgileri", "Class Details");

            enrolledStudentsTitle.Text =
                Localization.SelectText("Kayıtlı Öğrenciler",
                        "Enrolled Students");

            availableStudentsTitle.Text =
                Localization.SelectText("Eklenebilir Öğrenciler",
                        "Available Students");

            classNameInput.Hint =
                Localization.SelectText("Sınıf Adı", "Class Name");

            classDescriptionInput.Hint =
                Localization.SelectText("Açıklama", "Description");

            createClassButton.Text =
                Localization.SelectText("Oluştur", "Create");

            updateClassButton.Text =
                Localization.SelectText("Güncelle", "Update");

            deleteClassButton.Text =
                Localization.SelectText("Sil", "Delete");

            clearClassButton.Text =
                Localization.SelectText("Temizle", "Clear");

            enrollStudentButton.Text =
                Localization.SelectText("Öğrenci Ekle", "Enroll Student");

            removeStudentButton.Text =
                Localization.SelectText("Öğrenciyi Çıkar", "Remove Student");

            UpdateClassColumnHeaders();

            secSekmeler.Invalidate();

            if (tabOgretmen.SelectedTab == tabClasses)
            {
                RunClassAction(RefreshMembershipLists);
            }
        }

        // Puts new data into a table and removes the selection.
        private void BindClassGrid(
            DataGridView grid,
            DataTable data)
        {
            grid.DataSource = null;
            grid.Columns.Clear();

            grid.AutoGenerateColumns = true;

            grid.DataSource = data;

            grid.ClearSelection();
        }

        // Loads the teacher's classes again and keeps the selected class if possible.
        private void RefreshClassList(
            long? preferredId = null,
            string preferredName = null)
        {
            bindingClassLists = true;

            try
            {
                BindClassGrid(
                    classesGrid,
                    ClassService.GetClasses(ogretmenId));

                HideClassColumn(classesGrid, "ClassId");

                HideClassColumn(classesGrid, "Description");

                UpdateClassColumnHeaders();

                DataGridViewRow targetRow = null;

                foreach (DataGridViewRow row
                    in classesGrid.Rows)
                {
                    long id = Convert.ToInt64(
                        row.Cells["ClassId"].Value);

                    string name = Convert.ToString(
                        row.Cells["ClassName"].Value);

                    if ((preferredId.HasValue
                        && id == preferredId.Value)

                        || (!string.IsNullOrWhiteSpace(preferredName)

                        && string.Equals(
                            name,
                            preferredName,
                            StringComparison.OrdinalIgnoreCase)))
                    {
                        targetRow = row;
                        break;
                    }
                }

                if (targetRow == null
                    && classesGrid.Rows.Count > 0)
                {
                    targetRow = classesGrid.Rows[0];
                }

                if (targetRow != null)
                {
                    classesGrid.CurrentCell =
                        targetRow.Cells["ClassName"];

                    targetRow.Selected = true;
                }
            }
            finally
            {
                bindingClassLists = false;
            }

            UpdateClassSelection();
        }

        // Shows the selected class in the boxes and turns the buttons on or off.
        private void UpdateClassSelection()
        {
            selectedClassId = GetSelectedId(
                classesGrid, "ClassId");

            bool hasSelection = selectedClassId.HasValue;

            createClassButton.Enabled = !hasSelection;
            updateClassButton.Enabled = hasSelection;
            deleteClassButton.Enabled = hasSelection;

            if (hasSelection)
            {
                var row = classesGrid.SelectedRows[0];

                classNameInput.Text = Convert.ToString(
                    row.Cells["ClassName"].Value);

                classDescriptionInput.Text = Convert.ToString(
                    row.Cells["Description"].Value);
            }
            else
            {
                classNameInput.Clear();
                classDescriptionInput.Clear();
            }

            RefreshMembershipLists();
        }

        // Loads the students in the class and the students who can be added.
        private void RefreshMembershipLists()
        {
            if (selectedClassId.HasValue)
            {
                BindClassGrid(
                    enrolledStudentsGrid,

                    ClassService.GetClassStudents(
                        ogretmenId,
                        selectedClassId.Value));

                BindClassGrid(
                    availableStudentsGrid,

                    ClassService.GetAvailableStudents(
                        ogretmenId,
                        selectedClassId.Value));
            }
            else
            {
                BindClassGrid(
                    enrolledStudentsGrid, new DataTable());

                BindClassGrid(
                    availableStudentsGrid, new DataTable());
            }

            HideClassColumn(
                enrolledStudentsGrid, "StudentId");

            HideClassColumn(
                enrolledStudentsGrid, "JoinedAt");

            HideClassColumn(
                availableStudentsGrid, "StudentId");

            UpdateClassColumnHeaders();

            UpdateMembershipButtons();
        }

        // Hides a column of a table if it exists.
        private void HideClassColumn(
            DataGridView grid, string columnName)
        {
            if (grid.Columns.Contains(columnName))
            {
                grid.Columns[columnName].Visible = false;
            }
        }

        // Changes the title of a column if it exists.
        private void SetClassColumnHeader(
            DataGridView grid,
            string columnName,
            string header)
        {
            if (grid.Columns.Contains(columnName))
            {
                grid.Columns[columnName].HeaderText = header;
            }
        }

        // Writes the column titles of the class tables in the selected language.
        private void UpdateClassColumnHeaders()
        {
            SetClassColumnHeader(
                classesGrid, "ClassName",
                Localization.SelectText("Sınıf", "Class"));

            SetClassColumnHeader(
                classesGrid, "StudentCount",
                Localization.SelectText("Öğrenciler", "Students"));

            SetClassColumnHeader(
                classesGrid, "AssignmentCount",
                Localization.SelectText("Ödevler", "Assignments"));

            foreach (var grid in new[]
            {
                enrolledStudentsGrid,
                availableStudentsGrid
            })
            {
                SetClassColumnHeader(
                    grid, "FullName",
                    Localization.SelectText("Ad Soyad", "Full Name"));

                SetClassColumnHeader(
                    grid, "Username",
                    Localization.SelectText("Kullanıcı Adı", "Username"));
            }
        }

        // Returns the id in the selected row of a table, or null when nothing is selected.
        private static long? GetSelectedId(
            DataGridView grid,
            string columnName)
        {
            if (grid.SelectedRows.Count != 1
                || !grid.Columns.Contains(columnName))
            {
                return null;
            }

            return Convert.ToInt64(
                grid.SelectedRows[0]
                    .Cells[columnName].Value);
        }

        // Turns the add and remove student buttons on or off.
        private void UpdateMembershipButtons()
        {
            enrollStudentButton.Enabled =
                selectedClassId.HasValue

                && GetSelectedId(
                    availableStudentsGrid,
                    "StudentId").HasValue;

            removeStudentButton.Enabled =
                selectedClassId.HasValue

                && GetSelectedId(
                    enrolledStudentsGrid,
                    "StudentId").HasValue;
        }

        // Checks that a class name is written before saving.
        private bool ValidateClassInput()
        {
            if (string.IsNullOrWhiteSpace(
                classNameInput.Text))
            {
                ShowClassWarning(
                    Localization.SelectText(
                        "Sınıf adı boş bırakılamaz.",
                        "Class name cannot be empty."));

                return false;
            }

            return true;
        }

        // Creates a new class from the boxes.
        private void HandleCreateClass()
        {
            if (!ValidateClassInput())
                return;

            string name = classNameInput.Text.Trim();

            bool created = ClassService.CreateClass(
                ogretmenId,
                name,
                classDescriptionInput.Text);

            if (!created)
            {
                ShowClassWarning(
                    Localization.SelectText(
                        "Sınıf oluşturulamadı. İsim zaten kullanılıyor olabilir.",
                        "Class could not be created. The name may already exist."));

                return;
            }

            RefreshClassList(preferredName: name);
        }

        // Saves the changes of the selected class.
        private void HandleUpdateClass()
        {
            if (!selectedClassId.HasValue
                || !ValidateClassInput())
                return;

            bool updated = ClassService.UpdateClass(
                ogretmenId,
                selectedClassId.Value,
                classNameInput.Text,
                classDescriptionInput.Text);

            if (!updated)
            {
                ShowClassWarning(
                    Localization.SelectText(
                        "Sınıf güncellenemedi.",
                        "Class could not be updated."));

                return;
            }

            RefreshClassList(selectedClassId);
        }

        // Deletes the selected class after asking the teacher.
        private void HandleDeleteClass()
        {
            if (!selectedClassId.HasValue)
                return;

            DialogResult result = MessageBox.Show(
                Localization.SelectText(
                    "Bu sınıfı silmek istediğinizden emin misiniz?",
                    "Are you sure you want to delete this class?"),

                Localization.SelectText("Onay", "Confirm"),

                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            bool deleted = ClassService.DeleteClass(
                ogretmenId,
                selectedClassId.Value);

            if (!deleted)
            {
                ShowClassWarning(
                    Localization.SelectText(
                        "Sınıf silinemedi. Sınıfa ait ödevler olabilir.",
                        "Class could not be deleted. It may contain assignments."));

                return;
            }

            RefreshClassList();
        }

        // Adds the selected student to the selected class.
        private void HandleEnrollStudent()
        {
            long? studentId = GetSelectedId(
                availableStudentsGrid, "StudentId");

            if (!selectedClassId.HasValue
                || !studentId.HasValue)
                return;

            bool enrolled = ClassService.EnrollStudent(
                ogretmenId,
                selectedClassId.Value,
                studentId.Value);

            if (!enrolled)
            {
                ShowClassWarning(
                    Localization.SelectText(
                        "Öğrenci eklenemedi.",
                        "Student could not be enrolled."));

                return;
            }

            RefreshClassList(selectedClassId);
        }

        // Removes the selected student from the class after asking the teacher.
        private void HandleRemoveStudent()
        {
            long? studentId = GetSelectedId(
                enrolledStudentsGrid, "StudentId");

            if (!selectedClassId.HasValue
                || !studentId.HasValue)
                return;

            DialogResult result = MessageBox.Show(
                Localization.SelectText(
                    "Öğrenci sınıftan çıkarılsın mı?",
                    "Remove this student from the class?"),

                Localization.SelectText("Onay", "Confirm"),

                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            bool removed = ClassService.RemoveStudent(
                ogretmenId,
                selectedClassId.Value,
                studentId.Value);

            if (!removed)
            {
                ShowClassWarning(
                    Localization.SelectText(
                        "Öğrenci çıkarılamadı. Mevcut teslimleri olabilir.",
                        "Student could not be removed. Existing submissions may be present."));

                return;
            }

            RefreshClassList(selectedClassId);
        }

        // Empties the class boxes and removes the selection.
        private void ClearClassEditor()
        {
            bindingClassLists = true;

            try
            {
                classesGrid.ClearSelection();
            }
            finally
            {
                bindingClassLists = false;
            }

            UpdateClassSelection();
        }

        // Shows a warning message on the classes tab.
        private void ShowClassWarning(string message)
        {
            MessageBox.Show(
                message,
                Localization.SelectText("Uyarı", "Warning"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        // Runs a class action and shows a friendly message if something goes wrong.
        private void RunClassAction(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    Localization.SelectText(
                        "Sınıf işlemi başarısız: ",
                        "Class operation failed: ")
                    + ex.Message,

                    Localization.SelectText("Hata", "Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}