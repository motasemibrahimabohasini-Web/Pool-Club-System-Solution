using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PoolClubBusinessLayer;
using PresintationLayer;

namespace Pool_Club
{
    public partial class ctrlPoolTable : UserControl
    {
        public ctrlPoolTable()
        {
            InitializeComponent();
            btnEnd.Enabled = false; // Disable end button initially
           
        }
        public class GameEndedEventArgs : EventArgs
        {
           
            public int TableNumber { get; set; }
            public double TotalPrice { get; set; }
            public string PlayerName { get; set; }
            public double _Seconds { get; set; }

            public DateTime _Date { get; set; }
           public GameEndedEventArgs(int tableNumber, double totalPrice, string playerName , Double seconds , DateTime Date)
            {
                TableNumber = tableNumber;
                TotalPrice = totalPrice;
                PlayerName = playerName;
                this._Seconds = seconds;
                this._Date = Date;
            }
        }
        public event EventHandler<GameEndedEventArgs> OnGameEnded;

        [Category("Pool Config"),
               Description("Table Number")
               ]
        public int TableNumber { get; set; } = 1;


        [Category("Pool Config"),
               Description("Price Per Second") 
               ]
        public float PricePerSecond { get; set; } = 01;
        private string GetName(string name)
        {
            lbPlayername.Text = name;
            return name;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            
            frmName nameForm = new frmName();
            nameForm.SendName += new frmName.DataBack(GetName);
            nameForm.ShowDialog();
            timer1.Start();
            btnEnd.Enabled = true; // Enable end button when game starts
            btnStart.Enabled = false; // Disable start button to prevent multiple starts

        }
        int seconds = 0;
        int minutes = 0;
        int hours =0; 


        private void timer1_Tick(object sender, EventArgs e)
        {
            seconds++;
            if (seconds == 60)
            {
                minutes++;
                seconds = 0;
            }
            if (minutes == 60)
            {
                hours++;
                minutes = 0;
            }

            lbPlayingTime.Text = string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void ctrlPoolTable_Load(object sender, EventArgs e)
        {
            groupBox1.Text = "Table " + TableNumber.ToString();
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            string time = lbPlayingTime.Text;
            double seconds = TimeSpan.Parse(time).TotalSeconds;

            double totalPrice = seconds * PricePerSecond;
            MessageBox.Show("Total Price: " + totalPrice.ToString("C2"));
           
          
            OnGameEnded?.Invoke(this, new GameEndedEventArgs(TableNumber,totalPrice,lbPlayername.Text,seconds,DateTime.Now));

            lbPlayername.Text = "Player Name";
            lbPlayingTime.Text = "00:00:00";
            seconds = 0;
            btnStart.Enabled = true; // Re-enable start button for a new game
            btnEnd.Enabled = false; // Disable end button after the game ends
        }
    }
}
