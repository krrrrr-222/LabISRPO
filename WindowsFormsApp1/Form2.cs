using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2(int students, int hours, int subgroups, int total)
        {
            InitializeComponent();

            lblStudents.Text = "Студентов в группе: " + students;
            lblHours.Text = "Часов по плану: " + hours;
            lblSubgroups.Text = "Подгрупп: " + subgroups;
            lblTotal.Text = "Итого часов: " + total;
        }
    }
}
