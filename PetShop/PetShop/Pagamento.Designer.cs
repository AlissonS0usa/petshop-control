namespace PetShop
{
    partial class Pagamento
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Pagamento));
            this.dgvPagProdutos = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.cbClienteID = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.Usuário = new System.Windows.Forms.Label();
            this.txtPagNomeClie = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.dgvTransacoes = new System.Windows.Forms.DataGridView();
            this.btnPagPrint = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.dgvFaturaProduto = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtPagPrecoProduto = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtPagNomeProduto = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnPagReiniciar = new System.Windows.Forms.Button();
            this.btnPagAddConta = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtPagQtdProduto = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label16 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.btnPesquisarCliente = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPagProdutos)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransacoes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFaturaProduto)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvPagProdutos
            // 
            this.dgvPagProdutos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPagProdutos.Location = new System.Drawing.Point(31, 345);
            this.dgvPagProdutos.Name = "dgvPagProdutos";
            this.dgvPagProdutos.RowHeadersWidth = 51;
            this.dgvPagProdutos.RowTemplate.Height = 24;
            this.dgvPagProdutos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPagProdutos.Size = new System.Drawing.Size(593, 194);
            this.dgvPagProdutos.TabIndex = 13;
            this.dgvPagProdutos.DoubleClick += new System.EventHandler(this.dgvPagProdutos_DoubleClick);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.cbClienteID);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.Usuário);
            this.panel3.Controls.Add(this.txtPagNomeClie);
            this.panel3.Location = new System.Drawing.Point(31, 16);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(385, 113);
            this.panel3.TabIndex = 12;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(9, 45);
            this.label3.MinimumSize = new System.Drawing.Size(0, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(133, 21);
            this.label3.TabIndex = 22;
            this.label3.Text = "ID do Cliente";
            // 
            // cbClienteID
            // 
            this.cbClienteID.FormattingEnabled = true;
            this.cbClienteID.Items.AddRange(new object[] {
            "Pássaro ",
            "Cachorro",
            "Gato",
            "Comida"});
            this.cbClienteID.Location = new System.Drawing.Point(13, 76);
            this.cbClienteID.Name = "cbClienteID";
            this.cbClienteID.Size = new System.Drawing.Size(144, 24);
            this.cbClienteID.TabIndex = 21;
            this.cbClienteID.SelectionChangeCommitted += new System.EventHandler(this.cbClienteID_SelectionChangeCommitted);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(13, 9);
            this.label9.MinimumSize = new System.Drawing.Size(2, 10);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(84, 26);
            this.label9.TabIndex = 8;
            this.label9.Text = "Cliente";
            // 
            // Usuário
            // 
            this.Usuário.AutoSize = true;
            this.Usuário.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Usuário.Location = new System.Drawing.Point(172, 49);
            this.Usuário.MinimumSize = new System.Drawing.Size(0, 10);
            this.Usuário.Name = "Usuário";
            this.Usuário.Size = new System.Drawing.Size(163, 21);
            this.Usuário.TabIndex = 4;
            this.Usuário.Text = "Nome do Cliente";
            // 
            // txtPagNomeClie
            // 
            this.txtPagNomeClie.Location = new System.Drawing.Point(176, 76);
            this.txtPagNomeClie.Name = "txtPagNomeClie";
            this.txtPagNomeClie.Size = new System.Drawing.Size(198, 22);
            this.txtPagNomeClie.TabIndex = 5;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Gainsboro;
            this.panel1.Controls.Add(this.lblTotal);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.dgvTransacoes);
            this.panel1.Controls.Add(this.btnPagPrint);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.dgvFaturaProduto);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.dgvPagProdutos);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Location = new System.Drawing.Point(253, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1074, 557);
            this.panel1.TabIndex = 34;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(870, 279);
            this.lblTotal.MinimumSize = new System.Drawing.Size(0, 10);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(35, 24);
            this.lblTotal.TabIndex = 46;
            this.lblTotal.Text = "R$";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label10.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(802, 311);
            this.label10.MinimumSize = new System.Drawing.Size(2, 10);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(126, 26);
            this.label10.TabIndex = 28;
            this.label10.Text = "Transações";
            // 
            // dgvTransacoes
            // 
            this.dgvTransacoes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransacoes.Location = new System.Drawing.Point(660, 343);
            this.dgvTransacoes.Name = "dgvTransacoes";
            this.dgvTransacoes.RowHeadersWidth = 51;
            this.dgvTransacoes.RowTemplate.Height = 24;
            this.dgvTransacoes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransacoes.Size = new System.Drawing.Size(396, 196);
            this.dgvTransacoes.TabIndex = 27;
            // 
            // btnPagPrint
            // 
            this.btnPagPrint.Location = new System.Drawing.Point(731, 269);
            this.btnPagPrint.Name = "btnPagPrint";
            this.btnPagPrint.Size = new System.Drawing.Size(119, 34);
            this.btnPagPrint.TabIndex = 26;
            this.btnPagPrint.Text = "Print";
            this.btnPagPrint.UseVisualStyleBackColor = true;
            this.btnPagPrint.Click += new System.EventHandler(this.btnPagPrint_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(757, 16);
            this.label8.MinimumSize = new System.Drawing.Size(2, 10);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(219, 26);
            this.label8.TabIndex = 25;
            this.label8.Text = "Fatura dos Produtos";
            // 
            // dgvFaturaProduto
            // 
            this.dgvFaturaProduto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFaturaProduto.Location = new System.Drawing.Point(660, 52);
            this.dgvFaturaProduto.Name = "dgvFaturaProduto";
            this.dgvFaturaProduto.RowHeadersWidth = 51;
            this.dgvFaturaProduto.RowTemplate.Height = 24;
            this.dgvFaturaProduto.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFaturaProduto.Size = new System.Drawing.Size(396, 211);
            this.dgvFaturaProduto.TabIndex = 24;
            this.dgvFaturaProduto.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFaturaProduto_CellContentClick);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this.btnPesquisarCliente);
            this.panel2.Controls.Add(this.txtPagPrecoProduto);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.txtPagNomeProduto);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.btnPagReiniciar);
            this.panel2.Controls.Add(this.btnPagAddConta);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.txtPagQtdProduto);
            this.panel2.Location = new System.Drawing.Point(31, 135);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(593, 168);
            this.panel2.TabIndex = 23;
            // 
            // txtPagPrecoProduto
            // 
            this.txtPagPrecoProduto.Location = new System.Drawing.Point(237, 78);
            this.txtPagPrecoProduto.Name = "txtPagPrecoProduto";
            this.txtPagPrecoProduto.Size = new System.Drawing.Size(116, 22);
            this.txtPagPrecoProduto.TabIndex = 25;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(241, 45);
            this.label7.MinimumSize = new System.Drawing.Size(0, 10);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(67, 21);
            this.label7.TabIndex = 24;
            this.label7.Text = "Preço ";
            // 
            // txtPagNomeProduto
            // 
            this.txtPagNomeProduto.Location = new System.Drawing.Point(13, 78);
            this.txtPagNomeProduto.Name = "txtPagNomeProduto";
            this.txtPagNomeProduto.Size = new System.Drawing.Size(164, 22);
            this.txtPagNomeProduto.TabIndex = 23;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(9, 45);
            this.label4.MinimumSize = new System.Drawing.Size(0, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(168, 21);
            this.label4.TabIndex = 22;
            this.label4.Text = "Nome do Produto";
            // 
            // btnPagReiniciar
            // 
            this.btnPagReiniciar.Location = new System.Drawing.Point(280, 116);
            this.btnPagReiniciar.Name = "btnPagReiniciar";
            this.btnPagReiniciar.Size = new System.Drawing.Size(148, 34);
            this.btnPagReiniciar.TabIndex = 18;
            this.btnPagReiniciar.Text = "Reiniciar";
            this.btnPagReiniciar.UseVisualStyleBackColor = true;
            this.btnPagReiniciar.Click += new System.EventHandler(this.btnPagReiniciar_Click);
            // 
            // btnPagAddConta
            // 
            this.btnPagAddConta.Location = new System.Drawing.Point(126, 116);
            this.btnPagAddConta.Name = "btnPagAddConta";
            this.btnPagAddConta.Size = new System.Drawing.Size(148, 34);
            this.btnPagAddConta.TabIndex = 16;
            this.btnPagAddConta.Text = "Add na Conta";
            this.btnPagAddConta.UseVisualStyleBackColor = true;
            this.btnPagAddConta.Click += new System.EventHandler(this.button3_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(13, 9);
            this.label5.MinimumSize = new System.Drawing.Size(2, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(94, 26);
            this.label5.TabIndex = 8;
            this.label5.Text = "Produto";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(363, 45);
            this.label6.MinimumSize = new System.Drawing.Size(0, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(217, 21);
            this.label6.TabIndex = 4;
            this.label6.Text = "Quantidade de Produto";
            // 
            // txtPagQtdProduto
            // 
            this.txtPagQtdProduto.Location = new System.Drawing.Point(367, 78);
            this.txtPagQtdProduto.Name = "txtPagQtdProduto";
            this.txtPagQtdProduto.Size = new System.Drawing.Size(213, 22);
            this.txtPagQtdProduto.TabIndex = 5;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(255, 311);
            this.label14.MinimumSize = new System.Drawing.Size(2, 10);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(104, 26);
            this.label14.TabIndex = 19;
            this.label14.Text = "Produtos";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::PetShop.Properties.Resources.download;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(37, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(149, 89);
            this.pictureBox1.TabIndex = 45;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(44, 339);
            this.label2.MinimumSize = new System.Drawing.Size(0, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 24);
            this.label2.TabIndex = 39;
            this.label2.Text = "Cliente";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.LightCoral;
            this.panel4.Controls.Add(this.label16);
            this.panel4.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel4.Location = new System.Drawing.Point(37, 390);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(196, 49);
            this.panel4.TabIndex = 44;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(7, 13);
            this.label16.MinimumSize = new System.Drawing.Size(0, 10);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(122, 24);
            this.label16.TabIndex = 42;
            this.label16.Text = "Pagamento";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(44, 220);
            this.label19.MinimumSize = new System.Drawing.Size(0, 10);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(92, 24);
            this.label19.TabIndex = 36;
            this.label19.Text = "Produto";
            this.label19.Click += new System.EventHandler(this.label19_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(44, 280);
            this.label1.MinimumSize = new System.Drawing.Size(0, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 24);
            this.label1.TabIndex = 40;
            this.label1.Text = "Funcionários";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(44, 166);
            this.label18.MinimumSize = new System.Drawing.Size(0, 10);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(68, 24);
            this.label18.TabIndex = 43;
            this.label18.Text = "Menu";
            this.label18.Click += new System.EventHandler(this.label18_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(44, 464);
            this.label15.MinimumSize = new System.Drawing.Size(0, 10);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(51, 24);
            this.label15.TabIndex = 41;
            this.label15.Text = "Sair";
            this.label15.Click += new System.EventHandler(this.label15_Click);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Document = this.printDocument1;
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Visible = false;
            // 
            // btnPesquisarCliente
            // 
            this.btnPesquisarCliente.BackColor = System.Drawing.SystemColors.Control;
            this.btnPesquisarCliente.Image = ((System.Drawing.Image)(resources.GetObject("btnPesquisarCliente.Image")));
            this.btnPesquisarCliente.Location = new System.Drawing.Point(184, 74);
            this.btnPesquisarCliente.Margin = new System.Windows.Forms.Padding(4);
            this.btnPesquisarCliente.Name = "btnPesquisarCliente";
            this.btnPesquisarCliente.Size = new System.Drawing.Size(37, 31);
            this.btnPesquisarCliente.TabIndex = 26;
            this.btnPesquisarCliente.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.btnPesquisarCliente.UseVisualStyleBackColor = false;
            this.btnPesquisarCliente.Click += new System.EventHandler(this.btnPesquisarCliente_Click);
            // 
            // Pagamento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Red;
            this.ClientSize = new System.Drawing.Size(1350, 581);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Pagamento";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pagamento";
            this.Load += new System.EventHandler(this.Pagamento_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPagProdutos)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransacoes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFaturaProduto)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvPagProdutos;
        private System.Windows.Forms.Panel panel3;
        public System.Windows.Forms.Label label9;
        public System.Windows.Forms.Label Usuário;
        private System.Windows.Forms.TextBox txtPagNomeClie;
        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Label label14;
        private System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel4;
        public System.Windows.Forms.Label label19;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label label18;
        public System.Windows.Forms.Label label16;
        public System.Windows.Forms.Label label15;
        public System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbClienteID;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtPagPrecoProduto;
        public System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtPagNomeProduto;
        public System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnPagReiniciar;
        private System.Windows.Forms.Button btnPagAddConta;
        public System.Windows.Forms.Label label5;
        public System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtPagQtdProduto;
        private System.Windows.Forms.Button btnPagPrint;
        public System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dgvFaturaProduto;
        public System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridView dgvTransacoes;
        public System.Windows.Forms.Label lblTotal;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Windows.Forms.Button btnPesquisarCliente;
    }
}
