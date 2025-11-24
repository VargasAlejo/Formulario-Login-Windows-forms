using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CRUD_Prueba
{
    class Conexion
    {
        SqlConnection cnx;

        public Conexion() // Método constructor
        {
            try
            {
                cnx = new SqlConnection("Data Source=ALEJANDRO-VARGA;Initial Catalog=LoginDB;User ID=sa;Password=alejo100;");
                cnx.Open();
                MessageBox.Show("Conectado correctamente", "Éxito al conectar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message, "Error inesperado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
