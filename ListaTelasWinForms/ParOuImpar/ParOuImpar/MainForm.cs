using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ParOuImpar
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnVerificarClick(object sender, EventArgs e)
		{
			Double numero;
			
			numero = double.Parse(txtNumero.Text);
			
			if (numero % 2 == 0){
				lblResultado.Text = "PAR";
			}else{
				lblResultado.Text = "ÍMPAR";
			}
		}
	}
}
