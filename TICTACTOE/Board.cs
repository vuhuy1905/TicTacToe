using System;
using System.Collections.Generic;


namespace TicTacToe
{
    public enum Cell { Empty, X, O }


    public static class CellExtensions
    {
        public static char ToChar(this Cell c) => c switch
        {
            Cell.X => 'X',
            Cell.O => 'O',
            _ => ' '
        };
        public static Cell Opponent(this Cell c) => c switch
        {
            Cell.X => Cell.O,
            Cell.O => Cell.X,
            _ => Cell.Empty
        };
    }


    public class Board
    {
        private readonly Cell[,] _grid = new Cell[3, 3];


        public int Size => 3;


        public Cell this[int r, int c] => _grid[r, c]; // Indexer


        public bool IsFull()
        {
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 3; c++)
                    if (_grid[r, c] == Cell.Empty) return false;
            return true;
        }


        public void Reset()
        {
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 3; c++)
                    _grid[r, c] = Cell.Empty;
        }


        public bool TryPlace(int r, int c, Cell mark, out string? error)
        {
            error = null;
            if (r < 0 || r >= 3 || c < 0 || c >= 3)
            {
                error = "Vị trí ngoài bảng (0-2).";
                return false;
            }
            if (mark == Cell.Empty)
            {
                error = "Dấu không hợp lệ.";
                return false;
            }
            if (_grid[r, c] != Cell.Empty)
            {
                error = "Ô đã có người đánh.";
                return false;
            }
            _grid[r, c] = mark;
            return true;
        }


        public Cell? CheckWin()
        {
            for (int i = 0; i < 3; i++)
            {
                // Kiểm tra hàng ngang
                if (_grid[i, 0] != Cell.Empty && _grid[i, 0] == _grid[i, 1] && _grid[i, 1] == _grid[i, 2])
                    return _grid[i, 0];
                // Kiểm tra cột dọc
                if (_grid[0, i] != Cell.Empty && _grid[0, i] == _grid[1, i] && _grid[1, i] == _grid[2, i])
                    return _grid[0, i];
            }
            // Kiểm tra đường chéo chính và phụ
            if (_grid[1, 1] != Cell.Empty)
            {
                if (_grid[0, 0] == _grid[1, 1] && _grid[1, 1] == _grid[2, 2]) return _grid[1, 1];
                if (_grid[0, 2] == _grid[1, 1] && _grid[1, 1] == _grid[2, 0]) return _grid[1, 1];
            }
            // Không ai thắng
            return null;
        }


        public IEnumerable<(int r, int c)> EmptyCells()
        {
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 3; c++)
                    if (_grid[r, c] == Cell.Empty)
                        yield return (r, c);
        }


        public void Draw()
        {
            Console.WriteLine();
            Console.WriteLine("     0     1     2");
            for (int r = 0; r < 3; r++)
            {
                Console.Write("{0} ", r);
                for (int c = 0; c < 3; c++)
                {
                    Console.Write(" {0} ", _grid[r, c].ToChar()); //In ký tự đại diện cho ô hiện tại (X, O hoặc khoảng trắng)
                    if (c < 2) Console.Write(" | ");
                }
                Console.WriteLine();
                if (r < 2) Console.WriteLine(" -----+-----+-----");
            } 
            Console.WriteLine();
        }


        public Board Clone()
        {
            var b = new Board();
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 3; c++)
                    b._grid[r, c] = _grid[r, c];
            return b;
        }
    }
}
