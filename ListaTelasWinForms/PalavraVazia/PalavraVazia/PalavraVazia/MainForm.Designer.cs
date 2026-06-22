/*
 * Created by SharpDevelop.
 * User: Guilherme
 * Date: 20/06/2026
 * Time: 16:54
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace PalavraVazia
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtPalavra;
		private System.Windows.Forms.Button btnVerificarPalavra;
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
			this.txtPalavra = new System.Windows.Forms.TextBox();
			this.btnVerificarPalavra = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(58, 106);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(154, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Digite uma palavra:";
			// 
			// txtPalavra
			// 
			this.txtPalavra.Location = new System.Drawing.Point(58, 132);
			this.txtPalavra.Name = "txtPalavra";
			this.txtPalavra.Size = new System.Drawing.Size(344, 26);
			this.txtPalavra.TabIndex = 1;
			// 
			// btnVerificarPalavra
			// 
			this.btnVerificarPalavra.Location = new System.Drawing.Point(154, 196);
			this.btnVerificarPalavra.Name = "btnVerificarPalavra";
			this.btnVerificarPalavra.Size = new System.Drawing.Size(177, 47);
			this.btnVerificarPalavra.TabIndex = 2;
			this.btnVerificarPalavra.Text = "Verificar palavra";
			this.btnVerificarPalavra.UseVisualStyleBackColor = true;
			this.btnVerificarPalavra.Click += new System.EventHandler(this.BtnVerificarPalavraClick);
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(58, 255);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(344, 51);
			this.lblResultado.TabIndex = 3;
			this.lblResultado.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(484, 361);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnVerificarPalavra);
			this.Controls.Add(this.txtPalavra);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Palavra vazia";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
