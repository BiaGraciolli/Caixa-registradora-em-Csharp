/* *******************************************************************
 * Colegio Técnico Antônio Teixeira Fernandes (Univap)
 * Curso Técnico em Informática - Data de Entrega: 27/08/2025
 * Autores do Projeto: Beatriz Graciolli Nascimento
 *                     Isabela Bueno Ferreira
 * Turma: 2I
 * Atividade Proposta em aula
 * Observação: 
 * 
 * Form1.cs
 * ************************************************************/     
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROJETOPVB3BIMESTRE
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private string precot = "0";
        private double totalcompra = 0;
        private double valorcaixa;

        private void buttonConfirmar_Click(object sender, EventArgs e)
        {
            string entrada = textBoxDinheiroCaixa.Text.Trim();
            if (double.TryParse(entrada, out valorcaixa))
            {
                if (valorcaixa > 0)
                {
                    textBoxDinheiroCaixa.ReadOnly = true;
                    entrada = String.Format("{0:C2}", valorcaixa);
                    textBoxDinheiroCaixa.Text = entrada;
                    labelValidar.Visible = false;
                    buttonConfirmar.Visible = false;
                    textBoxProduto.ReadOnly = false;
                    buttonProduto.Enabled = true;
                    button7.Enabled = true;
                    button8.Enabled = true;
                    button9.Enabled = true;
                    button6.Enabled = true;
                    button5.Enabled = true;
                    button4.Enabled = true;
                    button3.Enabled = true;
                    button2.Enabled = true;
                    button1calc.Enabled = true;
                    button0.Enabled = true;
                    buttonRemover.Enabled = true;
                    DateTime data = DateTime.Now;
                    string semana = data.ToString("dddd");
                    string mes = data.ToString("MMMM");
                    textBoxSaida.AppendText("---------------------------------------------------" + Environment.NewLine);
                    textBoxSaida.AppendText("LANCHONETE DELÍCIA" + Environment.NewLine);
                    textBoxSaida.AppendText("Data: " + semana + ", " + data.ToString("dd") + " de " + mes + " de " + data.ToString("yyyy") + Environment.NewLine + "Hora: " + data.ToString("HH:mm:ss"));
                    textBoxSaida.AppendText(Environment.NewLine + "---------------------------------------------------" + Environment.NewLine);
                }
            }
            else
            {
                labelValidar.Visible = true;
                labelValidar.Text = "Valor Inválido.";
            }

        }

        private void buttonProduto_Click(object sender, EventArgs e)
        {
            labelAviso.Visible = false;
            string produto = textBoxProduto.Text.Trim();
            double preco = double.Parse(precot) / 100.0;
            int x = 0;
            if (produto.Length == 0)
            {
                labelAviso.Visible = true;
                labelAviso.Text = "Não há produto registrado.";
                x = 1;
            }
            if (preco <= 0)
            {
                labelAviso.Visible = true;
                labelAviso.Text = "Não há preço registrado.";
                x = 1;
            }
            if (x == 0)
            {
                if (textBoxSaida.Text.Length == 4)
                {
                    textBoxSaida.AppendText("PRODUTOS: " + Environment.NewLine);
                }
                totalcompra += preco;
                textBoxProduto.Text = "";
                precot = "0";
                labelPreco.Text = "R$0,00";
                buttonFinalizar.Enabled = true;
                textBoxPagamento.ReadOnly = false;
                textBoxSaida.AppendText(produto + " ................. " + preco.ToString("C2") + Environment.NewLine);
            }
        }
        private void button0_Click(object sender, EventArgs e)
        {
            precot += "0";
            double preco = double.Parse(precot) / 100.0;
            labelPreco.Text = preco.ToString("C2");
        }

        private void button1calc_Click(object sender, EventArgs e)
        {
            precot += "1";
            double preco = double.Parse(precot)/ 100.0;
            labelPreco.Text = preco.ToString("C2");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            precot += "2";
            double preco = double.Parse(precot) / 100.0;
            labelPreco.Text = preco.ToString("C2");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            precot += "3";
            double preco = double.Parse(precot) / 100.0;
            labelPreco.Text = preco.ToString("C2");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            precot += "4";
            double preco = double.Parse(precot) / 100.0;
            labelPreco.Text = preco.ToString("C2");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            precot += "5";
            double preco = double.Parse(precot) / 100.0;
            labelPreco.Text = preco.ToString("C2");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            precot += "6";
            double preco = double.Parse(precot) / 100.0;
            labelPreco.Text = preco.ToString("C2");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            precot += "7";
            double preco = double.Parse(precot) / 100.0;
            labelPreco.Text = preco.ToString("C2");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            precot += "8";
            double preco = double.Parse(precot) / 100.0;
            labelPreco.Text = preco.ToString("C2");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            precot += "9";
            double preco = double.Parse(precot) / 100.0;
            labelPreco.Text = preco.ToString("C2");
        }

        private void buttonRemover_Click(object sender, EventArgs e)
        {
            if (precot.Length > 1)
            {
                precot = precot.Substring(0, precot.Length - 1);
            }
            else
            {
                precot = "0";
            }
            double preco = double.Parse(precot) / 100.0;
            labelPreco.Text = preco.ToString("C2");
        }

        private void buttonFinalizar_Click(object sender, EventArgs e)
        {
            double pagamento;
            if (double.TryParse(textBoxPagamento.Text.Trim(), out pagamento))
            {
                double troco = pagamento - totalcompra;
                if (totalcompra > pagamento)
                {
                    MessageBox.Show("Pagamento insuficiente!");

                }
                else
                {
                    buttonFinalizar.Enabled = false;
                    textBoxProduto.ReadOnly = true;
                    buttonProduto.Enabled = false;
                    button7.Enabled = false;
                    button8.Enabled = false;
                    button9.Enabled = false;
                    button6.Enabled = false;
                    button5.Enabled = false;
                    button4.Enabled = false;
                    button3.Enabled = false;
                    button2.Enabled = false;
                    button1calc.Enabled = false;
                    button0.Enabled = false;
                    buttonRemover.Enabled = false;
                    textBoxSaida.AppendText("---------------------------------------------------" + Environment.NewLine);
                    textBoxSaida.AppendText("Subtotal:................................" + totalcompra.ToString("C2") + Environment.NewLine);
                    textBoxSaida.AppendText("Valor pago:.............................." + pagamento.ToString("C2") + Environment.NewLine);
                    textBoxSaida.AppendText("Troco:..................................." + troco.ToString("C2") + Environment.NewLine);
                    textBoxSaida.AppendText(Environment.NewLine + "---------------------------------------------------");
                    textBoxSaida.AppendText("OBRIGADO PELA PREFERÊNCIA!" + Environment.NewLine);
                    textBoxSaida.AppendText( "---------------------------------------------------" + Environment.NewLine);
                    valorcaixa += pagamento;
                    valorcaixa -= troco;
                    textBoxDinheiroCaixa.Text = valorcaixa.ToString("C2");
                }
            }
            else
            {
                MessageBox.Show("Pagamento insuficiente!");
            }
        }

        private void buttonLimpar_Click(object sender, EventArgs e)
        {
            totalcompra = 0;
            precot = "0";
            textBoxProduto.Text = "";
            labelPreco.Text = "R$0,00";
            textBoxPagamento.Text = "";
            textBoxSaida.Clear();
            DateTime data = DateTime.Now;
            string semana = data.ToString("dddd");
            string mes = data.ToString("MMMM");
            textBoxSaida.AppendText("---------------------------------------------------" + Environment.NewLine);
            textBoxSaida.AppendText("LANCHONETE DELÍCIA" + Environment.NewLine);
            textBoxSaida.AppendText("Data: " + semana + ", " + data.ToString("dd") + " de " + mes + " de " + data.ToString("yyyy") + Environment.NewLine + "Hora: " + data.ToString("HH:mm:ss"));
            textBoxSaida.AppendText(Environment.NewLine + "---------------------------------------------------" + Environment.NewLine);
            textBoxProduto.ReadOnly = false;
            buttonProduto.Enabled = true;
            buttonFinalizar.Enabled = false;
            textBoxPagamento.ReadOnly = true;
            button0.Enabled = true;
            button1calc.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;
            button6.Enabled = true;
            button7.Enabled = true;
            button8.Enabled = true;
            button9.Enabled = true;
            buttonRemover.Enabled = true;
            labelValidar.Visible = false;
            labelAviso.Visible = false;
            labelAviso2.Visible = false;
        }
    }
}

