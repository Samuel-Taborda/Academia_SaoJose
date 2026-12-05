namespace Academia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            F_login f_login = new F_login(this);
            f_login.ShowDialog();
        }

        private void lb_nome_Click(object sender, EventArgs e)
        {

        }

        private static void abrirForm(int nivel, Form f)
        {
            if (globais.logado)
            {
                if (globais.nivel >= nivel)
                {
                    f.ShowDialog();
                }
                else
                {
                    MessageBox.Show("É preciso ter um nivel de acesso maios!!");
                }
            }
            else
            {
                MessageBox.Show("É preciso estar logado!");
            }
        }

        private void logoffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            globais.logado = false;
            pb_led.Image = Properties.Resources.ledvermelho;
            lb_usuario.Text = "-";
            lb_acessos.Text = "0";
            globais.nivel = 0;
        }

        private void logonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_login f_login = new F_login(this);
            f_login.ShowDialog();
        }

        private void manutençãoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void bancoDeDadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void novoUsuárioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_novoUsuario f_novoUsuario = new F_novoUsuario();
            abrirForm(1, f_novoUsuario);
        }

        private void gestãoDeUsuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_bancoDeDados f_bancoDeDados = new F_bancoDeDados();
            abrirForm(2, f_bancoDeDados);
        }

        private void novoAlunoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_novoAluno f_novoaluno = new F_novoAluno();
            abrirForm(1, f_novoaluno);
        }

        private void horariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_horarios f_horarios = new F_horarios();
            abrirForm(1, f_horarios);
        }

        private void professoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_professores f_professores = new F_professores();
            abrirForm(2, f_professores);
        }

        private void gestaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_turmas f_turmas = new F_turmas();
            abrirForm(2, f_turmas);
        }

        private void alunosToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void gestaoDeAlunosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_alunos f_alunos = new F_alunos();
            abrirForm(1, f_alunos);
        }
    }
}

