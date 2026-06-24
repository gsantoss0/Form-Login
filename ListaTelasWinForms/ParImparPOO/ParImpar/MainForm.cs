using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ParImpar
{

	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnVerificarClick(object sender, EventArgs e)
		{
			Verificador verificador = new Verificador();
			
			verificador.Numero = Convert.ToInt32(txtNumero.Text);
			
			lblResultado.Text = verificador.Verificar();
		}
	}
}
