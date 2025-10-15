using BusinessLogic;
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
        public Logic logic = new Logic();
        public Form1()
        {
            InitializeComponent();
            logic.SetOnReload(() =>
            {

                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() =>
                    {
                        UpdateStudentList();
                        reload_gistogram();
                    }));
                }
                else
                {
                    UpdateStudentList();
                    reload_gistogram();
                }
            });
            UpdateStudentList();
            reload_gistogram();
        }
        public void UpdateStudentList()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(UpdateStudentList));
                return;
            }
            dataGridView1.SuspendLayout();
            try
            {
                dataGridView1.Rows.Clear();
                foreach (var student in logic.GetList())
                {
                    dataGridView1.Rows.Add(student.Item1, student.Item3, student.Item2, student.Item4);
                }
            }
            finally
            {
                dataGridView1.ResumeLayout();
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
            if (int.TryParse(textBox4.Text, out int id))
                logic.DeleteStudent(id);
            UpdateStudentList();
            reload_gistogram();
            logic.GetList();
            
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
    }
}
