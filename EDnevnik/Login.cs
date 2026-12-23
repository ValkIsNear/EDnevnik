using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EDnevnik
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            if (txt_name.Text == "" || txt_pass.Text == "")
            {
                MessageBox.Show("Unesite email i lozinku");
                return;
            }

            try
            {
                SqlConnection veza = Konekcija.Connect();
                SqlCommand komanda = new SqlCommand("SELECT * FROM osoba WHERE email=@username", veza);
                komanda.Parameters.AddWithValue("@username", txt_name.Text);
                SqlDataAdapter adapter = new SqlDataAdapter(komanda);
                DataTable tabela = new DataTable();
                adapter.Fill(tabela);

                if (tabela.Rows.Count != 1)
                {
                    MessageBox.Show("Nepostojeci e-mail!");
                    return;
                }

                if (String.Compare(tabela.Rows[0]["pass"].ToString(), txt_pass.Text) != 0)
                {
                    MessageBox.Show("Neispravna lozinka");
                    return;
                }

                MessageBox.Show("Login Successful!");
                Program.user_ime = tabela.Rows[0]["ime"].ToString();
                Program.user_prezime = tabela.Rows[0]["prezime"].ToString();
                Program.user_uloga = Convert.ToInt32(tabela.Rows[0]["uloga"]);
                this.Hide();
                Glavna frm_Glavna = new Glavna();
                frm_Glavna.Show();
            }
            catch (Exception greska)
            {
                MessageBox.Show(greska.Message);
            }
        }
    }
}
