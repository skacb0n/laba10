using Xunit;
namespace ChessTests;
public class ChessTests
{
    //позиция
    [Theory]
    [InlineData("a1", 0, 7)]
    [InlineData("h8", 7, 0)]
    [InlineData("e4", 4, 4)]
    [InlineData("a8", 0, 0)]
    [InlineData("h1", 7, 7)]
    [InlineData("a8", 0, 0)]
    [InlineData("e5", 4, 3)]
    [InlineData("b2", 1, 6)]
    [InlineData("c3", 2, 5)]
    [InlineData("d4", 3, 4)]
    [InlineData("f6", 5, 2)]
    [InlineData("g7", 6, 1)]
    public void Posiion_FromNotation_Works(string notation, int expectedCol, int expectedRow)
    {
        var pos = Position.FromNotation(notation);
        Assert.Equal(expectedCol, pos.Col);
        Assert.Equal(expectedRow, pos.Row);
    }
    //пешка
    [Theory]
    [InlineData("w", "e2", "e4", true)]
    [InlineData("w", "e2", "e3", true)]
    [InlineData("w", "e4", "e5", true)]
    [InlineData("w", "e2", "d3", true)]
    [InlineData("b", "a7", "b6", true)]
    [InlineData("b", "a7", "a5", true)]
    [InlineData("b", "a2", "b1", true)]
    [InlineData("b", "a2", "a1", true)]
    [InlineData("w", "e2", "d4", false)]
    [InlineData("b", "e7", "d5", false)]
    public void Pawn_ValidMove_ReturnsExpected(string color, string from, string to, bool expected)
    {
        var pawn = new Pawn { Color = color };
        var start = Position.FromNotation(from);
        var end = Position.FromNotation(to);
        var result = pawn.ValidMove(start, end);
        Assert.Equal(expected, result);
    }
    //ладья
    [Theory]
    [InlineData("a1", "a8", true)]
    [InlineData("a1", "h1", true)]
    [InlineData("a1", "h8", false)]
    [InlineData("e4", "e8", true)]
    [InlineData("h8", "a1", false)]
    [InlineData("a8", "h8", true)]
    [InlineData("a8", "a1", true)]
    [InlineData("d4", "d8", true)]
    [InlineData("d4", "a4", true)]
    [InlineData("d4", "h8", false)]
    [InlineData("d4", "d4", true)]
    [InlineData("a1", "b1", true)]
    [InlineData("a1", "a2", true)]
    public void Rook_ValidMove_ReturnsExpected(string from, string to, bool expected)
    {
        var rook = new Rook { Color = "w" };
        var start = Position.FromNotation(from);
        var end = Position.FromNotation(to);
        var result = rook.ValidMove(start, end);
        Assert.Equal(expected, result);
    }
    //конь
    [Theory]
    [InlineData("g1", "f3", true)]
    [InlineData("g1", "h3", true)]
    [InlineData("g1", "e2", true)]
    [InlineData("g1", "g3", false)]
    [InlineData("b1", "c3", true)]
    [InlineData("d4", "b3", true)]
    [InlineData("d4", "b5", true)]
    [InlineData("d4", "c2", true)]
    [InlineData("d4", "c6", true)]
    [InlineData("d4", "e2", true)]
    [InlineData("a1", "a3", false)]
    [InlineData("h8", "f7", true)]
    [InlineData("h8", "g6", true)]
    [InlineData("h8", "h6", false)]
    [InlineData("g1", "e3", false)]
    [InlineData("g1", "f2", false)]
    [InlineData("b1", "d2", false)]
    public void Knight_ValidMove_ReturnsExpected(string from, string to, bool expected)
    {
        var knight = new Knight { Color = "w" };
        var start = Position.FromNotation(from);
        var end = Position.FromNotation(to);
        var result = knight.ValidMove(start, end);
        Assert.Equal(expected, result);
    }
    //слон
    [Theory]
    [InlineData("c1", "h6", true)]
    [InlineData("c1", "a3", true)]
    [InlineData("c1", "c8", false)]
    [InlineData("c1", "h1", false)]
    [InlineData("d4", "a7", true)]
    [InlineData("a1", "b2", true)]
    [InlineData("a1", "c3", true)]
    [InlineData("a1", "d4", true)]
    [InlineData("a1", "e5", true)]
    [InlineData("a1", "f6", true)]
    [InlineData("a1", "g7", true)]
    [InlineData("a1", "h8", true)]
    [InlineData("a1", "b1", false)]
    [InlineData("a1", "a2", false)]
    [InlineData("a1", "h1", false)]
    [InlineData("c1", "d2", true)]
    [InlineData("c1", "b2", true)]
    public void Bishop_ValidMove_ReturnsExpected(string from, string to, bool expected)
    {
        var bishop = new Bishop { Color = "w" };
        var start = Position.FromNotation(from);
        var end = Position.FromNotation(to);
        var result = bishop.ValidMove(start, end);
        Assert.Equal(expected, result);
    }
    //ферзь
    [Theory]
    [InlineData("d1", "d8", true)]
    [InlineData("d1", "h1", true)]
    [InlineData("d1", "h5", true)]
    [InlineData("d1", "a4", true)]
    [InlineData("d1", "e2", false)]
    [InlineData("d4", "d8", true)]
    [InlineData("d4", "a4", true)]
    [InlineData("d4", "a1", true)]
    [InlineData("d4", "a7", true)]
    [InlineData("d4", "h8", true)]
    [InlineData("a1", "a2", true)]
    [InlineData("a1", "b1", true)]
    [InlineData("a1", "h2", false)]
    [InlineData("h8", "a1", true)]
    [InlineData("d4", "d4", true)]
    [InlineData("d1", "g4", true)]
    [InlineData("d1", "b3", true)]
    [InlineData("d1", "f3", false)]
    public void Queen_ValidMove_ReturnsExpected(string from, string to, bool expected)
    {
        var queen = new Queen { Color = "w" };
        var start = Position.FromNotation(from);
        var end = Position.FromNotation(to);
        var result = queen.ValidMove(start, end);
        Assert.Equal(expected, result);
    }
    //король
    [Theory]
    [InlineData("e1", "e2", true)]
    [InlineData("e1", "d2", true)]
    [InlineData("e1", "e3", false)]
    [InlineData("e1", "h1", false)]
    [InlineData("e8", "e7", true)]
    [InlineData("d4", "d5", true)]
    [InlineData("d4", "e5", true)]
    [InlineData("d4", "e4", true)]
    [InlineData("d4", "e3", true)]
    [InlineData("d4", "d3", true)]
    [InlineData("d4", "c3", true)]
    [InlineData("d4", "c4", true)]
    [InlineData("h8", "g7", true)]
    [InlineData("h8", "h6", false)]
    [InlineData("h8", "f8", false)]
    [InlineData("d4", "d4", true)]
    [InlineData("e1", "f2", true)]
    [InlineData("e1", "d1", true)]
    [InlineData("e1", "f1", true)]
    public void King_ValidMove_ReturnsExpected(string from, string to, bool expected)
    {
        var king = new King { Color = "w" };
        var start = Position.FromNotation(from);
        var end = Position.FromNotation(to);
        var result = king.ValidMove(start, end);
        Assert.Equal(expected, result);
    }
}