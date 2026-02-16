using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sportsStats
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool isHockeySelected()
        {
            return hockeyButton.Checked;
        }

        private void teamsButton_Click(object sender, EventArgs e)
        {
            if (isHockeySelected())
            {
                contentPanel.Controls.Clear();
                TeamsHockeyControl newHockeyTeams = new TeamsHockeyControl();
                newHockeyTeams.Dock = DockStyle.Fill;
                contentPanel.Controls.Add(newHockeyTeams);
            }
            else
            {
                // show soccer teams
            }
        }

        private void playersButton_Click(object sender, EventArgs e)
        {
            if (isHockeySelected())
            {
                contentPanel.Controls.Clear();
                PlayersHockeyControl newHockeyPlayers = new PlayersHockeyControl();
                newHockeyPlayers.Dock = DockStyle.Fill;
                contentPanel.Controls.Add(newHockeyPlayers);
            }
            else
            {
                // show soccer players
            }
        }

        private void statsButton_Click(object sender, EventArgs e)
        {
            if (isHockeySelected())
            {
                // show hockey stats
            }
            else
            {
                // show soccer stats
            }
        }

        private void scheduleButton_Click(object sender, EventArgs e)
        {
            if (isHockeySelected())
            {
                // show hockey schedule
            }
            else
            {
                // show soccer schedule
            }
        }
    }
}
