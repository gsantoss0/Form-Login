/*
 * Created by SharpDevelop.
 * User: Guilherme
 * Date: 20/06/2026
 * Time: 16:35
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ClubeBeneficios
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
		private System.Windows.Forms.Button btnVerficarClube;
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
			this.btnVerficarClube = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(158, 36);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(170, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Clube de benefícios";
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(56, 96);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(319, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Você não é um membro inativo? (sim/não)";
			// 
			// txtResposta
			// 
			this.txtResposta.Location = new System.Drawing.Point(56, 122);
			this.txtResposta.Name = "txtResposta";
			this.txtResposta.Size = new System.Drawing.Size(350, 26);
			this.txtResposta.TabIndex = 2;
			// 
			// btnVerficarClube
			// 
			this.btnVerficarClube.Location = new System.Drawing.Point(158, 176);
			this.btnVerficarClube.Name = "btnVerficarClube";
			this.btnVerficarClube.Size = new System.Drawing.Size(170, 53);
			this.btnVerficarClube.TabIndex = 3;
			this.btnVerficarClube.Text = "Verificar inscrição";
			this.btnVerficarClube.UseVisualStyleBackColor = true;
			this.btnVerficarClube.Click += new System.EventHandler(this.BtnVerficarClubeClick);
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(56, 270);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(350, 61);
			this.lblResultado.TabIndex = 4;
			this.lblResultado.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(484, 361);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnVerficarClube);
			this.Controls.Add(this.txtResposta);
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
			this.Text = "Clube de benefícios";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
