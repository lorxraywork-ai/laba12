namespace work14
{
    partial class FormOsn
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.label_select = new System.Windows.Forms.Label();
            this.SelectFunction = new System.Windows.Forms.ComboBox();
            this.groupBox_RaddOrGrad = new System.Windows.Forms.GroupBox();
            this.radioButton_radian = new System.Windows.Forms.RadioButton();
            this.radioButton_grade = new System.Windows.Forms.RadioButton();
            this.groupBox_Settings = new System.Windows.Forms.GroupBox();
            this.textBox_a = new System.Windows.Forms.TextBox();
            this.label_a = new System.Windows.Forms.Label();
            this.label_p3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label_p1 = new System.Windows.Forms.Label();
            this.textBox_step = new System.Windows.Forms.TextBox();
            this.textBox_end = new System.Windows.Forms.TextBox();
            this.textBox_begin = new System.Windows.Forms.TextBox();
            this.label_step = new System.Windows.Forms.Label();
            this.label_end = new System.Windows.Forms.Label();
            this.label_begin = new System.Windows.Forms.Label();
            this.button_build = new System.Windows.Forms.Button();
            this.dataGridView_XY = new System.Windows.Forms.DataGridView();
            this.button_return = new System.Windows.Forms.Button();
            this.groupBox_RaddOrGrad.SuspendLayout();
            this.groupBox_Settings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_XY)).BeginInit();
            this.SuspendLayout();
            // 
            // label_select
            // 
            this.label_select.AutoSize = true;
            this.label_select.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_select.Location = new System.Drawing.Point(43, 45);
            this.label_select.Name = "label_select";
            this.label_select.Size = new System.Drawing.Size(132, 20);
            this.label_select.TabIndex = 0;
            this.label_select.Text = "Выбор функции:";
            // 
            // SelectFunction
            // 
            this.SelectFunction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SelectFunction.FormattingEnabled = true;
            this.SelectFunction.Items.AddRange(new object[] {
            "Cos(ax) ⋅ e^x",
            "-Cos(ax) ⋅ e^x",
            "-Sin(ax) ⋅ e^x"});
            this.SelectFunction.Location = new System.Drawing.Point(47, 81);
            this.SelectFunction.Name = "SelectFunction";
            this.SelectFunction.Size = new System.Drawing.Size(241, 21);
            this.SelectFunction.TabIndex = 1;
            // 
            // groupBox_RaddOrGrad
            // 
            this.groupBox_RaddOrGrad.Controls.Add(this.radioButton_radian);
            this.groupBox_RaddOrGrad.Controls.Add(this.radioButton_grade);
            this.groupBox_RaddOrGrad.ForeColor = System.Drawing.Color.Red;
            this.groupBox_RaddOrGrad.Location = new System.Drawing.Point(47, 125);
            this.groupBox_RaddOrGrad.Name = "groupBox_RaddOrGrad";
            this.groupBox_RaddOrGrad.Size = new System.Drawing.Size(241, 103);
            this.groupBox_RaddOrGrad.TabIndex = 2;
            this.groupBox_RaddOrGrad.TabStop = false;
            this.groupBox_RaddOrGrad.Text = "Еденицы измерения:";
            // 
            // radioButton_radian
            // 
            this.radioButton_radian.AutoSize = true;
            this.radioButton_radian.ForeColor = System.Drawing.SystemColors.ControlText;
            this.radioButton_radian.Location = new System.Drawing.Point(17, 52);
            this.radioButton_radian.Name = "radioButton_radian";
            this.radioButton_radian.Size = new System.Drawing.Size(69, 17);
            this.radioButton_radian.TabIndex = 1;
            this.radioButton_radian.TabStop = true;
            this.radioButton_radian.Text = "радианы";
            this.radioButton_radian.UseVisualStyleBackColor = true;
            // 
            // radioButton_grade
            // 
            this.radioButton_grade.AutoSize = true;
            this.radioButton_grade.ForeColor = System.Drawing.SystemColors.ControlText;
            this.radioButton_grade.Location = new System.Drawing.Point(17, 29);
            this.radioButton_grade.Name = "radioButton_grade";
            this.radioButton_grade.Size = new System.Drawing.Size(67, 17);
            this.radioButton_grade.TabIndex = 0;
            this.radioButton_grade.TabStop = true;
            this.radioButton_grade.Text = "градусы";
            this.radioButton_grade.UseVisualStyleBackColor = true;
            // 
            // groupBox_Settings
            // 
            this.groupBox_Settings.Controls.Add(this.textBox_a);
            this.groupBox_Settings.Controls.Add(this.label_a);
            this.groupBox_Settings.Controls.Add(this.label_p3);
            this.groupBox_Settings.Controls.Add(this.label6);
            this.groupBox_Settings.Controls.Add(this.label_p1);
            this.groupBox_Settings.Controls.Add(this.textBox_step);
            this.groupBox_Settings.Controls.Add(this.textBox_end);
            this.groupBox_Settings.Controls.Add(this.textBox_begin);
            this.groupBox_Settings.Controls.Add(this.label_step);
            this.groupBox_Settings.Controls.Add(this.label_end);
            this.groupBox_Settings.Controls.Add(this.label_begin);
            this.groupBox_Settings.ForeColor = System.Drawing.Color.Red;
            this.groupBox_Settings.Location = new System.Drawing.Point(47, 252);
            this.groupBox_Settings.Name = "groupBox_Settings";
            this.groupBox_Settings.Size = new System.Drawing.Size(241, 172);
            this.groupBox_Settings.TabIndex = 3;
            this.groupBox_Settings.TabStop = false;
            this.groupBox_Settings.Text = "Параметры";
            // 
            // textBox_a
            // 
            this.textBox_a.Location = new System.Drawing.Point(125, 136);
            this.textBox_a.MaxLength = 5;
            this.textBox_a.Name = "textBox_a";
            this.textBox_a.Size = new System.Drawing.Size(39, 20);
            this.textBox_a.TabIndex = 10;
            this.textBox_a.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            this.textBox_a.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox4_KeyPress);
            // 
            // label_a
            // 
            this.label_a.AutoSize = true;
            this.label_a.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label_a.Location = new System.Drawing.Point(49, 139);
            this.label_a.Name = "label_a";
            this.label_a.Size = new System.Drawing.Size(70, 13);
            this.label_a.TabIndex = 9;
            this.label_a.Text = "Параметр а:";
            // 
            // label_p3
            // 
            this.label_p3.AutoSize = true;
            this.label_p3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label_p3.Location = new System.Drawing.Point(173, 107);
            this.label_p3.Name = "label_p3";
            this.label_p3.Size = new System.Drawing.Size(13, 13);
            this.label_p3.TabIndex = 8;
            this.label_p3.Text = "π";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label6.Location = new System.Drawing.Point(173, 65);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(13, 13);
            this.label6.TabIndex = 7;
            this.label6.Text = "π";
            // 
            // label_p1
            // 
            this.label_p1.AutoSize = true;
            this.label_p1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label_p1.Location = new System.Drawing.Point(173, 34);
            this.label_p1.Name = "label_p1";
            this.label_p1.Size = new System.Drawing.Size(13, 13);
            this.label_p1.TabIndex = 6;
            this.label_p1.Text = "π";
            // 
            // textBox_step
            // 
            this.textBox_step.Location = new System.Drawing.Point(125, 100);
            this.textBox_step.MaxLength = 5;
            this.textBox_step.Name = "textBox_step";
            this.textBox_step.Size = new System.Drawing.Size(39, 20);
            this.textBox_step.TabIndex = 5;
            this.textBox_step.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            this.textBox_step.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox3_KeyPress);
            // 
            // textBox_end
            // 
            this.textBox_end.Location = new System.Drawing.Point(125, 58);
            this.textBox_end.MaxLength = 5;
            this.textBox_end.Name = "textBox_end";
            this.textBox_end.Size = new System.Drawing.Size(39, 20);
            this.textBox_end.TabIndex = 4;
            this.textBox_end.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            this.textBox_end.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox2_KeyPress);
            // 
            // textBox_begin
            // 
            this.textBox_begin.Location = new System.Drawing.Point(125, 27);
            this.textBox_begin.MaxLength = 5;
            this.textBox_begin.Name = "textBox_begin";
            this.textBox_begin.Size = new System.Drawing.Size(39, 20);
            this.textBox_begin.TabIndex = 3;
            this.textBox_begin.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            this.textBox_begin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
            // 
            // label_step
            // 
            this.label_step.AutoSize = true;
            this.label_step.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label_step.Location = new System.Drawing.Point(82, 107);
            this.label_step.Name = "label_step";
            this.label_step.Size = new System.Drawing.Size(27, 13);
            this.label_step.TabIndex = 2;
            this.label_step.Text = "Шаг";
            // 
            // label_end
            // 
            this.label_end.AutoSize = true;
            this.label_end.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label_end.Location = new System.Drawing.Point(4, 58);
            this.label_end.Name = "label_end";
            this.label_end.Size = new System.Drawing.Size(105, 13);
            this.label_end.TabIndex = 1;
            this.label_end.Text = "Конечное значение";
            // 
            // label_begin
            // 
            this.label_begin.AutoSize = true;
            this.label_begin.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label_begin.Location = new System.Drawing.Point(7, 30);
            this.label_begin.Name = "label_begin";
            this.label_begin.Size = new System.Drawing.Size(112, 13);
            this.label_begin.TabIndex = 0;
            this.label_begin.Text = "Начальное значение";
            // 
            // button_build
            // 
            this.button_build.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button_build.Location = new System.Drawing.Point(213, 449);
            this.button_build.Name = "button_build";
            this.button_build.Size = new System.Drawing.Size(75, 46);
            this.button_build.TabIndex = 4;
            this.button_build.Text = "Построить график";
            this.button_build.UseVisualStyleBackColor = true;
            this.button_build.Click += new System.EventHandler(this.button_build_Click);
            // 
            // dataGridView_XY
            // 
            this.dataGridView_XY.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_XY.Location = new System.Drawing.Point(305, 12);
            this.dataGridView_XY.Name = "dataGridView_XY";
            this.dataGridView_XY.Size = new System.Drawing.Size(233, 483);
            this.dataGridView_XY.TabIndex = 5;
            // 
            // button_return
            // 
            this.button_return.ForeColor = System.Drawing.Color.Green;
            this.button_return.Location = new System.Drawing.Point(119, 449);
            this.button_return.Name = "button_return";
            this.button_return.Size = new System.Drawing.Size(75, 46);
            this.button_return.TabIndex = 6;
            this.button_return.Text = "Вычислить значения";
            this.button_return.UseVisualStyleBackColor = true;
            this.button_return.Click += new System.EventHandler(this.button1_Click);
            // 
            // FormOsn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 507);
            this.Controls.Add(this.button_return);
            this.Controls.Add(this.dataGridView_XY);
            this.Controls.Add(this.button_build);
            this.Controls.Add(this.groupBox_Settings);
            this.Controls.Add(this.groupBox_RaddOrGrad);
            this.Controls.Add(this.SelectFunction);
            this.Controls.Add(this.label_select);
            this.Name = "FormOsn";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Построения графика функции";
            this.groupBox_RaddOrGrad.ResumeLayout(false);
            this.groupBox_RaddOrGrad.PerformLayout();
            this.groupBox_Settings.ResumeLayout(false);
            this.groupBox_Settings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_XY)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_select;
        private System.Windows.Forms.ComboBox SelectFunction;
        private System.Windows.Forms.GroupBox groupBox_RaddOrGrad;
        private System.Windows.Forms.RadioButton radioButton_radian;
        private System.Windows.Forms.RadioButton radioButton_grade;
        private System.Windows.Forms.GroupBox groupBox_Settings;
        private System.Windows.Forms.Label label_end;
        private System.Windows.Forms.Label label_begin;
        private System.Windows.Forms.Label label_p1;
        private System.Windows.Forms.TextBox textBox_step;
        private System.Windows.Forms.TextBox textBox_end;
        private System.Windows.Forms.TextBox textBox_begin;
        private System.Windows.Forms.Label label_step;
        private System.Windows.Forms.Label label_p3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button_build;
        private System.Windows.Forms.DataGridView dataGridView_XY;
        private System.Windows.Forms.TextBox textBox_a;
        private System.Windows.Forms.Label label_a;
        private System.Windows.Forms.Button button_return;
    }
}

