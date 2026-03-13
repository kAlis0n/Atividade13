namespace Tabuada
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lsTabuada = new ListBox();
            btnGerar = new Button();
            label1 = new Label();
            txtNumero = new TextBox();
            SuspendLayout();
            // 
            // lsTabuada
            // 
            lsTabuada.FormattingEnabled = true;
            lsTabuada.ItemHeight = 15;
            lsTabuada.Location = new Point(15, 50);
            lsTabuada.Name = "lsTabuada";
            lsTabuada.Size = new Size(253, 199);
            lsTabuada.TabIndex = 0;
            // 
            // btnGerar
            // 
            btnGerar.Location = new Point(193, 12);
            btnGerar.Name = "btnGerar";
            btnGerar.Size = new Size(75, 23);
            btnGerar.TabIndex = 1;
            btnGerar.Text = "Calcular";
            btnGerar.UseVisualStyleBackColor = true;
            btnGerar.Click += btnGerar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 15);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 2;
            label1.Text = "Número:";
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(75, 12);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(100, 23);
            txtNumero.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(283, 266);
            Controls.Add(txtNumero);
            Controls.Add(label1);
            Controls.Add(btnGerar);
            Controls.Add(lsTabuada);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lsTabuada;
        private Button btnGerar;
        private Label label1;
        private TextBox txtNumero;
    }
}
