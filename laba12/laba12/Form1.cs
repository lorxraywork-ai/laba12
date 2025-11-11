using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace laba12
{
    public partial class Form_2massiv : Form
    {
        public Form_2massiv()
        {
            InitializeComponent();
            radioButton_manually.Checked = true;
           
            numericUpDown_column.Maximum = 100;
       
            
            numericUpDown_column.Minimum = 1;

            dataGridView1.Columns.Add($"{numericUpDown_column.Value}", $"{numericUpDown_column.Value}");
            dataGridView1.Rows.Add();
            dataGridView1.ColumnHeadersVisible = false;
            dataGridView1.RowHeadersVisible = false;
        }
        private void DataGridRefresh() //перерписываю datagrid
        {
           
            dataGridView1.Columns.Clear();                       
            dataGridView1.Rows.Clear();

            for (int i = 0; i < numericUpDown_column.Value; i++)
            {
                dataGridView1.Columns.Add($"Column{i}", $"{i}");
            }
            for (int y = 0; y < numericUpDown_column.Value; y++)
            {
                dataGridView1.Rows.Add();
            }

            
            


        }
        private void DataGridPaint()
        {
   
            try
            {
                for (int i = 0; i < numericUpDown_column.Value; i++)
                {
                    for (int y = 0; y < numericUpDown_column.Value; y++)
                    {
                        try
                        {
                            dataGridView1.Rows[i].Cells[y].Value = Array2[i, y];
                        }
                        catch { }
                        
                    }


                }
            }
            catch { }
            
        }

        private void ArrayRefresh()
        {
            Random rnd = new Random();
            int rows = Array2.GetLength(0);
            int cols = Array2.GetLength(1);

            int[,] copy = new int[rows, cols];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    copy[i, j] = Array2[i, j];

            Array2 = new int[Convert.ToInt32(numericUpDown_column.Value), Convert.ToInt32(numericUpDown_column.Value)];



            if (true)
            {
                for (int i = 0; i < numericUpDown_column.Value; i++)
                {
                    for (int y = 0; y < numericUpDown_column.Value; y++)
                    {
                        int row = i;
                        int col = y;
                        if (row >= 0 && row < copy.GetLength(0) && col >= 0 && col < copy.GetLength(1))
                        {
                            Array2[i, y] = copy[i, y];
                        }
                       

                    }


                }
            }
            
        }

        private void DataGridWrite()
        {

            Random rnd = new Random();
            Array2 = new int[Convert.ToInt32(numericUpDown_column.Value), Convert.ToInt32(numericUpDown_column.Value)];
            if (radioButton_random.Checked)
            {
                for (int i = 0; i < numericUpDown_column.Value; i++)
                {
                    for (int y = 0; y < numericUpDown_column.Value; y++)
                    {
                       
                     int num = rnd.Next(-100, 100);
                     dataGridView1.Rows[i].Cells[y].Value = $"{num}";
                     Array2[i, y] = num;
                        
                        
                    }


                }
            }
            else if (radioButton_manually.Checked)
            {
                for (int i = 0; i < numericUpDown_column.Value; i++)
                {
                    for (int y = 0; y < numericUpDown_column.Value; y++)
                    {
                        
                       
                        Array2[i, y] = Convert.ToInt32(dataGridView1.Rows[i].Cells[y].Value);
                    }


                }
            }
        }

        private void dataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.CellStyle.BackColor = Color.Aquamarine;
        }
        private int[,] Array2 = new int[1, 1];
        protected List<int[,]> Array = new List<int[,]>();
        private int count_stroke = 1;
        private int count_column = 1;

        

        private void numericUpDown_column_ValueChanged(object sender, EventArgs e)
        {
            //Array.Add(new int[,] { { Convert.ToInt32(numericUpDown_stroke.Value), Convert.ToInt32(numericUpDown_column.Value) } });
            ArrayRefresh();
            this.Refresh();
        }

        private void Form_2massiv_Paint(object sender, PaintEventArgs e)
        {
            DataGridRefresh();
            
            DataGridPaint();
            label1.Text = $"Размер массива {Array2.GetLength(0)}";
            


        }

        private void button_return_Click(object sender, EventArgs e)
        {
           MathForm a = new MathForm();
            Array2 = a.SwapOfMin(Array2);
            label_return.Visible = true;
            label_return.Text = a.ReturnOfSwap();
            this.Refresh();
/*
            label2.Text = " ";
            for (int i = 0; i < Array2.GetLength(0); i++)
            {
                for (int y = 0; y < Array2.GetLength(1); y++)
                {
                    label2.Text += " " + Array2[i, y].ToString();
                }
                label2.Text += "\n";
            }*/
        }

        private void radioButton_random_CheckedChanged(object sender, EventArgs e)
        {
            numericUpDown_column.Visible = true;
            dataGridView1.ReadOnly = true;
            DataGridWrite();

        }

        private void radioButton_manually_CheckedChanged(object sender, EventArgs e)
        {
            dataGridView1.ReadOnly = false;

            numericUpDown_column.Visible = true;
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (radioButton_manually.Checked)
            {
                int row = e.RowIndex;
                int col = e.ColumnIndex;

                var cellValue = dataGridView1.Rows[row].Cells[col].Value;
                if(int.TryParse(cellValue?.ToString(), out int newValue))
                {
                    Array2[row, col] = newValue;
                }
                else
                {
                    MessageBox.Show("Введите только цифры!", "Error");
                    dataGridView1.Rows[row].Cells[col].Value = 0;
                }

            }
           
           
        }

        private void radioButton_file_CheckedChanged(object sender, EventArgs e)
        {
            dataGridView1.ReadOnly = true;

            if (radioButton_file.Checked)
            {
                numericUpDown_column.Visible = false;

                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                openFileDialog.Title = "Выберите файл";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    List<int[]> num = new List<int[]>();

                    using (StreamReader reader = new StreamReader(filePath))
                    {

                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            int[] numbers = line
                            .Split(' ')
                            .Select(int.Parse)
                            .ToArray();
                            num.Add(numbers);



                        }
                    }

                    int rows = num.Count;
                    Array2 = new int[rows, rows];

                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < rows; j++)
                        {
                            Array2[i, j] = num[i][j];
                        }
                    }
                    numericUpDown_column.Value = rows;
                    this.Refresh();

                }





            }


        }
    }
}
