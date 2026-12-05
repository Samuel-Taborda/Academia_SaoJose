using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Academia
{
    public partial class F_novoAluno : Form
    {
        public F_novoAluno()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void F_novoAluno_Load(object sender, EventArgs e)
        {
            btn_turma.Enabled = false;
            Dictionary<string, string> combo = new Dictionary<string, string>();
            combo.Add("A", "Ativa");
            combo.Add("B", "Bloqueda");
            combo.Add("C", "Cancelada");
            cb_status.DataSource = new BindingSource(combo, null);
            cb_status.ValueMember = "Key";
            cb_status.DisplayMember = "Value";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tb_nome.Enabled = true;
            mtb_telefone.Enabled = true;
            btn_gravar.Enabled = true;
            btn_cancelar.Enabled = true;
            btn_novo.Enabled = false;
            cb_status.Enabled = true;
            btn_turma.Enabled = true;
            tb_nome.Text = "";
            tb_nome.Focus();
            mtb_telefone.Text = "";
            tb_turma.Text = "";
            button1.Enabled = true;

        }

        private void btn_cancelar_Click(object sender, EventArgs e)
        {
            tb_nome.Enabled = false;
            mtb_telefone.Enabled = false;
            btn_gravar.Enabled = false;
            btn_cancelar.Enabled = false;
            btn_novo.Enabled = true;
            cb_status.Enabled = false;
            btn_turma.Enabled = false;
            tb_nome.Text = "";
            tb_nome.Focus();
            mtb_telefone.Text = "";
            tb_turma.Text = "";
            button1.Enabled = false;
            pictureBox1.Image = null;
        }

        private void btn_gravar_Click(object sender, EventArgs e)
        {
            if (tb_nome.Text != "")
            {
                if (mtb_telefone.MaskCompleted)
                {
                    if (pictureBox1.ImageLocation.ToString() != "")
                    {
                        if (tb_turma.Text != "")
                        {
                            string sql = String.Format(@"
                                    INSERT INTO tb_alunos (T_nomeAluno, T_telefone, T_status, N_idTurma, T_foto)
                                    VALUES ('{0}', '{1}', '{2}', {3}, '{4}')", tb_nome.Text, mtb_telefone.Text, cb_status.SelectedValue, tb_turma.Tag.ToString(), pictureBox1.ImageLocation.ToString());
                            banco.dml(sql);
                            MessageBox.Show("Novo aluno INSERIDO!");

                            tb_nome.Enabled = false;
                            mtb_telefone.Enabled = false;
                            btn_gravar.Enabled = false;
                            btn_cancelar.Enabled = false;
                            btn_novo.Enabled = true;
                            tb_nome.Text = "";
                            tb_nome.Focus();
                            mtb_telefone.Text = "";
                            tb_turma.Text = "";
                            button1.Enabled = false;
                            pictureBox1.Image = null;
                        }
                        else 
                        {
                            MessageBox.Show("Selecione uma TURMA!");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Nenhuma foto SELECIONADA!");
                    }
                }
                else
                {
                    MessageBox.Show("Telefone INCOMPLETO!");
                }
            }
            else
            {
                MessageBox.Show("Nome INCOMPLETO!!");
            }
        }

        private void btn_turma_Click(object sender, EventArgs e)
        {
            F_seleçaoTurma f_seleçaoturma = new F_seleçaoTurma();
            f_seleçaoturma.ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string origemCompleto = "";
            string foto = "";
            string pastaDestino = globais.caminhoFotos;
            string destinoCompleto = "";
            bool substituir = false;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                origemCompleto = openFileDialog1.FileName;
                foto = openFileDialog1.SafeFileName;
                destinoCompleto = pastaDestino + foto;

                if (File.Exists(destinoCompleto))
                {
                    if (MessageBox.Show("O arquivo ja existe!Voce deseja substituir?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        substituir = true;
                    }
                    else
                    {
                        substituir = false;
                    }
                }
                System.IO.File.Copy(origemCompleto, destinoCompleto, substituir);
                if (File.Exists(destinoCompleto))
                {
                    pictureBox1.ImageLocation = destinoCompleto;
                }
                else
                {
                    MessageBox.Show("A imagem nao foi copiada!");
                }
            }
            else 
            {
                return;
            }
        }
    }
}
