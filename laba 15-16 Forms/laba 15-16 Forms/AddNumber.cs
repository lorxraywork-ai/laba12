using Mylib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace laba_15_16_Forms
{
    public partial class AddNumber : Form
    {
        int[] num;
        public AddNumber(int []n)
        {
            InitializeComponent();
            num = n;
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '-' && textBox1.SelectionStart == 0 && !textBox1.Text.Contains('-'))
                return;


            e.Handled = true;
        }

        private void button_add_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Должно быть введено число!");
                return;
            }

            num[0] = Convert.ToInt32(textBox1.Text);
            this.Close();
        }

        private void button_cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
