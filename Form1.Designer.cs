namespace Massive
{
    partial class Form1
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
            this.btnSubmit = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.textVvod = new System.Windows.Forms.TextBox();
            this.buttonTheme = new System.Windows.Forms.Button();
            this.btnGenerateArray = new System.Windows.Forms.Button();
            this.nudRows = new System.Windows.Forms.NumericUpDown();
            this.DgvArray = new System.Windows.Forms.DataGridView();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.lblPositiveColumns = new System.Windows.Forms.Label();
            this.nudCols = new System.Windows.Forms.NumericUpDown();
            this.btnAnalyze = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRows)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DgvArray)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCols)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(57, 118);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(75, 23);
            this.btnSubmit.TabIndex = 1;
            this.btnSubmit.Text = "Проверить";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(57, 167);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(75, 23);
            this.buttonClear.TabIndex = 3;
            this.buttonClear.Text = "Очистить";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(190, 118);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(243, 357);
            this.dataGridView1.TabIndex = 4;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_1);
            // 
            // textVvod
            // 
            this.textVvod.Location = new System.Drawing.Point(190, 78);
            this.textVvod.Name = "textVvod";
            this.textVvod.Size = new System.Drawing.Size(243, 20);
            this.textVvod.TabIndex = 0;
            // 
            // buttonTheme
            // 
            this.buttonTheme.Location = new System.Drawing.Point(13, 13);
            this.buttonTheme.Name = "buttonTheme";
            this.buttonTheme.Size = new System.Drawing.Size(132, 23);
            this.buttonTheme.TabIndex = 5;
            this.buttonTheme.Text = "Сменить тему";
            this.buttonTheme.UseVisualStyleBackColor = true;
            this.buttonTheme.Click += new System.EventHandler(this.buttonTheme_Click);
            // 
            // btnGenerateArray
            // 
            this.btnGenerateArray.Location = new System.Drawing.Point(518, 167);
            this.btnGenerateArray.Name = "btnGenerateArray";
            this.btnGenerateArray.Size = new System.Drawing.Size(111, 23);
            this.btnGenerateArray.TabIndex = 6;
            this.btnGenerateArray.Text = "Сгенерировать";
            this.btnGenerateArray.UseVisualStyleBackColor = true;
            this.btnGenerateArray.Click += new System.EventHandler(this.button1_Click);
            // 
            // nudRows
            // 
            this.nudRows.Location = new System.Drawing.Point(518, 78);
            this.nudRows.Name = "nudRows";
            this.nudRows.Size = new System.Drawing.Size(120, 20);
            this.nudRows.TabIndex = 7;
            // 
            // DgvArray
            // 
            this.DgvArray.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvArray.Location = new System.Drawing.Point(760, 121);
            this.DgvArray.Name = "DgvArray";
            this.DgvArray.Size = new System.Drawing.Size(319, 295);
            this.DgvArray.TabIndex = 8;
            // 
            // txtStatus
            // 
            this.txtStatus.Location = new System.Drawing.Point(760, 77);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.Size = new System.Drawing.Size(319, 20);
            this.txtStatus.TabIndex = 9;
            // 
            // lblPositiveColumns
            // 
            this.lblPositiveColumns.AutoSize = true;
            this.lblPositiveColumns.Location = new System.Drawing.Point(757, 445);
            this.lblPositiveColumns.Name = "lblPositiveColumns";
            this.lblPositiveColumns.Size = new System.Drawing.Size(35, 13);
            this.lblPositiveColumns.TabIndex = 10;
            this.lblPositiveColumns.Text = "label1";
            this.lblPositiveColumns.Click += new System.EventHandler(this.lblPositiveColumns_Click);
            // 
            // nudCols
            // 
            this.nudCols.Location = new System.Drawing.Point(518, 121);
            this.nudCols.Name = "nudCols";
            this.nudCols.Size = new System.Drawing.Size(120, 20);
            this.nudCols.TabIndex = 11;
            // 
            // btnAnalyze
            // 
            this.btnAnalyze.Location = new System.Drawing.Point(518, 214);
            this.btnAnalyze.Name = "btnAnalyze";
            this.btnAnalyze.Size = new System.Drawing.Size(111, 23);
            this.btnAnalyze.TabIndex = 12;
            this.btnAnalyze.Text = "Анализировать";
            this.btnAnalyze.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1291, 637);
            this.Controls.Add(this.btnAnalyze);
            this.Controls.Add(this.nudCols);
            this.Controls.Add(this.lblPositiveColumns);
            this.Controls.Add(this.txtStatus);
            this.Controls.Add(this.DgvArray);
            this.Controls.Add(this.nudRows);
            this.Controls.Add(this.btnGenerateArray);
            this.Controls.Add(this.buttonTheme);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.textVvod);
            this.Name = "Form1";
            this.Text = "Ввод";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRows)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DgvArray)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCols)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox textVvod;
        private System.Windows.Forms.Button buttonTheme;
        private System.Windows.Forms.Button btnGenerateArray;
        private System.Windows.Forms.NumericUpDown nudRows;
        private System.Windows.Forms.DataGridView DgvArray;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.Label lblPositiveColumns;
        private System.Windows.Forms.NumericUpDown nudCols;
        private System.Windows.Forms.Button btnAnalyze;
    }
}

