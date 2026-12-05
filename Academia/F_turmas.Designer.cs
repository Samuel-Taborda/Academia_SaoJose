namespace Academia
{
    partial class F_turmas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(F_turmas));
            dataGridView1 = new DataGridView();
            panel1 = new Panel();
            btn_fechar = new Button();
            btn_imprimir = new Button();
            btn_excluir = new Button();
            btn_salvar = new Button();
            btn_novo = new Button();
            nud_max = new NumericUpDown();
            cb_horario = new ComboBox();
            cb_status = new ComboBox();
            cb_professor = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            tb_turma = new TextBox();
            label5 = new Label();
            tb_vagas = new TextBox();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nud_max).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(508, 392);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.RowHeaderMouseClick += dataGridView1_RowHeaderMouseClick;
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_fechar);
            panel1.Controls.Add(btn_imprimir);
            panel1.Controls.Add(btn_excluir);
            panel1.Controls.Add(btn_salvar);
            panel1.Controls.Add(btn_novo);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 422);
            panel1.Name = "panel1";
            panel1.Size = new Size(789, 28);
            panel1.TabIndex = 1;
            // 
            // btn_fechar
            // 
            btn_fechar.Location = new Point(702, 2);
            btn_fechar.Name = "btn_fechar";
            btn_fechar.Size = new Size(75, 23);
            btn_fechar.TabIndex = 10;
            btn_fechar.Text = "Fechar";
            btn_fechar.UseVisualStyleBackColor = true;
            btn_fechar.Click += btn_fechar_Click;
            // 
            // btn_imprimir
            // 
            btn_imprimir.Location = new Point(561, 2);
            btn_imprimir.Name = "btn_imprimir";
            btn_imprimir.Size = new Size(113, 23);
            btn_imprimir.TabIndex = 10;
            btn_imprimir.Text = "Imprimir Turma";
            btn_imprimir.UseVisualStyleBackColor = true;
            btn_imprimir.Click += btn_imprimir_Click;
            // 
            // btn_excluir
            // 
            btn_excluir.Location = new Point(394, 2);
            btn_excluir.Name = "btn_excluir";
            btn_excluir.Size = new Size(126, 23);
            btn_excluir.TabIndex = 10;
            btn_excluir.Text = "Excluir Turma";
            btn_excluir.UseVisualStyleBackColor = true;
            btn_excluir.Click += btn_excluir_Click;
            // 
            // btn_salvar
            // 
            btn_salvar.Location = new Point(201, 2);
            btn_salvar.Name = "btn_salvar";
            btn_salvar.Size = new Size(152, 23);
            btn_salvar.TabIndex = 10;
            btn_salvar.Text = "Salvar Edições";
            btn_salvar.UseVisualStyleBackColor = true;
            btn_salvar.Click += btn_salvar_Click;
            // 
            // btn_novo
            // 
            btn_novo.Location = new Point(12, 2);
            btn_novo.Name = "btn_novo";
            btn_novo.Size = new Size(138, 23);
            btn_novo.TabIndex = 0;
            btn_novo.Text = "Nova Turma";
            btn_novo.UseVisualStyleBackColor = true;
            btn_novo.Click += btn_novo_Click;
            // 
            // nud_max
            // 
            nud_max.Location = new Point(526, 147);
            nud_max.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nud_max.Name = "nud_max";
            nud_max.Size = new Size(120, 23);
            nud_max.TabIndex = 2;
            nud_max.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cb_horario
            // 
            cb_horario.FormattingEnabled = true;
            cb_horario.Location = new Point(526, 208);
            cb_horario.Name = "cb_horario";
            cb_horario.Size = new Size(138, 23);
            cb_horario.TabIndex = 3;
            // 
            // cb_status
            // 
            cb_status.FormattingEnabled = true;
            cb_status.Location = new Point(656, 147);
            cb_status.Name = "cb_status";
            cb_status.Size = new Size(121, 23);
            cb_status.TabIndex = 4;
            // 
            // cb_professor
            // 
            cb_professor.FormattingEnabled = true;
            cb_professor.Location = new Point(526, 86);
            cb_professor.Name = "cb_professor";
            cb_professor.Size = new Size(251, 23);
            cb_professor.TabIndex = 5;
            cb_professor.SelectedIndexChanged += comboBox3_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(526, 190);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 6;
            label1.Text = "Horário";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(656, 129);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 7;
            label2.Text = "Status";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(526, 68);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 8;
            label3.Text = "Professor";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(526, 129);
            label4.Name = "label4";
            label4.Size = new Size(107, 15);
            label4.TabIndex = 9;
            label4.Text = "Máximo de Alunos";
            // 
            // tb_turma
            // 
            tb_turma.Location = new Point(526, 30);
            tb_turma.Name = "tb_turma";
            tb_turma.Size = new Size(251, 23);
            tb_turma.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(526, 11);
            label5.Name = "label5";
            label5.Size = new Size(93, 15);
            label5.TabIndex = 11;
            label5.Text = "Nome da Turma";
            // 
            // tb_vagas
            // 
            tb_vagas.Cursor = Cursors.No;
            tb_vagas.Location = new Point(526, 265);
            tb_vagas.Name = "tb_vagas";
            tb_vagas.ReadOnly = true;
            tb_vagas.Size = new Size(100, 23);
            tb_vagas.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(526, 247);
            label6.Name = "label6";
            label6.Size = new Size(37, 15);
            label6.TabIndex = 13;
            label6.Text = "Vagas";
            // 
            // F_turmas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(789, 450);
            Controls.Add(label6);
            Controls.Add(tb_vagas);
            Controls.Add(label5);
            Controls.Add(tb_turma);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cb_professor);
            Controls.Add(cb_status);
            Controls.Add(cb_horario);
            Controls.Add(nud_max);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "F_turmas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "F_turmas";
            Load += F_turmas_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nud_max).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Panel panel1;
        private Button btn_novo;
        private NumericUpDown nud_max;
        private ComboBox cb_horario;
        private ComboBox cb_status;
        private ComboBox cb_professor;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btn_fechar;
        private Button btn_imprimir;
        private Button btn_excluir;
        private Button btn_salvar;
        private TextBox tb_turma;
        private Label label5;
        private TextBox tb_vagas;
        private Label label6;
    }
}