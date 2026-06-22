/*
 * Created by SharpDevelop.
 * User: Guilherme
 * Date: 17/06/2026
 * Time: 21:00
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace CompraCarroNovo
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Button btnVerificarCompra;
		private System.Windows.Forms.RadioButton rbtnSimDesejo;
		private System.Windows.Forms.RadioButton rbtnNaoDesejo;
		private System.Windows.Forms.RadioButton rbtnSimDinheiro;
		private System.Windows.Forms.RadioButton rbtnNaoDinheiro;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.GroupBox groupBox2;
		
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
			this.label3 = new System.Windows.Forms.Label();
			this.btnVerificarCompra = new System.Windows.Forms.Button();
			this.rbtnSimDesejo = new System.Windows.Forms.RadioButton();
			this.rbtnNaoDesejo = new System.Windows.Forms.RadioButton();
			this.rbtnSimDinheiro = new System.Windows.Forms.RadioButton();
			this.rbtnNaoDinheiro = new System.Windows.Forms.RadioButton();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(120, 25);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(186, 24);
			this.label1.TabIndex = 0;
			this.label1.Text = "Compra de carro novo";
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(90, 85);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(233, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Deseja comprar um carro novo?";
			this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(90, 165);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(233, 23);
			this.label3.TabIndex = 4;
			this.label3.Text = "Tem dinheiro suficiente?";
			this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// btnVerificarCompra
			// 
			this.btnVerificarCompra.Location = new System.Drawing.Point(106, 238);
			this.btnVerificarCompra.Name = "btnVerificarCompra";
			this.btnVerificarCompra.Size = new System.Drawing.Size(200, 40);
			this.btnVerificarCompra.TabIndex = 7;
			this.btnVerificarCompra.Text = "Verificar compra";
			this.btnVerificarCompra.UseVisualStyleBackColor = true;
			this.btnVerificarCompra.Click += new System.EventHandler(this.BtnVerificarCompraClick);
			// 
			// rbtnSimDesejo
			// 
			this.rbtnSimDesejo.Location = new System.Drawing.Point(6, 15);
			this.rbtnSimDesejo.Name = "rbtnSimDesejo";
			this.rbtnSimDesejo.Size = new System.Drawing.Size(104, 24);
			this.rbtnSimDesejo.TabIndex = 8;
			this.rbtnSimDesejo.TabStop = true;
			this.rbtnSimDesejo.Text = "Sim";
			this.rbtnSimDesejo.UseVisualStyleBackColor = true;
			// 
			// rbtnNaoDesejo
			// 
			this.rbtnNaoDesejo.Location = new System.Drawing.Point(136, 15);
			this.rbtnNaoDesejo.Name = "rbtnNaoDesejo";
			this.rbtnNaoDesejo.Size = new System.Drawing.Size(58, 24);
			this.rbtnNaoDesejo.TabIndex = 9;
			this.rbtnNaoDesejo.TabStop = true;
			this.rbtnNaoDesejo.Text = "Não";
			this.rbtnNaoDesejo.UseVisualStyleBackColor = true;
			// 
			// rbtnSimDinheiro
			// 
			this.rbtnSimDinheiro.Location = new System.Drawing.Point(6, 13);
			this.rbtnSimDinheiro.Name = "rbtnSimDinheiro";
			this.rbtnSimDinheiro.Size = new System.Drawing.Size(57, 24);
			this.rbtnSimDinheiro.TabIndex = 10;
			this.rbtnSimDinheiro.TabStop = true;
			this.rbtnSimDinheiro.Text = "Sim";
			this.rbtnSimDinheiro.UseVisualStyleBackColor = true;
			// 
			// rbtnNaoDinheiro
			// 
			this.rbtnNaoDinheiro.Location = new System.Drawing.Point(136, 13);
			this.rbtnNaoDinheiro.Name = "rbtnNaoDinheiro";
			this.rbtnNaoDinheiro.Size = new System.Drawing.Size(58, 24);
			this.rbtnNaoDinheiro.TabIndex = 11;
			this.rbtnNaoDinheiro.TabStop = true;
			this.rbtnNaoDinheiro.Text = "Não";
			this.rbtnNaoDinheiro.UseVisualStyleBackColor = true;
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.rbtnSimDesejo);
			this.groupBox1.Controls.Add(this.rbtnNaoDesejo);
			this.groupBox1.Location = new System.Drawing.Point(106, 111);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(200, 45);
			this.groupBox1.TabIndex = 12;
			this.groupBox1.TabStop = false;
			// 
			// groupBox2
			// 
			this.groupBox2.Controls.Add(this.rbtnSimDinheiro);
			this.groupBox2.Controls.Add(this.rbtnNaoDinheiro);
			this.groupBox2.Location = new System.Drawing.Point(106, 189);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(200, 43);
			this.groupBox2.TabIndex = 13;
			this.groupBox2.TabStop = false;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(434, 311);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.btnVerificarCompra);
			this.Controls.Add(this.label3);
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
			this.Text = "Compra de carro novo";
			this.groupBox1.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			this.ResumeLayout(false);

		}
	}
}
