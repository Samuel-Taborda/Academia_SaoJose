using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using iTextSharp;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace Academia
{
    public partial class F_turmas : Form
    {
        string id_selecionado;
        bool verificar = false;
        public F_turmas()
        {
            InitializeComponent();
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void F_turmas_Load(object sender, EventArgs e)
        {
            resetar();
            resetarh();
            resetarp();
            resetars();
        }
        public void resetar()
        {
            string sql = @"
                SELECT
                    tbt.N_IDTURMA as 'ID',
                    tbt.T_DSCTURMA as 'Turma',
                    tbh.T_DSCHORARIO as 'Horário',
                    tbp.T_NOMEPROFESSOR as 'Professor',
                    tbt.N_MAXALUNO as 'Máx.Alunos',
                CASE
                    WHEN tbt.T_STATUS = 'A' THEN 'Ativa'
                    WHEN tbt.T_STATUS = 'B' THEN 'Bloqueada'
                    WHEN tbt.T_STATUS = 'C' THEN 'Cancelada'
                END as 'Status'
                FROM 
                    tb_turmas as tbt
                INNER JOIN
                    tb_horarios as tbh on tbh.N_IDHORARIO = tbt.N_IDHORARIO
                INNER JOIN
                    tb_professores as tbp on tbp.N_IDPROFESSOR = tbt.N_IDPROFESSOR
                ";
            dataGridView1.DataSource = banco.dql(sql);
        }
        public void resetarp()
        {
            string sql = @"
                select
                    N_IDPROFESSOR,
                    T_NOMEPROFESSOR
                from
                    tb_professores
                order by
                    N_IDPROFESSOR";
            cb_professor.Items.Clear();
            cb_professor.DataSource = banco.dql(sql);
            cb_professor.DisplayMember = "T_NOMEPROFESSOR";
            cb_professor.ValueMember = "N_IDPROFESSOR";

        }

        public void resetarh()
        {
            string sql = @"
                select
                    N_IDHORARIO,
                    T_DSCHORARIO
                from
                    tb_horarios
                order by
                    N_IDHORARIO";
            cb_horario.Items.Clear();
            cb_horario.DataSource = banco.dql(sql);
            cb_horario.DisplayMember = "T_DSCHORARIO";
            cb_horario.ValueMember = "N_IDHORARIO";
        }

        public void resetars()
        {
            cb_status.Items.Clear();
            Dictionary<string, string> st = new Dictionary<string, string>();
            st.Add("A", "Ativa");
            st.Add("B", "Bloqueada");
            st.Add("C", "Cancelada");
            cb_status.DataSource = new BindingSource(st, null);
            cb_status.DisplayMember = "Value";
            cb_status.ValueMember = "Key";
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            id_selecionado = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            string sql = @"
                            SELECT
                                N_IDPROFESSOR,
                                N_IDHORARIO,
                                T_STATUS
                            FROM    
                                tb_turmas
                            WHERE
                                N_IDTURMA = " + id_selecionado;
            DataTable dt = banco.dql(sql);
            tb_turma.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            cb_professor.SelectedValue = dt.Rows[0].Field<Int64>("N_IDPROFESSOR").ToString();
            cb_horario.SelectedValue = dt.Rows[0].Field<Int64>("N_IDHORARIO").ToString();
            cb_status.SelectedValue = dt.Rows[0].Field<string>("T_STATUS").ToString();
            nud_max.Value = int.Parse(dataGridView1.SelectedRows[0].Cells[4].Value.ToString());
            verificar = false;

            // VAGAS

            string sqll = String.Format(@"
                    SELECT
                        COUNT(N_idAluno) as 'Quantidade'
                    FROM
                        tb_alunos
                    WHERE N_idTurma = {0}
                    GROUP BY
                        N_idTurma", id_selecionado);
            DataTable dtt = banco.dql(sqll);
            if (dtt.Rows.Count > 0)
            {
                tb_vagas.Text = Convert.ToString(int.Parse(dataGridView1.SelectedRows[0].Cells[4].Value.ToString()) - int.Parse(dtt.Rows[0].Field<Int64>("Quantidade").ToString()));
            }
            else
            {
                tb_vagas.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
            }


        }

        private void btn_salvar_Click(object sender, EventArgs e)
        {
            if (id_selecionado != null)
            {
                if (verificar == false)
                {
                    string sql = String.Format(@"
                    UPDATE
                        tb_turmas
                    SET
                        T_DSCTURMA = '{0}',
                        N_IDPROFESSOR = '{1}',
                        N_IDHORARIO = '{2}',
                        N_MAXALUNO = '{3}',
                        T_STATUS = '{4}'
                    WHERE
                        N_IDTURMA = '{5}'
                    ", tb_turma.Text, cb_professor.SelectedValue.ToString(), cb_horario.SelectedValue.ToString(), nud_max.Value.ToString(), cb_status.SelectedValue.ToString(), id_selecionado);
                    banco.dml(sql);
                    MessageBox.Show("Turma ATUALIZADA com sucesso!!");
                    resetar();
                }
                else
                {
                    string sql = String.Format(@"
                        INSERT INTO tb_turmas (T_dscTurma, N_idProfessor, N_idHorario, N_maxAluno, T_status)
                        VALUES ('{0}', '{1}', '{2}', '{3}', '{4}')", tb_turma.Text, cb_professor.SelectedValue.ToString(), cb_horario.SelectedValue.ToString(), nud_max.Value.ToString(), cb_status.SelectedValue.ToString());
                    string sql1 = @"
                    select * from tb_turmas where T_dscTurma = '" + tb_turma.Text + "'";
                    DataTable dt = banco.dql(sql1);
                    if (dt.Rows.Count == 0)
                    {
                        banco.dml(sql);
                        resetar();
                        verificar = false;
                        int d = dataGridView1.Rows.Count;
                        dataGridView1.Rows[d - 1].Selected = true;

                    }
                    else
                    {
                        MessageBox.Show("Ja existe uma turma com esse nome!!");
                    }
                }
            }
            else
            {
                MessageBox.Show("Selecione um registro ou clique em nova turma!");
            }
        }

        private void btn_excluir_Click(object sender, EventArgs e)
        {
            DialogResult d = MessageBox.Show("Você realmente quer EXCLUIR essa turma?", "Resposta", MessageBoxButtons.YesNo);
            if (d == DialogResult.Yes)
            {
                string sql = String.Format(@"
                                DELETE FROM               
                                    tb_turmas
                                WHERE
                                    N_IDTURMA = '{0}'", id_selecionado);
                banco.dml(sql);
                resetar();
            }
        }

        private void btn_novo_Click(object sender, EventArgs e)
        {
            tb_turma.Clear();
            tb_turma.Focus();
            cb_horario.Text = "";
            cb_professor.Text = "";
            cb_status.Text = "";
            nud_max.Value = 1;
            verificar = true;
        }

        private void btn_fechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_imprimir_Click(object sender, EventArgs e)
        {
            string nomeArquivo = globais.caminho + @"\turmas.pdf";
            FileStream arquivoPDF = new FileStream(nomeArquivo, FileMode.Create);
            Document doc = new Document(PageSize.A4);
            PdfWriter escritorPDF = PdfWriter.GetInstance(doc, arquivoPDF);

            doc.Open();
            string dados = "";

            iTextSharp.text.Image gojo = iTextSharp.text.Image.GetInstance(globais.caminho + @"fotos\images.png");
            gojo.ScaleToFit(140f, 120f);
            gojo.Alignment = Element.ALIGN_BASELINE;


            // gojo.SetAbsolutePosition(100f, 700f); 


            Paragraph paragrafo = new Paragraph(dados, new iTextSharp.text.Font(iTextSharp.text.Font.NORMAL, 14, (int)System.Drawing.FontStyle.Bold));

            paragrafo.Alignment = Element.ALIGN_CENTER;
            paragrafo.Add("CFB Cursos\n");

            paragrafo.Font = new iTextSharp.text.Font(iTextSharp.text.Font.NORMAL, 14, (int)System.Drawing.FontStyle.Regular);
            paragrafo.Alignment = Element.ALIGN_CENTER;
            paragrafo.Add("CRIANDO UM PDF!\n");

            string text = "youtube.com/cfbcursos";
            paragrafo.Font = new iTextSharp.text.Font(iTextSharp.text.Font.NORMAL, 12, (int)System.Drawing.FontStyle.Regular);
            paragrafo.Alignment = Element.ALIGN_CENTER;
            paragrafo.Add(text + "\n\n\n");

            PdfPTable tabela = new PdfPTable(3);
            tabela.DefaultCell.FixedHeight = 20;
            tabela.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell celula = new PdfPCell(new Phrase("Tabela de Preços"));
            celula.Colspan = 3; // Linha 1 mesclada
            //celula.Rotation = 90
            celula.AddElement(gojo);
            celula.HorizontalAlignment = Element.ALIGN_MIDDLE;
            tabela.AddCell(celula);

            tabela.AddCell("Código");
            tabela.AddCell("Produto");
            tabela.AddCell("Preço");

            tabela.AddCell("01");
            tabela.AddCell("Mouse");
            tabela.AddCell("25,00");

            tabela.AddCell("02");
            tabela.AddCell("Teclado");
            tabela.AddCell("65,00");

            PdfPCell celula2 = new PdfPCell(new Phrase("Tabela de preços"));
            celula2.Colspan = 3;
            celula2.FixedHeight = 35;
            celula2.HorizontalAlignment = Element.ALIGN_CENTER;
            celula2.VerticalAlignment = Element.ALIGN_MIDDLE;
            tabela.AddCell(celula2);

            PdfPTable banco = new PdfPTable(6);
            banco.HorizontalAlignment = Element.ALIGN_CENTER;

            PdfPCell titulo = new PdfPCell(new Phrase("Banco de dados Turmas", new iTextSharp.text.Font(iTextSharp.text.Font.NORMAL, 14, (int)System.Drawing.FontStyle.Bold)));
            titulo.Colspan = 6;
            titulo.HorizontalAlignment = Element.ALIGN_CENTER;
            titulo.VerticalAlignment = Element.ALIGN_MIDDLE;
            titulo.FixedHeight = 60;
            banco.AddCell(titulo);
            banco.DefaultCell.FixedHeight = 60;
            banco.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER;
            banco.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;

            var fontec = new iTextSharp.text.Font(iTextSharp.text.Font.NORMAL, 14, (int)System.Drawing.FontStyle.Bold);
            var fonte2 = new iTextSharp.text.Font(iTextSharp.text.Font.NORMAL, 12, (int)System.Drawing.FontStyle.Regular);
         
            banco.AddCell(new Phrase("ID", fontec));
            banco.AddCell(new Phrase("Turma", fontec));
            banco.AddCell(new Phrase("Horário", fontec));
            banco.AddCell(new Phrase("Professor", fontec));
            banco.AddCell(new Phrase("Máx.Alunos", fontec));
            banco.AddCell(new Phrase("Status", fontec));
            for (int i = 0; i < dataGridView1.RowCount; i++) 
            {
                for (int c = 0; c < 6; c++)
                {
                    banco.AddCell(new Phrase(dataGridView1.Rows[i].Cells[c].Value.ToString(), fonte2));
                }
            } 


            doc.Open();
            doc.Add(gojo);
            doc.Add(paragrafo);
            doc.Add(tabela);
            doc.Add(new Paragraph("\n"));
            doc.Add(banco);
            doc.Close();

            DialogResult dr = MessageBox.Show("Deseja abrir o relatório?", "", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                ProcessStartInfo pse = new ProcessStartInfo
                {
                    FileName = globais.caminho + @"\turmas.pdf",
                    UseShellExecute = true
                };
                Process.Start(pse);
            }
        }
    }
}
