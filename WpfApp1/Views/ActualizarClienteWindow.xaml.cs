using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace WpfApp1.Views
{
    public partial class ActualizarClienteWindow : Window
    {
        private const string ConnectionString =
            "Server=LAB411-003\\SQLEXPRESS;Database=Neptuno;User Id=userTecsup;Password=123456;TrustServerCertificate=True;";

        private string _idCliente;

        public ActualizarClienteWindow(string idCliente)
        {
            InitializeComponent();
            _idCliente = idCliente;
            CargarDatosCliente();
        }

        private void CargarDatosCliente()
        {
            try
            {
                using (var con = new SqlConnection(ConnectionString))
                {
                    using (var cmd = new SqlCommand("SELECT * FROM Clientes WHERE idCliente = @idCliente", con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@idCliente", SqlDbType.VarChar, 5) { Value = _idCliente });
                        con.Open();

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtIdCliente.Text = reader["idCliente"].ToString();
                                // SIN NombreCompañía
                                txtNombreContacto.Text = reader["NombreContacto"]?.ToString() ?? "";
                                txtCargoContacto.Text = reader["CargoContacto"]?.ToString() ?? "";
                                txtDireccion.Text = reader["Direccion"]?.ToString() ?? "";
                                txtCiudad.Text = reader["Ciudad"]?.ToString() ?? "";
                                txtRegion.Text = reader["Region"]?.ToString() ?? "";
                                txtCodPostal.Text = reader["CodPostal"]?.ToString() ?? "";
                                txtPais.Text = reader["Pais"]?.ToString() ?? "";
                                txtTelefono.Text = reader["Telefono"]?.ToString() ?? "";
                                txtFax.Text = reader["Fax"]?.ToString() ?? "";
                            }
                            else
                            {
                                MessageBox.Show("No se encontró el cliente especificado.", "Error",
                                               MessageBoxButton.OK, MessageBoxImage.Warning);
                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos del cliente: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
            }
        }

        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var con = new SqlConnection(ConnectionString))
                {
                    using (var cmd = new SqlCommand("USP_ActualizarClientes", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new SqlParameter("@idCliente", SqlDbType.VarChar, 5)
                        { Value = _idCliente });

                        // Parámetros opcionales - SIN NombreCompañía
                        cmd.Parameters.Add(new SqlParameter("@NombreCompania", SqlDbType.VarChar, 100)
                        {
                            Value = string.IsNullOrWhiteSpace(txtNombreContacto.Text)
                              ? (object)DBNull.Value : txtNombreContacto.Text.Trim()
                        });

                        cmd.Parameters.Add(new SqlParameter("@NombreContacto", SqlDbType.VarChar, 100)
                        {
                            Value = string.IsNullOrWhiteSpace(txtNombreContacto.Text)
                                ? (object)DBNull.Value : txtNombreContacto.Text.Trim()
                        });

                        cmd.Parameters.Add(new SqlParameter("@CargoContacto", SqlDbType.VarChar, 100)
                        {
                            Value = string.IsNullOrWhiteSpace(txtCargoContacto.Text)
                                ? (object)DBNull.Value : txtCargoContacto.Text.Trim()
                        });

                        cmd.Parameters.Add(new SqlParameter("@Direccion", SqlDbType.VarChar, 100)
                        {
                            Value = string.IsNullOrWhiteSpace(txtDireccion.Text)
                                ? (object)DBNull.Value : txtDireccion.Text.Trim()
                        });

                        cmd.Parameters.Add(new SqlParameter("@Ciudad", SqlDbType.VarChar, 100)
                        {
                            Value = string.IsNullOrWhiteSpace(txtCiudad.Text)
                                ? (object)DBNull.Value : txtCiudad.Text.Trim()
                        });

                        cmd.Parameters.Add(new SqlParameter("@Region", SqlDbType.VarChar, 100)
                        {
                            Value = string.IsNullOrWhiteSpace(txtRegion.Text)
                                ? (object)DBNull.Value : txtRegion.Text.Trim()
                        });

                        cmd.Parameters.Add(new SqlParameter("@CodPostal", SqlDbType.VarChar, 100)
                        {
                            Value = string.IsNullOrWhiteSpace(txtCodPostal.Text)
                                ? (object)DBNull.Value : txtCodPostal.Text.Trim()
                        });

                        cmd.Parameters.Add(new SqlParameter("@Pais", SqlDbType.VarChar, 100)
                        {
                            Value = string.IsNullOrWhiteSpace(txtPais.Text)
                                ? (object)DBNull.Value : txtPais.Text.Trim()
                        });

                        cmd.Parameters.Add(new SqlParameter("@Telefono", SqlDbType.VarChar, 100)
                        {
                            Value = string.IsNullOrWhiteSpace(txtTelefono.Text)
                                ? (object)DBNull.Value : txtTelefono.Text.Trim()
                        });

                        cmd.Parameters.Add(new SqlParameter("@Fax", SqlDbType.VarChar, 30)
                        {
                            Value = string.IsNullOrWhiteSpace(txtFax.Text)
                                ? (object)DBNull.Value : txtFax.Text.Trim()
                        });

                        con.Open();
                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Cliente actualizado correctamente.", "Éxito",
                                           MessageBoxButton.OK, MessageBoxImage.Information);
                            this.DialogResult = true;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("No se pudo actualizar el cliente.", "Advertencia",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar cliente: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}