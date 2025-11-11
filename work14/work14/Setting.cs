using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace work14
{
    public partial class Setting : Form
    {
        Graph g;
        public Setting(Graph form)
        {
            g = form;
            InitializeComponent();
            trackBar_lineTrack.Minimum = 0;
            trackBar_lineTrack.Maximum = 50;
            checkBox_legend.Checked = g.Legend;
            checkBox_heigh.Checked = g.Heigh;
            trackBar_lineTrack.Value = g.Depth;

            if (g.Line)
                radioButton_spl.Checked = true;
            else
                radioButton_dot.Checked = true;

            button_color2.BackColor = g.ColorBack;
            button_color1.BackColor = g.ColorLine;
        }

        private void button_save_Click(object sender, EventArgs e)
        {
            this.Close();
            g.Legend = checkBox_legend.Checked;
            g.Heigh = checkBox_heigh.Checked;
            g.Depth = trackBar_lineTrack.Value;

            if (radioButton_spl.Checked)
                g.Line = true;
            else
                g.Line = false;
        }

        private void button_color1_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.Cancel)
                return;
            // установка цвета формы
            g.ColorLine = colorDialog1.Color;
            button_color1.BackColor = colorDialog1.Color;
        }

        private void button_color2_Click(object sender, EventArgs e)
        {
            if (colorDialog2.ShowDialog() == DialogResult.Cancel)
                return;
            // установка цвета формы
            g.ColorBack = colorDialog2.Color;
            button_color2.BackColor = colorDialog2.Color;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
