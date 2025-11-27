
namespace PROJETOPVB3BIMESTRE
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxDinheiroCaixa = new System.Windows.Forms.TextBox();
            this.buttonConfirmar = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxProduto = new System.Windows.Forms.TextBox();
            this.labelPreco = new System.Windows.Forms.Label();
            this.button1calc = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button0 = new System.Windows.Forms.Button();
            this.buttonRemover = new System.Windows.Forms.Button();
            this.buttonProduto = new System.Windows.Forms.Button();
            this.labelValidar = new System.Windows.Forms.Label();
            this.labelAviso = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxPagamento = new System.Windows.Forms.TextBox();
            this.buttonFinalizar = new System.Windows.Forms.Button();
            this.labelAviso2 = new System.Windows.Forms.Label();
            this.textBoxSaida = new System.Windows.Forms.TextBox();
            this.buttonLimpar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(168, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "Dinheiro do caixa:";
            // 
            // textBoxDinheiroCaixa
            // 
            this.textBoxDinheiroCaixa.Location = new System.Drawing.Point(184, 5);
            this.textBoxDinheiroCaixa.Name = "textBoxDinheiroCaixa";
            this.textBoxDinheiroCaixa.Size = new System.Drawing.Size(127, 23);
            this.textBoxDinheiroCaixa.TabIndex = 1;
            // 
            // buttonConfirmar
            // 
            this.buttonConfirmar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonConfirmar.Location = new System.Drawing.Point(317, 4);
            this.buttonConfirmar.Name = "buttonConfirmar";
            this.buttonConfirmar.Size = new System.Drawing.Size(129, 27);
            this.buttonConfirmar.TabIndex = 2;
            this.buttonConfirmar.Text = "Confirmar";
            this.buttonConfirmar.UseVisualStyleBackColor = true;
            this.buttonConfirmar.Click += new System.EventHandler(this.buttonConfirmar_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(0, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 28);
            this.label2.TabIndex = 3;
            this.label2.Text = "Produto:";
            // 
            // textBoxProduto
            // 
            this.textBoxProduto.Location = new System.Drawing.Point(0, 88);
            this.textBoxProduto.Name = "textBoxProduto";
            this.textBoxProduto.ReadOnly = true;
            this.textBoxProduto.Size = new System.Drawing.Size(434, 23);
            this.textBoxProduto.TabIndex = 4;
            // 
            // labelPreco
            // 
            this.labelPreco.AutoSize = true;
            this.labelPreco.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelPreco.Location = new System.Drawing.Point(169, 133);
            this.labelPreco.Name = "labelPreco";
            this.labelPreco.Size = new System.Drawing.Size(77, 28);
            this.labelPreco.TabIndex = 5;
            this.labelPreco.Text = "R$ 0,00";
            // 
            // button1calc
            // 
            this.button1calc.Enabled = false;
            this.button1calc.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.button1calc.Location = new System.Drawing.Point(116, 299);
            this.button1calc.Name = "button1calc";
            this.button1calc.Size = new System.Drawing.Size(62, 56);
            this.button1calc.TabIndex = 6;
            this.button1calc.Text = "1";
            this.button1calc.UseVisualStyleBackColor = true;
            this.button1calc.Click += new System.EventHandler(this.button1calc_Click);
            // 
            // button2
            // 
            this.button2.Enabled = false;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.button2.Location = new System.Drawing.Point(184, 299);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(62, 56);
            this.button2.TabIndex = 7;
            this.button2.Text = "2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Enabled = false;
            this.button3.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.button3.Location = new System.Drawing.Point(252, 299);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(62, 56);
            this.button3.TabIndex = 8;
            this.button3.Text = "3";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Enabled = false;
            this.button4.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.button4.Location = new System.Drawing.Point(116, 237);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(62, 56);
            this.button4.TabIndex = 9;
            this.button4.Text = "4";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Enabled = false;
            this.button5.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.button5.Location = new System.Drawing.Point(184, 237);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(62, 56);
            this.button5.TabIndex = 10;
            this.button5.Text = "5";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button6
            // 
            this.button6.Enabled = false;
            this.button6.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.button6.Location = new System.Drawing.Point(252, 237);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(62, 56);
            this.button6.TabIndex = 11;
            this.button6.Text = "6";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // button7
            // 
            this.button7.Enabled = false;
            this.button7.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.button7.Location = new System.Drawing.Point(116, 175);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(62, 56);
            this.button7.TabIndex = 12;
            this.button7.Text = "7";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // button8
            // 
            this.button8.Enabled = false;
            this.button8.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.button8.Location = new System.Drawing.Point(184, 175);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(62, 56);
            this.button8.TabIndex = 13;
            this.button8.Text = "8";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // button9
            // 
            this.button9.Enabled = false;
            this.button9.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.button9.Location = new System.Drawing.Point(252, 175);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(62, 56);
            this.button9.TabIndex = 14;
            this.button9.Text = "9";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // button0
            // 
            this.button0.Enabled = false;
            this.button0.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.button0.Location = new System.Drawing.Point(116, 361);
            this.button0.Name = "button0";
            this.button0.Size = new System.Drawing.Size(62, 56);
            this.button0.TabIndex = 15;
            this.button0.Text = "0";
            this.button0.UseVisualStyleBackColor = true;
            this.button0.Click += new System.EventHandler(this.button0_Click);
            // 
            // buttonRemover
            // 
            this.buttonRemover.Enabled = false;
            this.buttonRemover.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonRemover.Location = new System.Drawing.Point(184, 361);
            this.buttonRemover.Name = "buttonRemover";
            this.buttonRemover.Size = new System.Drawing.Size(130, 56);
            this.buttonRemover.TabIndex = 16;
            this.buttonRemover.Text = "Remover";
            this.buttonRemover.UseVisualStyleBackColor = true;
            this.buttonRemover.Click += new System.EventHandler(this.buttonRemover_Click);
            // 
            // buttonProduto
            // 
            this.buttonProduto.Enabled = false;
            this.buttonProduto.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonProduto.Location = new System.Drawing.Point(14, 471);
            this.buttonProduto.Name = "buttonProduto";
            this.buttonProduto.Size = new System.Drawing.Size(420, 42);
            this.buttonProduto.TabIndex = 17;
            this.buttonProduto.Text = "Adicionar produto";
            this.buttonProduto.UseVisualStyleBackColor = true;
            this.buttonProduto.Click += new System.EventHandler(this.buttonProduto_Click);
            // 
            // labelValidar
            // 
            this.labelValidar.AutoSize = true;
            this.labelValidar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelValidar.Location = new System.Drawing.Point(452, 7);
            this.labelValidar.Name = "labelValidar";
            this.labelValidar.Size = new System.Drawing.Size(90, 21);
            this.labelValidar.TabIndex = 18;
            this.labelValidar.Text = "                    ";
            // 
            // labelAviso
            // 
            this.labelAviso.AutoSize = true;
            this.labelAviso.Location = new System.Drawing.Point(18, 437);
            this.labelAviso.Name = "labelAviso";
            this.labelAviso.Size = new System.Drawing.Size(70, 15);
            this.labelAviso.TabIndex = 19;
            this.labelAviso.Text = "                     ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(530, 237);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(206, 28);
            this.label4.TabIndex = 20;
            this.label4.Text = "Pagamento do cliente:";
            // 
            // textBoxPagamento
            // 
            this.textBoxPagamento.Location = new System.Drawing.Point(530, 270);
            this.textBoxPagamento.Name = "textBoxPagamento";
            this.textBoxPagamento.ReadOnly = true;
            this.textBoxPagamento.Size = new System.Drawing.Size(206, 23);
            this.textBoxPagamento.TabIndex = 21;
            // 
            // buttonFinalizar
            // 
            this.buttonFinalizar.Enabled = false;
            this.buttonFinalizar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonFinalizar.Location = new System.Drawing.Point(530, 299);
            this.buttonFinalizar.Name = "buttonFinalizar";
            this.buttonFinalizar.Size = new System.Drawing.Size(206, 40);
            this.buttonFinalizar.TabIndex = 22;
            this.buttonFinalizar.Text = "Finalizar compra";
            this.buttonFinalizar.UseVisualStyleBackColor = true;
            this.buttonFinalizar.Click += new System.EventHandler(this.buttonFinalizar_Click);
            // 
            // labelAviso2
            // 
            this.labelAviso2.AutoSize = true;
            this.labelAviso2.Location = new System.Drawing.Point(603, 351);
            this.labelAviso2.Name = "labelAviso2";
            this.labelAviso2.Size = new System.Drawing.Size(46, 15);
            this.labelAviso2.TabIndex = 23;
            this.labelAviso2.Text = "             ";
            // 
            // textBoxSaida
            // 
            this.textBoxSaida.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.textBoxSaida.Location = new System.Drawing.Point(819, 133);
            this.textBoxSaida.Multiline = true;
            this.textBoxSaida.Name = "textBoxSaida";
            this.textBoxSaida.ReadOnly = true;
            this.textBoxSaida.Size = new System.Drawing.Size(429, 468);
            this.textBoxSaida.TabIndex = 24;
            // 
            // buttonLimpar
            // 
            this.buttonLimpar.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.buttonLimpar.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonLimpar.Location = new System.Drawing.Point(928, 36);
            this.buttonLimpar.Name = "buttonLimpar";
            this.buttonLimpar.Size = new System.Drawing.Size(232, 70);
            this.buttonLimpar.TabIndex = 25;
            this.buttonLimpar.Text = "Limpar/Nova venda";
            this.buttonLimpar.UseVisualStyleBackColor = false;
            this.buttonLimpar.Click += new System.EventHandler(this.buttonLimpar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.ClientSize = new System.Drawing.Size(1295, 639);
            this.Controls.Add(this.buttonLimpar);
            this.Controls.Add(this.textBoxSaida);
            this.Controls.Add(this.labelAviso2);
            this.Controls.Add(this.buttonFinalizar);
            this.Controls.Add(this.textBoxPagamento);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.labelAviso);
            this.Controls.Add(this.labelValidar);
            this.Controls.Add(this.buttonProduto);
            this.Controls.Add(this.buttonRemover);
            this.Controls.Add(this.button0);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1calc);
            this.Controls.Add(this.labelPreco);
            this.Controls.Add(this.textBoxProduto);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonConfirmar);
            this.Controls.Add(this.textBoxDinheiroCaixa);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxDinheiroCaixa;
        private System.Windows.Forms.Button buttonConfirmar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxProduto;
        private System.Windows.Forms.Label labelPreco;
        private System.Windows.Forms.Button button1calc;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button0;
        private System.Windows.Forms.Button buttonRemover;
        private System.Windows.Forms.Button buttonProduto;
        private System.Windows.Forms.Label labelValidar;
        private System.Windows.Forms.Label labelAviso;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxPagamento;
        private System.Windows.Forms.Button buttonFinalizar;
        private System.Windows.Forms.Label labelAviso2;
        private System.Windows.Forms.TextBox textBoxSaida;
        private System.Windows.Forms.Button buttonLimpar;
    }
}

