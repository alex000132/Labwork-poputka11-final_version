using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Labwork_poputka11_final_version
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Добро пожаловать!", "Приветствие", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MessageBox.Show(DateTime.Now.ToString(""), DateTime.Now.ToString("hh:mm"));
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
           "Вы действительно хотите закрыть форму?",
           "Закрытие",
           MessageBoxButtons.YesNo,
           MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void task2_Click(object sender, EventArgs e)
        {
            LabForm labForm = new LabForm();
            labForm.Show();
        }

        private void task3_Click(object sender, EventArgs e)
        {
            DateForm dateForm = new DateForm();
            dateForm.ShowDialog();
        }
    }
}
