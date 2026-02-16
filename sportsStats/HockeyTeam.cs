using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sportsStats
{
    internal class HockeyTeam
    {
        // variables or ... properties. shall i say.
        public int TeamID { get; set; }
        public string Name { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int Ties { get; set; }

        public HockeyTeam(int teamID, string name, int wins, int losses, int ties)
        {
            TeamID = teamID;
            Name = name;
            Wins = wins;
            Losses = losses;
            Ties = ties;
        }

        public string Record
        {
            get { return $"{Wins}-{Losses}-{Ties}"; }
        }

    }
}
