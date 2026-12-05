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
    public partial class F_novoUsuario : Form
    {
        public F_novoUsuario()
        {
            InitializeComponent();
        }

        private void F_novoUsuario_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (tb_username.Text == "" || tb_nome.Text == "" || tb_senha.Text == "" || cb_status.Text == "")
            {
                MessageBox.Show("Preencha todos os campos!!!");

            }
            else
            {
                string sql = "SELECT * FROM tb_usuarios WHERE T_USERNAME='" + tb_username.Text + "' ";
                DataTable verificar = new DataTable();
                verificar = banco.dql(sql);
                if (verificar.Rows.Count > 0)
                {
                    MessageBox.Show("Username já cadastrado!!");
                    tb_username.Focus();

                }
                else
                {
                    banco.CadastroUsuario(tb_nome.Text, tb_username.Text, tb_senha.Text, cb_status.Text, int.Parse(nup_nível.Text));
                    MessageBox.Show("Usuario Cadastrado!!");

                }
            }
        }

        private void btn_fechar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void F_novoUsuario_FormClosed(object sender, FormClosedEventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btn_salvar_Click(object sender, EventArgs e)
        {

        }

        private void btn_limpar_Click(object sender, EventArgs e)
        {
            tb_nome.Clear();
            tb_senha.Clear();
            tb_username.Clear();
            nup_nível.Value = 0;
            cb_status.Text = "";
            tb_nome.Focus();
        }
    }
}
