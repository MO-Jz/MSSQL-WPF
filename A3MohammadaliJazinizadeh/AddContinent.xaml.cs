using System.Windows;
using System.Data.SqlClient;


namespace A3MohammadaliJazinizadeh
{
    public partial class AddContinent : Window
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=WorldDB;Integrated Security=True";

        public AddContinent()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Continent (ContinentName) VALUES (@name)", connection);
                cmd.Parameters.AddWithValue("@name", txtContinent.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Continent added.");
                Close();
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}