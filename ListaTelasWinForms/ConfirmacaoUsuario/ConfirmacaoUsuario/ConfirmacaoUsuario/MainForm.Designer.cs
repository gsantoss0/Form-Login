/*
 * Created by SharpDevelop.
 * User: Guilherme
 * Date: 20/06/2026
 * Time: 16:10
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ConfirmacaoUsuario
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtNome;
		private System.Windows.Forms.Button btnVerificarUsuario;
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
			this.txtNome = new System.Windows.Forms.TextBox();
			this.btnVerificarUsuario = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(124, 35);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(232, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Reconhecimento de usuário";
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(40, 113);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(132, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Digite seu nome:";
			// 
			// txtNome
			// 
			this.txtNome.Location = new System.Drawing.Point(40, 139);
			this.txtNome.Name = "txtNome";
			this.txtNome.Size = new System.Drawing.Size(375, 26);
			this.txtNome.TabIndex = 2;
			// 
			// btnVerificarUsuario
			// 
			this.btnVerificarUsuario.Location = new System.Drawing.Point(159, 212);
			this.btnVerificarUsuario.Name = "btnVerificarUsuario";
			this.btnVerificarUsuario.Size = new System.Drawing.Size(154, 37);
			this.btnVerificarUsuario.TabIndex = 3;
			this.btnVerificarUsuario.Text = "Verificar usuário";
			this.btnVerificarUsuario.UseVisualStyleBackColor = true;
			this.btnVerificarUsuario.Click += new System.EventHandler(this.BtnVerificarUsuarioClick);
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(134, 272);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(197, 23);
			this.lblResultado.TabIndex = 4;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(484, 351);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnVerificarUsuario);
			this.Controls.Add(this.txtNome);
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
			this.Text = "Reconhecimento de usuário";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
