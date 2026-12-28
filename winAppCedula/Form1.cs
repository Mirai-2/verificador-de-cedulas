namespace winAppCedula
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                if (txtCedula.Text != "")
                {
                    string cedula = txtCedula.Text;
                    clCedula objCedula = new clCedula(cedula);
                    if (objCedula.vefificarCedula())
                        MessageBox.Show("cédula correcta");
                    else
                        MessageBox.Show("cédula incorrecta");
                }
                else
                    MessageBox.Show("ingrese un valor");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}