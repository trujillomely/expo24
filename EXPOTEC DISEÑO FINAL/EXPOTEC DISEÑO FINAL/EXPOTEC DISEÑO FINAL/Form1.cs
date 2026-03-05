using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Data.SqlClient;
using IBM.Data.DB2; //LIBRERIA DE DB2
using System.Threading.Tasks;
using System.Windows.Forms;


namespace EXPOTEC_DISEÑO_FINAL
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            txtpassword.UseSystemPasswordChar = true;//Establece la propiedad del txt verdadero
            //Selecciona el check y devuelve valor booleano
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
        }
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hwnd, int wmsg, int wparam, int lparam);

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                txtpassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtpassword.UseSystemPasswordChar = true;
            }
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string miConexion = "DATABASE = EXPOTEC"; //CADENA DE CONEXION
            using (DB2Connection connection = new DB2Connection(miConexion))
            {
                //Definiciòn de cada variable
                string usuario = txtuser.Text;//guardamos lo que haya en el textbox txtuser a nuestra variable usuario
                string password = txtpassword.Text;//guardamos lo que haya en el textbox txtpassword a nuestra variable password
                try
                {
                    connection.Open();
                    string queryRol = "SELECT COALESCE(r.nombre, 'Paciente') AS rol " +
                      "FROM usuario u " +
                      "LEFT JOIN usuario_rol ur ON u.usuario_id = ur.usuario_id " +
                      "LEFT JOIN rol r ON ur.rol_id = r.rol_id " +
                      "WHERE u.nombre = @usuario AND u.contraseña = @password";//Consulta SQL para buscar usuario
                    DB2Command cmd = new DB2Command(queryRol, connection);
                    cmd.Parameters.Add("@usuario", usuario);
                    cmd.Parameters.Add("@password", password);

                    string rol = "";
                    DB2DataReader reader = cmd.ExecuteReader();
                    //Ejecutar consulta
                    if (reader.Read())
                    {
                        rol = reader["rol"].ToString();
                    }
                    reader.Close();

                    //USUARIO EXISTENTE

                    switch (rol)
                    {
                        case "Paciente":
                            new FrmMenuPaciente().Show();
                            this.Hide();
                            break;
                        case "Doctor":
                            new FrmMenuDoctor().Show();
                            this.Hide();
                            break;
                        case "Administrador":
                            new FrmPrincipal().Show();
                            this.Hide();
                            break;
                        case "Secretario":
                            new FrmMenuSecretario().Show();
                            this.Hide();
                            break;
                        default:
                            MessageBox.Show("Nombre o contraseña incorrectos.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ERROR al iniciar sesion:" + ex.Message);
                }
                finally
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }
        }

        private void btnlogin_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void txtuser_Enter(object sender, EventArgs e)
        {
            if (txtuser.Text == "Usuario")
            {
                txtuser.Text = "";
                txtuser.ForeColor = Color.Black;
            }
        }

        private void txtpassword_Enter(object sender, EventArgs e)
        {
            if (txtpassword.Text == "Contraseña")
            {
                txtpassword.Text = "";
                txtpassword.ForeColor = Color.Black;
            }
        }

        private void txtuser_Leave(object sender, EventArgs e)
        {
            if (txtuser.Text == "")
            {
                txtuser.Text = "Usuario";
                txtuser.ForeColor = Color.Black;
            }
        }

        private void txtpassword_Leave(object sender, EventArgs e)
        {
            if (txtpassword.Text == "")
            {
                txtpassword.Text = "Contraseña";
                txtpassword.ForeColor = Color.Black;
            }
        }

        private void txtuser_TextChanged(object sender, EventArgs e)
        {
            txtuser.Focus();
        }

        private void txtuser_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtpassword.Focus();
        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {
            txtpassword.Focus();
        }

        private void txtpassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            btnlogin.Focus();
        }
    }
}
