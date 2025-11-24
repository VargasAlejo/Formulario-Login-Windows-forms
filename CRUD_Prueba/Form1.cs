using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CRUD_Prueba
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Conexion c = new Conexion();
        }

        private void ButtonHover(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.DodgerBlue;  // color cuando el mouse entra
            btn.ForeColor = Color.White;
        }

        private void ButtonLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.White;       // color original
            btn.ForeColor = Color.Black;
        }



        private void inicio_sesi_Click(object sender, EventArgs e)
        {
            // 1️⃣ Verificar campos vacíos
            if (string.IsNullOrWhiteSpace(user.Text))
            {
                MessageBox.Show("Por favor, ingresa el nombre de usuario.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(contra.Text))
            {
                MessageBox.Show("Por favor, ingresa la contraseña.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2️⃣ Preparar conexión
            string conexionString = "Data Source=ALEJANDRO-VARGA;Initial Catalog=LoginDB;User ID=sa;Password=alejo100;";
            using (SqlConnection con = new SqlConnection(conexionString))
            {
                try
                {
                    con.Open();

                    // 3️⃣ Consulta SQL segura (con parámetros)
                    string query = "SELECT COUNT(*) FROM Usuarios WHERE Usuario=@usuario AND Clave=@clave";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@usuario", user.Text);
                        cmd.Parameters.AddWithValue("@clave", contra.Text);

                        int count = (int)cmd.ExecuteScalar();

                        // 4️⃣ Validación
                        if (count > 0)
                        {
                            MessageBox.Show("Inicio de sesión exitoso. ¡Bienvenido!", "Acceso concedido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 🔹 Abrir el formulario principal (Main)
                            Main mainForm = new Main();
                            mainForm.Show();

                            // 🔹 Ocultar el login
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Usuario o contraseña incorrectos.", "Error de inicio de sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al conectar con la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool controlLoginEmpty(string param)
        {
            if (string.IsNullOrEmpty(param))
            {
                return true;
            }
            return false;
        }

        private void sendMessage(string caption, string message, MessageBoxButtons buttons)
        {
            MessageBox.Show(message, caption, buttons);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void limpiar_Click(object sender, EventArgs e)
        {
            user.Clear();
            contra.Clear();
        }

        private void regis_Click(object sender, EventArgs e)
        {
            // 1️⃣ Validar campos vacíos
            if (string.IsNullOrWhiteSpace(user.Text))
            {
                MessageBox.Show("Por favor, ingresa el nombre de usuario.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(contra.Text))
            {
                MessageBox.Show("Por favor, ingresa la contraseña.", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2️⃣ Conexión a la base de datos
            string conexionString = "Data Source=ALEJANDRO-VARGA;Initial Catalog=LoginDB;User ID=sa;Password=alejo100;";
            using (SqlConnection con = new SqlConnection(conexionString))
            {
                try
                {
                    con.Open();

                    // 3️⃣ Verificar si el usuario ya existe
                    string queryVerificar = "SELECT COUNT(*) FROM Usuarios WHERE Usuario = @usuario";
                    using (SqlCommand cmdVerificar = new SqlCommand(queryVerificar, con))
                    {
                        cmdVerificar.Parameters.AddWithValue("@usuario", user.Text);
                        int existe = (int)cmdVerificar.ExecuteScalar();

                        if (existe > 0)
                        {
                            MessageBox.Show("El usuario ya existe. Intenta con otro nombre de usuario.", "Registro duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // 4️⃣ Insertar el nuevo usuario
                    string queryInsertar = "INSERT INTO Usuarios (Usuario, Clave) VALUES (@usuario, @clave)";
                    using (SqlCommand cmdInsertar = new SqlCommand(queryInsertar, con))
                    {
                        cmdInsertar.Parameters.AddWithValue("@usuario", user.Text);
                        cmdInsertar.Parameters.AddWithValue("@clave", contra.Text);
                        cmdInsertar.ExecuteNonQuery();

                        MessageBox.Show("Usuario registrado con éxito.", "Registro completado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // ✅ Limpiar los campos después de registrar
                        user.Clear();
                        contra.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al registrar el usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void user_TextChanged(object sender, EventArgs e)
        {

        }

        private async void Form1_Shown(object sender, EventArgs e)
        {
            // Crear el mensaje de bienvenida
            Label lblBienvenida = new Label();
            lblBienvenida.Text = "🌐 Holaaa mundo !!🌐";
            lblBienvenida.Font = new Font("Poppins", 20, FontStyle.Bold);
            lblBienvenida.ForeColor = Color.FromArgb(0, 190, 255); // Azul eléctrico suave
            lblBienvenida.BackColor = Color.Transparent;
            lblBienvenida.AutoSize = true;

            // Centrarlo en el espacio derecho del formulario
            int posX = (this.ClientSize.Width / 2) + 40;
            int posY = (this.ClientSize.Height / 2) - 100;
            lblBienvenida.Location = new Point(posX, posY);

            // Añadir el label encima de todo
            this.Controls.Add(lblBienvenida);
            lblBienvenida.BringToFront();

            // ✨ Efecto de aparición (fade-in)
            for (int i = 0; i <= 100; i += 5)
            {
                lblBienvenida.ForeColor = Color.FromArgb(i * 2, 0, 180 + (i / 5), 255);
                await Task.Delay(15);
            }

            // Mantiene visible
            await Task.Delay(3500);

            // ✨ Efecto de salida (fade-out)
            for (int i = 100; i >= 0; i -= 5)
            {
                lblBienvenida.ForeColor = Color.FromArgb(i * 2, 0, 180 + (i / 5), 255);
                await Task.Delay(15);
            }

            lblBienvenida.Dispose();
        }


    }
}
