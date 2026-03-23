namespace lab2_tsp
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
            this.txtE = new System.Windows.Forms.TextBox();
            this.txtPercent = new System.Windows.Forms.TextBox();
            this.txtK = new System.Windows.Forms.TextBox();
            this.txtT_forward = new System.Windows.Forms.TextBox();
            this.txtT = new System.Windows.Forms.TextBox();
            this.lblForward = new System.Windows.Forms.Label();
            this.lblFuture = new System.Windows.Forms.Label();
            this.lblOptionCall = new System.Windows.Forms.Label();
            this.labelForwardTitle = new System.Windows.Forms.Label();
            this.labelFutureTitle = new System.Windows.Forms.Label();
            this.labelOptionTitle = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtE
            // 
            this.txtE.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtE.Location = new System.Drawing.Point(449, 106);
            this.txtE.Name = "txtE";
            this.txtE.Size = new System.Drawing.Size(126, 22);
            this.txtE.TabIndex = 0;
            // 
            // txtPercent
            // 
            this.txtPercent.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtPercent.Location = new System.Drawing.Point(449, 218);
            this.txtPercent.Name = "txtPercent";
            this.txtPercent.Size = new System.Drawing.Size(126, 22);
            this.txtPercent.TabIndex = 1;
            // 
            // txtK
            // 
            this.txtK.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtK.Location = new System.Drawing.Point(449, 190);
            this.txtK.Name = "txtK";
            this.txtK.Size = new System.Drawing.Size(126, 22);
            this.txtK.TabIndex = 2;
            // 
            // txtT_forward
            // 
            this.txtT_forward.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtT_forward.Location = new System.Drawing.Point(449, 162);
            this.txtT_forward.Name = "txtT_forward";
            this.txtT_forward.Size = new System.Drawing.Size(126, 22);
            this.txtT_forward.TabIndex = 3;
            // 
            // txtT
            // 
            this.txtT.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtT.Location = new System.Drawing.Point(449, 134);
            this.txtT.Name = "txtT";
            this.txtT.Size = new System.Drawing.Size(126, 22);
            this.txtT.TabIndex = 4;
            // 
            // lblForward
            // 
            this.lblForward.AutoSize = true;
            this.lblForward.Font = new System.Drawing.Font("Arial Narrow", 9.969231F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblForward.Location = new System.Drawing.Point(181, 288);
            this.lblForward.Name = "lblForward";
            this.lblForward.Size = new System.Drawing.Size(0, 22);
            this.lblForward.TabIndex = 5;
            // 
            // lblFuture
            // 
            this.lblFuture.AutoSize = true;
            this.lblFuture.Font = new System.Drawing.Font("Arial Narrow", 9.969231F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblFuture.Location = new System.Drawing.Point(181, 333);
            this.lblFuture.Name = "lblFuture";
            this.lblFuture.Size = new System.Drawing.Size(0, 22);
            this.lblFuture.TabIndex = 6;
            // 
            // lblOptionCall
            // 
            this.lblOptionCall.AutoSize = true;
            this.lblOptionCall.Font = new System.Drawing.Font("Arial Narrow", 9.969231F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblOptionCall.Location = new System.Drawing.Point(181, 385);
            this.lblOptionCall.Name = "lblOptionCall";
            this.lblOptionCall.Size = new System.Drawing.Size(0, 22);
            this.lblOptionCall.TabIndex = 7;
            // 
            // labelForwardTitle
            // 
            this.labelForwardTitle.AutoSize = true;
            this.labelForwardTitle.Font = new System.Drawing.Font("Arial Narrow", 9.969231F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelForwardTitle.Location = new System.Drawing.Point(40, 288);
            this.labelForwardTitle.Name = "labelForwardTitle";
            this.labelForwardTitle.Size = new System.Drawing.Size(86, 22);
            this.labelForwardTitle.TabIndex = 8;
            this.labelForwardTitle.Text = "ФОРВАРД:";
            // 
            // labelFutureTitle
            // 
            this.labelFutureTitle.AutoSize = true;
            this.labelFutureTitle.Font = new System.Drawing.Font("Arial Narrow", 9.969231F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelFutureTitle.Location = new System.Drawing.Point(40, 333);
            this.labelFutureTitle.Name = "labelFutureTitle";
            this.labelFutureTitle.Size = new System.Drawing.Size(91, 22);
            this.labelFutureTitle.TabIndex = 9;
            this.labelFutureTitle.Text = "ФЬЮЧЕРС:";
            // 
            // labelOptionTitle
            // 
            this.labelOptionTitle.AutoSize = true;
            this.labelOptionTitle.Font = new System.Drawing.Font("Arial Narrow", 9.969231F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelOptionTitle.Location = new System.Drawing.Point(40, 385);
            this.labelOptionTitle.Name = "labelOptionTitle";
            this.labelOptionTitle.Size = new System.Drawing.Size(117, 22);
            this.labelOptionTitle.TabIndex = 10;
            this.labelOptionTitle.Text = "ОПЦИОН CALL";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.btnCalculate.Font = new System.Drawing.Font("Arial Narrow", 9.969231F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCalculate.Location = new System.Drawing.Point(449, 280);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(255, 69);
            this.btnCalculate.TabIndex = 11;
            this.btnCalculate.Text = "РАСЧИТАТЬ";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.btnClear.Font = new System.Drawing.Font("Arial Narrow", 9.969231F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnClear.Location = new System.Drawing.Point(449, 360);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(255, 67);
            this.btnClear.TabIndex = 12;
            this.btnClear.Text = "СБРОСИТЬ";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 9.969231F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(40, 106);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(192, 22);
            this.label1.TabIndex = 13;
            this.label1.Text = "ВВЕДИТЕ ПАРАМЕТРЫ:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.73846F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(-3, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(806, 29);
            this.label2.TabIndex = 14;
            this.label2.Text = "КАЛЬКУЛЯТОР ФОРВАРДОВ, ФЬЮЧЕРСОВ, ОПЦИОНОВ CALL";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Narrow", 9.969231F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(40, 244);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 22);
            this.label3.TabIndex = 15;
            this.label3.Text = "РЕЗУЛЬТАТЫ:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Narrow", 9.969231F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(360, 106);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 22);
            this.label4.TabIndex = 16;
            this.label4.Text = "E = ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Narrow", 9.969231F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(360, 134);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(36, 22);
            this.label5.TabIndex = 17;
            this.label5.Text = "T = ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Narrow", 9.969231F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(360, 162);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(32, 22);
            this.label6.TabIndex = 18;
            this.label6.Text = "t = ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Narrow", 9.969231F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(360, 190);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(35, 22);
            this.label7.TabIndex = 19;
            this.label7.Text = "k = ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial Narrow", 9.969231F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label8.Location = new System.Drawing.Point(360, 218);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(40, 22);
            this.label8.TabIndex = 20;
            this.label8.Text = "% = ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.labelOptionTitle);
            this.Controls.Add(this.labelFutureTitle);
            this.Controls.Add(this.labelForwardTitle);
            this.Controls.Add(this.lblOptionCall);
            this.Controls.Add(this.lblFuture);
            this.Controls.Add(this.lblForward);
            this.Controls.Add(this.txtT);
            this.Controls.Add(this.txtT_forward);
            this.Controls.Add(this.txtK);
            this.Controls.Add(this.txtPercent);
            this.Controls.Add(this.txtE);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtE;
        private System.Windows.Forms.TextBox txtPercent;
        private System.Windows.Forms.TextBox txtK;
        private System.Windows.Forms.TextBox txtT_forward;
        private System.Windows.Forms.TextBox txtT;
        private System.Windows.Forms.Label lblForward;
        private System.Windows.Forms.Label lblFuture;
        private System.Windows.Forms.Label lblOptionCall;
        private System.Windows.Forms.Label labelForwardTitle;
        private System.Windows.Forms.Label labelFutureTitle;
        private System.Windows.Forms.Label labelOptionTitle;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
    }
}

