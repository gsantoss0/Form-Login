
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace OrdemDecrescente
{

	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnOrdenarClick(object sender, EventArgs e)
		{
			double num1;
            double num2;
            double num3;

            
            if (!double.TryParse(txtNumero1.Text, out num1))
            {
                ExibirMensagemErro(txtNumero1);
                return;
            }

            
            if (!double.TryParse(txtNumero2.Text, out num2))
            {
                ExibirMensagemErro(txtNumero2);
                return;
            }

            
            if (!double.TryParse(txtNumero3.Text, out num3))
            {
                ExibirMensagemErro(txtNumero3);
                return;
            }
            
            String ordem = "";
            
            if (num1 >= num2 && num1 >= num3){
            	//num1 = maior numero
            	if (num2 >= num3)
            		ordem = num1 + " , " + num2 + " , " + num3;
            	else
            		ordem = num1 + " , " + num3 + " , " + num2;
            }
            
            if (num2 >= num1 && num2 >= num3){
            	//num2 = maior numero
            	if (num1 >= num3)
            		ordem = num2 + " , " + num1 + " , " + num3;
            	else
            		ordem = num2 + " , " + num3 + " , " + num1;
            }
            
            if (num3 >= num2 && num3 >= num1){
            	//num3 = maior numero
            	if (num2 >= num1)
            		ordem = num3 + " , " + num2 + " , " + num1;
            	else
            		ordem = num3 + " , " + num1 + " , " + num2;
            }
            
            lblOrdem.Text = "Ordem decrescente: "+ ordem;
		}
            
            private void ExibirMensagemErro(TextBox campoIncorreto)
        	{
            MessageBox.Show("Por favor, preencha todos os campos apenas com números válidos!", "Erro de Digitação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            
       	 	}
		}
	}