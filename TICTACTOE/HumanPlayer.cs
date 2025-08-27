using System;


namespace TicTacToe
{
    public class HumanPlayer : Player
    {
        public HumanPlayer(string name, Cell mark) : base(name, mark) { }


        public override (int r, int c) GetMove(Board board)
        {
            while (true)
            {
                try
                {
                    Console.Write($"{Name} ({Mark.ToChar()}) nhập toạ độ hàng cột (vd: 0 2): ");
                    var line = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(line))
                        throw new ArgumentException("Dữ liệu trống.");
                    var parts = line.Trim().Split(new[] { ' ', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries); //	Tách chuỗi nhập thành các phần dựa trên các ký tự phân cách (space, dấu phẩy, chấm phẩy, tab).

                    if (parts.Length != 2)
                        throw new FormatException("Cần 2 số: hàng và cột.");
                    if (!int.TryParse(parts[0], out int r) || !int.TryParse(parts[1], out int c)) // Kiểm tra xem cả hai giá trị có phải là số nguyên hay không
                        throw new FormatException("Không phải số nguyên.");


                    return (r, c);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi nhập liệu: {ex.Message}. Hãy thử lại!\n");
                }
            }
        }
    }
}