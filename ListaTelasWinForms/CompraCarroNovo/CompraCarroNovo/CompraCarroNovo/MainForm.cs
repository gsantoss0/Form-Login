using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CompraCarroNovo
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void BtnVerificarCompraClick(object sender, EventArgs e)
        {
        	if (rbtnSimDesejo.Checked && rbtnSimDinheiro.Checked){
        		MessageBox.Show("Parabéns, você pode comprar um carro novo!", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        	}else{
        		MessageBox.Show("Você não pode comprar um carro novo.", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        	}
        }

    }
}