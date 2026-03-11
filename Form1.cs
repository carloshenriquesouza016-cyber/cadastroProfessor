using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace cadastroProfessor
{

   
    public partial class frmPrincipal : Form

    {
        Conexao conexao = new Conexao();
        string sql;
        MySqlCommand comando;
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (txtNome.Text == "" || txtNascimento.Text == "" || txtTelefone.Text == "")
            {
                MessageBox.Show("Preencha todos os campos para Cadastrar o professor!");
            }
            else
            {

                try
                {
                    conexao.abrirConexao();
                    sql = "INSERT INTO professor (nome, datanascimento, telefone) VALUES (@nome, @datanascimento, @telefone)";
                    comando = new MySqlCommand(sql, conexao.conexao);
                    comando.Parameters.AddWithValue("@nome", txtNome.Text);
                    comando.Parameters.AddWithValue("@datanascimento", txtNascimento.Text);
                    comando.Parameters.AddWithValue("@telefone", txtTelefone.Text);
                    comando.ExecuteNonQuery();
                    MessageBox.Show("Professor Cadastrado com Sucesso!");
                    limparCampos();
                    txtNome.Focus();
                }

                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
                finally
                {
                    conexao.fecharConexao();
                }
            }
        }

        public void limparCampos()
        {
            txtNome.Clear();
            txtNascimento.Clear();
            txtTelefone.Clear();

        }
    }
}
