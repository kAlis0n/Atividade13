namespace ConversorDinheiro
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            double r, d, c;

            if (string.IsNullOrWhiteSpace(txtCotacao.Text) && string.IsNullOrWhiteSpace(txtDolares.Text))
            {
                lblResultado.Text = "";
                return;
            }

            c = Convert.ToDouble(txtCotacao.Text);
            d = Convert.ToDouble(txtDolares.Text);
            r = d * c;
            lblResultado.Text = r.ToString();
        }
    }
}
