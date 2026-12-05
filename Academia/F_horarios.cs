using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Academia
{
    public partial class F_horarios : Form
    {
        public DataTable dt;
        public F_horarios()
        {
            InitializeComponent();
        }

        private void F_horarios_Load(object sender, EventArgs e)
        {
            string sql = @"
                    SELECT
                        N_idHorario as ID,
                        T_dscHorario
                    FROM
                        tb_horarios";
            dt = banco.dql(sql);
            dataGridView1.DataSource = dt;
        }
        public void atualizar()
        {
            string sql = @"
                          SELECT
                              N_idHorario as ID,
                              T_dscHorario
                                    FROM
                          tb_horarios";
            dt = banco.dql(sql);
            dataGridView1.DataSource = dt;
        }

        private void btn_novo_Click(object sender, EventArgs e)
        {
            try
            {
                if (mtb_horario.MaskCompleted)
                {
                    DataTable dv = banco.dql("select * from tb_horarios\nwhere T_dscHorario = '" + mtb_horario.Text + "'");
                    if (dv.Rows.Count == 0)
                    {
                        banco.adicionarHorario(mtb_horario.Text);
                        DialogResult r = MessageBox.Show("Horario Cadastrado!!");
                        if (DialogResult.OK == r || DialogResult.Cancel == r)
                        {
                            atualizar();
                        }
                    }
                    else
                    {
                        MessageBox.Show("HORARIO já cadastrado!!");
                    }
                }
                else
                {
                    MessageBox.Show("Complete o HORARIO!!");
                }
            }
            catch
            {
                throw;
            }
        }
        public string antes;
        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            tb_id.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            mtb_horario.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            antes = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
        }

        private void btn_salvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (mtb_horario.MaskCompleted)
                {
                    if (mtb_horario.Text != antes)
                    {
                        string sql = "select * from tb_horarios where T_dscHorario = '" + mtb_horario.Text + "'";
                        DataTable dt = banco.dql(sql);
                        if (dt.Rows.Count == 0)
                        {
                            int id = int.Parse(tb_id.Text);
                            string valor = mtb_horario.Text;
                            banco.editarRegistro("tb_horarios", valor, id, "T_dscHorario", "N_idHorario");
                            DialogResult d = MessageBox.Show("Horario atualizado com SUCESSO!");
                            if (d == DialogResult.Cancel || d == DialogResult.OK)
                            {
                                atualizar();
                                antes = mtb_horario.Text;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Nao foi possivel salvar!\nHORARIO já cadastrado!!!");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Nao houve alterações no horario escrito em relaçao ao que ja estava!");
                    }
                }
                else
                {
                    MessageBox.Show("Preenche o Horario COMPLETO!");
                }
            }
            catch
            {
                throw;
            }
        }

        private void btn_excluir_Click(object sender, EventArgs e)
        {
            try
            {
                if (tb_id.Text != "")
                {
                    DialogResult d = MessageBox.Show("Voce tem certeza que deseja apagaresse registro?", "apagar", MessageBoxButtons.YesNo);
                    if (d == DialogResult.Yes)
                    {
                        banco.removerRegistro(tb_id.Text, "tb_horarios", "N_idHorario");
                        MessageBox.Show("Registro removido com SUCESSO!");
                        atualizar();
                    }
                }
                else
                {
                    MessageBox.Show("Selecione um REGISTRO!");
                }
            }
            catch
            {
                throw;
            }
        }

        private void btn_fechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

