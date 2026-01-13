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
    public partial class AddCity : Window
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=WorldDB;Integrated Security=True";

        public AddCity()
        {
            InitializeComponent();
            LoadCountries();
        }

        private void LoadCountries()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("SELECT CountryId, CountryName FROM Country", connection);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbCountrys.Items.Add(new ComboItem { Id = reader.GetInt32(0), Name = reader.GetString(1) });
                    }
                }
                cmbCountrys.DisplayMemberPath = "Name";
                cmbCountrys.SelectedValuePath = "Id";
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO City (CityName, Population, IsCapital, CountryId) VALUES (@name, @pop, @cap, @cid)", connection);
                cmd.Parameters.AddWithValue("@name", txtCityName.Text);
                cmd.Parameters.AddWithValue("@pop", txtPopulation.Text);
                cmd.Parameters.AddWithValue("@cap", chkCapital.IsChecked == true);
                cmd.Parameters.AddWithValue("@cid", cmbCountrys.SelectedValue);
                cmd.ExecuteNonQuery();
                MessageBox.Show("City added.");
                Close();
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}