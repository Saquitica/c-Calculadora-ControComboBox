using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora_controcombobox
{
    public partial class Form1 : Form
    {
        double Valor1, Valor2, Resultado;
        public Form1()

        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void Sumar()
        {
            Entradas();
            Resultado = Valor1 + Valor2;
            Salidas();
        }
        private void Restar()
        {
            Entradas();
            Resultado = Valor1 - Valor2;
            Salidas();
        }
        private void multiplicar()
        {
            Entradas();
            Resultado = Valor1 * Valor2;
            Salidas();
        }
        private void dividir()
        {
            Entradas();
            Resultado = Valor1 / Valor2;
            Salidas();
        }
        private void pontencia()
        {
            Entradas();
            Resultado = Math.Pow(Valor1, Valor2);
            Salidas();
        }
        private void Entradas()
        {
            try
            {
                Valor1 = double.Parse(TBprimer.Text);
                Valor2 = double.Parse(TBsegundo.Text);
            }
            catch
            {
                MessageBox.Show("ENTRADA NO VVALIDA. INTENTELO DE NUEVO");
                TBprimer.Focus();
            }
        }
        private void Salidas()
        {
            TBresultado.Text = Convert.ToString(Resultado);
        }
        private void Limpiar()
        {
            TBprimer.Clear();
            TBresultado.Clear();
            TBsegundo.Clear();
        }

        private void Bcalcular_Click(object sender, EventArgs e)
        {
            if (CBcalculo.SelectedItem == "SUMAR")
            {
                Sumar();
            }
            else
                if (CBcalculo.SelectedItem == "RESTAR")
                {
                    Restar();

                }
                else
                    if (CBcalculo.SelectedItem == "DIVIDIR")
                    {
                        dividir();
                    }
                    else
                        if (CBcalculo.SelectedItem == "MULTIPLICAR")
                        {
                            multiplicar();
                        }
                        else
                            if (CBcalculo.SelectedItem == "POTENCIA") 
                            {
                                pontencia();
                            }        
        }

        private void Bfinaliza_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Bnuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }
    }
}
