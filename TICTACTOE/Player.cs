namespace TicTacToe
{
    public abstract class Player
    {
        public string Name { get; }
        public Cell Mark { get; }
        protected Player(string name, Cell mark)
        {
            Name = name;
            Mark = mark;
        }
        public abstract (int r, int c) GetMove(Board board);
    }
}