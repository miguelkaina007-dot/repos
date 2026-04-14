namespace Pokemon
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
            lblTitulo = new Label();
            lblNome = new Label();
            lblAltura = new Label();
            lblPeso = new Label();
            txtNome = new MaskedTextBox();
            txtAltura = new MaskedTextBox();
            txtPeso = new MaskedTextBox();
            btnBuscar = new Button();
            lblHabilidade = new Label();
            txtHabilidade = new MaskedTextBox();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(20, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(148, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "POKÉMON:";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.BackColor = Color.Transparent;
            lblNome.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(20, 57);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(73, 25);
            lblNome.TabIndex = 1;
            lblNome.Text = "Nome:";
            // 
            // lblAltura
            // 
            lblAltura.AutoSize = true;
            lblAltura.BackColor = Color.Transparent;
            lblAltura.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblAltura.Location = new Point(15, 161);
            lblAltura.Name = "lblAltura";
            lblAltura.Size = new Size(78, 25);
            lblAltura.TabIndex = 2;
            lblAltura.Text = "Altura:";
            // 
            // lblPeso
            // 
            lblPeso.AutoSize = true;
            lblPeso.BackColor = Color.Transparent;
            lblPeso.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblPeso.Location = new Point(32, 229);
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new Size(61, 25);
            lblPeso.TabIndex = 3;
            lblPeso.Text = "Peso:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(99, 62);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(183, 23);
            txtNome.TabIndex = 4;
            // 
            // txtAltura
            // 
            txtAltura.Location = new Point(99, 161);
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(183, 23);
            txtAltura.TabIndex = 5;
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(99, 231);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(183, 23);
            txtPeso.TabIndex = 6;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(316, 49);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(110, 46);
            btnBuscar.TabIndex = 7;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // lblHabilidade
            // 
            lblHabilidade.AutoSize = true;
            lblHabilidade.BackColor = Color.Transparent;
            lblHabilidade.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblHabilidade.Location = new Point(15, 290);
            lblHabilidade.Name = "lblHabilidade";
            lblHabilidade.Size = new Size(121, 25);
            lblHabilidade.TabIndex = 8;
            lblHabilidade.Text = "Habilidade:";
            // 
            // txtHabilidade
            // 
            txtHabilidade.Location = new Point(142, 292);
            txtHabilidade.Name = "txtHabilidade";
            txtHabilidade.Size = new Size(201, 23);
            txtHabilidade.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._2a9j5M2;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(788, 490);
            Controls.Add(txtHabilidade);
            Controls.Add(lblHabilidade);
            Controls.Add(btnBuscar);
            Controls.Add(txtPeso);
            Controls.Add(txtAltura);
            Controls.Add(txtNome);
            Controls.Add(lblPeso);
            Controls.Add(lblAltura);
            Controls.Add(lblNome);
            Controls.Add(lblTitulo);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblNome;
        private Label lblAltura;
        private Label lblPeso;
        private MaskedTextBox txtNome;
        private MaskedTextBox txtAltura;
        private MaskedTextBox txtPeso;
        private Button btnBuscar;
        private Label lblHabilidade;
        private MaskedTextBox txtHabilidade;
    }
}
