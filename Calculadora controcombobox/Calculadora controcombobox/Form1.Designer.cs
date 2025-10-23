namespace Calculadora_controcombobox
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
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
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.TBprimer = new System.Windows.Forms.TextBox();
            this.TBsegundo = new System.Windows.Forms.TextBox();
            this.TBresultado = new System.Windows.Forms.TextBox();
            this.Bcalcular = new System.Windows.Forms.Button();
            this.Bnuevo = new System.Windows.Forms.Button();
            this.Bfinaliza = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.CBcalculo = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Historic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(34, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "PRIMER VALOR";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Historic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(34, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "SEGUNDO VALOR";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Historic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(34, 116);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "RESULTADO";
            // 
            // TBprimer
            // 
            this.TBprimer.Location = new System.Drawing.Point(150, 60);
            this.TBprimer.Name = "TBprimer";
            this.TBprimer.Size = new System.Drawing.Size(100, 20);
            this.TBprimer.TabIndex = 3;
            // 
            // TBsegundo
            // 
            this.TBsegundo.Location = new System.Drawing.Point(150, 86);
            this.TBsegundo.Name = "TBsegundo";
            this.TBsegundo.Size = new System.Drawing.Size(100, 20);
            this.TBsegundo.TabIndex = 4;
            // 
            // TBresultado
            // 
            this.TBresultado.Location = new System.Drawing.Point(150, 112);
            this.TBresultado.Name = "TBresultado";
            this.TBresultado.Size = new System.Drawing.Size(100, 20);
            this.TBresultado.TabIndex = 5;
            // 
            // Bcalcular
            // 
            this.Bcalcular.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.Bcalcular.Font = new System.Drawing.Font("Segoe UI Historic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Bcalcular.Location = new System.Drawing.Point(53, 183);
            this.Bcalcular.Name = "Bcalcular";
            this.Bcalcular.Size = new System.Drawing.Size(75, 23);
            this.Bcalcular.TabIndex = 6;
            this.Bcalcular.Text = "CALCULAR";
            this.Bcalcular.UseVisualStyleBackColor = false;
            this.Bcalcular.Click += new System.EventHandler(this.Bcalcular_Click);
            // 
            // Bnuevo
            // 
            this.Bnuevo.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.Bnuevo.Font = new System.Drawing.Font("Segoe UI Historic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Bnuevo.Location = new System.Drawing.Point(53, 212);
            this.Bnuevo.Name = "Bnuevo";
            this.Bnuevo.Size = new System.Drawing.Size(75, 23);
            this.Bnuevo.TabIndex = 7;
            this.Bnuevo.Text = "NUEVO";
            this.Bnuevo.UseVisualStyleBackColor = false;
            this.Bnuevo.Click += new System.EventHandler(this.Bnuevo_Click);
            // 
            // Bfinaliza
            // 
            this.Bfinaliza.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.Bfinaliza.Font = new System.Drawing.Font("Segoe UI Historic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Bfinaliza.Location = new System.Drawing.Point(53, 241);
            this.Bfinaliza.Name = "Bfinaliza";
            this.Bfinaliza.Size = new System.Drawing.Size(75, 23);
            this.Bfinaliza.TabIndex = 8;
            this.Bfinaliza.Text = "FINALIZA";
            this.Bfinaliza.UseVisualStyleBackColor = false;
            this.Bfinaliza.Click += new System.EventHandler(this.Bfinaliza_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Historic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(268, 188);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(219, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "ESCOJA LA OPERACION ARITMETICA";
            // 
            // CBcalculo
            // 
            this.CBcalculo.FormattingEnabled = true;
            this.CBcalculo.Items.AddRange(new object[] {
            "SUMAR",
            "RESTAR",
            "MULTIPLICAR",
            "DIVIDIR",
            "POTENCIA"});
            this.CBcalculo.Location = new System.Drawing.Point(271, 212);
            this.CBcalculo.Name = "CBcalculo";
            this.CBcalculo.Size = new System.Drawing.Size(195, 21);
            this.CBcalculo.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(572, 292);
            this.Controls.Add(this.CBcalculo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Bfinaliza);
            this.Controls.Add(this.Bnuevo);
            this.Controls.Add(this.Bcalcular);
            this.Controls.Add(this.TBresultado);
            this.Controls.Add(this.TBsegundo);
            this.Controls.Add(this.TBprimer);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox TBprimer;
        private System.Windows.Forms.TextBox TBsegundo;
        private System.Windows.Forms.TextBox TBresultado;
        private System.Windows.Forms.Button Bcalcular;
        private System.Windows.Forms.Button Bnuevo;
        private System.Windows.Forms.Button Bfinaliza;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox CBcalculo;
    }
}

