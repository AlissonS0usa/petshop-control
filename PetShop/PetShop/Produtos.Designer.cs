namespace PetShop
{
    partial class Produtos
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
            this.label1 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvProduto = new System.Windows.Forms.DataGridView();
            this.label14 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.cbCategoriaProd = new System.Windows.Forms.ComboBox();
            this.btnEditarFun = new System.Windows.Forms.Button();
            this.btnRemoverFun = new System.Windows.Forms.Button();
            this.btnSalvarFun = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtPrecoProd = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtQtdProd = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.Usuário = new System.Windows.Forms.Label();
            this.txtNomeProd = new System.Windows.Forms.TextBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduto)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(44, 278);
            this.label1.MinimumSize = new System.Drawing.Size(0, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 24);
            this.label1.TabIndex = 30;
            this.label1.Text = "Funcionários";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(7, 12);
            this.label19.MinimumSize = new System.Drawing.Size(0, 10);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(92, 24);
            this.label19.TabIndex = 36;
            this.label19.Text = "Produto";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(44, 150);
            this.label18.MinimumSize = new System.Drawing.Size(0, 10);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(68, 24);
            this.label18.TabIndex = 35;
            this.label18.Text = "Menu";
            this.label18.Click += new System.EventHandler(this.label18_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(44, 404);
            this.label16.MinimumSize = new System.Drawing.Size(0, 10);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(122, 24);
            this.label16.TabIndex = 34;
            this.label16.Text = "Pagamento";
            this.label16.Click += new System.EventHandler(this.label16_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(44, 464);
            this.label15.MinimumSize = new System.Drawing.Size(0, 10);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(51, 24);
            this.label15.TabIndex = 33;
            this.label15.Text = "Sair";
            this.label15.Click += new System.EventHandler(this.label15_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Gainsboro;
            this.panel1.Controls.Add(this.dgvProduto);
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Location = new System.Drawing.Point(266, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1074, 557);
            this.panel1.TabIndex = 31;
            // 
            // dgvProduto
            // 
            this.dgvProduto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProduto.Location = new System.Drawing.Point(38, 295);
            this.dgvProduto.Name = "dgvProduto";
            this.dgvProduto.RowHeadersWidth = 51;
            this.dgvProduto.RowTemplate.Height = 28;
            this.dgvProduto.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProduto.Size = new System.Drawing.Size(1020, 245);
            this.dgvProduto.TabIndex = 20;
            this.dgvProduto.DoubleClick += new System.EventHandler(this.dgvProduto_DoubleClick);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(438, 260);
            this.label14.MinimumSize = new System.Drawing.Size(2, 10);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(192, 26);
            this.label14.TabIndex = 19;
            this.label14.Text = "Lista de Produtos";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.cbCategoriaProd);
            this.panel3.Controls.Add(this.btnEditarFun);
            this.panel3.Controls.Add(this.btnRemoverFun);
            this.panel3.Controls.Add(this.btnSalvarFun);
            this.panel3.Controls.Add(this.label12);
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.txtPrecoProd);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.txtQtdProd);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.Usuário);
            this.panel3.Controls.Add(this.txtNomeProd);
            this.panel3.Location = new System.Drawing.Point(38, 20);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1020, 226);
            this.panel3.TabIndex = 12;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(339, 60);
            this.label3.MinimumSize = new System.Drawing.Size(0, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 24);
            this.label3.TabIndex = 20;
            this.label3.Text = "Categoria";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // cbCategoriaProd
            // 
            this.cbCategoriaProd.FormattingEnabled = true;
            this.cbCategoriaProd.Items.AddRange(new object[] {
            "Pássaro ",
            "Cachorro",
            "Gato"});
            this.cbCategoriaProd.Location = new System.Drawing.Point(343, 91);
            this.cbCategoriaProd.Name = "cbCategoriaProd";
            this.cbCategoriaProd.Size = new System.Drawing.Size(167, 24);
            this.cbCategoriaProd.TabIndex = 19;
            // 
            // btnEditarFun
            // 
            this.btnEditarFun.Location = new System.Drawing.Point(458, 167);
            this.btnEditarFun.Name = "btnEditarFun";
            this.btnEditarFun.Size = new System.Drawing.Size(113, 23);
            this.btnEditarFun.TabIndex = 18;
            this.btnEditarFun.Text = "Editar";
            this.btnEditarFun.UseVisualStyleBackColor = true;
            this.btnEditarFun.Click += new System.EventHandler(this.btnEditarFun_Click);
            // 
            // btnRemoverFun
            // 
            this.btnRemoverFun.Location = new System.Drawing.Point(612, 167);
            this.btnRemoverFun.Name = "btnRemoverFun";
            this.btnRemoverFun.Size = new System.Drawing.Size(113, 23);
            this.btnRemoverFun.TabIndex = 17;
            this.btnRemoverFun.Text = "Remover";
            this.btnRemoverFun.UseVisualStyleBackColor = true;
            this.btnRemoverFun.Click += new System.EventHandler(this.btnRemoverFun_Click);
            // 
            // btnSalvarFun
            // 
            this.btnSalvarFun.Location = new System.Drawing.Point(312, 167);
            this.btnSalvarFun.Name = "btnSalvarFun";
            this.btnSalvarFun.Size = new System.Drawing.Size(113, 23);
            this.btnSalvarFun.TabIndex = 16;
            this.btnSalvarFun.Text = "Adicionar";
            this.btnSalvarFun.UseVisualStyleBackColor = true;
            this.btnSalvarFun.Click += new System.EventHandler(this.btnSalvarFun_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(753, 63);
            this.label12.MinimumSize = new System.Drawing.Size(0, 10);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(68, 24);
            this.label12.TabIndex = 13;
            this.label12.Text = "Preço";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(747, 69);
            this.label11.MinimumSize = new System.Drawing.Size(0, 10);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(0, 24);
            this.label11.TabIndex = 11;
            // 
            // txtPrecoProd
            // 
            this.txtPrecoProd.Location = new System.Drawing.Point(751, 96);
            this.txtPrecoProd.Name = "txtPrecoProd";
            this.txtPrecoProd.Size = new System.Drawing.Size(244, 22);
            this.txtPrecoProd.TabIndex = 12;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(523, 60);
            this.label10.MinimumSize = new System.Drawing.Size(0, 10);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(127, 24);
            this.label10.TabIndex = 9;
            this.label10.Text = "Quantidade";
            // 
            // txtQtdProd
            // 
            this.txtQtdProd.Location = new System.Drawing.Point(527, 93);
            this.txtQtdProd.Name = "txtQtdProd";
            this.txtQtdProd.Size = new System.Drawing.Size(187, 22);
            this.txtQtdProd.TabIndex = 10;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(13, 9);
            this.label9.MinimumSize = new System.Drawing.Size(2, 10);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(104, 26);
            this.label9.TabIndex = 8;
            this.label9.Text = "Produtos";
            // 
            // Usuário
            // 
            this.Usuário.AutoSize = true;
            this.Usuário.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Usuário.Location = new System.Drawing.Point(24, 60);
            this.Usuário.MinimumSize = new System.Drawing.Size(0, 10);
            this.Usuário.Name = "Usuário";
            this.Usuário.Size = new System.Drawing.Size(70, 24);
            this.Usuário.TabIndex = 4;
            this.Usuário.Text = "Nome";
            // 
            // txtNomeProd
            // 
            this.txtNomeProd.Location = new System.Drawing.Point(28, 93);
            this.txtNomeProd.Name = "txtNomeProd";
            this.txtNomeProd.Size = new System.Drawing.Size(295, 22);
            this.txtNomeProd.TabIndex = 5;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.LightCoral;
            this.panel4.Controls.Add(this.label19);
            this.panel4.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel4.Location = new System.Drawing.Point(37, 199);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(196, 49);
            this.panel4.TabIndex = 37;
            this.panel4.Paint += new System.Windows.Forms.PaintEventHandler(this.panel4_Paint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(44, 341);
            this.label2.MinimumSize = new System.Drawing.Size(0, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 24);
            this.label2.TabIndex = 27;
            this.label2.Text = "Cliente";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::PetShop.Properties.Resources.download;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(37, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(149, 89);
            this.pictureBox1.TabIndex = 38;
            this.pictureBox1.TabStop = false;
            // 
            // Produtos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Red;
            this.ClientSize = new System.Drawing.Size(1350, 581);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Produtos";
            this.Text = "Produtos";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduto)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label label19;
        public System.Windows.Forms.Label label18;
        public System.Windows.Forms.Label label16;
        public System.Windows.Forms.Label label15;
        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnEditarFun;
        private System.Windows.Forms.Button btnRemoverFun;
        private System.Windows.Forms.Button btnSalvarFun;
        public System.Windows.Forms.Label label12;
        public System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtPrecoProd;
        public System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtQtdProd;
        public System.Windows.Forms.Label label9;
        public System.Windows.Forms.Label Usuário;
        private System.Windows.Forms.TextBox txtNomeProd;
        private System.Windows.Forms.Panel panel4;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbCategoriaProd;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView dgvProduto;
    }
}