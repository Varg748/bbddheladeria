using System;
using System.Linq;
using System.Windows.Forms;
using SistemaHeladería_V4__Neciosup_A.DataClases; // Ajusta según tu carpeta de DataClasses

namespace SistemaHeladería_V4__Neciosup_A.Classes
{
    public class ClsUsuario
    {
        // Instanciamos el DataContext de los Procedimientos Almacenados
        private DataClassesSPDataContext dc = new DataClassesSPDataContext();

        // Método para validar las credenciales del usuario
        public bool IniciarSesion(string usuario, string password)
        {
            try
            {
                // Ejecutamos el SP_Autenticar pasándole los parámetros correspondientes
                var resultado = dc.SP_Autenticar(usuario, password).ToList();

                // Si el procedimiento devuelve algún registro, las credenciales son válidas
                if (resultado.Count > 0)
                {
                    var datosUsuario = resultado.First();

                    // Opcional: Verificamos si el usuario está activo ('A')
                    if (datosUsuario.estado.ToString() == "A")
                    {
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("El usuario se encuentra inactivo.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión al autenticar: " + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}