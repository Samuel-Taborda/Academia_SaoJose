namespace Academia
{
    partial class F_novoAluno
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(F_novoAluno));
            tb_nome = new TextBox();
            tb_turma = new TextBox();
            mtb_telefone = new MaskedTextBox();
            cb_status = new ComboBox();
            panel1 = new Panel();
            btn_fechar = new Button();
            btn_cancelar = new Button();
            btn_gravar = new Button();
            btn_novo = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btn_turma = new Button();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            openFileDialog1 = new OpenFileDialog();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // tb_nome
            // 
            tb_nome.Enabled = false;
            tb_nome.Location = new Point(12, 30);
            tb_nome.Name = "tb_nome";
            tb_nome.Size = new Size(271, 23);
            tb_nome.TabIndex = 0;
            // 
            // tb_turma
            // 
            tb_turma.Location = new Point(139, 112);
            tb_turma.Name = "tb_turma";
            tb_turma.ReadOnly = true;
            tb_turma.Size = new Size(231, 23);
            tb_turma.TabIndex = 1;
            // 
            // mtb_telefone
            // 
            mtb_telefone.Enabled = false;
            mtb_telefone.Location = new Point(303, 30);
            mtb_telefone.Mask = "(00)00000-0000";
            mtb_telefone.Name = "mtb_telefone";
            mtb_telefone.Size = new Size(103, 23);
            mtb_telefone.TabIndex = 3;
            // 
            // cb_status
            // 
            cb_status.Enabled = false;
            cb_status.FormattingEnabled = true;
            cb_status.Location = new Point(12, 112);
            cb_status.Name = "cb_status";
            cb_status.Size = new Size(121, 23);
            cb_status.TabIndex = 4;
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_fechar);
            panel1.Controls.Add(btn_cancelar);
            panel1.Controls.Add(btn_gravar);
            panel1.Controls.Add(btn_novo);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 166);
            panel1.Name = "panel1";
            panel1.Size = new Size(553, 37);
            panel1.TabIndex = 5;
            // 
            // btn_fechar
            // 
            btn_fechar.Location = new Point(454, 11);
            btn_fechar.Name = "btn_fechar";
            btn_fechar.Size = new Size(75, 23);
            btn_fechar.TabIndex = 16;
            btn_fechar.Text = "Fechar";
            btn_fechar.UseVisualStyleBackColor = true;
            btn_fechar.Click += button4_Click;
            // 
            // btn_cancelar
            // 
            btn_cancelar.Enabled = false;
            btn_cancelar.Location = new Point(218, 11);
            btn_cancelar.Name = "btn_cancelar";
            btn_cancelar.Size = new Size(90, 23);
            btn_cancelar.TabIndex = 15;
            btn_cancelar.Text = "Cancelar";
            btn_cancelar.UseVisualStyleBackColor = true;
            btn_cancelar.Click += btn_cancelar_Click;
            // 
            // btn_gravar
            // 
            btn_gravar.Enabled = false;
            btn_gravar.Location = new Point(114, 11);
            btn_gravar.Name = "btn_gravar";
            btn_gravar.Size = new Size(86, 23);
            btn_gravar.TabIndex = 14;
            btn_gravar.Text = " Gravar";
            btn_gravar.UseVisualStyleBackColor = true;
            btn_gravar.Click += btn_gravar_Click;
            // 
            // btn_novo
            // 
            btn_novo.Location = new Point(12, 11);
            btn_novo.Name = "btn_novo";
            btn_novo.Size = new Size(87, 23);
            btn_novo.TabIndex = 13;
            btn_novo.Text = "Novo";
            btn_novo.UseVisualStyleBackColor = true;
            btn_novo.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 6;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 94);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 7;
            label2.Text = "Status";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(303, 9);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 8;
            label3.Text = "Telefone";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(139, 94);
            label4.Name = "label4";
            label4.Size = new Size(41, 15);
            label4.TabIndex = 9;
            label4.Text = "Turma";
            // 
            // btn_turma
            // 
            btn_turma.Location = new Point(366, 112);
            btn_turma.Name = "btn_turma";
            btn_turma.Size = new Size(28, 23);
            btn_turma.TabIndex = 11;
            btn_turma.Text = "...";
            btn_turma.UseVisualStyleBackColor = true;
            btn_turma.Click += btn_turma_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(444, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(85, 113);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.Enabled = false;
            button1.Location = new Point(432, 137);
            button1.Name = "button1";
            button1.Size = new Size(109, 23);
            button1.TabIndex = 13;
            button1.Text = "Adicionar Foto";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.Filter = "JPG(*.jpg)|\".jpg|PNG(*.png)|*.png";
            // 
            // F_novoAluno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(553, 203);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Controls.Add(btn_turma);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(cb_status);
            Controls.Add(mtb_telefone);
            Controls.Add(tb_turma);
            Controls.Add(tb_nome);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "F_novoAluno";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Novo Aluno";
            Load += F_novoAluno_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tb_nome;
        private MaskedTextBox mtb_telefone;
        private ComboBox cb_status;
        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btn_turma;
        private Button btn_fechar;
        private Button btn_cancelar;
        private Button btn_gravar;
        private Button btn_novo;
        public TextBox tb_turma;
        private PictureBox pictureBox1;
        private Button button1;
        private OpenFileDialog openFileDialog1;
    }
}