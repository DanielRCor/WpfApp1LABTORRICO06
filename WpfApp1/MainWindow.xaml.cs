using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Views;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private const string ConnectionString =
            "Server=LAB411-003\\SQLEXPRESS;Database=Neptuno;User Id=userTecsup;Password=123456;TrustServerCertificate=True;";

        public MainWindow()
        {
            InitializeComponent();
            CargarClientes();
        }

        private void CargarClientes()
        {
            try
            {
                using (var con = new SqlConnection(ConnectionString))
                {
                    using (var cmd = new SqlCommand("USP_ListarClientes", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        con.Open();

                        var adapter = new SqlDataAdapter(cmd);
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        dgClientes.ItemsSource = dataTable.DefaultView;
                        txtStatus.Text = $"Se cargaron {dataTable.Rows.Count} clientes.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar clientes: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
                txtStatus.Text = "Error al cargar datos.";
            }
        }

        private void BuscarPorIdCliente()
        {
            // Solicita el ID al usuario usando un InputBox simple
            string idCliente = Microsoft.VisualBasic.Interaction.InputBox(
                "Ingrese el ID del cliente a buscar:", "Buscar Cliente", "");

            if (string.IsNullOrWhiteSpace(idCliente))
                return;

            try
            {
                using (var con = new SqlConnection(ConnectionString))
                {
                    using (var cmd = new SqlCommand("USP_BuscarClientePorId", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@idCliente", SqlDbType.VarChar, 5) { Value = idCliente });

                        con.Open();
                        var adapter = new SqlDataAdapter(cmd);
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        dgClientes.ItemsSource = dataTable.DefaultView;
                        txtStatus.Text = $"Resultados para ID: {idCliente}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar cliente: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                txtStatus.Text = "Error al buscar cliente.";
            }
        }
        private void btnNuevoCliente_Click(object sender, RoutedEventArgs e)
        {
            var ventana = new RegistrarClienteWindow();
            ventana.Owner = this;
            if (ventana.ShowDialog() == true)
            {
                CargarClientes();
            }
        }

        private void btnActualizarCliente_Click(object sender, RoutedEventArgs e)
        {
            var selectedRow = dgClientes.SelectedItem as DataRowView;
            if (selectedRow == null)
            {
                MessageBox.Show("Selecciona un cliente para actualizar.", "Información",
                               MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string idCliente = selectedRow["idCliente"].ToString();
            var ventana = new ActualizarClienteWindow(idCliente);
            ventana.Owner = this;
            if (ventana.ShowDialog() == true)
            {
                CargarClientes();
            }
        }

        private void btnEliminarCliente_Click(object sender, RoutedEventArgs e)
        {
            var selectedRow = dgClientes.SelectedItem as DataRowView;
            if (selectedRow == null)
            {
                MessageBox.Show("Selecciona un cliente para eliminar.", "Información",
                               MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string idCliente = selectedRow["idCliente"].ToString();
            string nombreContacto = selectedRow["NombreContacto"]?.ToString() ?? "Sin nombre";

            var result = MessageBox.Show($"¿Estás seguro de eliminar el cliente ID: {idCliente}?",
                                       "Confirmar Eliminación", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                EliminarCliente(idCliente);
            }
        }

        private void EliminarCliente(string idCliente)
        {
            try
            {
                using (var con = new SqlConnection(ConnectionString))
                {
                    using (var cmd = new SqlCommand("USP_EliminarClientes", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@idCliente", SqlDbType.VarChar, 5) { Value = idCliente });

                        con.Open();
                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Cliente eliminado correctamente.", "Éxito",
                                           MessageBoxButton.OK, MessageBoxImage.Information);
                            CargarClientes();
                        }
                        else
                        {
                            MessageBox.Show("No se pudo eliminar el cliente.", "Error",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar cliente: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnRefrescar_Click(object sender, RoutedEventArgs e)
        {
            CargarClientes();
        }
    }
}