using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace EquacaoSegundoGrauPOO
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        void BtnCalcularRaizesClick(object sender, EventArgs e)
        {
            Operacao operacao = new Operacao();
            
            double a,b,c;
            
            if (!double.TryParse(txtA.Text, out a) || 
                !double.TryParse(txtB.Text, out b) || 
                !double.TryParse(txtC.Text, out c))
            {
                ExibirMensagemErro(); 
                return; 
            }

            
            operacao.ValorA = a;
            operacao.ValorB = b;
            operacao.ValorC = c;
            
            
            double delta = operacao.CalcularDelta();
            lblRaizes.Text = operacao.CalcularRaizes();
        }
        
        
        private void ExibirMensagemErro()
        {
            MessageBox.Show("Por favor, preencha todos os campos apenas com números!", "Erro de Digitação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}