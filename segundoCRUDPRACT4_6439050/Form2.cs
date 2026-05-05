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
    public partial class Form2 : Form
    {
        SqlConnection conn;
        string sCn;
        public Form2()
        {
            InitializeComponent();

            Conexion cn = new Conexion();
            cn.conec();
            sCn = cn.cadena;

            conn = new SqlConnection(sCn);
            conn.Open();
        }

        private void insertar2_Click(object sender, EventArgs e)
        {
            try
            {
                string insert = "INSERT INTO Alumno VALUES(@cod,@pn,@sn,@pa,@sa,@edad,@dir)";
                SqlCommand cmd = new SqlCommand(insert, conn);
                cmd.Parameters.AddWithValue("@cod", textcod2.Text);
                cmd.Parameters.AddWithValue("@pn", textpn2.Text);
                cmd.Parameters.AddWithValue("@sn", textsn2.Text);
                cmd.Parameters.AddWithValue("@pa", textpa2.Text);
                cmd.Parameters.AddWithValue("@sa", textsa2.Text);
                cmd.Parameters.AddWithValue("@edad", Convert.ToInt32(textedad2.Text));
                cmd.Parameters.AddWithValue("@dir", textdir2.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Alumno agregado");
                
                textcod2.Text = "";
                textpn2.Text = "";
                textsn2.Text = "";
                textpa2.Text = "";
                textsa2.Text = "";
                textedad2.Text = "";
                textdir2.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnRegistros_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Hide();
        }

    }
}
