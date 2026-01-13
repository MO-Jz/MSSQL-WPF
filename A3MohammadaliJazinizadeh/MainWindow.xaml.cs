using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Configuration;
using System.Windows.Controls;
using System.Collections.Generic;

namespace A3MohammadaliJazinizadeh
{
    public partial class MainWindow : Window
    {
        string connString = "Server=(localdb)\\MSSQLLocalDB;Database=WorldDB;Trusted_Connection=True;";

        public MainWindow()
        {
            InitializeComponent();
            LoadContinents();
        }

        
            private void LoadContinents()
        {
            List<ComboItem> continents = new List<ComboItem>();

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT ContinentId, ContinentName FROM Continent", conn);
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
        }
    


        private void cmbContinents_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbContinents.SelectedItem == null) return;
            dynamic selected = cmbContinents.SelectedItem;
            int continentId = selected.Id;

            lstCountries.Items.Clear();
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT CountryId, CountryName FROM Country WHERE ContinentId = @id", conn);
                cmd.Parameters.AddWithValue("@id", continentId);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lstCountries.Items.Add(new { Id = reader.GetInt32(0), Name = reader.GetString(1) });
                }
            }
        }

        private void lstCountries_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstCountries.SelectedItem == null) return;
            dynamic selected = lstCountries.SelectedItem;
            int countryId = selected.Id;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT CityId, CityName, IsCapital, Population FROM City WHERE CountryId = @id", conn);
                adapter.SelectCommand.Parameters.AddWithValue("@id", countryId);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgCities.ItemsSource = dt.DefaultView;
            }
        }

        private void AddContinent_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddContinent();
            window.Owner = this;
            window.ShowDialog();
            LoadContinents();
        }

        private void AddCountry_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddCountry();
            window.Owner = this;
            window.ShowDialog();
            LoadContinents();
        }

        private void AddCity_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddCity();
            window.Owner = this;
            window.ShowDialog();
            if (lstCountries.SelectedItem != null)
                lstCountries_SelectionChanged(null, null);
        }
    }
}

