namespace Cadastro
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtNome.Text) || 
               string.IsNullOrWhiteSpace(txtIdade.Text))
            {
                lstPessoas.Items.Add("");
                return;
            }
            Pessoa novaPessoa = new Pessoa();
            novaPessoa.nome = txtNome.Text;
            novaPessoa.idade = txtIdade.Text;

            Repositorio.pessoas.Add(novaPessoa);
            lstPessoas.Items.Add($"Nome: {novaPessoa.nome}  Idade: {novaPessoa.idade}");
        }
    }
}
