using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Metade20
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnVerificarMetadeClick(object sender, EventArgs e)
		{
			Double numero;
			
			numero = double.Parse(txtNumero.Text);
			
			
			if (numero > 20){
				numero = numero / 2;
				lblResultado.Text = numero.ToString();
			}else{
				lblResultado.Text = "Número Inválido";
			}
		}
	}
}
