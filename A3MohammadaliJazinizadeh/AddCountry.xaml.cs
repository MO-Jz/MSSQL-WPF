using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Data.SqlClient;


namespace A3MohammadaliJazinizadeh
{
    public partial class AddCountry : Window
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=WorldDB;Integrated Security=True";

        public AddCountry()
        {
            InitializeComponent();
            Loaded += AddCountry_Loaded;
        }

        private void AddCountry_Loaded(object sender, RoutedEventArgs e)
        {
            List<ComboItem> continents = new List<ComboItem>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("SELECT ContinentId, ContinentName FROM Continent", connection);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        continents.Add(new ComboItem
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        });
                    }
                }

                cmbContinents.ItemsSource = continents;
                cmbContinents.DisplayMemberPath = "Name";
                cmbContinents.SelectedValuePath = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load continents: " + ex.Message);
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (cmbContinents.SelectedValue == null || string.IsNullOrWhiteSpace(txtCountry.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Country (CountryName, Language, Currency, ContinentId) VALUES (@name, @lang, @curr, @cid)", connection);
                cmd.Parameters.AddWithValue("@name", txtCountry.Text);
                cmd.Parameters.AddWithValue("@lang", txtLanguage.Text);
                cmd.Parameters.AddWithValue("@curr", txtCurrency.Text);
                cmd.Parameters.AddWithValue("@cid", cmbContinents.SelectedValue);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Country added.");
                Close();
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
