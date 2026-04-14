namespace ViaCEP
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
            lblCEP = new Label();
            lblLogradouro = new Label();
            lblBairro = new Label();
            lblCidade = new Label();
            lblUF = new Label();
            btnBuscar = new Button();
            txtCEP = new MaskedTextBox();
            txtLogradouro = new MaskedTextBox();
            txtBairro = new MaskedTextBox();
            txtCidade = new MaskedTextBox();
            txtUF = new MaskedTextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblCEP
            // 
            lblCEP.AutoSize = true;
            lblCEP.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCEP.Location = new Point(197, 60);
            lblCEP.Name = "lblCEP";
            lblCEP.Size = new Size(54, 30);
            lblCEP.TabIndex = 0;
            lblCEP.Text = "CEP:";
            // 
            // lblLogradouro
            // 
            lblLogradouro.AutoSize = true;
            lblLogradouro.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLogradouro.Location = new Point(126, 132);
            lblLogradouro.Name = "lblLogradouro";
            lblLogradouro.Size = new Size(125, 30);
            lblLogradouro.TabIndex = 1;
            lblLogradouro.Text = "Logradouro:";
            // 
            // lblBairro
            // 
            lblBairro.AutoSize = true;
            lblBairro.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBairro.Location = new Point(179, 200);
            lblBairro.Name = "lblBairro";
            lblBairro.Size = new Size(72, 30);
            lblBairro.TabIndex = 2;
            lblBairro.Text = "Bairro:";
            // 
            // lblCidade
            // 
            lblCidade.AutoSize = true;
            lblCidade.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCidade.Location = new Point(169, 268);
            lblCidade.Name = "lblCidade";
            lblCidade.Size = new Size(82, 30);
            lblCidade.TabIndex = 3;
            lblCidade.Text = "Cidade:";
            // 
            // lblUF
            // 
            lblUF.AutoSize = true;
            lblUF.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUF.Location = new Point(209, 345);
            lblUF.Name = "lblUF";
            lblUF.Size = new Size(42, 30);
            lblUF.TabIndex = 4;
            lblUF.Text = "UF:";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(586, 56);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(120, 47);
            btnBuscar.TabIndex = 5;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtCEP
            // 
            txtCEP.CutCopyMaskFormat = MaskFormat.IncludePromptAndLiterals;
            txtCEP.Location = new Point(257, 67);
            txtCEP.Mask = "00000-000";
            txtCEP.Name = "txtCEP";
            txtCEP.Size = new Size(141, 23);
            txtCEP.TabIndex = 6;
            // 
            // txtLogradouro
            // 
            txtLogradouro.Location = new Point(257, 141);
            txtLogradouro.Name = "txtLogradouro";
            txtLogradouro.Size = new Size(244, 23);
            txtLogradouro.TabIndex = 7;
            // 
            // txtBairro
            // 
            txtBairro.Location = new Point(257, 207);
            txtBairro.Name = "txtBairro";
            txtBairro.Size = new Size(244, 23);
            txtBairro.TabIndex = 8;
            // 
            // txtCidade
            // 
            txtCidade.Location = new Point(257, 277);
            txtCidade.Name = "txtCidade";
            txtCidade.Size = new Size(244, 23);
            txtCidade.TabIndex = 9;
            // 
            // txtUF
            // 
            txtUF.Location = new Point(257, 354);
            txtUF.Name = "txtUF";
            txtUF.Size = new Size(244, 23);
            txtUF.TabIndex = 10;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.OIP;
            pictureBox1.Location = new Point(535, 298);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(265, 153);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumSeaGreen;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(txtUF);
            Controls.Add(txtCidade);
            Controls.Add(txtBairro);
            Controls.Add(txtLogradouro);
            Controls.Add(txtCEP);
            Controls.Add(btnBuscar);
            Controls.Add(lblUF);
            Controls.Add(lblCidade);
            Controls.Add(lblBairro);
            Controls.Add(lblLogradouro);
            Controls.Add(lblCEP);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCEP;
        private Label lblLogradouro;
        private Label lblBairro;
        private Label lblCidade;
        private Label lblUF;
        private Button btnBuscar;
        private MaskedTextBox txtCEP;
        private MaskedTextBox txtLogradouro;
        private MaskedTextBox txtBairro;
        private MaskedTextBox txtCidade;
        private MaskedTextBox txtUF;
        private PictureBox pictureBox1;
    }
}
