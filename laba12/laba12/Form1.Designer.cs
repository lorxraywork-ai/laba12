namespace laba12
{
    partial class Form_2massiv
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
            this.label_column = new System.Windows.Forms.Label();
            this.numericUpDown_column = new System.Windows.Forms.NumericUpDown();
            this.groupBox_input = new System.Windows.Forms.GroupBox();
            this.radioButton_file = new System.Windows.Forms.RadioButton();
            this.radioButton_random = new System.Windows.Forms.RadioButton();
            this.radioButton_manually = new System.Windows.Forms.RadioButton();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button_return = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label_return = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_column)).BeginInit();
            this.groupBox_input.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label_column
            // 
            this.label_column.AutoSize = true;
            this.label_column.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_column.Location = new System.Drawing.Point(12, 29);
            this.label_column.Name = "label_column";
            this.label_column.Size = new System.Drawing.Size(157, 24);
            this.label_column.TabIndex = 1;
            this.label_column.Text = "Размер массива";
            // 
            // numericUpDown_column
            // 
            this.numericUpDown_column.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numericUpDown_column.Location = new System.Drawing.Point(187, 31);
            this.numericUpDown_column.Name = "numericUpDown_column";
            this.numericUpDown_column.ReadOnly = true;
            this.numericUpDown_column.Size = new System.Drawing.Size(83, 24);
            this.numericUpDown_column.TabIndex = 3;
            this.numericUpDown_column.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_column.ValueChanged += new System.EventHandler(this.numericUpDown_column_ValueChanged);
            // 
            // groupBox_input
            // 
            this.groupBox_input.Controls.Add(this.radioButton_file);
            this.groupBox_input.Controls.Add(this.radioButton_random);
            this.groupBox_input.Controls.Add(this.radioButton_manually);
            this.groupBox_input.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox_input.Location = new System.Drawing.Point(465, 38);
            this.groupBox_input.Name = "groupBox_input";
            this.groupBox_input.Size = new System.Drawing.Size(241, 150);
            this.groupBox_input.TabIndex = 4;
            this.groupBox_input.TabStop = false;
            this.groupBox_input.Text = "Ввод массива";
            // 
            // radioButton_file
            // 
            this.radioButton_file.AutoSize = true;
            this.radioButton_file.Location = new System.Drawing.Point(27, 113);
            this.radioButton_file.Name = "radioButton_file";
            this.radioButton_file.Size = new System.Drawing.Size(95, 22);
            this.radioButton_file.TabIndex = 2;
            this.radioButton_file.TabStop = true;
            this.radioButton_file.Text = "Из файла";
            this.radioButton_file.UseVisualStyleBackColor = true;
            this.radioButton_file.CheckedChanged += new System.EventHandler(this.radioButton_file_CheckedChanged);
            // 
            // radioButton_random
            // 
            this.radioButton_random.AutoSize = true;
            this.radioButton_random.Location = new System.Drawing.Point(27, 75);
            this.radioButton_random.Name = "radioButton_random";
            this.radioButton_random.Size = new System.Drawing.Size(94, 22);
            this.radioButton_random.TabIndex = 1;
            this.radioButton_random.TabStop = true;
            this.radioButton_random.Text = "Случайно";
            this.radioButton_random.UseVisualStyleBackColor = true;
            this.radioButton_random.CheckedChanged += new System.EventHandler(this.radioButton_random_CheckedChanged);
            // 
            // radioButton_manually
            // 
            this.radioButton_manually.AutoSize = true;
            this.radioButton_manually.Location = new System.Drawing.Point(27, 34);
            this.radioButton_manually.Name = "radioButton_manually";
            this.radioButton_manually.Size = new System.Drawing.Size(85, 22);
            this.radioButton_manually.TabIndex = 0;
            this.radioButton_manually.TabStop = true;
            this.radioButton_manually.Text = "Вручную";
            this.radioButton_manually.UseVisualStyleBackColor = true;
            this.radioButton_manually.CheckedChanged += new System.EventHandler(this.radioButton_manually_CheckedChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(36, 312);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(670, 216);
            this.dataGridView1.TabIndex = 5;
            this.dataGridView1.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellValueChanged);
            this.dataGridView1.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dataGridView1_EditingControlShowing);
            // 
            // button_return
            // 
            this.button_return.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_return.Location = new System.Drawing.Point(152, 181);
            this.button_return.Name = "button_return";
            this.button_return.Size = new System.Drawing.Size(106, 41);
            this.button_return.TabIndex = 6;
            this.button_return.Text = "Вычислить";
            this.button_return.UseVisualStyleBackColor = true;
            this.button_return.Click += new System.EventHandler(this.button_return_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(87, 552);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "label1";
            // 
            // label_return
            // 
            this.label_return.AutoSize = true;
            this.label_return.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_return.ForeColor = System.Drawing.Color.Red;
            this.label_return.Location = new System.Drawing.Point(111, 278);
            this.label_return.Name = "label_return";
            this.label_return.Size = new System.Drawing.Size(46, 18);
            this.label_return.TabIndex = 8;
            this.label_return.Text = "label2";
            this.label_return.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(87, 609);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Массив:";
            // 
            // Form_2massiv
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(778, 766);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label_return);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button_return);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBox_input);
            this.Controls.Add(this.numericUpDown_column);
            this.Controls.Add(this.label_column);
            this.Name = "Form_2massiv";
            this.Text = "Двумерный массив";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form_2massiv_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_column)).EndInit();
            this.groupBox_input.ResumeLayout(false);
            this.groupBox_input.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label_column;
        private System.Windows.Forms.NumericUpDown numericUpDown_column;
        private System.Windows.Forms.GroupBox groupBox_input;
        private System.Windows.Forms.RadioButton radioButton_file;
        private System.Windows.Forms.RadioButton radioButton_random;
        private System.Windows.Forms.RadioButton radioButton_manually;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button_return;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label_return;
        private System.Windows.Forms.Label label2;
    }
}

