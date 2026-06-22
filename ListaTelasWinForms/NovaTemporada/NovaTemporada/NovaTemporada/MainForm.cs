using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace NovaTemporada
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnVerificarAcessoClick(object sender, EventArgs e)
		{
			if(rbtnSimAssinante.Checked && rbtnSimAssistiu.Checked){
				MessageBox.Show("Ótimo, agora você pode assistir à nova temporada!", "Verificação", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}else{
				MessageBox.Show("Você não pode assistir a nova temporada.", "Verificação", MessageBoxButtons.OK, MessageBoxIcon.None);
			}
		}
	}
}
