using BusinessLogic;
using DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ProgaLaba1
{
    public partial class Form1 : Form
    {
        public Logic logic;
        public Form1()
        {
            InitializeComponent();

            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\ProgaLabs\ProgaLaba2\DataAccess\StudentsDB.mdf;Integrated Security=True";
            var repo = new DapperStudentRepository(connectionString);
            var repo1 = new EfStudentRepository();
            var service = new StudentService(repo, @"C:\ProgaLabs\updated.flag");
            logic = new Logic(service, @"C:\ProgaLabs\updated.flag", UpdateStudentList);

            UpdateStudentList();
        }
        public void UpdateStudentList()
        {

            if (dataGridView1.InvokeRequired)
            {
                dataGridView1.Invoke(new Action(UpdateStudentList));
            }
            else
            {
                var students = logic.GetList();
                dataGridView1.Rows.Clear();
                foreach (var st in students)
                    dataGridView1.Rows.Add(st.Item1, st.Item3, st.Item2, st.Item4);
                reload_gistogram();
            }


        }

        public void button1_Click(object sender, EventArgs e)
        {

        }

        public void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        public void button3_Click(object sender, EventArgs e)
        {
            Form2 newForm = new Form2();
            newForm.init(this);
            newForm.Show();
        }

        public void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        public void button2_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(textBox4.Text);
            logic.DeleteStudent(id);
            UpdateStudentList();
            reload_gistogram();            
        }

        public void chart1_Click(object sender, EventArgs e)
        {
            logic.GetGistogram();
        }

        public void reload_gistogram()
        {
            
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            
            ChartArea area = new ChartArea("Default");
            chart1.ChartAreas.Add(area);
            chart1.ChartAreas[0].AxisY.Interval = 1;        
            Series series = new Series("Направления");
            series.ChartType = SeriesChartType.Column;
            chart1.Series.Add(series);

            series.Points.Clear();
            foreach (var speciality in logic.GetGistogram())
            {
                series.Points.AddXY(speciality.Key, speciality.Value);
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            int id;
            if (int.TryParse(textBox1.Text, out id))
            {
                var student = logic.GetById(id);
                MessageBox.Show(student != null
                    ? $"Id: {student.Id}\nИмя: {student.Name}\nСпециальность: {student.Speciality}\nГруппа: {student.Group}"
                    : "Студент не найден!");
            }
        }
    }
}
