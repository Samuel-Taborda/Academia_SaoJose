namespace Academia
{
    partial class F_login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(F_login));
            label1 = new Label();
            label2 = new Label();
            tb_usarname = new TextBox();
            tb_senha = new TextBox();
            btn_logar = new Button();
            btn_cancelar = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 0;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 53);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 1;
            label2.Text = "Senha";
            // 
            // tb_usarname
            // 
            tb_usarname.Location = new Point(12, 27);
            tb_usarname.Name = "tb_usarname";
            tb_usarname.Size = new Size(148, 23);
            tb_usarname.TabIndex = 2;
            tb_usarname.Text = "sh144";
            tb_usarname.KeyDown += tb_usarname_KeyDown;
            // 
            // tb_senha
            // 
            tb_senha.Location = new Point(12, 71);
            tb_senha.Name = "tb_senha";
            tb_senha.PasswordChar = '*';
            tb_senha.Size = new Size(148, 23);
            tb_senha.TabIndex = 3;
            tb_senha.Text = "123";
            tb_senha.TextChanged += tb_senha_TextChanged;
            tb_senha.KeyDown += tb_senha_KeyDown;
            // 
            // btn_logar
            // 
            btn_logar.Location = new Point(12, 105);
            btn_logar.Name = "btn_logar";
            btn_logar.Size = new Size(148, 23);
            btn_logar.TabIndex = 4;
            btn_logar.Text = "Logar";
            btn_logar.UseVisualStyleBackColor = true;
            btn_logar.Click += btn_logar_Click;
            // 
            // btn_cancelar
            // 
            btn_cancelar.Location = new Point(12, 134);
            btn_cancelar.Name = "btn_cancelar";
            btn_cancelar.Size = new Size(148, 23);
            btn_cancelar.TabIndex = 5;
            btn_cancelar.Text = "Cancelar";
            btn_cancelar.UseVisualStyleBackColor = true;
            btn_cancelar.Click += btn_cancelar_Click;
            // 
            // button1
            // 
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(166, 71);
            button1.Name = "button1";
            button1.Size = new Size(21, 23);
            button1.TabIndex = 6;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // F_login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(199, 173);
            Controls.Add(button1);
            Controls.Add(btn_cancelar);
            Controls.Add(btn_logar);
            Controls.Add(tb_senha);
            Controls.Add(tb_usarname);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "F_login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += F_login_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox tb_usarname;
        private TextBox tb_senha;
        private Button btn_logar;
        private Button btn_cancelar;
        private Button button1;
    }
}