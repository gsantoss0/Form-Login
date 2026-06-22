/*
 * Created by SharpDevelop.
 * User: Guilherme
 * Date: 20/06/2026
 * Time: 16:22
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace FaixaNumero
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtNumero;
		private System.Windows.Forms.Button btnValidarNumero;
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
			this.txtNumero = new System.Windows.Forms.TextBox();
			this.btnValidarNumero = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(60, 79);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(195, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Digite um número inteiro:";
			// 
			// txtNumero
			// 
			this.txtNumero.Location = new System.Drawing.Point(60, 105);
			this.txtNumero.Name = "txtNumero";
			this.txtNumero.Size = new System.Drawing.Size(348, 26);
			this.txtNumero.TabIndex = 1;
			this.txtNumero.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// btnValidarNumero
			// 
			this.btnValidarNumero.Location = new System.Drawing.Point(140, 154);
			this.btnValidarNumero.Name = "btnValidarNumero";
			this.btnValidarNumero.Size = new System.Drawing.Size(184, 44);
			this.btnValidarNumero.TabIndex = 2;
			this.btnValidarNumero.Text = "Validar número";
			this.btnValidarNumero.UseVisualStyleBackColor = true;
			this.btnValidarNumero.Click += new System.EventHandler(this.BtnValidarNumeroClick);
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(140, 247);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(184, 23);
			this.lblResultado.TabIndex = 3;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(484, 361);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnValidarNumero);
			this.Controls.Add(this.txtNumero);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = " Número fora da faixa esperada";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
