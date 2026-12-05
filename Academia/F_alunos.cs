using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text;

namespace Academia
{
    public partial class F_alunos : Form
    {
        string turmaAtual = "";
        string idSelecionado = "";
        string turma = "";
        public F_alunos()
        {
            InitializeComponent();
        }

        private void carteirinha(string caminho) 
        {
            FileStream pdf = new FileStream(caminho, FileMode.Create);
            Document doc = new Document(PageSize.ID_3);
            PdfWriter escrever = PdfWriter.GetInstance(doc, pdf);

            Paragraph titulo = new Paragraph("Academia São José ", new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, (int)iTextSharp.text.Font.BOLDITALIC));
            titulo.Alignment = Element.ALIGN_CENTER;

            Paragraph paragrafo1 = new Paragraph();
            paragrafo1.Add(new Chunk("Nome: ", new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, (int)iTextSharp.text.Font.BOLD)));
            Chunk nome = new Chunk(" " + dataGridView1.SelectedRows[0].Cells[1].Value.ToString(), new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, (int)iTextSharp.text.Font.NORMAL));
            paragrafo1.Add(nome);

            Paragraph paragrafo2 = new Paragraph();
            paragrafo2.Add(new Chunk("Turma: ", new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, (int)iTextSharp.text.Font.BOLD)));
            Chunk turma = new Chunk(" " + dataGridView1.SelectedRows[0].Cells[3].Value.ToString(), new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, (int)iTextSharp.text.Font.NORMAL));
            paragrafo2.Add(turma);

            Paragraph paragrafo3 = new Paragraph();
            paragrafo3.Add(new Chunk("Telefone: ", new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, (int)iTextSharp.text.Font.BOLD)));
            Chunk telefone = new Chunk(" " + dataGridView1.SelectedRows[0].Cells[2].Value.ToString(), new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, (int)iTextSharp.text.Font.NORMAL));
            paragrafo3.Add(telefone);

            Paragraph paragrafo4 = new Paragraph();
            paragrafo4.Add(new Chunk("Status: ", new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, (int)iTextSharp.text.Font.BOLD)));
            Chunk status;

            if (dataGridView1.SelectedRows[0].Cells[4].ToString() == "A")
            {
                status = new Chunk(" Ativo", new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, (int)iTextSharp.text.Font.NORMAL));
            }
            else if (dataGridView1.SelectedRows[0].Cells[4].ToString() == "B")
            {
                status = new Chunk(" Bloqueado", new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, (int)iTextSharp.text.Font.NORMAL));
            }
            else
            {
                status = new Chunk(" Cancelado", new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, (int)iTextSharp.text.Font.NORMAL));
            }
            paragrafo4.Add(status);

            string sql = @"SELECT T_foto FROM tb_alunos WHERE N_idAluno = " + idSelecionado;
            DataTable dt = banco.dql(sql);

            iTextSharp.text.Image foto = iTextSharp.text.Image.GetInstance(dt.Rows[0].Field<string>("T_foto"));
            foto.Alignment = Element.ALIGN_RIGHT;
            foto.ScaleAbsolute(85, 113);
            float posx = doc.PageSize.Width - doc.RightMargin - 20f;
            float posy = doc.PageSize.Height - doc.TopMargin - 30;
            foto.SetAbsolutePosition(230f, 60f);

            doc.Open();
            doc.Add(titulo);
            doc.Add(new Phrase("\n\n"));
            doc.Add(paragrafo1);
            doc.Add(paragrafo2);
            doc.Add(paragrafo3);
            doc.Add(paragrafo4);
            doc.Add(foto);
            doc.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void Atualizadata()
        {
            // Populando DatagrifView
            string sql = @"
                    SELECT
                        tba.N_idAluno as 'ID',
                        tba.T_nomeAluno as 'Nome',
                        tba.T_telefone as 'Telefone',
                        tbt.T_dscTurma as 'Turma',
                        CASE
                            WHEN tba.T_status = 'A' THEN 'Ativo'
                            WHEN tba.T_status = 'B' THEN 'Bloqueado'
                            WHEN tba.T_status = 'C' THEN 'Cancelado'
                        END as 'Status'
                    FROM tb_alunos as tba
                    INNER JOIN tb_turmas as tbt on tba.N_idTurma = tbt.N_idTurma";
            DataTable dt = banco.dql(sql);
            dataGridView1.DataSource = dt;

            //Populando combobox Turmas
            string sql2 = @"
                    SELECT
                        tbt.N_idTurma,
                        ('Vagas: ' || (
                                        tbt.N_maxAluno - (
                                                        SELECT
                                                            COUNT(tba.N_idAluno)
                                                        FROM tb_alunos as tba
                                                        WHERE tba.T_status = 'A' and tba.N_idTurma = tbt.N_idTurma
                                                      )
                                       ) || ' \\ Turma: ' || tbt.T_dscTurma
                        ) as 'Turmas'
                    FROM tb_turmas as tbt";
            DataTable dt2 = banco.dql(sql2);
            cb_turmas.DataSource = dt2;
            cb_turmas.ValueMember = "N_idTurma";
            cb_turmas.DisplayMember = "Turmas";

            //Populando variaveis Globais
            turma = cb_turmas.Text;
            turmaAtual = cb_turmas.Text;
            idSelecionado = dataGridView1.Rows[0].Cells[0].Value.ToString();

            //Populando os componentes
            tb_nome.Text = dataGridView1.Rows[0].Cells[1].Value.ToString();
            mtb_telefone.Text = dataGridView1.Rows[0].Cells[2].Value.ToString();
            string sql4 = @"
                        SELECT
                            T_status as 'Status',
                            N_idTurma,
                            T_foto as 'Foto'
                        FROM tb_alunos
                        WHERE N_idAluno = " + idSelecionado;
            DataTable dt3 = banco.dql(sql4);
            cb_status.SelectedValue = dt3.Rows[0].Field<string>("Status");
            cb_turmas.SelectedValue = dt3.Rows[0].Field<Decimal>("N_idTurma").ToString();

            //Populando PixeBox
            pb_foto.ImageLocation = dt3.Rows[0].Field<string>("Foto");
        }

        private void F_alunos_Load(object sender, EventArgs e)
        {
            // Configurando ComboBox Status
            Dictionary<string, string> status = new Dictionary<string, string>();
            status.Add("A", "Ativo");
            status.Add("B", "Bloqueado");
            status.Add("C", "Cancelado");
            cb_status.DataSource = status.ToList();
            cb_status.ValueMember = "Key";
            cb_status.DisplayMember = "Value";

            // Configuradno o data grid view e etc
            Atualizadata();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {

        }

        private void btn_salvar_Click(object sender, EventArgs e)
        {
            if (tb_nome.Text != "")
            {
                if (mtb_telefone.MaskCompleted)
                {
                    turma = cb_turmas.Text;
                    if (turmaAtual != turma)
                    {
                        int vagas = (int)char.GetNumericValue(turma[7]);
                        if (vagas < 1)
                        {
                            MessageBox.Show("A turma selecionada nao tem vagas!");
                        }
                        else
                        {
                            string update = String.Format(@"
                                            UPDATE tb_alunos
                                            SET N_idTurma = {0}
                                            WHERE N_idAluno = {1}", cb_turmas.SelectedValue.ToString(), idSelecionado);
                            banco.dml(update);
                        }
                    }
                    string sql = String.Format(@"
                                        UPDATE tb_alunos
                                        SET T_nomeAluno = '{0}',
                                            T_telefone = '{1}',
                                            T_status = '{2}',
                                            T_foto = '{4}'
                                        WHERE N_idAluno = {3}", tb_nome.Text, mtb_telefone.Text, cb_status.SelectedValue, idSelecionado, pb_foto.ImageLocation.ToString());
                    banco.dml(sql);
                    Atualizadata();
                    turmaAtual = cb_turmas.Text;
                    MessageBox.Show("Dados salvos com SUCESSO!");
                }
                else
                {
                    MessageBox.Show("Digite o telefone completo para SALVAR!");
                }
            }
            else
            {
                MessageBox.Show("Digite algum nome para salvar alteraçoes!");
            }

        }

        private void btn_excluir_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Confirmar exclusão?", "", MessageBoxButtons.YesNo))
            {
                string sql = String.Format(@"
                                    DELETE FROM tb_alunos
                                    WHERE N_idAluno = {0}", idSelecionado);
                banco.dml(sql);
                Atualizadata();
            }
        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            idSelecionado = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            string sql = @"
                        SELECT
                            T_status as 'Status',
                            N_idTurma,
                            T_foto
                        FROM tb_alunos
                        WHERE N_idAluno = " + idSelecionado;
            DataTable dt = banco.dql(sql);
            tb_nome.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            mtb_telefone.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
            cb_status.SelectedValue = dt.Rows[0].Field<string>("Status");
            cb_turmas.SelectedValue = dt.Rows[0].Field<Decimal>("N_idTurma").ToString();
            turmaAtual = cb_turmas.Text;
            pb_foto.ImageLocation = dt.Rows[0].Field<string>("T_foto").ToString();
        }

        private void btn_fechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void pb_foto_DoubleClick(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string origem = openFileDialog1.FileName;
                string foto = openFileDialog1.SafeFileName;
                string destino = globais.caminhoFotos;
                string completo = destino + foto;
                bool sub = false;
                if (File.Exists(completo))
                {
                    if (MessageBox.Show("Arquivo ja existente, deseja substitui-lo?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        sub = true;
                    }
                    else
                    {
                        sub = false;
                    }
                }
                System.IO.File.Copy(origem, completo, sub);
                if (File.Exists(completo))
                {
                    pb_foto.ImageLocation = completo;
                }
                else
                {
                    MessageBox.Show("Imagem nao copiada!");
                }
            }
        }

        private void btn_imprimir_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string caminho = saveFileDialog1.FileName;
                if (File.Exists(caminho))
                {
                    if (MessageBox.Show("o Arquivo ja existe!Voce deseja substitui-lo?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        carteirinha(caminho);
                    }
                }
                else 
                {
                    carteirinha(caminho);
                }
               
            }
        }
    }
}
