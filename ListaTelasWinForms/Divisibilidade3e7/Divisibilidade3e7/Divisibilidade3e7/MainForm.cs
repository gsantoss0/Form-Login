using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Divisibilidade3e7
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnVerficarDivisibilidadClick(object sender, EventArgs e)
		{
			Double numero;
			
			numero = double.Parse(txtNumero.Text);
			
			if(numero % 21 == 0){
				lblVerificacao.Text = "O número É divisível por 3 e 7 simultaneamente!";
			}else{
				lblVerificacao.Text= "O número NÃO É divisível por 3 e 7 simultaneamente!";
			}
			
		}
	}
}
