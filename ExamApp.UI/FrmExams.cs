using ExamApp.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ExamApp.UI
{
    public partial class FrmExams : Form
    {
        IExamRepository repo = new ExamRepository();

        public FrmExams()
        {
            InitializeComponent();
            Yukle();
        }

        void Yukle()
        {
            cmbStudent.DataSource = repo.GetStudents();
            cmbStudent.DisplayMember = "FullName";
            cmbStudent.ValueMember = "StudentId";

            cmbSubject.DataSource = repo.GetSubjects();
            cmbSubject.DisplayMember = "Name";
            cmbSubject.ValueMember = "SubjectId";

            dgvResults.DataSource = repo.GetResults()
                .Select(r => new
                {
                    Id = r.ExamResultId,
                    Telebe = r.Student.FullName,
                    Qrup = r.Student.GroupName,
                    Fenn = r.Subject.Name,
                    Bal = r.Score,
                    Netice = r.Score >= 51 ? "Kecdi" : "Kesildi"
                })
                .ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbStudent.SelectedValue == null || cmbSubject.SelectedValue == null)
            {
                MessageBox.Show("Evvelce telebe ve fenn elave edin!");
                return;
            }

            int bal;
            if (int.TryParse(txtScore.Text, out bal) == false || bal < 0 || bal > 100)
            {
                MessageBox.Show("Bal 0-100 arasi eded olmalidir!");
                return;
            }

            repo.AddResult(new ExamResult
            {
                StudentId = Convert.ToInt32(cmbStudent.SelectedValue),
                SubjectId = Convert.ToInt32(cmbSubject.SelectedValue),
                Score = bal
            });

            txtScore.Clear();
            Yukle();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvResults.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvResults.CurrentRow.Cells["Id"].Value);
            repo.DeleteResult(id);
            Yukle();
        }
    }
}