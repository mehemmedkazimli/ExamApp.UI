using ExamApp.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ExamApp.UI
{
    public partial class FrmStudents : Form
    {
        IExamRepository repo = new ExamRepository();

        public FrmStudents()
        {
            InitializeComponent();
            Yukle();
        }

        void Yukle()
        {
            dgvStudents.DataSource = repo.GetStudents()
                .Select(s => new { Id = s.StudentId, AdSoyad = s.FullName, Qrup = s.GroupName })
                .ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtFullName.Text == "" || txtGroup.Text == "")
            {
                MessageBox.Show("Butun xanalari doldurun!");
                return;
            }

            repo.AddStudent(new Student
            {
                FullName = txtFullName.Text,
                GroupName = txtGroup.Text
            });

            txtFullName.Clear();
            txtGroup.Clear();
            Yukle();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvStudents.CurrentRow.Cells["Id"].Value);
            repo.DeleteStudent(id);
            Yukle();
        }
    }
}