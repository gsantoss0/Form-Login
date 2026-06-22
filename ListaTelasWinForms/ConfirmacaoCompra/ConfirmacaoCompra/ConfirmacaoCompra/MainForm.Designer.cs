/*
 * Created by SharpDevelop.
 * User: Guilherme
 * Date: 20/06/2026
 * Time: 16:00
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ConfirmacaoCompra
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtResposta;
		private System.Windows.Forms.Button btnConfirmarCompra;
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
			this.label2 = new System.Windows.Forms.Label();
			this.txtResposta = new System.Windows.Forms.TextBox();
			this.btnConfirmarCompra = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(121, 26);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(194, 22);
			this.label1.TabIndex = 0;
			this.label1.Text = "Confirmação de compra";
			// 
			// label2
			// 
			this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(51, 98);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(282, 22);
			this.label2.TabIndex = 1;
			this.label2.Text = "Deseja comprar o produto? (sim/não)";
			// 
			// txtResposta
			// 
			this.txtResposta.Location = new System.Drawing.Point(51, 122);
			this.txtResposta.Name = "txtResposta";
			this.txtResposta.Size = new System.Drawing.Size(315, 26);
			this.txtResposta.TabIndex = 2;
			// 
			// btnConfirmarCompra
			// 
			this.btnConfirmarCompra.Location = new System.Drawing.Point(121, 189);
			this.btnConfirmarCompra.Name = "btnConfirmarCompra";
			this.btnConfirmarCompra.Size = new System.Drawing.Size(178, 38);
			this.btnConfirmarCompra.TabIndex = 3;
			this.btnConfirmarCompra.Text = "Confirmar compra";
			this.btnConfirmarCompra.UseVisualStyleBackColor = true;
			this.btnConfirmarCompra.Click += new System.EventHandler(this.BtnConfirmarCompraClick);
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(121, 255);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(178, 22);
			this.lblResultado.TabIndex = 4;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(436, 342);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnConfirmarCompra);
			this.Controls.Add(this.txtResposta);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Confirmação de compra";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
