using System;
public class Position
{
    public int Row { get;set; }
    public int Col { get;set; }
    public static Position FromNotation(string notation)
    {
        char colChar = char.ToLower(notation[0]);
        char rowChar = notation[1];
        int col = colChar - 'a';
        int row = 8 - (rowChar - '0');
        return new Position { Col = col, Row = row };
    }
}
public abstract class Piece
{
    public string Color { get; set; }
    public abstract bool ValidMove(Position start,Position end);
}
public class Pawn : Piece
{
    public override bool ValidMove(Position start,Position end)
    {
        int dir = Color == "w" ? -1 : 1;
        int startRow = Color == "w" ? 6 : 1;
        if (start.Col == end.Col && start.Row + dir == end.Row)
            return true;
        if (start.Col == end.Col && start.Row == startRow && start.Row + 2 * dir == end.Row)
            return true;
        if (Math.Abs(start.Col - end.Col) == 1 && start.Row + dir == end.Row)
            return true;
        return false;
    }
}
public class Rook : Piece
{
    public override bool ValidMove(Position start,Position end)
    {
        return start.Row == end.Row || start.Col == end.Col;
    }
}
public class Knight : Piece
{
    public override bool ValidMove(Position start,Position end)
    {
        int kRow = Math.Abs(start.Row - end.Row);
        int kCol = Math.Abs(start.Col - end.Col);
        return (kRow == 2 && kCol == 1) || (kRow == 1 && kCol == 2);
    }
}
public class Bishop : Piece
{
    public override bool ValidMove(Position start,Position end)
    {
        return Math.Abs(start.Row - end.Row) == Math.Abs(start.Col - end.Col);
    }
}
public class Queen : Piece
{
    public override bool ValidMove(Position start,Position end)
    {
        bool straight = start.Row == end.Row || start.Col == end.Col;
        bool diagonal = Math.Abs(start.Row - end.Row) == Math.Abs(start.Col - end.Col);
        return straight || diagonal;
    }
}
public class King : Piece
{
    public override bool ValidMove(Position start,Position end)
    {
        int kRow = Math.Abs(start.Row - end.Row);
        int kCol = Math.Abs(start.Col - end.Col);
        return kRow <= 1 && kCol <= 1;
    }
}
public class Programm
{
    public static void Main()
    {
        Console.Write("Фигура (1-пешка, 2-ладья, 3-конь, 4-слон, 5-ферзь, 6-король): ");
        string choice = Console.ReadLine();
        Console.Write("цвет (w/b): ");
        string color = Console.ReadLine();
        Console.Write("Откуда? (например, e3) ");
        Position start = Position.FromNotation(Console.ReadLine());
        Console.Write("Куда? (например, d5) ");
        Position end = Position.FromNotation(Console.ReadLine());
        Piece piece = choice switch
        {
            "1" => new Pawn { Color = color },
            "2" => new Rook { Color = color },
            "3" => new Knight { Color = color },
            "4" => new Bishop { Color = color },
            "5" => new Queen { Color = color },
            "6" => new King { Color = color },
            _ => null
        };
        bool valid = piece?.ValidMove(start, end) ?? false;
        Console.WriteLine(valid ? "Валидный ход!" : "Невалидный ход(");
    }
}