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
    public partial class LibraryScreen: Form
    {
        public LibraryScreen()
        {
            InitializeComponent();
        }

        private void ProfileScreenButton_Click(object sender, EventArgs e)
        {
            ProfileScreen profile = new ProfileScreen();
            profile.Show();

            this.Hide();
        }

        private void BookTransactionsButton_Click(object sender, EventArgs e)
        {
            BookTransactionScreen bookTransactionScreen = new BookTransactionScreen();
            bookTransactionScreen.Show();

            this.Hide();
        }

        private void ReservationScreenButton_Click(object sender, EventArgs e)
        {
            ReservationScreen reservationScreen = new ReservationScreen();
            reservationScreen.Show();

            this.Hide();
        }

        private void LogScreenButton_Click(object sender, EventArgs e)
        {
            LogScreen logScreen = new LogScreen();
            logScreen.Show();

            this.Hide();
        }

        private void StatScreenButton_Click(object sender, EventArgs e)
        {
            StatScreen statScreen = new StatScreen();
            statScreen.Show();

            this.Hide();
        }

        private void BookRecommendButton_Click(object sender, EventArgs e)
        {
            BookRecommendScreen bookrecommendscreen = new BookRecommendScreen();
            bookrecommendscreen.Show();

            this.Hide();
        }
    }
}
