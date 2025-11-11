namespace work14
{
    partial class Setting
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox_settings = new System.Windows.Forms.GroupBox();
            this.button_color2 = new System.Windows.Forms.Button();
            this.button_color1 = new System.Windows.Forms.Button();
            this.groupBox_Vid = new System.Windows.Forms.GroupBox();
            this.radioButton_dot = new System.Windows.Forms.RadioButton();
            this.radioButton_spl = new System.Windows.Forms.RadioButton();
            this.label_BackColor = new System.Windows.Forms.Label();
            this.label_colorLine = new System.Windows.Forms.Label();
            this.trackBar_lineTrack = new System.Windows.Forms.TrackBar();
            this.label_line = new System.Windows.Forms.Label();
            this.checkBox_heigh = new System.Windows.Forms.CheckBox();
            this.checkBox_legend = new System.Windows.Forms.CheckBox();
            this.button_save = new System.Windows.Forms.Button();
            this.button_back = new System.Windows.Forms.Button();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.colorDialog2 = new System.Windows.Forms.ColorDialog();
            this.groupBox_settings.SuspendLayout();
            this.groupBox_Vid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_lineTrack)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox_settings
            // 
            this.groupBox_settings.Controls.Add(this.button_color2);
            this.groupBox_settings.Controls.Add(this.button_color1);
            this.groupBox_settings.Controls.Add(this.groupBox_Vid);
            this.groupBox_settings.Controls.Add(this.label_BackColor);
            this.groupBox_settings.Controls.Add(this.label_colorLine);
            this.groupBox_settings.Controls.Add(this.trackBar_lineTrack);
            this.groupBox_settings.Controls.Add(this.label_line);
            this.groupBox_settings.Controls.Add(this.checkBox_heigh);
            this.groupBox_settings.Controls.Add(this.checkBox_legend);
            this.groupBox_settings.Location = new System.Drawing.Point(23, 12);
            this.groupBox_settings.Name = "groupBox_settings";
            this.groupBox_settings.Size = new System.Drawing.Size(279, 386);
            this.groupBox_settings.TabIndex = 0;
            this.groupBox_settings.TabStop = false;
            this.groupBox_settings.Text = "Параметры";
            // 
            // button_color2
            // 
            this.button_color2.Location = new System.Drawing.Point(88, 225);
            this.button_color2.Name = "button_color2";
            this.button_color2.Size = new System.Drawing.Size(32, 26);
            this.button_color2.TabIndex = 8;
            this.button_color2.UseVisualStyleBackColor = true;
            this.button_color2.Click += new System.EventHandler(this.button_color2_Click);
            // 
            // button_color1
            // 
            this.button_color1.Location = new System.Drawing.Point(92, 193);
            this.button_color1.Name = "button_color1";
            this.button_color1.Size = new System.Drawing.Size(32, 26);
            this.button_color1.TabIndex = 7;
            this.button_color1.UseVisualStyleBackColor = true;
            this.button_color1.Click += new System.EventHandler(this.button_color1_Click);
            // 
            // groupBox_Vid
            // 
            this.groupBox_Vid.Controls.Add(this.radioButton_dot);
            this.groupBox_Vid.Controls.Add(this.radioButton_spl);
            this.groupBox_Vid.Location = new System.Drawing.Point(31, 284);
            this.groupBox_Vid.Name = "groupBox_Vid";
            this.groupBox_Vid.Size = new System.Drawing.Size(210, 96);
            this.groupBox_Vid.TabIndex = 6;
            this.groupBox_Vid.TabStop = false;
            this.groupBox_Vid.Text = "Вид кривой:";
            // 
            // radioButton_dot
            // 
            this.radioButton_dot.AutoSize = true;
            this.radioButton_dot.Location = new System.Drawing.Point(17, 53);
            this.radioButton_dot.Name = "radioButton_dot";
            this.radioButton_dot.Size = new System.Drawing.Size(72, 17);
            this.radioButton_dot.TabIndex = 1;
            this.radioButton_dot.TabStop = true;
            this.radioButton_dot.Text = "Точечная";
            this.radioButton_dot.UseVisualStyleBackColor = true;
            // 
            // radioButton_spl
            // 
            this.radioButton_spl.AutoSize = true;
            this.radioButton_spl.Location = new System.Drawing.Point(17, 30);
            this.radioButton_spl.Name = "radioButton_spl";
            this.radioButton_spl.Size = new System.Drawing.Size(76, 17);
            this.radioButton_spl.TabIndex = 0;
            this.radioButton_spl.TabStop = true;
            this.radioButton_spl.Text = "Сплошная";
            this.radioButton_spl.UseVisualStyleBackColor = true;
            // 
            // label_BackColor
            // 
            this.label_BackColor.AutoSize = true;
            this.label_BackColor.Location = new System.Drawing.Point(19, 232);
            this.label_BackColor.Name = "label_BackColor";
            this.label_BackColor.Size = new System.Drawing.Size(61, 13);
            this.label_BackColor.TabIndex = 5;
            this.label_BackColor.Text = "Цвет фона";
            // 
            // label_colorLine
            // 
            this.label_colorLine.AutoSize = true;
            this.label_colorLine.Location = new System.Drawing.Point(19, 201);
            this.label_colorLine.Name = "label_colorLine";
            this.label_colorLine.Size = new System.Drawing.Size(65, 13);
            this.label_colorLine.TabIndex = 4;
            this.label_colorLine.Text = "Цвет линии";
            // 
            // trackBar_lineTrack
            // 
            this.trackBar_lineTrack.Location = new System.Drawing.Point(22, 142);
            this.trackBar_lineTrack.Name = "trackBar_lineTrack";
            this.trackBar_lineTrack.Size = new System.Drawing.Size(251, 45);
            this.trackBar_lineTrack.TabIndex = 3;
            // 
            // label_line
            // 
            this.label_line.AutoSize = true;
            this.label_line.Location = new System.Drawing.Point(28, 108);
            this.label_line.Name = "label_line";
            this.label_line.Size = new System.Drawing.Size(86, 13);
            this.label_line.TabIndex = 2;
            this.label_line.Text = "Толщина линий";
            // 
            // checkBox_heigh
            // 
            this.checkBox_heigh.AutoSize = true;
            this.checkBox_heigh.Location = new System.Drawing.Point(161, 42);
            this.checkBox_heigh.Name = "checkBox_heigh";
            this.checkBox_heigh.Size = new System.Drawing.Size(80, 17);
            this.checkBox_heigh.TabIndex = 1;
            this.checkBox_heigh.Text = "Заголовок";
            this.checkBox_heigh.UseVisualStyleBackColor = true;
            // 
            // checkBox_legend
            // 
            this.checkBox_legend.AutoSize = true;
            this.checkBox_legend.Location = new System.Drawing.Point(28, 42);
            this.checkBox_legend.Name = "checkBox_legend";
            this.checkBox_legend.Size = new System.Drawing.Size(69, 17);
            this.checkBox_legend.TabIndex = 0;
            this.checkBox_legend.Text = "Легенда";
            this.checkBox_legend.UseVisualStyleBackColor = true;
            // 
            // button_save
            // 
            this.button_save.ForeColor = System.Drawing.Color.Green;
            this.button_save.Location = new System.Drawing.Point(134, 414);
            this.button_save.Name = "button_save";
            this.button_save.Size = new System.Drawing.Size(75, 23);
            this.button_save.TabIndex = 1;
            this.button_save.Text = "Применить";
            this.button_save.UseVisualStyleBackColor = true;
            this.button_save.Click += new System.EventHandler(this.button_save_Click);
            // 
            // button_back
            // 
            this.button_back.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.button_back.Location = new System.Drawing.Point(227, 414);
            this.button_back.Name = "button_back";
            this.button_back.Size = new System.Drawing.Size(75, 23);
            this.button_back.TabIndex = 2;
            this.button_back.Text = "Назад";
            this.button_back.UseVisualStyleBackColor = true;
            this.button_back.Click += new System.EventHandler(this.button1_Click);
            // 
            // Setting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(314, 449);
            this.Controls.Add(this.button_back);
            this.Controls.Add(this.button_save);
            this.Controls.Add(this.groupBox_settings);
            this.Name = "Setting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Настройки";
            this.groupBox_settings.ResumeLayout(false);
            this.groupBox_settings.PerformLayout();
            this.groupBox_Vid.ResumeLayout(false);
            this.groupBox_Vid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_lineTrack)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox_settings;
        private System.Windows.Forms.CheckBox checkBox_heigh;
        private System.Windows.Forms.CheckBox checkBox_legend;
        private System.Windows.Forms.TrackBar trackBar_lineTrack;
        private System.Windows.Forms.Label label_line;
        private System.Windows.Forms.Button button_save;
        private System.Windows.Forms.GroupBox groupBox_Vid;
        private System.Windows.Forms.Label label_BackColor;
        private System.Windows.Forms.Label label_colorLine;
        private System.Windows.Forms.RadioButton radioButton_dot;
        private System.Windows.Forms.RadioButton radioButton_spl;
        private System.Windows.Forms.Button button_back;
        private System.Windows.Forms.Button button_color1;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Button button_color2;
        private System.Windows.Forms.ColorDialog colorDialog2;
    }
}