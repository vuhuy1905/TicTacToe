using System;


namespace TicTacToe
{
    public class Game
    {
        private readonly Board _board = new Board();
        private Player _p1 = null!;
        private Player _p2 = null!;
        private Stats _stats = null!;


        public void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            _stats = StatsStore.Load();


            while (true)
            {
                Console.Clear();
                Console.WriteLine("       ==== TIC TAC TOE ====");
                Console.WriteLine("Thống kê: " + _stats);
                Console.WriteLine($"File lưu: {StatsStore.PathInfo()}\n");


                var mode = AskMode();
                SetupPlayers(mode);


                PlayOneMatch();


                Console.Write("Chơi lại? (y/n): ");
                var again = Console.ReadLine();
                if (!string.Equals(again, "y", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Tạm biệt!");
                    break;
                }
            }
        }


        private int AskMode()
        {
            while (true)
            {
                Console.WriteLine("Chọn chế độ:");
                Console.WriteLine("1) Người vs Máy");
                Console.WriteLine("2) Người vs Người");
                Console.Write("Lựa chọn: ");
                var s = Console.ReadLine();
                if (int.TryParse(s, out int m) && (m == 1 || m == 2)) return m;
                Console.WriteLine("Lựa chọn không hợp lệ.\n");
            }
        }
        private void SetupPlayers(int mode)
        {
            _board.Reset();


            var first = AskFirstPlayer();
            if (mode == 1)
            {
                if (first == 1)
                {
                    _p1 = new HumanPlayer("Bạn", Cell.X);
                    _p2 = new ComputerPlayer("Máy", Cell.O);
                }
                else
                {
                    _p1 = new ComputerPlayer("Máy", Cell.X);
                    _p2 = new HumanPlayer("Bạn", Cell.O);
                }
            }
            else
            {
                _p1 = new HumanPlayer("Người 1", first == 1 ? Cell.X : Cell.O);
                _p2 = new HumanPlayer("Người 2", first == 1 ? Cell.O : Cell.X);
            }
        }


        private int AskFirstPlayer()
        {
            while (true)
            {
                Console.Write("Ai đi trước? (1) Người/Người1, (2) Máy/Người2: ");
                var s = Console.ReadLine();
                if (int.TryParse(s, out int m) && (m == 1 || m == 2)) return m;
                Console.WriteLine("Lựa chọn không hợp lệ.\n");
            }
        }
        private void PlayOneMatch()
        {
            var current = _p1.Mark == Cell.X ? _p1 : _p2;
            var other = current == _p1 ? _p2 : _p1;


            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Lượt của {current.Name} ({current.Mark.ToChar()})");
                _board.Draw();


                (int r, int c) move;
                while (true)
                {
                    move = current.GetMove(_board);
                    if (_board.TryPlace(move.r, move.c, current.Mark, out var err)) break;
                    Console.WriteLine($"Không đặt được: {err}\n");
                }


                var winner = _board.CheckWin();
                if (winner != null)
                {
                    EndMatch((Cell)winner, current.Name);
                    return;
                }
                if (_board.IsFull())
                {
                    EndMatch(Cell.Empty, null);
                    return;
                }


                (current, other) = (other, current);
            }
        }


        private void EndMatch(Cell winner, string? winnerName)
        {
            Console.Clear();
            _board.Draw();
            _stats.GamesPlayed++;
            if (winner == Cell.X) { _stats.WinsX++; Console.WriteLine($"Kết quả: {winnerName} (X) thắng!\n"); }
            else if (winner == Cell.O) { _stats.WinsO++; Console.WriteLine($"Kết quả: {winnerName} (O) thắng!\n"); }
            else { _stats.Draws++; Console.WriteLine("Kết quả: Hoà!\n"); }


            Console.WriteLine("Thống kê mới: " + _stats + "\n");
            try
            {
                StatsStore.Save(_stats);
                Console.WriteLine("Đã lưu thống kê.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lưu thất bại: {ex.Message}");
            }
        }


        public static void Main()
        {
            try
            {
                new Game().Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Đã có lỗi không mong muốn: " + ex);
                Console.WriteLine("Nhấn Enter để thoát...");
                Console.ReadLine();
            }
        }
    }
}