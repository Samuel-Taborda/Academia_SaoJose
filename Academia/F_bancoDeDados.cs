using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;

namespace Academia
{
    public partial class F_bancoDeDados : Form
    {
        string antes;
        public int c;
        public int r;
        public F_bancoDeDados()
        {
            InitializeComponent();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void F_bancoDeDados_Load(object sender, EventArgs e)
        {
            DataTable dt = banco.obterTodosUsuarios();
            dataGridView1.DataSource = dt;
        }

        private void btn_excluir_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Confirma exclusão de registro?", "Exclusao confirmada", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    DataTable d = new DataTable();

                    DataGridViewRow linha = new DataGridViewRow();
                    linha = dataGridView1.SelectedRows[0];
                    string username = linha.Cells[2].Value.ToString();

                    try
                    {
                        banco.removerRegistro(username, "tb_usuarios", "T_username");
                        dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
                    }
                    catch
                    {
                        MessageBox.Show("Atualize a página!");
                    }

                }
                else
                {
                    MessageBox.Show("Selecione um REGISTRO!!");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            F_novoUsuario f_novoUsuario = new F_novoUsuario();
            DataTable dt = banco.obterTodosUsuarios();
            if (f_novoUsuario.ShowDialog() == DialogResult.Cancel) ;
            {
                dataGridView1.DataSource = dt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedCells.Count > 0)
            {
                if (dataGridView1.SelectedCells[0].ColumnIndex != 0)
                {
                    r = dataGridView1.CurrentCell.RowIndex;
                    c = dataGridView1.CurrentCell.ColumnIndex;
                    antes = dataGridView1.CurrentCell.Value.ToString();
                    
                    dataGridView1.ReadOnly = false;
                    dataGridView1.CurrentCell = dataGridView1.SelectedCells[0];
                    dataGridView1.BeginEdit(true);
                    
                }
                else
                {
                    MessageBox.Show("A primeira coluna nao pode ser ALTERADA!");
                }
            }
            else
            {
                MessageBox.Show("Selecione um campo específico!");
            }
        }
        
        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.ReadOnly = true;
            if (antes != dataGridView1.Rows[r].Cells[c].Value.ToString()) 
            {
                if (dataGridView1.Rows[r].Cells[c].Value.ToString() != "")
                {
                    banco.editarRegistro("tb_usuarios", dataGridView1.Rows[r].Cells[c].Value.ToString(), int.Parse(dataGridView1.Rows[r].Cells[0].Value.ToString()), dataGridView1.Columns[c].Name.ToString(), "N_idUsuario");
                }
                else 
                {
                    MessageBox.Show("O ESPAÇO NAO PODE FICAR EM BRANCO!!");
                    dataGridView1.Rows[r].Cells[c].Value = antes;
                }

            }
        }
    }
}
