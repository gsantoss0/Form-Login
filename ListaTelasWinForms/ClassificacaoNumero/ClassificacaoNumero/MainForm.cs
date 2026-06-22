using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ClassificacaoNumero
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnClassificarClick(object sender, EventArgs e)
		{
			Double numero;
			
			numero = double.Parse(txtNumero.Text);
			
			if (numero == 0){
				lblClassificacao.Text = "NÚMERO NULO";
			}else if (numero > 0){
				lblClassificacao.Text = "NÚMERO POSITVO";
			}else if (numero < 0){
				lblClassificacao.Text = "NÚMERO NEGATIVO";
			}
		}
	}
}
