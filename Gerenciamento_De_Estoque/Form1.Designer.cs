namespace Gerenciamento_De_Estoque
{
    partial class Estoque
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.quantCaixa = new System.Windows.Forms.TextBox();
            this.materialCaixa = new System.Windows.Forms.ComboBox();
            this.NovoBotao = new System.Windows.Forms.Button();
            this.BotaoSalvar = new System.Windows.Forms.Button();
            this.BotaoExcluir = new System.Windows.Forms.Button();
            this.refCaixa = new System.Windows.Forms.TextBox();
            this.valorCaixa = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.EstoqueGridView = new System.Windows.Forms.DataGridView();
            this.tamCaixa = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.EstoqueGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // quantCaixa
            // 
            this.quantCaixa.Location = new System.Drawing.Point(456, 130);
            this.quantCaixa.Name = "quantCaixa";
            this.quantCaixa.Size = new System.Drawing.Size(427, 22);
            this.quantCaixa.TabIndex = 7;
            // 
            // materialCaixa
            // 
            this.materialCaixa.FormattingEnabled = true;
            this.materialCaixa.Items.AddRange(new object[] {
            "MDF"});
            this.materialCaixa.Location = new System.Drawing.Point(911, 81);
            this.materialCaixa.Name = "materialCaixa";
            this.materialCaixa.Size = new System.Drawing.Size(426, 24);
            this.materialCaixa.TabIndex = 10;
            // 
            // NovoBotao
            // 
            this.NovoBotao.BackColor = System.Drawing.Color.White;
            this.NovoBotao.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NovoBotao.Location = new System.Drawing.Point(11, 167);
            this.NovoBotao.Name = "NovoBotao";
            this.NovoBotao.Size = new System.Drawing.Size(426, 48);
            this.NovoBotao.TabIndex = 18;
            this.NovoBotao.Text = "Novo";
            this.NovoBotao.UseVisualStyleBackColor = false;
            this.NovoBotao.Click += new System.EventHandler(this.NovoBotao_Click);
            // 
            // BotaoSalvar
            // 
            this.BotaoSalvar.BackColor = System.Drawing.Color.White;
            this.BotaoSalvar.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BotaoSalvar.Location = new System.Drawing.Point(457, 167);
            this.BotaoSalvar.Name = "BotaoSalvar";
            this.BotaoSalvar.Size = new System.Drawing.Size(426, 48);
            this.BotaoSalvar.TabIndex = 19;
            this.BotaoSalvar.Text = "Salvar";
            this.BotaoSalvar.UseVisualStyleBackColor = false;
            this.BotaoSalvar.Click += new System.EventHandler(this.BotaoSalvar_Click);
            // 
            // BotaoExcluir
            // 
            this.BotaoExcluir.BackColor = System.Drawing.Color.White;
            this.BotaoExcluir.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BotaoExcluir.Location = new System.Drawing.Point(912, 167);
            this.BotaoExcluir.Name = "BotaoExcluir";
            this.BotaoExcluir.Size = new System.Drawing.Size(426, 48);
            this.BotaoExcluir.TabIndex = 20;
            this.BotaoExcluir.Text = "Excluir";
            this.BotaoExcluir.UseVisualStyleBackColor = false;
            this.BotaoExcluir.Click += new System.EventHandler(this.BotaoExcluir_Click);
            // 
            // refCaixa
            // 
            this.refCaixa.Location = new System.Drawing.Point(12, 83);
            this.refCaixa.Name = "refCaixa";
            this.refCaixa.Size = new System.Drawing.Size(427, 22);
            this.refCaixa.TabIndex = 21;
            // 
            // valorCaixa
            // 
            this.valorCaixa.Location = new System.Drawing.Point(11, 130);
            this.valorCaixa.Name = "valorCaixa";
            this.valorCaixa.Size = new System.Drawing.Size(427, 22);
            this.valorCaixa.TabIndex = 23;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Britannic Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(9, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(427, 19);
            this.label2.TabIndex = 25;
            this.label2.Text = "Referência:";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Britannic Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(452, 59);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(427, 19);
            this.label3.TabIndex = 26;
            this.label3.Text = "Tamanho:";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Britannic Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(9, 108);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(427, 19);
            this.label5.TabIndex = 28;
            this.label5.Text = "Valor:";
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Britannic Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(452, 108);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(427, 19);
            this.label6.TabIndex = 29;
            this.label6.Text = "Quantidade:";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Britannic Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(911, 59);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(427, 19);
            this.label4.TabIndex = 30;
            this.label4.Text = "Material:";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Britannic Bold", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(4, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1331, 43);
            this.label1.TabIndex = 32;
            this.label1.Text = "Estoque Duxx";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // EstoqueGridView
            // 
            this.EstoqueGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.EstoqueGridView.BackgroundColor = System.Drawing.Color.DarkGray;
            this.EstoqueGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.EstoqueGridView.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.EstoqueGridView.Location = new System.Drawing.Point(0, 233);
            this.EstoqueGridView.Name = "EstoqueGridView";
            this.EstoqueGridView.RowHeadersWidth = 51;
            this.EstoqueGridView.RowTemplate.Height = 24;
            this.EstoqueGridView.Size = new System.Drawing.Size(1349, 516);
            this.EstoqueGridView.TabIndex = 33;
            this.EstoqueGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.EstoqueGridView_CellDoubleClick);
            // 
            // tamCaixa
            // 
            this.tamCaixa.Location = new System.Drawing.Point(456, 83);
            this.tamCaixa.Name = "tamCaixa";
            this.tamCaixa.Size = new System.Drawing.Size(427, 22);
            this.tamCaixa.TabIndex = 34;
            // 
            // Estoque
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(1349, 749);
            this.Controls.Add(this.tamCaixa);
            this.Controls.Add(this.EstoqueGridView);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.valorCaixa);
            this.Controls.Add(this.refCaixa);
            this.Controls.Add(this.BotaoExcluir);
            this.Controls.Add(this.BotaoSalvar);
            this.Controls.Add(this.NovoBotao);
            this.Controls.Add(this.materialCaixa);
            this.Controls.Add(this.quantCaixa);
            this.Name = "Estoque";
            this.Text = "Gerenciador de Estoque Duxx";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.Load += new System.EventHandler(this.Estoque_Load);
            ((System.ComponentModel.ISupportInitialize)(this.EstoqueGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox quantCaixa;
        private System.Windows.Forms.ComboBox materialCaixa;
        private System.Windows.Forms.Button NovoBotao;
        private System.Windows.Forms.Button BotaoSalvar;
        private System.Windows.Forms.Button BotaoExcluir;
        private System.Windows.Forms.TextBox refCaixa;
        private System.Windows.Forms.TextBox valorCaixa;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView EstoqueGridView;
        private System.Windows.Forms.TextBox tamCaixa;
    }
}

