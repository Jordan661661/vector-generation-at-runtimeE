namespace GeneracionDeVector
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtQualifying1 = new System.Windows.Forms.TextBox();
            this.txtQualifying2 = new System.Windows.Forms.TextBox();
            this.txtQualifying3 = new System.Windows.Forms.TextBox();
            this.txtCalculateAverage = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 95);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(183, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Enter unit qualification 1:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 134);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(183, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Enter unit qualification 2:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 173);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(183, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Enter unit qualification 3:";
            // 
            // txtQualifying1
            // 
            this.txtQualifying1.Location = new System.Drawing.Point(223, 92);
            this.txtQualifying1.Name = "txtQualifying1";
            this.txtQualifying1.Size = new System.Drawing.Size(100, 26);
            this.txtQualifying1.TabIndex = 3;
            // 
            // txtQualifying2
            // 
            this.txtQualifying2.Location = new System.Drawing.Point(223, 134);
            this.txtQualifying2.Name = "txtQualifying2";
            this.txtQualifying2.Size = new System.Drawing.Size(100, 26);
            this.txtQualifying2.TabIndex = 4;
            // 
            // txtQualifying3
            // 
            this.txtQualifying3.Location = new System.Drawing.Point(223, 173);
            this.txtQualifying3.Name = "txtQualifying3";
            this.txtQualifying3.Size = new System.Drawing.Size(100, 26);
            this.txtQualifying3.TabIndex = 5;
            // 
            // txtCalculateAverage
            // 
            this.txtCalculateAverage.Location = new System.Drawing.Point(91, 263);
            this.txtCalculateAverage.Name = "txtCalculateAverage";
            this.txtCalculateAverage.Size = new System.Drawing.Size(152, 57);
            this.txtCalculateAverage.TabIndex = 6;
            this.txtCalculateAverage.Text = "Calculate Average";
            this.txtCalculateAverage.UseVisualStyleBackColor = true;
            this.txtCalculateAverage.Click += new System.EventHandler(this.txtCalculateAverage_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(25, 223);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 20);
            this.label4.TabIndex = 7;
            this.label4.Text = "Average: ";
            // 
            // lblAverage
            // 
            this.lblAverage.AutoSize = true;
            this.lblAverage.Location = new System.Drawing.Point(107, 223);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(0, 20);
            this.lblAverage.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblAverage);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtCalculateAverage);
            this.Controls.Add(this.txtQualifying3);
            this.Controls.Add(this.txtQualifying2);
            this.Controls.Add(this.txtQualifying1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtQualifying1;
        private System.Windows.Forms.TextBox txtQualifying2;
        private System.Windows.Forms.TextBox txtQualifying3;
        private System.Windows.Forms.Button txtCalculateAverage;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblAverage;
    }
}

