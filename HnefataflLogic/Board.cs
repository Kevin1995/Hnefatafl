using System;
using System.Collections.Generic;
using System.Text;

namespace HnefataflLogic
{
    public class Board
    {
        private readonly Piece[,] pieces = new Piece[11, 11];

        public Piece this[int row, int col]
        {
            get { return pieces[row, col]; }
            set { pieces[row, col] = value; }
        }

        public Piece this[Position pos]
        {
            get { return this[pos.Row, pos.Column]; }
            set { this[pos.Row, pos.Column] = value; }
        }

        public static Board Initial()
        {
            Board board = new Board();
            board.AddStartPieces();
            return board;
        }
        private void AddStartPieces()
        {
            // Attackers  
            this[0, 3] = new Rook(Player.Attacker);
            this[0, 4] = new Rook(Player.Attacker);
            this[0, 5] = new Rook(Player.Attacker);
            this[0, 6] = new Rook(Player.Attacker);
            this[0, 7] = new Rook(Player.Attacker);
            this[1, 5] = new Rook(Player.Attacker);

            this[10, 3] = new Rook(Player.Attacker);
            this[10, 4] = new Rook(Player.Attacker);
            this[10, 5] = new Rook(Player.Attacker);
            this[10, 6] = new Rook(Player.Attacker);
            this[10, 7] = new Rook(Player.Attacker);
            this[9, 5] = new Rook(Player.Attacker);

            this[3, 0] = new Rook(Player.Attacker);
            this[4, 0] = new Rook(Player.Attacker);
            this[5, 0] = new Rook(Player.Attacker);
            this[6, 0] = new Rook(Player.Attacker);
            this[7, 0] = new Rook(Player.Attacker);
            this[5, 1] = new Rook(Player.Attacker);

            this[3, 10] = new Rook(Player.Attacker);
            this[4, 10] = new Rook(Player.Attacker);
            this[5, 10] = new Rook(Player.Attacker);
            this[6, 10] = new Rook(Player.Attacker);
            this[7, 10] = new Rook(Player.Attacker);
            this[5, 9] = new Rook(Player.Attacker);

            // Defenders
            this[5, 5] = new King(Player.Defender);

            this[5, 3] = new Rook(Player.Defender);
            this[5, 4] = new Rook(Player.Defender);
            this[5, 6] = new Rook(Player.Defender);
            this[5, 7] = new Rook(Player.Defender);

            this[3, 5] = new Rook(Player.Defender);
            this[4, 5] = new Rook(Player.Defender);
            this[6, 5] = new Rook(Player.Defender);
            this[7, 5] = new Rook(Player.Defender);

            this[4, 4] = new Rook(Player.Defender);
            this[4, 6] = new Rook(Player.Defender);
            this[6, 4] = new Rook(Player.Defender);
            this[6, 6] = new Rook(Player.Defender);
        }

        public static bool IsInside(Position pos)
        {
            return pos.Row >=0 && pos.Row < 11 && pos.Column >=0 && pos.Column < 11;
        }

        public bool IsEmpty(Position pos)
        {
            return this[pos] == null;
        }
    }
}
