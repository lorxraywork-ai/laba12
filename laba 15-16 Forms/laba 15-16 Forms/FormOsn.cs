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
using Mylib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace laba_15_16_Forms
{
    public partial class FormOsn : Form
    {
        public FormOsn()
        {
            InitializeComponent();
            textBox_y_Array1.Text = "0";
            textBox_y_Array2.Text = "0";
            radioButton_Random_100_100_Array2.Checked = true;
            radioButton_Random_100_100_Array1.Checked = true;
            dataGridView_Array1.ColumnHeadersVisible = false;
            dataGridView_Array1.AllowUserToAddRows = false;

            dataGridView_Array2.ColumnHeadersVisible = false;
            dataGridView_Array2.AllowUserToAddRows = false;

            dataGridView_SumOrMinusArray.ColumnHeadersVisible = false;
            dataGridView_SumOrMinusArray.AllowUserToAddRows = false;



        }










        private void textBox_N1_Array1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '-' && textBox_N1_Array1.SelectionStart == 0 && !textBox_N1_Array1.Text.Contains('-'))
                return;


            e.Handled = true;
        }

        private void textBox_N2_Array1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '-' && textBox_N2_Array1.SelectionStart == 0 && !textBox_N2_Array1.Text.Contains('-'))
                return;


            e.Handled = true;
        }

        private void textBox_N1_Array2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '-' && textBox_N1_Array2.SelectionStart == 0 && !textBox_N1_Array2.Text.Contains('-'))
                return;


            e.Handled = true;
        }

        private void textBox_N2_Array2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '-' && textBox_N2_Array2.SelectionStart == 0 && !textBox_N2_Array2.Text.Contains('-'))
                return;


            e.Handled = true;
        }

        private void textBox_y_Array1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '-' && textBox_y_Array1.SelectionStart == 0 && !textBox_y_Array1.Text.Contains('-'))
                return;


            e.Handled = true;
        }

        private void textBox_y_Array2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '-' && textBox_y_Array2.SelectionStart == 0 && !textBox_y_Array2.Text.Contains('-'))
                return;


            e.Handled = true;
        }





        MyArray arr1;


        private void button_returnArray1_Click(object sender, EventArgs e)
        {
            arr1 = new MyArray(Convert.ToInt32(numericUpDown_lenghArray1.Value));

            if (radioButton_Random_100_100_Array1.Checked)
            {
                arr1.FillArray(-100, 101);
            }
            else if (radioButton_Random_0_N1_Array1.Checked)
            {
                int n1 = Convert.ToInt32(textBox_N1_Array1.Text);
                if (n1 > 0)
                    arr1.FillArray(0, n1);
                else
                {
                    MessageBox.Show("Поле n1 заполнено неверно, введите число строго больше 0");
                    return;
                }


            }
            else if (radioButton_Random_N1_N2_Array1.Checked)
            {
                int n1 = Convert.ToInt32(textBox_N1_Array1.Text);
                int n2 = Convert.ToInt32(textBox_N2_Array1.Text);
                if (n1 < n2)
                    arr1.FillArray(n1, n2);
                else
                {
                    MessageBox.Show("Поля n1 и n2 заполнены неверно, n2 должно быть больше n1");
                    return;
                }

            }
            else if (radioButton_Random_FromFile_Array1.Checked)
            {
                try
                {
                    OpenFileDialog openFileDialog = new OpenFileDialog();
                    openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                    openFileDialog.Title = "Выберите файл";

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string path = openFileDialog.FileName;

                        // Считать первую строку
                        string firstLine = File.ReadLines(path).FirstOrDefault(); // или File.ReadAllText(path)
                        arr1.FillArrayFromStroke(firstLine);
                        numericUpDown_lenghArray1.Value = arr1.Arr.Length;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Выберите правильный формат файла");
                    return;
                }



            }

            PrintDataGrid();

            label_Array1.Text = $"Массив 1 [{arr1.Arr.Length}]";
        }

        private void PrintDataGrid()
        {
            int[] array = arr1.Arr;

            dataGridView_Array1.Columns.Clear();
            dataGridView_Array1.Rows.Clear();

            // Добавляем колонки по количеству элементов
            for (int i = 0; i < array.Length; i++)
            {
                dataGridView_Array1.Columns.Add("col" + i, "Элемент " + i);
            }

            // Создаём одну строку и заполняем значениями
            object[] row = new object[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                row[i] = array[i];
            }
            dataGridView_Array1.Rows.Add(row);

        }

        private void button_Array1UP_Click(object sender, EventArgs e)
        {
            if (arr1 != null)
            {
                arr1.ArrayUp();
                PrintDataGrid();
            }
            else
            {
                MessageBox.Show("массив не был задан ");
            }

        }

        private void button_Array1Down_Click(object sender, EventArgs e)
        {
            if (arr1 != null)
            {
                arr1.ArrayDown();
                PrintDataGrid();
            }
            else
            {
                MessageBox.Show("массив не был задан ");
            }
        }

        private void button_Array1StuckNumber_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox_y_Array1.Text) && arr1 != null)
            {
                arr1.ArrayStuckWitchNumber(Convert.ToInt32(textBox_y_Array1.Text));
                PrintDataGrid();
            }

            else
            {
                MessageBox.Show("поле у возможно пустое, либо массив был не задан ");
            }
        }

        private void button_Array1MinusNumber_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrWhiteSpace(textBox_y_Array1.Text) && arr1 != null)
            {
                arr1.ArrayMinusNumber(Convert.ToInt32(textBox_y_Array1.Text));
                PrintDataGrid();
            }
            else
            {
                MessageBox.Show("поле у возможно пустое, либо массив был не задан ");
            }

        }


        MyArray arr2;
        private void button_returnArray2_Click(object sender, EventArgs e)
        {
            arr2 = new MyArray(Convert.ToInt32(numericUpDown_lenghArray2.Value));

            if (radioButton_Random_100_100_Array2.Checked)
            {
                arr2.FillArray(-100, 100);
            }
            else if (radioButton_Random_0_N1_Array2.Checked)
            {
                int n1 = Convert.ToInt32(textBox_N1_Array2.Text);
                if (n1 > 0)
                    arr2.FillArray(0, n1);
                else
                {
                    MessageBox.Show("Поле n1 заполнено неверно, введите число строго больше 0");
                    return;
                }


            }
            else if (radioButton_Random_N1_N2_Array2.Checked)
            {
                int n1 = Convert.ToInt32(textBox_N1_Array2.Text);
                int n2 = Convert.ToInt32(textBox_N2_Array2.Text);
                if (n1 < n2)
                    arr2.FillArray(n1, n2);
                else
                {
                    MessageBox.Show("Поля n1 и n2 заполнены неверно, n2 должно быть больше n1");
                    return;
                }

            }
            else if (radioButton_Random_FromFile_Array2.Checked)
            {
                try
                {
                    OpenFileDialog openFileDialog = new OpenFileDialog();
                    openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                    openFileDialog.Title = "Выберите файл";

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string path = openFileDialog.FileName;

                        // Считать первую строку
                        string firstLine = File.ReadLines(path).FirstOrDefault(); // или File.ReadAllText(path)
                        arr2.FillArrayFromStroke(firstLine);
                        numericUpDown_lenghArray2.Value = arr2.Arr.Length;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }



            }

            PrintDataGrid2();

            label_Array2.Text = $"Массив 2 [{arr2.Arr.Length}]";
        }

        private void PrintDataGrid2()
        {
            int[] array = arr2.Arr;

            dataGridView_Array2.Columns.Clear();
            dataGridView_Array2.Rows.Clear();

            // Добавляем колонки по количеству элементов
            for (int i = 0; i < array.Length; i++)
            {
                dataGridView_Array2.Columns.Add("col" + i, "Элемент " + i);
            }

            // Создаём одну строку и заполняем значениями
            object[] row = new object[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                row[i] = array[i];
            }
            dataGridView_Array2.Rows.Add(row);

        }

        private void button_Array2UP_Click(object sender, EventArgs e)
        {

            if (arr2 != null)
            {
                arr2.ArrayUp();
                PrintDataGrid2();
            }
            else
            {
                MessageBox.Show("массив не был задан ");
            }
        }

        private void button_Array2Down_Click(object sender, EventArgs e)
        {
            if (arr2 != null)
            {
                arr2.ArrayDown();
                PrintDataGrid2();
            }
            else
            {
                MessageBox.Show("массив не был задан ");
            }
        }

        private void button_Array2StuckNumber_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox_y_Array2.Text) && arr2 != null)
            {
                arr2.ArrayStuckWitchNumber(Convert.ToInt32(textBox_y_Array2.Text));
                PrintDataGrid2();
            }

            else
            {
                MessageBox.Show("поле у возможно пустое, либо массив был не задан ");
            }
        }

        private void button_Array2MinusNumber_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrWhiteSpace(textBox_y_Array2.Text) && arr2 != null)
            {
                arr2.ArrayMinusNumber(Convert.ToInt32(textBox_y_Array2.Text));
                PrintDataGrid2();
            }
            else
            {
                MessageBox.Show("поле у возможно пустое, либо массив был не задан ");
            }
        }

        private int[] SumOrMinusArray;
        private void button_ArrayStucks_Click(object sender, EventArgs e)
        {
            if(arr1 != null && arr2 != null)
            {
                SumOrMinusArray = MyArray.ArrayStackArray(arr1.Arr, arr2.Arr);
                PrintDataGrid3();
                label_SumOrMinusArray.Text = $"Сумма массивов [{SumOrMinusArray.Length}]";
                SumOrMinusArray = null;
            }
            else
            {
                MessageBox.Show("Один из массивов не задан");
            }
            
        }

        private void PrintDataGrid3()
        {
            int[] array = SumOrMinusArray;

            dataGridView_SumOrMinusArray.Columns.Clear();
            dataGridView_SumOrMinusArray.Rows.Clear();

            // Добавляем колонки по количеству элементов
            for (int i = 0; i < array.Length; i++)
            {
                dataGridView_SumOrMinusArray.Columns.Add("col" + i, "Элемент " + i);
            }

            // Создаём одну строку и заполняем значениями
            object[] row = new object[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                row[i] = array[i];
            }
            dataGridView_SumOrMinusArray.Rows.Add(row);
            

        }

        private void button_ArrayMinus_Click(object sender, EventArgs e)
        {
            if (arr1 != null && arr2 != null)
            {
                SumOrMinusArray = MyArray.ArrayMinusArray(arr1.Arr, arr2.Arr);
                PrintDataGrid3();
                label_SumOrMinusArray.Text = $"Разность массивов [{SumOrMinusArray.Length}]";
                SumOrMinusArray = null;
            }
            else
            {
                MessageBox.Show("Один из массивов не задан");
            }
        }

        private void button_taskFunktionArr1_Click(object sender, EventArgs e)
        {
           
            if (arr1 != null)
            {
                int indexLast0 = arr1.IndexLast0();
               
                if (indexLast0 == -1)
                {
                   
                    MessageBox.Show("В массиве нет 0!", "Нет нулей");
                }
                else
                {
                    int[] num = { 15 };
                    

                    AddNumber addNumber = new AddNumber(num);
                    
                    this.Hide();
                    addNumber.ShowDialog();


                    if (!arr1.AddNumberInArray(num[0], indexLast0))
                        MessageBox.Show("Не удалось добавить число", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    PrintDataGrid();
                    label_Array1.Text = $"Массив 1 [{arr1.Arr.Length}]";
                    this.Show();
                }
            }
            else
            {
                MessageBox.Show("Массив не задан");
            }
        }

        private void button_taskFunktionArr2_Click(object sender, EventArgs e)
        {
            if (arr2 != null)
            {
                int indexLast0 = arr2.IndexLast0();

                if (indexLast0 == -1)
                {

                    MessageBox.Show("В массиве нет 0!", "Нет нулей");
                }
                else
                {
                    int[] num = { 15 };


                    AddNumber addNumber = new AddNumber(num);

                    this.Hide();
                    addNumber.ShowDialog();


                    if (!arr2.AddNumberInArray(num[0], indexLast0))
                        MessageBox.Show("Не удалось добавить число", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    PrintDataGrid2();
                    label_Array2.Text = $"Массив 2 [{arr2.Arr.Length}]";
                    this.Show();
                }
            }
            else
            {
                MessageBox.Show("Массив не задан");
            }
        }
    }
}
