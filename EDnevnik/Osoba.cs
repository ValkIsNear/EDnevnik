using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EDnevnik
{
    public partial class Osoba : Form
    {
        int broj_sloga = 0;
        DataTable tabela;

        public Osoba()
        {
            InitializeComponent();
            txt_pass.UseSystemPasswordChar = true;
        }

        private void Load_Data()
        {
            SqlConnection veza = Konekcija.Connect();
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM osoba ORDER BY id", veza);
            tabela = new DataTable();
            adapter.Fill(tabela);
        }

        private void Txt_Load()
        {
            bool prazno = tabela.Rows.Count == 0;
            string[] kolone = { "id", "ime", "prezime", "adresa", "jmbg", "email", "pass", "uloga" };
            TextBox[] polja = { txt_id, txt_ime, txt_prezime, txt_adresa, txt_jmbg, txt_email, txt_pass, txt_uloga };
            for (int i = 0; i < kolone.Length; i++)
                polja[i].Text = prazno ? "" : tabela.Rows[broj_sloga][kolone[i]].ToString();

            btn_first.Enabled = btn_prev.Enabled = broj_sloga > 0;
            btn_next.Enabled = btn_last.Enabled = broj_sloga < tabela.Rows.Count - 1;
            btn_izmeni.Enabled = btn_brisi.Enabled = !prazno;
        }

        private void Osoba_Load(object sender, EventArgs e)
        {
            Load_Data();
            Txt_Load();
        }

        private void btn_first_Click(object sender, EventArgs e)
        {
            broj_sloga = 0;
            Txt_Load();
        }

        private void btn_prev_Click(object sender, EventArgs e)
        {
            broj_sloga--;
            Txt_Load();
        }

        private void btn_next_Click(object sender, EventArgs e)
        {
            broj_sloga++;
            Txt_Load();
        }

        private void btn_last_Click(object sender, EventArgs e)
        {
            broj_sloga = tabela.Rows.Count - 1;
            Txt_Load();
        }

        private void btn_dodaj_Click(object sender, EventArgs e)
        {
            if (!Ispravno()) return;
            SqlCommand komanda = new SqlCommand(
                "INSERT INTO osoba (ime, prezime, adresa, jmbg, email, pass, uloga) " +
                "VALUES (@ime, @prezime, @adresa, @jmbg, @email, @pass, @uloga)");
            Dodaj_Parametre(komanda);
            if (Izvrsi(komanda))
            {
                Load_Data();
                broj_sloga = tabela.Rows.Count - 1;
                Txt_Load();
            }
        }

        private void btn_izmeni_Click(object sender, EventArgs e)
        {
            if (!Ispravno()) return;
            SqlCommand komanda = new SqlCommand(
                "UPDATE osoba SET ime=@ime, prezime=@prezime, adresa=@adresa, jmbg=@jmbg, " +
                "email=@email, pass=@pass, uloga=@uloga WHERE id=@id");
            Dodaj_Parametre(komanda);
            komanda.Parameters.AddWithValue("@id", txt_id.Text);
            if (Izvrsi(komanda))
            {
                Load_Data();
                Txt_Load();
            }
        }

        private void btn_brisi_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Da li ste sigurni?", "Brisanje", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            SqlCommand komanda = new SqlCommand("DELETE FROM osoba WHERE id=@id");
            komanda.Parameters.AddWithValue("@id", txt_id.Text);
            if (Izvrsi(komanda))
            {
                Load_Data();
                broj_sloga = Math.Max(0, Math.Min(broj_sloga, tabela.Rows.Count - 1));
                Txt_Load();
            }
        }

        private bool Ispravno()
        {
            if (txt_ime.Text.Trim() == "" || txt_prezime.Text.Trim() == "")
            {
                MessageBox.Show("Unesi ime i prezime.");
                return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(txt_jmbg.Text, "^[0-9]{1,15}$"))
            {
                MessageBox.Show("JMBG mora da sadrži samo cifre.");
                return false;
            }
            if (txt_uloga.Text != "1" && txt_uloga.Text != "2")
            {
                MessageBox.Show("Uloga mora biti 1 ili 2.");
                return false;
            }
            return true;
        }

        private void Dodaj_Parametre(SqlCommand komanda)
        {
            komanda.Parameters.AddWithValue("@ime", txt_ime.Text);
            komanda.Parameters.AddWithValue("@prezime", txt_prezime.Text);
            komanda.Parameters.AddWithValue("@adresa", txt_adresa.Text);
            komanda.Parameters.AddWithValue("@jmbg", txt_jmbg.Text);
            komanda.Parameters.AddWithValue("@email", txt_email.Text);
            komanda.Parameters.AddWithValue("@pass", txt_pass.Text);
            komanda.Parameters.AddWithValue("@uloga", txt_uloga.Text);
        }

        private bool Izvrsi(SqlCommand komanda)
        {
            SqlConnection veza = Konekcija.Connect();
            komanda.Connection = veza;
            try
            {
                veza.Open();
                komanda.ExecuteNonQuery();
                return true;
            }
            catch (SqlException greska)
            {
                MessageBox.Show(greska.Message);
                return false;
            }
            finally
            {
                veza.Close();
            }
        }
    }
}
