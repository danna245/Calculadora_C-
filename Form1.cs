using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComboBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            string num1 = textBox1.Text;
            string num2 = textBox2.Text;
            string operacion = comboBox1.Text;

            int numero1 = Convert.ToInt32(num1);
            int numero2 = Convert.ToInt32(num2);
            int resultado = 0;

            switch (operacion)
            {
                case "Suma":
                    resultado = numero1 + numero2;
                    break;

                case "Resta":
                    resultado = numero1 - numero2;
                    break;

                case "Multiplicación":
                    resultado = numero1 * numero2;
                    break;

                case "Divición":
                    if (numero2 != 0)
                    {
                        resultado = numero1 / numero2;
                    }
                    else
                    {
                        MessageBox.Show("No se puede dividir por cero.");
                        return;
                    }
                    break;

                default:
                    MessageBox.Show("Por favor selecciona una operación válida.");
                    return;
            }

            MessageBox.Show("El resultado es: " + resultado.ToString());
        }


        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
