namespace Academia
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            lb_acessos = new Label();
            lb_nome = new Label();
            lb_usuario = new Label();
            lb_acesso = new Label();
            pb_led = new PictureBox();
            menuStrip1 = new MenuStrip();
            manutençãoToolStripMenuItem = new ToolStripMenuItem();
            horariosToolStripMenuItem = new ToolStripMenuItem();
            professoresToolStripMenuItem = new ToolStripMenuItem();
            gestaToolStripMenuItem = new ToolStripMenuItem();
            usuáriosToolStripMenuItem = new ToolStripMenuItem();
            gestãoDeUsuarioToolStripMenuItem = new ToolStripMenuItem();
            novoUsuárioToolStripMenuItem = new ToolStripMenuItem();
            alunosToolStripMenuItem = new ToolStripMenuItem();
            novoAlunoToolStripMenuItem = new ToolStripMenuItem();
            gestaoDeAlunosToolStripMenuItem = new ToolStripMenuItem();
            loginToolStripMenuItem = new ToolStripMenuItem();
            logonToolStripMenuItem = new ToolStripMenuItem();
            logoffToolStripMenuItem = new ToolStripMenuItem();
            notifyIcon1 = new NotifyIcon(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pb_led).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDark;
            panel1.Controls.Add(lb_acessos);
            panel1.Controls.Add(lb_nome);
            panel1.Controls.Add(lb_usuario);
            panel1.Controls.Add(lb_acesso);
            panel1.Controls.Add(pb_led);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 408);
            panel1.Name = "panel1";
            panel1.Size = new Size(618, 42);
            panel1.TabIndex = 0;
            // 
            // lb_acessos
            // 
            lb_acessos.AutoSize = true;
            lb_acessos.Location = new Point(90, 16);
            lb_acessos.Name = "lb_acessos";
            lb_acessos.Size = new Size(12, 15);
            lb_acessos.TabIndex = 4;
            lb_acessos.Text = "-";
            // 
            // lb_nome
            // 
            lb_nome.AutoSize = true;
            lb_nome.Location = new Point(566, 16);
            lb_nome.Name = "lb_nome";
            lb_nome.Size = new Size(12, 15);
            lb_nome.TabIndex = 3;
            lb_nome.Text = "-";
            lb_nome.Click += lb_nome_Click;
            // 
            // lb_usuario
            // 
            lb_usuario.AutoSize = true;
            lb_usuario.Location = new Point(519, 16);
            lb_usuario.Name = "lb_usuario";
            lb_usuario.Size = new Size(50, 15);
            lb_usuario.TabIndex = 2;
            lb_usuario.Text = "Usuário:";
            // 
            // lb_acesso
            // 
            lb_acesso.AutoSize = true;
            lb_acesso.Location = new Point(46, 16);
            lb_acesso.Name = "lb_acesso";
            lb_acesso.Size = new Size(47, 15);
            lb_acesso.TabIndex = 1;
            lb_acesso.Text = "Acesso:";
            // 
            // pb_led
            // 
            pb_led.Image = Properties.Resources.ledvermelho;
            pb_led.Location = new Point(3, 7);
            pb_led.Name = "pb_led";
            pb_led.Size = new Size(37, 30);
            pb_led.SizeMode = PictureBoxSizeMode.StretchImage;
            pb_led.TabIndex = 0;
            pb_led.TabStop = false;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { manutençãoToolStripMenuItem, usuáriosToolStripMenuItem, alunosToolStripMenuItem, loginToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(618, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // manutençãoToolStripMenuItem
            // 
            manutençãoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { horariosToolStripMenuItem, professoresToolStripMenuItem, gestaToolStripMenuItem });
            manutençãoToolStripMenuItem.Name = "manutençãoToolStripMenuItem";
            manutençãoToolStripMenuItem.Size = new Size(86, 20);
            manutençãoToolStripMenuItem.Text = "Manutenção";
            manutençãoToolStripMenuItem.Click += manutençãoToolStripMenuItem_Click;
            // 
            // horariosToolStripMenuItem
            // 
            horariosToolStripMenuItem.Name = "horariosToolStripMenuItem";
            horariosToolStripMenuItem.Size = new Size(180, 22);
            horariosToolStripMenuItem.Text = "Horarios";
            horariosToolStripMenuItem.Click += horariosToolStripMenuItem_Click;
            // 
            // professoresToolStripMenuItem
            // 
            professoresToolStripMenuItem.Name = "professoresToolStripMenuItem";
            professoresToolStripMenuItem.Size = new Size(180, 22);
            professoresToolStripMenuItem.Text = "Professores";
            professoresToolStripMenuItem.Click += professoresToolStripMenuItem_Click;
            // 
            // gestaToolStripMenuItem
            // 
            gestaToolStripMenuItem.Name = "gestaToolStripMenuItem";
            gestaToolStripMenuItem.Size = new Size(180, 22);
            gestaToolStripMenuItem.Text = "Turmas";
            gestaToolStripMenuItem.Click += gestaToolStripMenuItem_Click;
            // 
            // usuáriosToolStripMenuItem
            // 
            usuáriosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { gestãoDeUsuarioToolStripMenuItem, novoUsuárioToolStripMenuItem });
            usuáriosToolStripMenuItem.Name = "usuáriosToolStripMenuItem";
            usuáriosToolStripMenuItem.Size = new Size(64, 20);
            usuáriosToolStripMenuItem.Text = "Usuários";
            // 
            // gestãoDeUsuarioToolStripMenuItem
            // 
            gestãoDeUsuarioToolStripMenuItem.Name = "gestãoDeUsuarioToolStripMenuItem";
            gestãoDeUsuarioToolStripMenuItem.Size = new Size(168, 22);
            gestãoDeUsuarioToolStripMenuItem.Text = "Gestão de usuario";
            gestãoDeUsuarioToolStripMenuItem.Click += gestãoDeUsuarioToolStripMenuItem_Click;
            // 
            // novoUsuárioToolStripMenuItem
            // 
            novoUsuárioToolStripMenuItem.Name = "novoUsuárioToolStripMenuItem";
            novoUsuárioToolStripMenuItem.Size = new Size(168, 22);
            novoUsuárioToolStripMenuItem.Text = "Novo usuário";
            novoUsuárioToolStripMenuItem.Click += novoUsuárioToolStripMenuItem_Click;
            // 
            // alunosToolStripMenuItem
            // 
            alunosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { novoAlunoToolStripMenuItem, gestaoDeAlunosToolStripMenuItem });
            alunosToolStripMenuItem.Name = "alunosToolStripMenuItem";
            alunosToolStripMenuItem.Size = new Size(56, 20);
            alunosToolStripMenuItem.Text = "Alunos";
            // 
            // novoAlunoToolStripMenuItem
            // 
            novoAlunoToolStripMenuItem.Name = "novoAlunoToolStripMenuItem";
            novoAlunoToolStripMenuItem.Size = new Size(164, 22);
            novoAlunoToolStripMenuItem.Text = "Novo aluno";
            novoAlunoToolStripMenuItem.Click += novoAlunoToolStripMenuItem_Click;
            // 
            // gestaoDeAlunosToolStripMenuItem
            // 
            gestaoDeAlunosToolStripMenuItem.Name = "gestaoDeAlunosToolStripMenuItem";
            gestaoDeAlunosToolStripMenuItem.Size = new Size(164, 22);
            gestaoDeAlunosToolStripMenuItem.Text = "Gestao de alunos";
            gestaoDeAlunosToolStripMenuItem.Click += gestaoDeAlunosToolStripMenuItem_Click;
            // 
            // loginToolStripMenuItem
            // 
            loginToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { logonToolStripMenuItem, logoffToolStripMenuItem });
            loginToolStripMenuItem.Name = "loginToolStripMenuItem";
            loginToolStripMenuItem.Size = new Size(49, 20);
            loginToolStripMenuItem.Text = "Login";
            // 
            // logonToolStripMenuItem
            // 
            logonToolStripMenuItem.Name = "logonToolStripMenuItem";
            logonToolStripMenuItem.Size = new Size(109, 22);
            logonToolStripMenuItem.Text = "Logon";
            logonToolStripMenuItem.Click += logonToolStripMenuItem_Click;
            // 
            // logoffToolStripMenuItem
            // 
            logoffToolStripMenuItem.Name = "logoffToolStripMenuItem";
            logoffToolStripMenuItem.Size = new Size(109, 22);
            logoffToolStripMenuItem.Text = "Logoff";
            logoffToolStripMenuItem.Click += logoffToolStripMenuItem_Click;
            // 
            // notifyIcon1
            // 
            notifyIcon1.Icon = (Icon)resources.GetObject("notifyIcon1.Icon");
            notifyIcon1.Text = "Academia São José";
            notifyIcon1.Visible = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(618, 450);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Academia - v1.0";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pb_led).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        public PictureBox pb_led;
        private Label lb_acesso;
        private PictureBox pictureBox1;
        public Label lb_usuario;
        public Label lb_acessos;
        public Label lb_nome;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem loginToolStripMenuItem;
        private ToolStripMenuItem logonToolStripMenuItem;
        private ToolStripMenuItem logoffToolStripMenuItem;
        private ToolStripMenuItem manutençãoToolStripMenuItem;
        private ToolStripMenuItem usuáriosToolStripMenuItem;
        private ToolStripMenuItem gestãoDeUsuarioToolStripMenuItem;
        private ToolStripMenuItem novoUsuárioToolStripMenuItem;
        private ToolStripMenuItem alunosToolStripMenuItem;
        private ToolStripMenuItem novoAlunoToolStripMenuItem;
        private ToolStripMenuItem horariosToolStripMenuItem;
        private ToolStripMenuItem professoresToolStripMenuItem;
        private ToolStripMenuItem gestaToolStripMenuItem;
        private ToolStripMenuItem gestaoDeAlunosToolStripMenuItem;
        private NotifyIcon notifyIcon1;
    }
}
