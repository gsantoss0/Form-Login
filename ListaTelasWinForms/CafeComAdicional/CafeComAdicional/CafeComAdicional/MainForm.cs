using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CafeComAdicional
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
			
		}
		void BtnPrepararCafeClick(object sender, EventArgs e)
		{
			string mensagem = "Seu café foi preparado";
			
			if(rbtnSimLeite.Checked && rbtnSimAcucar.Checked){
				mensagem += " com açúcar e leite.";
			}else if(rbtnNaoAcucar.Checked && rbtnNaoLeite.Checked){
				mensagem += " (sem adicionais).";
			}else if(rbtnSimLeite.Checked){
				mensagem += " com leite.";
			}else if (rbtnSimAcucar.Checked){
				mensagem += " com açúcar.";
			}
			
			MessageBox.Show(mensagem, "Pedido concluído", MessageBoxButtons.OK, MessageBoxIcon.Information);
			
		}
	}
}
