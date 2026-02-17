namespace ReWind
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void rtbMenu_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnPurchase_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void btnAddTicketHolder_Click(object sender, EventArgs e)
        {
            Form newForm = new Form2(); // Replace Form2 with your new form class
            this.Hide();
            newForm.Show();
            newForm.FormClosed += (s, args) => this.Close();
        }
    }
}
