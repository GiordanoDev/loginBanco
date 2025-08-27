using MySql.Data.MySqlClient;

namespace LoginBanco
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string usuario = txtUsuario.Text;
                string senha = txtSenha.Text;

                if (usuario != "" && senha != "")
                {
                    string conexaoBanco = "Server=localhost; Database=sistemaLogin; Uid=root; Pwd='';";

                    MySqlConnection conexao = new MySqlConnection(conexaoBanco);

                    conexao.Open();

                    string consultaUsuario = "select * from usuarios where usuario = @usuario and senha = @senha ";
                    MySqlCommand comandoSQL = new MySqlCommand(consultaUsuario, conexao);
                    comandoSQL.Parameters.AddWithValue("@usuario", usuario);
                    comandoSQL.Parameters.AddWithValue("@senha", senha);

                    int registro = Convert.ToInt32(comandoSQL.ExecuteScalar());

                    if (registro > 0)
                    {
                        MessageBox.Show("Login realizado com sucesso");
                    }
                    else
                    {
                        MessageBox.Show("usuário ou senha inválidos!");
                    }

                    conexao.Close();

                }
                else
                {
                    MessageBox.Show("Preencha os campos corretamente");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao realizar login " + ex.Message);
            }
        }

        private void btnCadastro_Click(object sender, EventArgs e)
        {
            cadastro telaCadastro = new cadastro();
            telaCadastro.Show();
            this.Hide();


        }
    }
}
