using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Academia
{
    public partial class F_login : Form
    {
        Form1 form1;
        public F_login(Form1 f)
        {
            InitializeComponent();
            form1 = f;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (tb_senha.PasswordChar == '*')
            {
                tb_senha.PasswordChar = '\0';
            }
            else
            {
                tb_senha.PasswordChar = '*';
            }
        }

        private void tb_senha_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_logar_Click(object sender, EventArgs e)
        {
            string username = tb_usarname.Text;
            string senha = tb_senha.Text;

            if (username == "" || senha == "")
            {
                tb_usarname.Focus();
                MessageBox.Show("Digite uma senha e um e-mail!");
            }
            else
            {
                DataTable usuario;
                string sql = "SELECT * FROM tb_usuarios WHERE T_USERNAME='" + username + "'AND T_SENHAUSUARIO='" + senha + "'";
                usuario = banco.dql(sql);
                if (usuario.Rows.Count > 0)
                {
                    globais.logado = true;
                    form1.pb_led.Image = Properties.Resources.ledverde;
                    form1.lb_nome.Text = usuario.Rows[0].Field<string>("T_NOMEUSUARIO");
                    form1.lb_acessos.Text = usuario.Rows[0].ItemArray[5].ToString();
                    globais.nivel = int.Parse(usuario.Rows[0].ItemArray[5].ToString());


                    this.Close();
                }
                else
                {
                    MessageBox.Show("Username ou senha incorretos!!!");
                    tb_usarname.Focus();
                }
            }
        }

        private void btn_cancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void F_login_Load(object sender, EventArgs e)
        {

        }

        private void tb_usarname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                tb_senha.Focus();

            }
        }

        private void tb_senha_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) 
            {
                btn_logar_Click(sender, e);
            }
        }
    }
}
