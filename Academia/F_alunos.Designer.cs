namespace Academia
{
    partial class F_alunos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(F_alunos));
            panel1 = new Panel();
            btn_fechar = new Button();
            btn_excluir = new Button();
            btn_imprimir = new Button();
            btn_salvar = new Button();
            tb_nome = new TextBox();
            mtb_telefone = new MaskedTextBox();
            cb_turmas = new ComboBox();
            cb_status = new ComboBox();
            pb_foto = new PictureBox();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            Telefone = new Label();
            label4 = new Label();
            label5 = new Label();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pb_foto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_fechar);
            panel1.Controls.Add(btn_excluir);
            panel1.Controls.Add(btn_imprimir);
            panel1.Controls.Add(btn_salvar);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 408);
            panel1.Name = "panel1";
            panel1.Size = new Size(641, 27);
            panel1.TabIndex = 0;
            // 
            // btn_fechar
            // 
            btn_fechar.Location = new Point(508, 1);
            btn_fechar.Name = "btn_fechar";
            btn_fechar.Size = new Size(121, 23);
            btn_fechar.TabIndex = 14;
            btn_fechar.Text = "Fechar";
            btn_fechar.UseVisualStyleBackColor = true;
            btn_fechar.Click += btn_fechar_Click;
            // 
            // btn_excluir
            // 
            btn_excluir.Location = new Point(169, 3);
            btn_excluir.Name = "btn_excluir";
            btn_excluir.Size = new Size(142, 23);
            btn_excluir.TabIndex = 15;
            btn_excluir.Text = "Excluir Aluno";
            btn_excluir.UseVisualStyleBackColor = true;
            btn_excluir.Click += btn_excluir_Click;
            // 
            // btn_imprimir
            // 
            btn_imprimir.Location = new Point(336, 1);
            btn_imprimir.Name = "btn_imprimir";
            btn_imprimir.Size = new Size(143, 23);
            btn_imprimir.TabIndex = 13;
            btn_imprimir.Text = "Imprimir Carteirinha";
            btn_imprimir.UseVisualStyleBackColor = true;
            btn_imprimir.Click += btn_imprimir_Click;
            // 
            // btn_salvar
            // 
            btn_salvar.Location = new Point(12, 1);
            btn_salvar.Name = "btn_salvar";
            btn_salvar.Size = new Size(128, 23);
            btn_salvar.TabIndex = 12;
            btn_salvar.Text = "Salvar Edições";
            btn_salvar.UseVisualStyleBackColor = true;
            btn_salvar.Click += btn_salvar_Click;
            // 
            // tb_nome
            // 
            tb_nome.Location = new Point(379, 30);
            tb_nome.Name = "tb_nome";
            tb_nome.Size = new Size(250, 23);
            tb_nome.TabIndex = 1;
            tb_nome.TextChanged += textBox1_TextChanged;
            // 
            // mtb_telefone
            // 
            mtb_telefone.Location = new Point(379, 79);
            mtb_telefone.Mask = "(00)00000-0000";
            mtb_telefone.Name = "mtb_telefone";
            mtb_telefone.Size = new Size(100, 23);
            mtb_telefone.TabIndex = 2;
            // 
            // cb_turmas
            // 
            cb_turmas.FormattingEnabled = true;
            cb_turmas.Location = new Point(379, 130);
            cb_turmas.Name = "cb_turmas";
            cb_turmas.Size = new Size(250, 23);
            cb_turmas.TabIndex = 3;
            // 
            // cb_status
            // 
            cb_status.FormattingEnabled = true;
            cb_status.Location = new Point(508, 79);
            cb_status.Name = "cb_status";
            cb_status.Size = new Size(121, 23);
            cb_status.TabIndex = 4;
            // 
            // pb_foto
            // 
            pb_foto.BorderStyle = BorderStyle.FixedSingle;
            pb_foto.Location = new Point(379, 159);
            pb_foto.Name = "pb_foto";
            pb_foto.Size = new Size(85, 113);
            pb_foto.SizeMode = PictureBoxSizeMode.StretchImage;
            pb_foto.TabIndex = 5;
            pb_foto.TabStop = false;
            pb_foto.DoubleClick += pb_foto_DoubleClick;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(361, 390);
            dataGridView1.TabIndex = 6;
            dataGridView1.RowHeaderMouseClick += dataGridView1_RowHeaderMouseClick;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(379, 12);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 7;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(508, 61);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 8;
            label2.Text = "Status";
            // 
            // Telefone
            // 
            Telefone.AutoSize = true;
            Telefone.Location = new Point(379, 61);
            Telefone.Name = "Telefone";
            Telefone.Size = new Size(51, 15);
            Telefone.TabIndex = 9;
            Telefone.Text = "Telefone";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(379, 112);
            label4.Name = "label4";
            label4.Size = new Size(46, 15);
            label4.TabIndex = 10;
            label4.Text = "Turmas";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(379, 295);
            label5.Name = "label5";
            label5.Size = new Size(188, 15);
            label5.TabIndex = 11;
            label5.Text = "Click duas vezes para alterar a foto";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.Filter = "JPG(*.jpg)|*.jpg|PNG(*.png)|*.png";
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.Filter = "PDF(*.pdf)|*.pdf";
            // 
            // F_alunos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(641, 435);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(Telefone);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(pb_foto);
            Controls.Add(cb_status);
            Controls.Add(cb_turmas);
            Controls.Add(mtb_telefone);
            Controls.Add(tb_nome);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "F_alunos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "F_alunos";
            Load += F_alunos_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pb_foto).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private TextBox tb_nome;
        private MaskedTextBox mtb_telefone;
        private ComboBox cb_turmas;
        private ComboBox cb_status;
        private PictureBox pb_foto;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Label Telefone;
        private Label label4;
        private Label label5;
        private Button btn_excluir;
        private Button btn_salvar;
        private Button btn_imprimir;
        private Button btn_fechar;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
    }
}