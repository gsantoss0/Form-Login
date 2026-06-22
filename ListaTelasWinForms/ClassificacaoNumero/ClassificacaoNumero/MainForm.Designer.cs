/*
 * Created by SharpDevelop.
 * User: Guilherme
 * Date: 16/06/2026
 * Time: 21:50
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ClassificacaoNumero
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtNumero;
		private System.Windows.Forms.Button btnClassificar;
		private System.Windows.Forms.Label lblClassificacao;
		private System.Windows.Forms.Label label2;
		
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
			this.txtNumero = new System.Windows.Forms.TextBox();
			this.btnClassificar = new System.Windows.Forms.Button();
			this.lblClassificacao = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(41, 101);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(142, 22);
			this.label1.TabIndex = 0;
			this.label1.Text = "Digite um número:";
			// 
			// txtNumero
			// 
			this.txtNumero.Location = new System.Drawing.Point(178, 97);
			this.txtNumero.Name = "txtNumero";
			this.txtNumero.Size = new System.Drawing.Size(218, 26);
			this.txtNumero.TabIndex = 1;
			// 
			// btnClassificar
			// 
			this.btnClassificar.Location = new System.Drawing.Point(179, 146);
			this.btnClassificar.Name = "btnClassificar";
			this.btnClassificar.Size = new System.Drawing.Size(122, 35);
			this.btnClassificar.TabIndex = 2;
			this.btnClassificar.Text = "Classificar";
			this.btnClassificar.UseVisualStyleBackColor = true;
			this.btnClassificar.Click += new System.EventHandler(this.BtnClassificarClick);
			// 
			// lblClassificacao
			// 
			this.lblClassificacao.AutoSize = true;
			this.lblClassificacao.Location = new System.Drawing.Point(157, 222);
			this.lblClassificacao.Name = "lblClassificacao";
			this.lblClassificacao.Size = new System.Drawing.Size(0, 18);
			this.lblClassificacao.TabIndex = 3;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(138, 47);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(189, 18);
			this.label2.TabIndex = 4;
			this.label2.Text = "Classificação de números";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(484, 297);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.lblClassificacao);
			this.Controls.Add(this.btnClassificar);
			this.Controls.Add(this.txtNumero);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Classificação de número";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
