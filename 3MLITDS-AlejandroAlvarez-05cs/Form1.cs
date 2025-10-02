using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLITDS_AlejandroAlvarez_05cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // agregar controladores de eventos TextChanged a los campos

            tbEdad.TextChanged += validarEdad;
            tbEstatura.TextChanged += validarEstatura;
            tbTelefono.Leave += validarTelefono;
            tbNombre.TextChanged += validarNombre;
            tbApellido.TextChanged += validarApellido;
        }
        private void validarNombre(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsTextoValido(textBox.Text))
            {
                MessageBox.Show(" por favor ingrese valores correctos para el nombre ", "Error Nombre ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Clear();
            }
        }
        private void validarApellido(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsTextoValido(textBox.Text))
            {
                MessageBox.Show(" por favor ingrese valores correctos para el apellidos ", "Error apellidos ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Clear();
            }
        }
        private void validarTelefono(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (textBox.Text.Length == 10 && EsTelefonoValido(textBox.Text))
            {
                textBox.BackColor = Color.Green;
            }
        }
        private bool EsTelefonoValido(string valor)
        {
            long resultado;
            return valor.Length == 10 && long.TryParse(valor, out resultado);
        }

        private bool EsEstaturaValida(string estatura)
        {
            return Regex.IsMatch(estatura, @"^\d+(\.\d{1,2})?$");
        }
        private void validarEstatura(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsEstaturaValida(textBox.Text))
            {
                MessageBox.Show(" Ingrese un valor  decimal para la estatura ", "Error Estatura ", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                textBox.Clear();
            }

        }
        private void validarEdad(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EdadValida(textBox.Text))
            {
                MessageBox.Show(" ingrese un valor entero para  edad ", "Error Edad ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Clear();
            }
        }
        private bool EsTextoValido(string texto)
        {
            return Regex.IsMatch(texto, @"^[a-zA-Z\s]+$");
            //return false;
        }
        private bool EdadValida(string edad)
        {
            return Regex.IsMatch(edad, @"^\d{1,3}$");
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            //limpiar los controles despues de guardar

            tbNombre.Clear();
            tbApellido.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            tbEdad.Clear();
            rbMujer.Checked = false;
            rbHombre.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string Nombre = tbNombre.Text;
            string Apellido = tbApellido.Text;
            string Estatura = tbEstatura.Text;
            string Telefono = tbTelefono.Text;
            string Edad = tbEdad.Text;

            //Obtener el genero seleccionado
            string Genero = "";
            if (rbHombre.Checked)
            {
                Genero = "Hombre";
            }
            else if (rbMujer.Checked)
            {
                Genero = "Mujer";
            }
            if (!string.IsNullOrEmpty(tbApellido.Text) && !string.IsNullOrEmpty(tbNombre.Text) && !string.IsNullOrEmpty(tbEdad.Text)
                && !string.IsNullOrEmpty(tbEstatura.Text) && !string.IsNullOrEmpty(tbTelefono.Text))

            {
                //crear una cadena con los datos


                string datos = $"Nombre :{Nombre}\r\nApellidos:{Apellido}\r\nTelefono{Telefono} \r\nEstatura {Estatura} cm\r\nEdad: " +
                    $"{Edad}\r\nGenero: {Genero}  ";
                MessageBox.Show(datos, "Informacion de registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                string ruta = @"C:\Users\aleja\OneDrive\Documents\nomas.txt";
                bool archivoexiste = File.Exists(ruta);
                using (StreamWriter writer = new StreamWriter(ruta, true))
                {
                    if (archivoexiste)
                    {
                        writer.WriteLine();
                        ;
                    }
                    writer.WriteLine(datos);

                }

                MessageBox.Show(datos, "Informacion de registro", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

            else
            {
                MessageBox.Show("Ingrese valores a los texBox", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
    }
}

