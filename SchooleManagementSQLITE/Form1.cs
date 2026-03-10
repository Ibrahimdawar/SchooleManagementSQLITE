using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SchooleManagementSQLITE
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}

		private void Form1_Load(object sender, EventArgs e)
		{

		}

		private void btnLogin_Click(object sender, EventArgs e)
		{
			if (txtUsername.Text == "" || txtPassword.Text == "")
			{
				MessageBox.Show("Please enter UserName and Password");
				return;
			
			}

			if (txtUsername.Text == "Ibrahim" && txtPassword.Text == "12345")
			{
				Dashboard dashboard = new Dashboard();
				dashboard.Show();
				this.Hide();
			}
			else
			{
				MessageBox.Show("Invalid Login");
			}
		}
	}
	}

