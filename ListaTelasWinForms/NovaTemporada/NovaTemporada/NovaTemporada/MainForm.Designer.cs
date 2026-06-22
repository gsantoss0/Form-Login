/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 18/06/2026
 * Time: 09:31
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace NovaTemporada
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.RadioButton rbtnNaoAssinante;
		private System.Windows.Forms.RadioButton rbtnSimAssinante;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.RadioButton rbtnNaoAssistiu;
		private System.Windows.Forms.RadioButton rbtnSimAssistiu;
		private System.Windows.Forms.Button btnVerificarAcesso;
		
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
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.rbtnSimAssinante = new System.Windows.Forms.RadioButton();
			this.rbtnNaoAssinante = new System.Windows.Forms.RadioButton();
			this.label2 = new System.Windows.Forms.Label();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.rbtnSimAssistiu = new System.Windows.Forms.RadioButton();
			this.rbtnNaoAssistiu = new System.Windows.Forms.RadioButton();
			this.btnVerificarAcesso = new System.Windows.Forms.Button();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(101, 29);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(188, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "É assinante do serviço?";
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.rbtnNaoAssinante);
			this.groupBox1.Controls.Add(this.rbtnSimAssinante);
			this.groupBox1.Location = new System.Drawing.Point(89, 55);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(200, 53);
			this.groupBox1.TabIndex = 1;
			this.groupBox1.TabStop = false;
			// 
			// rbtnSimAssinante
			// 
			this.rbtnSimAssinante.Location = new System.Drawing.Point(6, 23);
			this.rbtnSimAssinante.Name = "rbtnSimAssinante";
			this.rbtnSimAssinante.Size = new System.Drawing.Size(58, 24);
			this.rbtnSimAssinante.TabIndex = 2;
			this.rbtnSimAssinante.TabStop = true;
			this.rbtnSimAssinante.Text = "Sim";
			this.rbtnSimAssinante.UseVisualStyleBackColor = true;
			// 
			// rbtnNaoAssinante
			// 
			this.rbtnNaoAssinante.Location = new System.Drawing.Point(136, 23);
			this.rbtnNaoAssinante.Name = "rbtnNaoAssinante";
			this.rbtnNaoAssinante.Size = new System.Drawing.Size(58, 24);
			this.rbtnNaoAssinante.TabIndex = 2;
			this.rbtnNaoAssinante.TabStop = true;
			this.rbtnNaoAssinante.Text = "Não";
			this.rbtnNaoAssinante.UseVisualStyleBackColor = true;
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(79, 122);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(226, 23);
			this.label2.TabIndex = 2;
			this.label2.Text = "Assistiu à temporada anterior?";
			// 
			// groupBox2
			// 
			this.groupBox2.Controls.Add(this.rbtnNaoAssistiu);
			this.groupBox2.Controls.Add(this.rbtnSimAssistiu);
			this.groupBox2.Location = new System.Drawing.Point(89, 148);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(200, 53);
			this.groupBox2.TabIndex = 3;
			this.groupBox2.TabStop = false;
			// 
			// rbtnSimAssistiu
			// 
			this.rbtnSimAssistiu.Location = new System.Drawing.Point(6, 23);
			this.rbtnSimAssistiu.Name = "rbtnSimAssistiu";
			this.rbtnSimAssistiu.Size = new System.Drawing.Size(58, 24);
			this.rbtnSimAssistiu.TabIndex = 4;
			this.rbtnSimAssistiu.TabStop = true;
			this.rbtnSimAssistiu.Text = "Sim";
			this.rbtnSimAssistiu.UseVisualStyleBackColor = true;
			// 
			// rbtnNaoAssistiu
			// 
			this.rbtnNaoAssistiu.Location = new System.Drawing.Point(136, 23);
			this.rbtnNaoAssistiu.Name = "rbtnNaoAssistiu";
			this.rbtnNaoAssistiu.Size = new System.Drawing.Size(58, 24);
			this.rbtnNaoAssistiu.TabIndex = 4;
			this.rbtnNaoAssistiu.TabStop = true;
			this.rbtnNaoAssistiu.Text = "Não";
			this.rbtnNaoAssistiu.UseVisualStyleBackColor = true;
			// 
			// btnVerificarAcesso
			// 
			this.btnVerificarAcesso.Location = new System.Drawing.Point(89, 223);
			this.btnVerificarAcesso.Name = "btnVerificarAcesso";
			this.btnVerificarAcesso.Size = new System.Drawing.Size(200, 41);
			this.btnVerificarAcesso.TabIndex = 4;
			this.btnVerificarAcesso.Text = "Verificar acesso";
			this.btnVerificarAcesso.UseVisualStyleBackColor = true;
			this.btnVerificarAcesso.Click += new System.EventHandler(this.BtnVerificarAcessoClick);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(384, 302);
			this.Controls.Add(this.btnVerificarAcesso);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Nova temporada de streaming";
			this.groupBox1.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			this.ResumeLayout(false);

		}
	}
}
