/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 23/06/2026
 * Time: 08:19
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace EquacaoSegundoGrauPOO
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtA;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox txtB;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox txtC;
		private System.Windows.Forms.Button btnCalcularRaizes;
		private System.Windows.Forms.Label lblRaizes;
		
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
			this.txtA = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.txtB = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.txtC = new System.Windows.Forms.TextBox();
			this.btnCalcularRaizes = new System.Windows.Forms.Button();
			this.lblRaizes = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(77, 22);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(221, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Equação de segundo grau";
			this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(27, 68);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(100, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Valor de a:";
			// 
			// txtA
			// 
			this.txtA.Location = new System.Drawing.Point(108, 65);
			this.txtA.Name = "txtA";
			this.txtA.Size = new System.Drawing.Size(233, 26);
			this.txtA.TabIndex = 2;
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(27, 109);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(100, 23);
			this.label3.TabIndex = 3;
			this.label3.Text = "Valor de b:";
			// 
			// txtB
			// 
			this.txtB.Location = new System.Drawing.Point(108, 106);
			this.txtB.Name = "txtB";
			this.txtB.Size = new System.Drawing.Size(233, 26);
			this.txtB.TabIndex = 4;
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(27, 149);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(100, 23);
			this.label4.TabIndex = 5;
			this.label4.Text = "Valor de a:";
			// 
			// txtC
			// 
			this.txtC.Location = new System.Drawing.Point(108, 146);
			this.txtC.Name = "txtC";
			this.txtC.Size = new System.Drawing.Size(233, 26);
			this.txtC.TabIndex = 6;
			// 
			// btnCalcularRaizes
			// 
			this.btnCalcularRaizes.Location = new System.Drawing.Point(108, 178);
			this.btnCalcularRaizes.Name = "btnCalcularRaizes";
			this.btnCalcularRaizes.Size = new System.Drawing.Size(233, 27);
			this.btnCalcularRaizes.TabIndex = 7;
			this.btnCalcularRaizes.Text = "Calcular raízes";
			this.btnCalcularRaizes.UseVisualStyleBackColor = true;
			this.btnCalcularRaizes.Click += new System.EventHandler(this.BtnCalcularRaizesClick);
			// 
			// lblRaizes
			// 
			this.lblRaizes.Location = new System.Drawing.Point(27, 219);
			this.lblRaizes.Name = "lblRaizes";
			this.lblRaizes.Size = new System.Drawing.Size(314, 23);
			this.lblRaizes.TabIndex = 8;
			this.lblRaizes.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(384, 261);
			this.Controls.Add(this.lblRaizes);
			this.Controls.Add(this.btnCalcularRaizes);
			this.Controls.Add(this.txtC);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.txtB);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.txtA);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Equação de segundo grau";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
