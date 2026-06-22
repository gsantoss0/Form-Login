using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ConfirmacaoCompra
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnConfirmarCompraClick(object sender, EventArgs e)
		{
			string resposta;
			resposta = txtResposta.Text;
			
			if (resposta == "sim" || resposta == "s"){
				lblResultado.Text = "Obrigado pela compra!";
			}
		}
	}
}
