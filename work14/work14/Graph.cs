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

namespace work14
{
    public partial class Graph : Form
    {
        public Graph(double[,] m, int function)
        {
            InitializeComponent();
   
            matrix = m;
            chart1.Series.Clear();
            string func;

            if (function == 0)
                func = "Cos(ax) ⋅ e^x";
            else if (function == 1) 
                func = "-Cos(ax) ⋅ e^x";
            else
            {
                func = "-Sin(ax) ⋅ e^x";
            }


            try
            {
                Series series1 = new Series(func)
                {
                    ChartType = SeriesChartType.Spline,
                    BorderWidth = 4,
                };
                chart1.Series.Add(series1);
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    chart1.Series[0].Points.AddXY(matrix[i, 0], matrix[i, 1]);

                }
                Title title = new Title("Мой график");
                title.Name = "MainTitle";
                chart1.Titles.Add(title);
            }
            catch (Exception ex)
            { MessageBox.Show("Что-то пошло не так" + ex); }
           

            chart1.Series[0].Color = Color.Blue;
            ColorBack = this.BackColor;
            ColorLine = Color.Blue;
            Legend = chart1.Legends[0].Enabled;
            Heigh = chart1.Titles["MainTitle"].Visible;
            Depth = chart1.Series[0].BorderWidth;
            Line = true;
        }
        private double[,] matrix;

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "PNG Image|*.png";
                    saveFileDialog.Title = "Сохранить график как PNG";
                    saveFileDialog.FileName = "график.png";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        chart1.SaveImage(saveFileDialog.FileName, ChartImageFormat.Png);
                    }
                }
            }
            catch (Exception ex)
            { MessageBox.Show("Что-то пошло не так: " + ex.Message); }

        }

        private void button_settings_Click(object sender, EventArgs e)
        {
            Setting s = new Setting(this);
            this.Hide();
            s.ShowDialog();
            this.Show();
            settings_enter();
        }
        private void settings_enter()
        {
            chart1.Legends[0].Enabled = Legend;
            chart1.Titles["MainTitle"].Visible = Heigh;
            chart1.Series[0].BorderWidth = Depth;

            if (Line)
                chart1.Series[0].ChartType = SeriesChartType.Spline;
            else
                chart1.Series[0].ChartType = SeriesChartType.Point;

            chart1.Series[0].Color = ColorLine;
            this.BackColor = ColorBack;
        }
       
        
       
        
        

        public Color ColorLine { get; set; }

        public bool Line { get; set; }
        public bool Heigh { get; set; }
        public int Depth { get; set; }
        public Color ColorBack { get; set; }
        public bool Legend { get; set; }

    }
}
