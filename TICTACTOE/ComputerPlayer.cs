using System;
using System.Collections.Generic;


namespace TicTacToe
{
    public class ComputerPlayer : Player
    {
        private readonly Random _rng = new Random();
        public ComputerPlayer(string name, Cell mark) : base(name, mark) { }


        public override (int r, int c) GetMove(Board board)
        {
            foreach (var (r, c) in board.EmptyCells())
            {
                var b2 = board.Clone();
                b2.TryPlace(r, c, Mark, out _);
                if (b2.CheckWin() == Mark) return (r, c);
            }
            var opp = Mark.Opponent();
            foreach (var (r, c) in board.EmptyCells())
            {
                var b2 = board.Clone();
                b2.TryPlace(r, c, opp, out _);
                if (b2.CheckWin() == opp) return (r, c);
            }
            if (board[1, 1] == Cell.Empty) return (1, 1);
            var corners = new (int r, int c)[] { (0, 0), (0, 2), (2, 0), (2, 2) };
            foreach (var (r, c) in corners)
                if (board[r, c] == Cell.Empty) return (r, c);
            var empties = new List<(int r, int c)>(board.EmptyCells());
            return empties[_rng.Next(empties.Count)];
        }
    }
}