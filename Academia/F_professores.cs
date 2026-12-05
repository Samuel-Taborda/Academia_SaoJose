using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Academia
{
    public partial class F_professores : Form
    {
        string antesp, antest;

        public F_professores()
        {
            InitializeComponent();
            resetar();
        }
        public void resetar()
        {
            string sql = "SELECT N_idProfessor as ID, T_nomeProfessor as Professor, T_telefone as Telefone FROM tb_professores;";
            dgv_banco.DataSource = banco.dql(sql);
            tb_id.Clear();
            tb_professor.Clear();
            mtb_telefone.Clear();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn_novo_Click(object sender, EventArgs e)
        {
            if (tb_professor.Text != "")
            {
                if (mtb_telefone.MaskCompleted)
                {
                    string nome = tb_professor.Text;
                    string telefone = mtb_telefone.Text;
                    string sql = "SELECT * FROM tb_professores WHERE T_telefone = '" + telefone + "';";
                    DataTable dt = banco.dql(sql);
                    if (dt.Rows.Count == 0)
                    {
                        banco.adicionarProfessor(nome, telefone);
                        MessageBox.Show("Professor CADASTRADO com sucesso!!");
                        resetar();
                    }
                    else
                    {
                        MessageBox.Show("Telefone já cadastrado!");
                    }
                }
                else
                {
                    MessageBox.Show("Digite o número de TELEFONE!!");
                }
            }
            else
            {
                MessageBox.Show("Digite o nome do PROFESSOR!!");
            }
        }

        private void dgv_banco_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            tb_id.Text = dgv_banco.SelectedRows[0].Cells[0].Value.ToString();
            tb_professor.Text = dgv_banco.SelectedRows[0].Cells[1].Value.ToString();
            mtb_telefone.Text = dgv_banco.SelectedRows[0].Cells[2].Value.ToString();
            antesp = tb_professor.Text;
            antest = mtb_telefone.Text;
        }

        private void btn_salvar_Click(object sender, EventArgs e)
        {
            if (tb_professor.Text != "" || mtb_telefone.Text != "")
            {
                if (mtb_telefone.MaskCompleted)
                {
                    if (antesp != tb_professor.Text || antest != mtb_telefone.Text)
                    {
                        string sql = "SELECT * FROM tb_professores WHERE T_telefone = '" + mtb_telefone.Text + "';";

                        DataTable dt = banco.dql(sql);

                        if (dt.Rows.Count <= 1 && mtb_telefone.Text == antest)
                        {
                            banco.editarRegistro("tb_professores", tb_professor.Text, int.Parse(tb_id.Text), "T_nomeProfessor", "N_idProfessor");
                            MessageBox.Show("Professor ATUALIZADO com sucesso!!");
                            resetar();
                            antesp = tb_professor.Text;
                            antest = mtb_telefone.Text;
                        }
                        else if (dt.Rows.Count == 0)
                        {
                            banco.editarRegistro("tb_professores", tb_professor.Text, int.Parse(tb_id.Text), "T_nomeProfessor", "N_idProfessor");
                            banco.editarRegistro("tb_professores", mtb_telefone.Text, int.Parse(tb_id.Text), "T_telefone", "N_idProfessor");
                            MessageBox.Show("Dados Atualizados com sucesso");
                            resetar();
                            antesp = tb_professor.Text;
                            antest = mtb_telefone.Text;
                        }
                        else
                        {
                            MessageBox.Show("DADOS JA EXISTENTES");
                        }
                    }
                    else
                    {
                        MessageBox.Show("NADA foi modificado nos campos!!");
                    }
                }
                else
                {
                    MessageBox.Show("Complete o Telefone!!");

                }
            }
            else
            {
                MessageBox.Show("Preencha todos os CAMPOS!!");
            }
        }

        private void btn_excluir_Click(object sender, EventArgs e)
        {
            if (tb_id.Text != "")
            {
                DialogResult r = MessageBox.Show("Voce REALMENTE quer apagar esse registro?", "Excluir", MessageBoxButtons.YesNo);
                if (r == DialogResult.Yes)
                {
                    banco.removerRegistro(tb_id.Text, "tb_professores", "N_idProfessor");
                    resetar();
                }
            }
            else
            {
                MessageBox.Show("Selecione um REGISTRO");
            }
        }

        private void btn_fechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
