namespace Academia
{
    partial class F_novoUsuario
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(F_novoUsuario));
            label1 = new Label();
            tb_nome = new TextBox();
            tb_username = new TextBox();
            tb_senha = new TextBox();
            cb_status = new ComboBox();
            nup_nível = new NumericUpDown();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            l = new Label();
            panel1 = new Panel();
            btn_fechar = new Button();
            btn_confirmar = new Button();
            btn_limpar = new Button();
            ((System.ComponentModel.ISupportInitialize)nup_nível).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 23);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 0;
            label1.Text = "Nome";
            // 
            // tb_nome
            // 
            tb_nome.Location = new Point(12, 41);
            tb_nome.Name = "tb_nome";
            tb_nome.Size = new Size(227, 23);
            tb_nome.TabIndex = 1;
            // 
            // tb_username
            // 
            tb_username.Location = new Point(265, 41);
            tb_username.Name = "tb_username";
            tb_username.Size = new Size(178, 23);
            tb_username.TabIndex = 2;
            // 
            // tb_senha
            // 
            tb_senha.Location = new Point(12, 88);
            tb_senha.Name = "tb_senha";
            tb_senha.Size = new Size(148, 23);
            tb_senha.TabIndex = 3;
            // 
            // cb_status
            // 
            cb_status.FormattingEnabled = true;
            cb_status.Items.AddRange(new object[] { "A", "B", "C" });
            cb_status.Location = new Point(12, 139);
            cb_status.Name = "cb_status";
            cb_status.Size = new Size(119, 23);
            cb_status.TabIndex = 4;
            // 
            // nup_nível
            // 
            nup_nível.Location = new Point(157, 139);
            nup_nível.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            nup_nível.Name = "nup_nível";
            nup_nível.Size = new Size(82, 23);
            nup_nível.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(265, 23);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 6;
            label2.Text = "Username";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 70);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 7;
            label3.Text = "Senha";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 121);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 8;
            label4.Text = "Status";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(157, 121);
            label5.Name = "label5";
            label5.Size = new Size(34, 15);
            label5.TabIndex = 9;
            label5.Text = "Nível";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 178);
            label6.Name = "label6";
            label6.Size = new Size(51, 15);
            label6.TabIndex = 10;
            label6.Text = "A=Ativo";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(69, 178);
            label7.Name = "label7";
            label7.Size = new Size(73, 15);
            label7.TabIndex = 11;
            label7.Text = "B=Bloquedo";
            // 
            // l
            // 
            l.AutoSize = true;
            l.Location = new Point(148, 178);
            l.Name = "l";
            l.Size = new Size(79, 15);
            l.TabIndex = 12;
            l.Text = "C=Cancelado";
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_fechar);
            panel1.Controls.Add(btn_confirmar);
            panel1.Controls.Add(btn_limpar);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 199);
            panel1.Name = "panel1";
            panel1.Size = new Size(456, 33);
            panel1.TabIndex = 13;
            // 
            // btn_fechar
            // 
            btn_fechar.Location = new Point(368, 7);
            btn_fechar.Name = "btn_fechar";
            btn_fechar.Size = new Size(75, 23);
            btn_fechar.TabIndex = 3;
            btn_fechar.Text = "Fechar";
            btn_fechar.UseVisualStyleBackColor = true;
            btn_fechar.Click += btn_fechar_Click;
            // 
            // btn_confirmar
            // 
            btn_confirmar.Location = new Point(12, 7);
            btn_confirmar.Name = "btn_confirmar";
            btn_confirmar.Size = new Size(75, 23);
            btn_confirmar.TabIndex = 2;
            btn_confirmar.Text = "Confirmar";
            btn_confirmar.UseVisualStyleBackColor = true;
            btn_confirmar.Click += button3_Click;
            // 
            // btn_limpar
            // 
            btn_limpar.Location = new Point(106, 7);
            btn_limpar.Name = "btn_limpar";
            btn_limpar.Size = new Size(75, 23);
            btn_limpar.TabIndex = 0;
            btn_limpar.Text = "Limpar";
            btn_limpar.UseVisualStyleBackColor = true;
            btn_limpar.Click += btn_limpar_Click;
            // 
            // F_novoUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(456, 232);
            Controls.Add(panel1);
            Controls.Add(l);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(nup_nível);
            Controls.Add(cb_status);
            Controls.Add(tb_senha);
            Controls.Add(tb_username);
            Controls.Add(tb_nome);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "F_novoUsuario";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "F_novoUsuario";
            FormClosed += F_novoUsuario_FormClosed;
            Load += F_novoUsuario_Load;
            ((System.ComponentModel.ISupportInitialize)nup_nível).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tb_nome;
        private TextBox tb_username;
        private TextBox tb_senha;
        private ComboBox cb_status;
        private NumericUpDown nup_nível;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label l;
        private Panel panel1;
        private Button btn_fechar;
        private Button btn_confirmar;
        private Button btn_limpar;
    }
}