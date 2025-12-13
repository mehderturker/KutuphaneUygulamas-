using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KutuphaneUygulaması
{
    public partial class LoginScreen: Form
    {
        public LoginScreen()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            SignUpScreen signUpScreen = new SignUpScreen();
            signUpScreen.Show();

            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LibraryScreen libraryScreen = new LibraryScreen();
            libraryScreen.Show();

            this.Hide();
        }
    }
}
