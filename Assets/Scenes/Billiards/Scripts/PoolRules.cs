using Assets.Scenes.Billiards.Scripts;
using System.Collections.Generic;
using UnityEngine;


namespace Assets.Scenes.Billiards.Scripts
{
    // Simplified 8-ball for two players.
    public sealed class PoolRules
    {
        public bool   BallInHand { get; set; }
        public bool   Break      { get; private set; } = true;
        public int    Current    { get; private set; }
        public string Message    { get; private set; } = "Player  1  to  Break";
        public int    Winner     { get; private set; } = -1;
        public int[]  RacksWon   = new int[2];  // Racks won by each player in the match

        // 0 = open table, 1 = solids, 2 = stripes
        private readonly int[] _groups = new int[2];
        private readonly int[] _shots  = new int[2];



        public PoolRules(int firstPlayer = 0)
        {
            Current = firstPlayer;
            Message = $"Player  {firstPlayer + 1}  to  Break";

        }   // PoolRules()



        public void   CountShot()             => _shots[Current]++;

        public int    Group(int player)       => _groups[player];

        public static int GroupOf(int number) => (number == 0 || number == 8) ? 0 : number < 8 ? 1 : 2;

        public string GroupName(int player)   => _groups[player] == 1 ? " SOLIDS" : _groups[player] == 2 ? " STRIPES" : " OPEN";

        public int    Shots(int player)       => _shots[player];


        public int Remaining(PoolPhysics table, int player)
        {
            int count = 0;

            foreach (Ball b in table.Balls)
            {
                if (_groups[player] != 0 && !b.Potted && GroupOf(b.Number) == _groups[player])
                {
                    count++;
                }
            }

            return count;

        }   // Remaining()


        public void Resolve(PoolPhysics table)
        {
            List<int> potted = table.PottedThisShot;

            int first   = table.FirstHit;
            int me      = Current;
            int mine    = _groups[me];
            int other   = 1 - me;
            int ownLeft = 0;

            foreach (Ball b in table.Balls)
            {
                if (mine != 0 && GroupOf(b.Number) == mine && (!b.Potted || potted.Contains(b.Number)))
                {
                    ownLeft++;
                }
            }

            bool onEight = (mine != 0) && (ownLeft == 0);

            string foul = null;

            if (potted.Contains(0))
            {
                foul = " Cue  ball  scratched";
            }
            else if (first < 0)
            {
                foul = " No  ball  hit";
            }
            else if (onEight && first != 8)
            {
                foul = " Must  hit  the  8  ball  first";
            }
            else if (!onEight && mine != 0 && GroupOf(first) != mine)
            {
                foul = " Wrong  ball  hit  first";
            }
            else if (mine == 0 && !Break && first == 8)
            {
                foul = " 8  ball  hit  first  on  an  open  table";
            }

            if (potted.Contains(8))
            {
                if (!Break)
                {
                    Winner  = (onEight && foul == null) ? me : other;
                    Message = (Winner == me) ? "The  8  ball  was  potted  cleanly"
                            : (foul != null) ? $"8  ball  potted  on  a  foul.  {foul}"
                            : "8  ball  potted  too  early";

                    return;
                }

                Respot(table, 8);
            }

            bool keepTurn = false;

            foreach (int number in potted)
            {
                int group = GroupOf(number);

                if (group == 0 || foul != null)
                {
                    continue;
                }

                if (_groups[me] == 0 && !Break)
                {
                    _groups[me]    = group;
                    _groups[other] = 3 - group;
                }

                if (_groups[me] == 0 || _groups[me] == group)
                {
                    keepTurn = true;
                }
            }

            Break = false;

            if (foul != null)
            {
                BallInHand = true;
                Current    = other;

                Respot(table, 0);
                Message = $"{foul}.\nPlayer  {Current + 1}  has  ball  in  hand.    Click  to  place";

                return;
            }

            if (!keepTurn)
            {
                Current = other;
            }

            Message = $"Player  {Current + 1}  " + (keepTurn ? " shoots  again" : "  to  shoot");

        }   // Resolve()


        static void Respot(PoolPhysics table, int number)
        {
            if (!table.Balls[number].Potted && number != 0)
            {
                return;
            }

            float   side = (number == 0) ? -1.0f : 1.0f;
            Vector2 spot = new(PoolPhysics.HalfLength * 0.5f * side, 0.0f);

            for (int i = 0; i < 40 && !table.IsFree(spot, number); i++)
            {
                spot.x += PoolPhysics.Radius * 0.5f * side;
            }

            table.Place(number, spot);

        }   // Respot()


    }   // class PoolRules

}   // namespace Assets.Scenes.Billiards.Editor
