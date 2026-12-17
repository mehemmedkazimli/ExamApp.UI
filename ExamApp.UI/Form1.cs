using System;
using System.Windows.Forms;

namespace ExamApp.UI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSubjects_Click(object sender, EventArgs e)
        {
            new FrmSubjects().ShowDialog();
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            new FrmStudents().ShowDialog();
        }

        private void btnExams_Click(object sender, EventArgs e)
        {
            new FrmExams().ShowDialog();
        }
    }
}