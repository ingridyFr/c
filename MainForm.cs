/*
 * Created by SharpDevelop.
 * User: ingri
 * Date: 19/04/2025
 * Time: 15:27
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ErivaniaSalario
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void Button1Click(object sender, EventArgs e)
		{
			// coleta de dados
			
			string noemeFunc = textBox1.Text;
			float salarioBruto = float.Parse(textBox2.Text);
			float valeTrans = float.Parse(textBox3.Text);
			float percentual = float.Parse(textBox4.Text);
			float valeAdiantado = float.Parse(textBox7.Text);
			
			
			// calculo
			
			float desconto = (valeTrans * percentual) / 100;
			float salarioDesconto = (salarioBruto - desconto - valeAdiantado);
			
			// exibir resultado
			
			textBox5.Text = salarioDesconto.ToString("C");
			
			
			
		}
	}
}
