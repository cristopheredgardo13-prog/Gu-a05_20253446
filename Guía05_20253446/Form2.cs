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
    public partial class Form2 : Form
    {
        // Variables de clase
        private SqlConnection conn;
        private string sCn;

        public Form2()
        {
            InitializeComponent();
            conexion cn = new conexion();
            cn.conec();
            sCn = cn.cadena;
            conn = new SqlConnection(sCn);
        }

        private void btnIngresarC_Click(object sender, EventArgs e)
        {
            if (txtCliente.Text.Trim() == "")
            {
                MessageBox.Show("El nombre no puede estar vacío.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                conn.Open();
                string sql = "INSERT INTO CLIENTES(NombreCliente) VALUES (@nom)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add(new SqlParameter("@nom", SqlDbType.VarChar)).Value
                    = txtCliente.Text;
                cmd.ExecuteNonQuery();
                conn.Close();
                txtCliente.Clear();
                MessageBox.Show("Registro ingresado.", "Ingresar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }

        private void btnLimpiarC_Click(object sender, EventArgs e)
        {
            txtCliente.Clear();
        }

        private void btnVolverC_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Hide();
        }

        private void btnEliminarC_Click(object sender, EventArgs e)
        {
            if (txtCliente.Text.Trim() == "")
            {
                MessageBox.Show("Escribe el nombre a eliminar.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult conf = MessageBox.Show(
                "¿Eliminar a " + txtCliente.Text + "?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (conf == DialogResult.Yes)
            {
                try
                {
                    conn.Open();
                    string sql = "DELETE FROM CLIENTES WHERE NombreCliente = @nom";
                    SqlCommand del = new SqlCommand(sql, conn);
                    del.Parameters.Add(new SqlParameter("@nom", SqlDbType.VarChar)).Value
                        = txtCliente.Text;
                    del.ExecuteNonQuery();
                    conn.Close();
                    txtCliente.Clear();
                    MessageBox.Show("Cliente eliminado correctamente.");
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }
}
