using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace work14
{
    public partial class FormOsn : Form
    {
        public FormOsn()
        {
            InitializeComponent();
            SelectFunction.SelectedIndex = 0;
            radioButton_radian.Checked = true;
            dataGridView_XY.Columns.Add("XColumn", "X");
            dataGridView_XY.Columns.Add("YColumn", "Y");
            dataGridView_XY.RowHeadersVisible = false;
            dataGridView_XY.ReadOnly = true;
            button_return.Enabled = false;
            button_build.Enabled = false;
            dataGridView_XY.AllowUserToAddRows = false;

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            


            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '-' && textBox_begin.SelectionStart == 0 && !textBox_begin.Text.Contains('-'))
                return;
            if (e.KeyChar == ',' && textBox_begin.SelectionStart == 1 && !textBox_begin.Text.Contains(','))
                return;

            e.Handled = true;
        }

        

        

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '-' && textBox_end.SelectionStart == 0 && !textBox_end.Text.Contains('-'))
                return;

            if (e.KeyChar == ',' && textBox_end.SelectionStart == 1 && !textBox_end.Text.Contains(','))
                return;

            e.Handled = true;
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '-' && textBox_step.SelectionStart == 0 && !textBox_step.Text.Contains('-'))
                return;

            if (e.KeyChar == ',' && textBox_step.SelectionStart == 1 && !textBox_step.Text.Contains(','))
                return;

            
            e.Handled = true;
        }

        private void button_build_Click(object sender, EventArgs e)
        {
            if(matrix.GetLength(0) > 50)
            {
                MessageBox.Show("Точек для построения графика должно быть меньше 50");
                return;
            }
            try
            {
                Graph a = new Graph(matrix, SelectFunction.SelectedIndex);
                this.Hide();
                a.ShowDialog();
                this.Show();
            }
            catch (Exception ex)
            { MessageBox.Show("Что-то пошло не так, возможно вы не создали точки для построения графика \n"+ ex.Message); }
            
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '-' && textBox_a.SelectionStart == 0 && !textBox_a.Text.Contains('-'))
                return;

            if (e.KeyChar == ',' && textBox_a.SelectionStart == 1 && !textBox_a.Text.Contains(','))
                return;

            e.Handled = true;
        }

        private double[,] matrix;

        private void Operation(Func<double, double, double> MathOperation)       // функция которая заполняет массив значениями х и у, делегат для расчета значений 
        {
            try
            {
                double x; double x_last; double step;
               
               
                double y;
                double res1;
                x = Convert.ToDouble(textBox_begin.Text);
                x_last = Convert.ToDouble(textBox_end.Text);
                step = Convert.ToDouble(textBox_step.Text);

                for (int i = 0; i < matrix.GetLength(0); i++) {
                    res1 = MathOperation(x, Convert.ToDouble(textBox_a.Text));
                    y = res1 * Math.Pow(Math.E, x);
                    matrix[i, 0] = Math.Round(x, 3);
                    matrix[i, 1] = Math.Round(y, 3);
                    
                    x = Math.Round(x + step, 1);
                }

                if (radioButton_grade.Checked)     // перевожу ражианы в градусы, если это нужно 
                {
                    for (int i = 0; i < matrix.GetLength(0); i++)
                    {
                        matrix[i, 0] = Math.Round(matrix[i, 0] * (180 / Math.PI), 3);
                    }
                }
               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message);
            }
           
        }
        private double COS(double x, double a)
        {
            return Math.Cos(x * a);
        }
        private double _COS(double x, double a)
        {
            return -Math.Cos(x * a);
        }
        private double _SIN(double x, double a)
        {
            return -Math.Sin(x * a);
        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {



            double rows = Convert.ToDouble(textBox_end.Text) - Convert.ToDouble(textBox_begin.Text);
            rows = rows / Math.Abs(Convert.ToDouble(textBox_step.Text));
            matrix = new double[(int)rows + 1, 2];
            if (SelectFunction.SelectedIndex == 0)
            {
                Operation(COS);
            }
            else if (SelectFunction.SelectedIndex == 1)
            {
                Operation(_COS);
            }
            else if (SelectFunction.SelectedIndex == 2)
            {
                Operation(_SIN);
            }

            dataGridView_XY.Rows.Clear();

            
            int rowsCount = matrix.GetLength(0);
            for (int i = 0; i < rowsCount; i++)
            {
                dataGridView_XY.Rows.Add($"{matrix[i, 0]}", $"{matrix[i, 1]}");

            }
            if(matrix.GetLength(0) > 0)
                {
                    button_build.Enabled = true;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так: " + ex.Message);
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            CheckTextBoxes();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            CheckTextBoxes();
        }

        private void CheckTextBoxes()
        {
            
            if (string.IsNullOrWhiteSpace(textBox_begin.Text) ||
                string.IsNullOrWhiteSpace(textBox_end.Text) ||
                string.IsNullOrWhiteSpace(textBox_step.Text) ||
                string.IsNullOrWhiteSpace(textBox_a.Text))
            {
                button_return.Enabled = false;
            }
            else
            {
                button_return.Enabled = true;
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            CheckTextBoxes();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            CheckTextBoxes();
        }
    }
}
