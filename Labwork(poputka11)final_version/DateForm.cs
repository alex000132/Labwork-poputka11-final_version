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
    public partial class DateForm : LabForm
    {
        public DateForm()
        {
            InitializeComponent();
        }

        private void DateForm_Load(object sender, EventArgs e)
        {
            this.Text = "Задание №3";
            label2.Text = DateTime.Now.ToShortDateString();
        }
    }
}
