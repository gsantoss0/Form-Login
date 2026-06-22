using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ConfirmacaoCancelamento
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnVerificarCancelamentoClick(object sender, EventArgs e)
		{
			string resposta;
			resposta = txtResposta.Text;
			
			if (resposta == "não"){
				lblResultado.Text = "Por favor, confirme o cancelamento da operação";
			}else{
				lblResultado.Text = "";
			}
		}
	}
}
