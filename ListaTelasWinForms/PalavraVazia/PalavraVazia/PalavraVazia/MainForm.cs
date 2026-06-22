
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PalavraVazia
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
			
		}
		void BtnVerificarPalavraClick(object sender, EventArgs e)
		{
			
    if (txtPalavra.Text != "")
    {
        lblResultado.Text = "A palavra não está vazia";
    }
    else
    {
        lblResultado.Text = "O campo está vazio";
    }
		}
	}
}
