using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Guía05_20253446
{
    public partial class Form4 : Form
    {
        private SqlConnection conn;
        private string sCn;

        public Form4()
        {
            InitializeComponent();
            conexion cn = new conexion();
            cn.conec();
            sCn = cn.cadena;
            conn = new SqlConnection(sCn);
        }

        private void btnIngresarL_Click(object sender, EventArgs e)
        {
            if (txtLibro.Text.Trim() == "")
            {
                MessageBox.Show("El nombre no puede estar vacío.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                conn.Open();
                string sql = "INSERT INTO LIBROS(NombreLibro) VALUES (@nom)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add(new SqlParameter("@nom", SqlDbType.VarChar)).Value
                    = txtLibro.Text;
                cmd.ExecuteNonQuery();
                conn.Close();
                txtLibro.Clear();
                MessageBox.Show("Libro registrado.", "Ingresar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }

        private void btnLimpiarL_Click(object sender, EventArgs e)
        {
            txtLibro.Clear();
        }

        private void btnVolverL_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Hide();
        }

        private void btnEliminarL_Click(object sender, EventArgs e)
        {
            if (txtLibro.Text.Trim() == "")
            {
                MessageBox.Show("Escribe el nombre a eliminar.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult conf = MessageBox.Show(
                "¿Eliminar el libro " + txtLibro.Text + "?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (conf == DialogResult.Yes)
            {
                try
                {
                    conn.Open();
                    string sql = "DELETE FROM LIBROS WHERE NombreLibro = @nom";
                    SqlCommand del = new SqlCommand(sql, conn);
                    del.Parameters.Add(new SqlParameter("@nom", SqlDbType.VarChar)).Value
                        = txtLibro.Text;
                    del.ExecuteNonQuery();
                    conn.Close();
                    txtLibro.Clear();
                    MessageBox.Show("Libro eliminado correctamente.");
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }
}
