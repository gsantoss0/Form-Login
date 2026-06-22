using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Divisibilidade10e5e2
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
			
		}
		void BtnVerificarDivisoresClick(object sender, EventArgs e)
		{
			Double numero;
			
			numero = double.Parse(txtNumero.Text);
			
			
			if(numero % 2 == 0){
				lblVerificacao2.Text = "O número É divisível por 2!";
			}else{
				lblVerificacao2.Text = "O número NÃO É divisível por 2.";
			}
			
			if (numero % 5 == 0){
				lblVerificacao5.Text = "O número É divisível por 5!";
			}else{
				lblVerificacao5.Text = "O número NÃO É divisível por 5.";
			}
			
			if (numero % 10 == 0){
				lblVerficacao10.Text = "O número É divisível por 10!";
			}else{
				lblVerficacao10.Text = "O número NÃO É divisível por 10.";
			}
			
		}
	}
}
