namespace Academia
{
    partial class F_professores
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(F_professores));
            dgv_banco = new DataGridView();
            tb_id = new TextBox();
            tb_professor = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            panel1 = new Panel();
            btn_fechar = new Button();
            btn_salvar = new Button();
            btn_excluir = new Button();
            btn_novo = new Button();
            mtb_telefone = new MaskedTextBox();
            ((System.ComponentModel.ISupportInitialize)dgv_banco).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgv_banco
            // 
            dgv_banco.AllowUserToAddRows = false;
            dgv_banco.AllowUserToDeleteRows = false;
            dgv_banco.AllowUserToResizeColumns = false;
            dgv_banco.AllowUserToResizeRows = false;
            dgv_banco.BackgroundColor = SystemColors.ActiveCaptionText;
            dgv_banco.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_banco.Location = new Point(12, 61);
            dgv_banco.MultiSelect = false;
            dgv_banco.Name = "dgv_banco";
            dgv_banco.ReadOnly = true;
            dgv_banco.Size = new Size(346, 355);
            dgv_banco.TabIndex = 0;
            dgv_banco.CellContentClick += dataGridView1_CellContentClick;
            dgv_banco.RowHeaderMouseClick += dgv_banco_RowHeaderMouseClick;
            // 
            // tb_id
            // 
            tb_id.Location = new Point(12, 32);
            tb_id.Name = "tb_id";
            tb_id.ReadOnly = true;
            tb_id.Size = new Size(57, 23);
            tb_id.TabIndex = 1;
            tb_id.TabStop = false;
            // 
            // tb_professor
            // 
            tb_professor.Location = new Point(89, 32);
            tb_professor.Name = "tb_professor";
            tb_professor.Size = new Size(130, 23);
            tb_professor.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 14);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 4;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(89, 14);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 5;
            label2.Text = "Professor";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(237, 14);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 6;
            label3.Text = "Telefone";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(btn_fechar);
            panel1.Controls.Add(btn_salvar);
            panel1.Controls.Add(btn_excluir);
            panel1.Controls.Add(btn_novo);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 418);
            panel1.Name = "panel1";
            panel1.Size = new Size(372, 32);
            panel1.TabIndex = 7;
            // 
            // btn_fechar
            // 
            btn_fechar.BackColor = Color.Indigo;
            btn_fechar.FlatStyle = FlatStyle.Flat;
            btn_fechar.ForeColor = Color.White;
            btn_fechar.Location = new Point(283, 4);
            btn_fechar.Name = "btn_fechar";
            btn_fechar.Size = new Size(75, 23);
            btn_fechar.TabIndex = 9;
            btn_fechar.Text = "Fechar";
            btn_fechar.UseVisualStyleBackColor = false;
            btn_fechar.Click += btn_fechar_Click;
            // 
            // btn_salvar
            // 
            btn_salvar.BackColor = Color.Indigo;
            btn_salvar.FlatStyle = FlatStyle.Flat;
            btn_salvar.ForeColor = Color.White;
            btn_salvar.Location = new Point(121, 4);
            btn_salvar.Name = "btn_salvar";
            btn_salvar.Size = new Size(75, 23);
            btn_salvar.TabIndex = 9;
            btn_salvar.Text = "Salvar";
            btn_salvar.UseVisualStyleBackColor = false;
            btn_salvar.Click += btn_salvar_Click;
            // 
            // btn_excluir
            // 
            btn_excluir.BackColor = Color.Indigo;
            btn_excluir.FlatStyle = FlatStyle.Flat;
            btn_excluir.ForeColor = Color.White;
            btn_excluir.Location = new Point(202, 4);
            btn_excluir.Name = "btn_excluir";
            btn_excluir.Size = new Size(75, 23);
            btn_excluir.TabIndex = 8;
            btn_excluir.Text = "Excluir";
            btn_excluir.UseVisualStyleBackColor = false;
            btn_excluir.Click += btn_excluir_Click;
            // 
            // btn_novo
            // 
            btn_novo.BackColor = Color.Indigo;
            btn_novo.FlatStyle = FlatStyle.Flat;
            btn_novo.ForeColor = SystemColors.ButtonHighlight;
            btn_novo.Location = new Point(12, 4);
            btn_novo.Name = "btn_novo";
            btn_novo.Size = new Size(103, 23);
            btn_novo.TabIndex = 8;
            btn_novo.Text = "Novo Professor";
            btn_novo.UseVisualStyleBackColor = false;
            btn_novo.Click += btn_novo_Click;
            // 
            // mtb_telefone
            // 
            mtb_telefone.Location = new Point(237, 32);
            mtb_telefone.Mask = "\\(00\\)00000\\-0000";
            mtb_telefone.Name = "mtb_telefone";
            mtb_telefone.Size = new Size(100, 23);
            mtb_telefone.TabIndex = 8;
            // 
            // F_professores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Indigo;
            ClientSize = new Size(372, 450);
            Controls.Add(mtb_telefone);
            Controls.Add(panel1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(tb_professor);
            Controls.Add(tb_id);
            Controls.Add(dgv_banco);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "F_professores";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "F_professores";
            ((System.ComponentModel.ISupportInitialize)dgv_banco).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox tb_id;
        private TextBox tb_professor;
        private Label label1;
        private Label label2;
        private Label label3;
        private Panel panel1;
        private Button btn_salvar;
        private Button btn_novo;
        private Button btn_excluir;
        private Button btn_fechar;
        private MaskedTextBox mtb_telefone;
        private DataGridView dgv_banco;
    }
}