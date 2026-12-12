using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnCalc_Click(object sender, EventArgs e)
        {
            int students = (int)numStudents.Value;
            int hours = (int)numHours.Value;

            // при числе студентов больше 25 группа делится на две подгруппы
            int subgroups = students > 25 ? 2 : 1;
            int total = hours + (subgroups - 1) * (hours / 2);

            using (var form2 = new Form2(students, hours, subgroups, total))
            {
                form2.ShowDialog(this);
            }

            lblHint.Text = "Последний расчёт: " + total + " ч.";
        }
    }
}
