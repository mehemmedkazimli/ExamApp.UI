using ExamApp.Data;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ExamApp.UI
{
    public partial class FrmSubjects : Form
    {
        IExamRepository repo = new ExamRepository();

        public FrmSubjects()
        {
            InitializeComponent();
            Yukle();
        }

        void Yukle()
        {
            dgvSubjects.DataSource = repo.GetSubjects()
                .Select(s => new { Id = s.SubjectId, Fenn = s.Name })
                .ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtSubjectName.Text == "")
            {
                MessageBox.Show("Fenn adini yazin!");
                return;
            }

            repo.AddSubject(new Subject { Name = txtSubjectName.Text });
            txtSubjectName.Clear();
            Yukle();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSubjects.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvSubjects.CurrentRow.Cells["Id"].Value);
            repo.DeleteSubject(id);
            Yukle();
        }
    }
}