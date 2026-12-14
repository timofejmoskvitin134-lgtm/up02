
namespace moskv
{
    partial class WriteOffForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WriteOffForm));
            this.comboBoxProduct = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.numericUpDownQty = new System.Windows.Forms.NumericUpDown();
            this.comboBoxReason = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonWriteOff = new System.Windows.Forms.Button();
            this.buttonPrintAct = new System.Windows.Forms.Button();
            this.labelStock = new System.Windows.Forms.Label();
            this.button5 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownQty)).BeginInit();
            this.SuspendLayout();
            // 
            // comboBoxProduct
            // 
            this.comboBoxProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboBoxProduct.FormattingEnabled = true;
            this.comboBoxProduct.Location = new System.Drawing.Point(319, 66);
            this.comboBoxProduct.Name = "comboBoxProduct";
            this.comboBoxProduct.Size = new System.Drawing.Size(322, 32);
            this.comboBoxProduct.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label3.Location = new System.Drawing.Point(102, 129);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(211, 42);
            this.label3.TabIndex = 13;
            this.label3.Text = "ПРИЧИНА";
            // 
            // numericUpDownQty
            // 
            this.numericUpDownQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numericUpDownQty.Location = new System.Drawing.Point(647, 66);
            this.numericUpDownQty.Name = "numericUpDownQty";
            this.numericUpDownQty.Size = new System.Drawing.Size(104, 31);
            this.numericUpDownQty.TabIndex = 14;
            // 
            // comboBoxReason
            // 
            this.comboBoxReason.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboBoxReason.FormattingEnabled = true;
            this.comboBoxReason.Location = new System.Drawing.Point(319, 139);
            this.comboBoxReason.Name = "comboBoxReason";
            this.comboBoxReason.Size = new System.Drawing.Size(322, 32);
            this.comboBoxReason.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(0, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(313, 42);
            this.label1.TabIndex = 16;
            this.label1.Text = "ВЫБОР ТОВАРА";
            // 
            // buttonWriteOff
            // 
            this.buttonWriteOff.BackColor = System.Drawing.SystemColors.Desktop;
            this.buttonWriteOff.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonWriteOff.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonWriteOff.Location = new System.Drawing.Point(233, 245);
            this.buttonWriteOff.Name = "buttonWriteOff";
            this.buttonWriteOff.Size = new System.Drawing.Size(278, 73);
            this.buttonWriteOff.TabIndex = 52;
            this.buttonWriteOff.Text = "СПИСАТЬ";
            this.buttonWriteOff.UseVisualStyleBackColor = false;
            this.buttonWriteOff.Click += new System.EventHandler(this.button4_Click);
            // 
            // buttonPrintAct
            // 
            this.buttonPrintAct.BackColor = System.Drawing.SystemColors.Desktop;
            this.buttonPrintAct.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonPrintAct.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonPrintAct.Location = new System.Drawing.Point(233, 353);
            this.buttonPrintAct.Name = "buttonPrintAct";
            this.buttonPrintAct.Size = new System.Drawing.Size(278, 73);
            this.buttonPrintAct.TabIndex = 53;
            this.buttonPrintAct.Text = "ПЕЧАТЬ АКТА";
            this.buttonPrintAct.UseVisualStyleBackColor = false;
            this.buttonPrintAct.Click += new System.EventHandler(this.button1_Click);
            // 
            // labelStock
            // 
            this.labelStock.AutoSize = true;
            this.labelStock.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.labelStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelStock.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.labelStock.Location = new System.Drawing.Point(315, 188);
            this.labelStock.Name = "labelStock";
            this.labelStock.Size = new System.Drawing.Size(60, 24);
            this.labelStock.TabIndex = 55;
            this.labelStock.Text = "label4";
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.Black;
            this.button5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button5.ForeColor = System.Drawing.Color.White;
            this.button5.Location = new System.Drawing.Point(605, 390);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(133, 48);
            this.button5.TabIndex = 56;
            this.button5.Text = "НАЗАД В МЕНЮ";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // WriteOffForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(750, 450);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.labelStock);
            this.Controls.Add(this.buttonPrintAct);
            this.Controls.Add(this.buttonWriteOff);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxReason);
            this.Controls.Add(this.numericUpDownQty);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.comboBoxProduct);
            this.ForeColor = System.Drawing.SystemColors.ActiveBorder;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "WriteOffForm";
            this.Text = "Списание товаров";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownQty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxProduct;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numericUpDownQty;
        private System.Windows.Forms.ComboBox comboBoxReason;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonWriteOff;
        private System.Windows.Forms.Button buttonPrintAct;
        private System.Windows.Forms.Label labelStock;
        private System.Windows.Forms.Button button5;
    }
}