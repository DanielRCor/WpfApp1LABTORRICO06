using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace WpfApp1.Views
{
    public partial class RegistrarClienteWindow : Window
    {
        private const string ConnectionString =
            "Server=LAB411-003\\SQLEXPRESS;Database=Neptuno;User Id=userTecsup;Password=123456;TrustServerCertificate=True;";

        public RegistrarClienteWindow()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            // Validar solo ID Cliente como obligatorio
            if (string.IsNullOrWhiteSpace(txtIdCliente.Text))
            {
                MessageBox.Show("El ID del cliente es obligatorio.", "Validación",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                txtIdCliente.Focus();
                return;
            }

            try
            {
                using (var con = new SqlConnection(ConnectionString))
                {
                    using (var cmd = new SqlCommand("USP_InsertarClientes", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Parámetro obligatorio
                        cmd.Parameters.Add(new SqlParameter("@idCliente", SqlDbType.VarChar, 5)
                        { Value = txtIdCliente.Text.Trim() });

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
                            MessageBox.Show("Cliente registrado correctamente.", "Éxito",
                                           MessageBoxButton.OK, MessageBoxImage.Information);
                            this.DialogResult = true;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("No se pudo registrar el cliente.", "Error",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 2627) // Error de clave duplicada
                {
                    MessageBox.Show("Ya existe un cliente con ese ID. Use un ID diferente.", "Error",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show($"Error de base de datos: {sqlEx.Message}", "Error",
                                   MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar cliente: {ex.Message}", "Error",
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