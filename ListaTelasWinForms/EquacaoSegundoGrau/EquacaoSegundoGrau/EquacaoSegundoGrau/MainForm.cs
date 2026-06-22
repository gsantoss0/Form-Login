using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace EquacaoSegundoGrau
{

	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnRealizarEquacaoClick(object sender, EventArgs e)
		{
			double a;
            double b;
            double c;
            
            if (!double.TryParse(txtA.Text, out a))
            {
                ExibirMensagemErro(txtA);
                return;
            }

            if (!double.TryParse(txtB.Text, out b))
            {
                ExibirMensagemErro(txtB);
                return;
            }

            if (!double.TryParse(txtC.Text, out c))
            {
                ExibirMensagemErro(txtC);
                return;
            }
            
            if (a == 0){
            	MessageBox.Show("O Valor de 'a' não pode ser zero, pois não seria uma equação de segundo grau!", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            
            double delta = (b * b) - 4 * a * c;
            
            if (delta < 0){
            	MessageBox.Show("O valor de Delta não pode ser negativo!", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
            double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
            double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
            
            lblResultado.Text = "Solução: ( "+ x1 +" , "+ x2 + " )";
            
		}
            
            private void ExibirMensagemErro(TextBox campoIncorreto)
        {
            MessageBox.Show("Por favor, preencha todos os campos apenas com números!", "Erro de Digitação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            
        }
            
		}
}
