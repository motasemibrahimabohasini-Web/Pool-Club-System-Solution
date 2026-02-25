using PoolClubBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pool_Club
{
    public partial class MainScreen : Form
    {
        public MainScreen()
        {
            InitializeComponent();
        }

        private void ctrlPoolTable2_OnGameEnded(object sender, ctrlPoolTable.GameEndedEventArgs e)
        {
           clsReservation reservation = new clsReservation();
            reservation.TableID = e.TableNumber;
            reservation.Amount = e.TotalPrice;
            reservation.ReserveTimeMinutes = (int)e._Seconds;
            reservation.ReserveDate = e._Date;
            if(reservation.Save())
            {
                //Turn Of the Light Of Table  number : e.TableNumber
            }
            
        }

        private void ctrlPoolTable1_OnGameEnded(object sender, ctrlPoolTable.GameEndedEventArgs e)
        {
           
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReservations reservations = new frmReservations();
            reservations.ShowDialog();
        }

        private void resToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUsersList res = new frmUsersList();
            res.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void asdToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ctrlPoolTable1_Load(object sender, EventArgs e)
        {
            
        }

        private void ctrlPoolTable6_OnGameEnded(object sender, ctrlPoolTable.GameEndedEventArgs e)
        {
            ctrlPoolTable2_OnGameEnded(sender, e);
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPeopleList people = new frmPeopleList();
            people.ShowDialog();
        }
    }
}
