using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Divisibilidade3ou5
{

	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnVerificarClick(object sender, EventArgs e)
		{
			int numero;
			
			if (!int.TryParse(txtNumero.Text, out numero))
            {
                ExibirMensagemErro(txtNumero);
                return;
            }
			
			
		}
			
			private void ExibirMensagemErro(TextBox campoIncorreto)
        {
            MessageBox.Show("Por favor, preencha o campo apenas com números!", "Erro de Digitação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            
        }
	}
}

