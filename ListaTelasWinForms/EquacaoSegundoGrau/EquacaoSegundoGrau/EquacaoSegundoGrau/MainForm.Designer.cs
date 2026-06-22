/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 17/06/2026
 * Time: 11:09
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace EquacaoSegundoGrau
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtA;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtB;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox txtC;
		private System.Windows.Forms.Button btnRealizarEquacao;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label lblResultado;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.label1 = new System.Windows.Forms.Label();
			this.txtA = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.txtB = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.txtC = new System.Windows.Forms.TextBox();
			this.btnRealizarEquacao = new System.Windows.Forms.Button();
			this.label4 = new System.Windows.Forms.Label();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(35, 97);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(100, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Valor de a:";
			// 
			// txtA
			// 
			this.txtA.Location = new System.Drawing.Point(117, 94);
			this.txtA.Name = "txtA";
			this.txtA.Size = new System.Drawing.Size(179, 26);
			this.txtA.TabIndex = 1;
			this.txtA.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(35, 134);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(100, 23);
			this.label2.TabIndex = 2;
			this.label2.Text = "Valor de b:";
			// 
			// txtB
			// 
			this.txtB.Location = new System.Drawing.Point(117, 131);
			this.txtB.Name = "txtB";
			this.txtB.Size = new System.Drawing.Size(179, 26);
			this.txtB.TabIndex = 3;
			this.txtB.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(35, 169);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(100, 23);
			this.label3.TabIndex = 4;
			this.label3.Text = "Valor de c:";
			// 
			// txtC
			// 
			this.txtC.Location = new System.Drawing.Point(117, 166);
			this.txtC.Name = "txtC";
			this.txtC.Size = new System.Drawing.Size(179, 26);
			this.txtC.TabIndex = 5;
			this.txtC.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// btnRealizarEquacao
			// 
			this.btnRealizarEquacao.Location = new System.Drawing.Point(117, 213);
			this.btnRealizarEquacao.Name = "btnRealizarEquacao";
			this.btnRealizarEquacao.Size = new System.Drawing.Size(179, 32);
			this.btnRealizarEquacao.TabIndex = 6;
			this.btnRealizarEquacao.Text = "Realizar equação";
			this.btnRealizarEquacao.UseVisualStyleBackColor = true;
			this.btnRealizarEquacao.Click += new System.EventHandler(this.BtnRealizarEquacaoClick);
			// 
			// label4
			// 
			this.label4.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.Location = new System.Drawing.Point(97, 38);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(163, 23);
			this.label4.TabIndex = 7;
			this.label4.Text = "Equação de 2º grau";
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(135, 265);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(179, 68);
			this.lblResultado.TabIndex = 8;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(362, 353);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.btnRealizarEquacao);
			this.Controls.Add(this.txtC);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.txtB);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.txtA);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Equação de Segundo Grau";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
