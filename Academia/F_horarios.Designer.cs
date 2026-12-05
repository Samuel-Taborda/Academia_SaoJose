namespace Academia
{
    partial class F_horarios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(F_horarios));
            dataGridView1 = new DataGridView();
            panel1 = new Panel();
            btn_fechar = new Button();
            btn_excluir = new Button();
            btn_salvar = new Button();
            btn_novo = new Button();
            tb_id = new TextBox();
            mtb_horario = new MaskedTextBox();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.ActiveCaptionText;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(6, 53);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(371, 363);
            dataGridView1.TabIndex = 0;
            dataGridView1.TabStop = false;
            dataGridView1.RowHeaderMouseClick += dataGridView1_RowHeaderMouseClick;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.Controls.Add(btn_fechar);
            panel1.Controls.Add(btn_excluir);
            panel1.Controls.Add(btn_salvar);
            panel1.Controls.Add(btn_novo);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 422);
            panel1.Name = "panel1";
            panel1.Size = new Size(385, 28);
            panel1.TabIndex = 1;
            // 
            // btn_fechar
            // 
            btn_fechar.BackColor = Color.Indigo;
            btn_fechar.FlatStyle = FlatStyle.Flat;
            btn_fechar.ForeColor = SystemColors.Window;
            btn_fechar.Location = new Point(302, 2);
            btn_fechar.Name = "btn_fechar";
            btn_fechar.Size = new Size(75, 23);
            btn_fechar.TabIndex = 6;
            btn_fechar.Text = "Fechar";
            btn_fechar.UseVisualStyleBackColor = false;
            btn_fechar.Click += btn_fechar_Click;
            // 
            // btn_excluir
            // 
            btn_excluir.BackColor = Color.Indigo;
            btn_excluir.FlatStyle = FlatStyle.Flat;
            btn_excluir.ForeColor = SystemColors.Window;
            btn_excluir.Location = new Point(221, 2);
            btn_excluir.Name = "btn_excluir";
            btn_excluir.Size = new Size(75, 23);
            btn_excluir.TabIndex = 2;
            btn_excluir.Text = "Excluir";
            btn_excluir.UseVisualStyleBackColor = false;
            btn_excluir.Click += btn_excluir_Click;
            // 
            // btn_salvar
            // 
            btn_salvar.BackColor = Color.Indigo;
            btn_salvar.FlatStyle = FlatStyle.Flat;
            btn_salvar.ForeColor = SystemColors.Window;
            btn_salvar.Location = new Point(112, 2);
            btn_salvar.Name = "btn_salvar";
            btn_salvar.Size = new Size(103, 23);
            btn_salvar.TabIndex = 1;
            btn_salvar.Text = "Salvar Horário";
            btn_salvar.UseVisualStyleBackColor = false;
            btn_salvar.Click += btn_salvar_Click;
            // 
            // btn_novo
            // 
            btn_novo.BackColor = Color.Indigo;
            btn_novo.FlatStyle = FlatStyle.Flat;
            btn_novo.ForeColor = SystemColors.Window;
            btn_novo.Location = new Point(6, 3);
            btn_novo.Name = "btn_novo";
            btn_novo.Size = new Size(100, 22);
            btn_novo.TabIndex = 0;
            btn_novo.Text = "Novo Horário";
            btn_novo.UseVisualStyleBackColor = false;
            btn_novo.Click += btn_novo_Click;
            // 
            // tb_id
            // 
            tb_id.Location = new Point(6, 24);
            tb_id.Name = "tb_id";
            tb_id.ReadOnly = true;
            tb_id.Size = new Size(100, 23);
            tb_id.TabIndex = 2;
            tb_id.TabStop = false;
            // 
            // mtb_horario
            // 
            mtb_horario.Location = new Point(144, 24);
            mtb_horario.Mask = "00:00\\ \\a\\t\\é\\ 00:00";
            mtb_horario.Name = "mtb_horario";
            mtb_horario.Size = new Size(82, 23);
            mtb_horario.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.Window;
            label1.Location = new Point(6, 6);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 4;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.Window;
            label2.Location = new Point(144, 6);
            label2.Name = "label2";
            label2.Size = new Size(47, 15);
            label2.TabIndex = 5;
            label2.Text = "Horário";
            // 
            // F_horarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Indigo;
            ClientSize = new Size(385, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(mtb_horario);
            Controls.Add(tb_id);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "F_horarios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Horários";
            Load += F_horarios_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Panel panel1;
        private TextBox tb_id;
        private MaskedTextBox mtb_horario;
        private Button btn_fechar;
        private Button btn_excluir;
        private Button btn_salvar;
        private Button btn_novo;
        private Label label1;
        private Label label2;
    }
}