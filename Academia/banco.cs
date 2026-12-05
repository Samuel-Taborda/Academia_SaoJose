using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SQLite;
using System.Data;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Data.Common;

namespace Academia
{
    internal class banco
    {
        private static SQLiteConnection conexao;

        private static SQLiteConnection conexaoBanco() 
        {
            conexao = new SQLiteConnection("Data Source=" + globais.caminhoBanco + globais.nomeBanco);
            conexao.Open();
            return conexao;
        }

        public static DataTable obterTodosUsuarios() 
        {
            SQLiteDataAdapter da = new SQLiteDataAdapter();
            DataTable dt = new DataTable();
            try
            {
                using (var cmd = conexaoBanco().CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM tb_usuarios";
                    da = new SQLiteDataAdapter(cmd.CommandText, conexaoBanco());
                    da.Fill(dt);
                    cmd.Connection.Close();
                    return dt;
                }
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        public static DataTable dql(string sql)
        {
            SQLiteDataAdapter da = new SQLiteDataAdapter();
            DataTable dt = new DataTable();
            try
            {
                using (var cmd = conexaoBanco().CreateCommand())
                {
                    cmd.CommandText = sql;
                    da = new SQLiteDataAdapter(cmd.CommandText, conexaoBanco());
                    da.Fill(dt);
                    cmd.Connection.Close();
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static void dml(string sql)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conexaoBanco()))
            {
                cmd.ExecuteNonQuery();
                cmd.Connection.Close();
            }
        }

        public static void CadastroUsuario(string nome, string username, string senha, string status, int nivel) 
        {
            string sql = "INSERT INTO tb_usuarios (T_nomeUsuario, T_username, T_senhaUsuario, T_statusUsuario, N_nivelUsuario)\n" +
                          "VALUES (@nomeUsuario, @username, @senha, @status, @nivel)";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, banco.conexaoBanco()))
            {
                cmd.Parameters.AddWithValue("@nomeUsuario", nome);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@senha", senha);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@nivel", nivel);

                cmd.ExecuteNonQuery();
                cmd.Connection.Close();
            }
        }
        public static void removerRegistro(string username, string tabela, string coluna) 
        {
            string sql = "DELETE FROM " + tabela + "\nWHERE "+ coluna +" = '" + username + "'";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conexaoBanco())) 
            {
                cmd.ExecuteNonQuery();
                cmd.Connection.Close();
            }
        }
        public static void editarRegistro(string tabela, string valor, int id, string c, string cid)
        {
            string sql = "UPDATE " + tabela + "\nSET " + c + " = @valor\nWHERE " + cid + " = " + id;

            using (SQLiteCommand cmd = new SQLiteCommand(sql, banco.conexaoBanco()))
            {
                cmd.Parameters.AddWithValue("@valor", valor);
                cmd.ExecuteNonQuery();
                cmd.Connection.Close();
            }
        }

        /////////////////////////////////// TABELA HORARIO ////////////////////////////////////////////////////////
        public static void adicionarHorario(string v) 
        {
            string sql = $"insert into tb_horarios (T_dscHorario)\nvalues ('{v}')";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conexaoBanco())) 
            {
                cmd.ExecuteNonQuery();
                cmd.Connection.Close();
            }
        }
        ////////////////////////////////////// TABELA PROFESSOR ////////////////////////////////////////////////////////
        public static void adicionarProfessor(string nome, string telefone) 
        {
            string sql = "INSERT INTO tb_professores (T_nomeProfessor, T_telefone)\nVALUES (@nome, @telefone)";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conexaoBanco())) 
            {
                cmd.Parameters.AddWithValue("@nome", nome);
                cmd.Parameters.AddWithValue("@telefone", telefone);
                cmd.ExecuteNonQuery();
                cmd.Connection.Close();
            }
        }
   
    }
        
}
