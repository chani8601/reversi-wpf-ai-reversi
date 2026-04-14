using System;

public class Game
{
    private Board board;

    public Game()
    {
        board = new Board();
    }

    public void Start()
    {
        while (true)
        {
            Console.Clear();
            board.Print();

            Console.WriteLine("You are X | AI is O");

            // תור שחקן
            if (board.HasAnyValidMove('X'))
            {
                Console.Write("Enter row col: ");
                string[] input = Console.ReadLine().Split();

                int r = int.Parse(input[0]);
                int c = int.Parse(input[1]);

                if (!board.MakeMove(r, c, 'X'))
                {
                    Console.WriteLine("Invalid move");
                    Console.ReadKey();
                    continue;
                }
                board.Print();
                Console.ReadKey();
            }

            // תור AI
            if (board.HasAnyValidMove('O'))
            {
                var best = GetBestMove('O', 3);

                if (best.Item1 != -1)
                {
                    board.MakeMove(best.Item1, best.Item2, 'O');
                    Console.WriteLine($"AI played: {best.Item1},{best.Item2}");
                }

                board.Print();
                Console.ReadKey();
            }

            if (!board.HasAnyValidMove('X') && !board.HasAnyValidMove('O'))
            {
                Console.Clear();
                board.Print();
                Console.WriteLine("Game Over");
                Console.WriteLine(board.GetScore());
                break;
            }
        }
    }

    private (int, int) GetBestMove(char player, int depth)
    {
        var moves = board.GetValidMoves(player);

        if (moves.Count == 0)
            return (-1, -1);

        int bestScore = int.MinValue;
        (int, int) bestMove = moves[0];

        foreach (var move in moves)
        {
            Board copy = board.Clone();
            copy.MakeMove(move.Item1, move.Item2, player);

            int score = Minimax(copy, depth - 1, false);

            if (score > bestScore)
            {
                bestScore = score;
                bestMove = move;
            }
        }

        return bestMove;
    }

    private int Minimax(Board b, int depth, bool isMax)
    {
        if (depth == 0 || b.IsGameOver())
            return Evaluate(b);

        char player = isMax ? 'O' : 'X';

        var moves = b.GetValidMoves(player);

        if (moves.Count == 0)
            return Evaluate(b);

        int best = isMax ? int.MinValue : int.MaxValue;

        foreach (var m in moves)
        {
            Board copy = b.Clone();
            copy.MakeMove(m.Item1, m.Item2, player);

            int score = Minimax(copy, depth - 1, !isMax);

            if (isMax)
                best = Math.Max(best, score);
            else
                best = Math.Min(best, score);
        }

        return best;
    }

    private int Evaluate(Board b)
    {
        var score = b.GetScore();
        return score.Item2 - score.Item1; // O - X
    }
}