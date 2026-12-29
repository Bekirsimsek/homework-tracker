using System;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace HomeworkTracker
{
    public partial class TeacherForm
    {
        private MaterialComboBox assignmentClassPicker;

        // Adds the class picker to the assignment form.
        private void InitializeAssignmentClassPicker()
        {
            assignmentClassPicker = new MaterialComboBox
            {
                Name = "assignmentClassPicker",

                Hint = "Class",

                Dock = DockStyle.Fill,

                DropDownStyle =
                    ComboBoxStyle.DropDownList,

                Margin = new Padding(0, 3, 0, 3)
            };

            // Create an additional row above the existing buttons.
            tlpOdevDetay.SuspendLayout();

            tlpOdevDetay.RowCount = 4;

            tlpOdevDetay.RowStyles[2].Height = 56;

            tlpOdevDetay.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 52));

            tlpOdevDetay.SetRow(tlpOdevButon, 3);

            tlpOdevDetay.Controls.Add(
                assignmentClassPicker, 0, 2);

            tlpOdevDetay.SetColumnSpan(
                assignmentClassPicker, 3);

            tlpOdevler.RowStyles[1].Height += 56;

            tlpOdevDetay.ResumeLayout(true);

            Load += (sender, e) =>
                RunClassAction(RefreshAssignmentClasses);

            // Reload classes when returning to Assignments.
            tabOgretmen.SelectedIndexChanged +=
                (sender, e) =>
                {
                    if (tabOgretmen.SelectedTab == tabOdevler)
                    {
                        RunClassAction(() =>
                        {
                            RefreshAssignmentClasses();
                            RefreshAssignmentList();
                        });
                    }
                };
        }

        // Fills the class picker with the teacher's classes.
        private void RefreshAssignmentClasses()
        {
            assignmentClassPicker.DataSource = null;

            assignmentClassPicker.DisplayMember =
                "ClassName";

            assignmentClassPicker.ValueMember =
                "ClassId";

            assignmentClassPicker.DataSource =
                ClassService.GetClasses(ogretmenId);

            ResetAssignmentClassSelection();
        }

        // Removes the selected class in the assignment form.
        private void ResetAssignmentClassSelection()
        {
            assignmentClassPicker.Enabled = true;

            assignmentClassPicker.SelectedIndex =
                assignmentClassPicker.Items.Count == 1
                    ? 0
                    : -1;
        }

        // Returns the class chosen for the assignment, or null when none is chosen.
        private long? GetAssignmentClassId()
        {
            if (assignmentClassPicker.SelectedIndex < 0)
                return null;

            long classId;

            if (long.TryParse(
                Convert.ToString(
                    assignmentClassPicker.SelectedValue),
                out classId))
            {
                return classId;
            }

            return null;
        }

        // Selects the given class in the class picker.
        private void SelectAssignmentClass(long classId)
        {
            assignmentClassPicker.SelectedValue = classId;

            // An existing assignment cannot be moved
            // to another class.
            assignmentClassPicker.Enabled = false;
        }

        // Writes the class picker text in the selected language.
        private void ApplyAssignmentClassLanguage()
        {
            assignmentClassPicker.Hint =
                Localization.SelectText("Sınıf", "Class");
        }
    }
}