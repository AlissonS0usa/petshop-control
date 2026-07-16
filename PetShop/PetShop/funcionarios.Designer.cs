using System;

namespace PetShop
{
    partial class funcionarios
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.dgvFuncionario = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnEditarFun = new System.Windows.Forms.Button();
            this.btnRemoverFun = new System.Windows.Forms.Button();
            this.btnSalvarFun = new System.Windows.Forms.Button();
            this.dateNascFun = new System.Windows.Forms.DateTimePicker();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtTelefoneFun = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtEnderecoFun = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtSenhaFun = new System.Windows.Forms.TextBox();
            this.Usuário = new System.Windows.Forms.Label();
            this.txtNomeFun = new System.Windows.Forms.TextBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFuncionario)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightCoral;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Location = new System.Drawing.Point(37, 267);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(196, 49);
            this.panel2.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 13);
            this.label1.MinimumSize = new System.Drawing.Size(0, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 24);
            this.label1.TabIndex = 9;
            this.label1.Text = "Funcionários";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Gainsboro;
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.dgvFuncionario);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Location = new System.Drawing.Point(266, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1074, 557);
            this.panel1.TabIndex = 10;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(436, 316);
            this.label14.MinimumSize = new System.Drawing.Size(2, 10);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(234, 26);
            this.label14.TabIndex = 19;
            this.label14.Text = "Lista de Funcionários";
            // 
            // dgvFuncionario
            // 
            this.dgvFuncionario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFuncionario.Location = new System.Drawing.Point(38, 345);
            this.dgvFuncionario.Name = "dgvFuncionario";
            this.dgvFuncionario.RowHeadersWidth = 51;
            this.dgvFuncionario.RowTemplate.Height = 28;
            this.dgvFuncionario.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFuncionario.Size = new System.Drawing.Size(1020, 194);
            this.dgvFuncionario.TabIndex = 13;
            this.dgvFuncionario.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFuncionario_CellContentClick);
            this.dgvFuncionario.DoubleClick += new System.EventHandler(this.dgvFuncionario_DoubleClick);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.Controls.Add(this.btnEditarFun);
            this.panel3.Controls.Add(this.btnRemoverFun);
            this.panel3.Controls.Add(this.btnSalvarFun);
            this.panel3.Controls.Add(this.dateNascFun);
            this.panel3.Controls.Add(this.label13);
            this.panel3.Controls.Add(this.label12);
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.txtTelefoneFun);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.txtEnderecoFun);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.txtSenhaFun);
            this.panel3.Controls.Add(this.Usuário);
            this.panel3.Controls.Add(this.txtNomeFun);
            this.panel3.Location = new System.Drawing.Point(38, 20);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1020, 283);
            this.panel3.TabIndex = 12;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // btnEditarFun
            // 
            this.btnEditarFun.Location = new System.Drawing.Point(553, 237);
            this.btnEditarFun.Name = "btnEditarFun";
            this.btnEditarFun.Size = new System.Drawing.Size(113, 23);
            this.btnEditarFun.TabIndex = 18;
            this.btnEditarFun.Text = "Editar";
            this.btnEditarFun.UseVisualStyleBackColor = true;
            this.btnEditarFun.Click += new System.EventHandler(this.btnEditarFun_Click);
            // 
            // btnRemoverFun
            // 
            this.btnRemoverFun.Location = new System.Drawing.Point(697, 237);
            this.btnRemoverFun.Name = "btnRemoverFun";
            this.btnRemoverFun.Size = new System.Drawing.Size(113, 23);
            this.btnRemoverFun.TabIndex = 17;
            this.btnRemoverFun.Text = "Remover";
            this.btnRemoverFun.UseVisualStyleBackColor = true;
            this.btnRemoverFun.Click += new System.EventHandler(this.btnRemoverFun_Click);
            // 
            // btnSalvarFun
            // 
            this.btnSalvarFun.Location = new System.Drawing.Point(415, 237);
            this.btnSalvarFun.Name = "btnSalvarFun";
            this.btnSalvarFun.Size = new System.Drawing.Size(113, 23);
            this.btnSalvarFun.TabIndex = 16;
            this.btnSalvarFun.Text = "Adicionar";
            this.btnSalvarFun.UseVisualStyleBackColor = true;
            this.btnSalvarFun.Click += new System.EventHandler(this.btnSalvarFun_Click);
            // 
            // dateNascFun
            // 
            this.dateNascFun.Location = new System.Drawing.Point(752, 145);
            this.dateNascFun.Name = "dateNascFun";
            this.dateNascFun.Size = new System.Drawing.Size(200, 22);
            this.dateNascFun.TabIndex = 15;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(525, 143);
            this.label13.MinimumSize = new System.Drawing.Size(0, 10);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(210, 24);
            this.label13.TabIndex = 14;
            this.label13.Text = "Data de nascimento";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(525, 63);
            this.label12.MinimumSize = new System.Drawing.Size(0, 10);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(100, 24);
            this.label12.TabIndex = 13;
            this.label12.Text = "Telefone";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(519, 69);
            this.label11.MinimumSize = new System.Drawing.Size(0, 10);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(0, 24);
            this.label11.TabIndex = 11;
            // 
            // txtTelefoneFun
            // 
            this.txtTelefoneFun.Location = new System.Drawing.Point(523, 96);
            this.txtTelefoneFun.Name = "txtTelefoneFun";
            this.txtTelefoneFun.Size = new System.Drawing.Size(244, 22);
            this.txtTelefoneFun.TabIndex = 12;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(295, 60);
            this.label10.MinimumSize = new System.Drawing.Size(0, 10);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(106, 24);
            this.label10.TabIndex = 9;
            this.label10.Text = "Endereço";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // txtEnderecoFun
            // 
            this.txtEnderecoFun.Location = new System.Drawing.Point(299, 93);
            this.txtEnderecoFun.Multiline = true;
            this.txtEnderecoFun.Name = "txtEnderecoFun";
            this.txtEnderecoFun.Size = new System.Drawing.Size(187, 120);
            this.txtEnderecoFun.TabIndex = 10;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(13, 9);
            this.label9.MinimumSize = new System.Drawing.Size(2, 10);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(146, 26);
            this.label9.TabIndex = 8;
            this.label9.Text = "Funcionários";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(826, 69);
            this.label8.MinimumSize = new System.Drawing.Size(0, 10);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(72, 24);
            this.label8.TabIndex = 6;
            this.label8.Text = "Senha";
            // 
            // txtSenhaFun
            // 
            this.txtSenhaFun.Location = new System.Drawing.Point(830, 96);
            this.txtSenhaFun.Name = "txtSenhaFun";
            this.txtSenhaFun.PasswordChar = '*';
            this.txtSenhaFun.Size = new System.Drawing.Size(169, 22);
            this.txtSenhaFun.TabIndex = 7;
            // 
            // Usuário
            // 
            this.Usuário.AutoSize = true;
            this.Usuário.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Usuário.Location = new System.Drawing.Point(21, 60);
            this.Usuário.MinimumSize = new System.Drawing.Size(0, 10);
            this.Usuário.Name = "Usuário";
            this.Usuário.Size = new System.Drawing.Size(70, 24);
            this.Usuário.TabIndex = 4;
            this.Usuário.Text = "Nome";
            // 
            // txtNomeFun
            // 
            this.txtNomeFun.Location = new System.Drawing.Point(25, 93);
            this.txtNomeFun.Name = "txtNomeFun";
            this.txtNomeFun.Size = new System.Drawing.Size(255, 22);
            this.txtNomeFun.TabIndex = 5;
            this.txtNomeFun.TextChanged += new System.EventHandler(this.txtNomeFun_TextChanged);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(44, 464);
            this.label15.MinimumSize = new System.Drawing.Size(0, 10);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(51, 24);
            this.label15.TabIndex = 18;
            this.label15.Text = "Sair";
            this.label15.Click += new System.EventHandler(this.label15_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(44, 404);
            this.label16.MinimumSize = new System.Drawing.Size(0, 10);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(122, 24);
            this.label16.TabIndex = 19;
            this.label16.Text = "Pagamento";
            this.label16.Click += new System.EventHandler(this.label16_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(44, 341);
            this.label17.MinimumSize = new System.Drawing.Size(0, 10);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(82, 24);
            this.label17.TabIndex = 20;
            this.label17.Text = "Cliente";
            this.label17.Click += new System.EventHandler(this.label17_Click);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(43, 162);
            this.label18.MinimumSize = new System.Drawing.Size(0, 10);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(68, 24);
            this.label18.TabIndex = 21;
            this.label18.Text = "Menu";
            this.label18.Click += new System.EventHandler(this.label18_Click);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(44, 220);
            this.label19.MinimumSize = new System.Drawing.Size(0, 10);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(92, 24);
            this.label19.TabIndex = 22;
            this.label19.Text = "Produto";
            this.label19.Click += new System.EventHandler(this.label19_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::PetShop.Properties.Resources.download;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(37, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(149, 89);
            this.pictureBox1.TabIndex = 32;
            this.pictureBox1.TabStop = false;
            // 
            // funcionarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Red;
            this.ClientSize = new System.Drawing.Size(1350, 581);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "funcionarios";
            this.Text = "funcionarios";
            this.Load += new System.EventHandler(this.funcionarios_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFuncionario)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void label19_Click(object sender, EventArgs e)
        {
            Produtos obj1 = new Produtos();
            obj1.Show();
            this.Hide();
        }

        private void label17_Click(object sender, EventArgs e)
        {
           
            var obj = new Cliente();
            obj.Show();
            this.Hide();
            

        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        public System.Windows.Forms.Label label9;
        public System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtSenhaFun;
        public System.Windows.Forms.Label Usuário;
        public System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtEnderecoFun;
        private System.Windows.Forms.DataGridView dgvFuncionario;
        private System.Windows.Forms.Button btnEditarFun;
        private System.Windows.Forms.Button btnRemoverFun;
        private System.Windows.Forms.Button btnSalvarFun;
        private System.Windows.Forms.DateTimePicker dateNascFun;
        public System.Windows.Forms.Label label13;
        public System.Windows.Forms.Label label12;
        public System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtTelefoneFun;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label label14;
        public System.Windows.Forms.Label label15;
        public System.Windows.Forms.Label label16;
        public System.Windows.Forms.Label label17;
        public System.Windows.Forms.Label label18;
        public System.Windows.Forms.Label label19;
        private System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.TextBox txtNomeFun;
    }
}
