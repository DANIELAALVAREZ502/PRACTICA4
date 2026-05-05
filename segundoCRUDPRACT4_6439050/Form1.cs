using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace segundoCRUDPRACT4_6439050
{
    public partial class Form1 : Form
    {
        SqlConnection conn1;
        string sCn1;

        public Form1()
        {
            InitializeComponent();
            Conexion cn1 = new Conexion();
            cn1.conec();
            sCn1 = cn1.cadena;

            conn1 = new SqlConnection(sCn1);
            conn1.Open();

            modificar1.Visible = false;
        }

        private void buscar1_Click(object sender, EventArgs e)
        {
            string consulta = "SELECT * FROM Alumno WHERE CodigoAlumno='" + textcod1.Text + "'";
            SqlDataAdapter da = new SqlDataAdapter(consulta, conn1);
            SqlDataReader dr = da.SelectCommand.ExecuteReader();
            bool encontrado = false;
            while (dr.Read())
            {
                encontrado = true;
                textpn1.Text = dr["PrimerNombre"].ToString();
                textsn1.Text = dr["SegundoNombre"].ToString();
                textpa1.Text = dr["PrimerApellido"].ToString();
                textsa1.Text = dr["SegundoApellido"].ToString();
                textedad1.Text = dr["Edad"].ToString();
                textdir1.Text = dr["Direccion"].ToString();
            }
            dr.Close();

            if (encontrado)
            {
                MessageBox.Show("Datos encontrados");
                modificar1.Visible = true;
            }
            else
            {
                MessageBox.Show("No existe");

                textpn1.Text = "";
                textsn1.Text = "";
                textpa1.Text = "";
                textsa1.Text = "";
                textedad1.Text = "";
                textdir1.Text = "";
            }
        }

        private void modificar1_Click(object sender, EventArgs e)
        {
            string actualizar = "UPDATE Alumno SET " +
            "PrimerNombre='" + textpn1.Text +
            "', SegundoNombre='" + textsn1.Text +
            "', PrimerApellido='" + textpa1.Text +
            "', SegundoApellido='" + textsa1.Text +
            "', Edad=" + textedad1.Text +
            ", Direccion='" + textdir1.Text +
            "' WHERE CodigoAlumno='" + textcod1.Text + "'";

            SqlCommand cmd = new SqlCommand(actualizar, conn1);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Actualizado");
        }

        private void eliminar1_Click(object sender, EventArgs e)
        {
            string eliminar = "DELETE FROM Alumno WHERE CodigoAlumno='" + textcod1.Text + "'";

            SqlCommand cmd = new SqlCommand(eliminar, conn1);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Eliminado");
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show();
            this.Hide();
        }
    }
}
