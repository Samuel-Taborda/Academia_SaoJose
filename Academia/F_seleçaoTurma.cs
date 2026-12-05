using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Academia
{
    public partial class F_seleçaoTurma : Form
    {
        public F_seleçaoTurma()
        {
            InitializeComponent();
        }

        private void F_seleçaoTurma_Load(object sender, EventArgs e)
        {
            string sql = @"
                    SELECT 
                        tbt.N_idTurma as 'ID',
                        tbt.T_dscTurma as 'Descrição',
                        tbp.T_nomeProfessor as 'Professor',
                        tbt.N_maxAluno as 'Máx.Alunos',
                        tbh.T_dscHorario as 'Horário',
                    CASE
                        WHEN tbt.T_status = 'A' THEN 'Ativa'
                        WHEN tbt.T_status = 'B' THEN 'Bloqueada'
                        WHEN tbt.T_status = 'C' THEN 'Cancelada'
                    END as 'Status',
                    (    SELECT
                            COUNT(tba.N_idAluno)
                         FROM tb_alunos as tba
                         WHERE tba.N_idTurma = tbt.N_idTurma AND tba.T_status = 'A'
                    ) as 'Qtde. Alunos'
                    FROM tb_turmas as tbt
                    INNER JOIN tb_professores as tbp on tbp.N_idProfessor = tbt.N_idProfessor
                    INNER JOIN tb_horarios as tbh on tbh.N_idHorario = tbt.N_idHorario";

            DataTable dt = banco.dql(sql);
            dataGridView1.DataSource = dt;

        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows[0].Cells[3].Value == dataGridView1.SelectedRows[0].Cells[6].Value)
            {
                MessageBox.Show("Nao é possivel cadastra novo aluno pois a turma ja está LOTADA!");
            }
            else 
            {
                F_novoAluno aluno = (F_novoAluno)Application.OpenForms["F_novoAluno"];
                aluno.tb_turma.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                aluno.tb_turma.Tag = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                Close();
            }
        }
    }
}
