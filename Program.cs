Console.WriteLine("Board cut planner (lengths in mm)\n");

int board = Ask("Length of a bought board", 1, 20000);
int kerf = Ask("Saw kerf width", 0, 20);

var pieces = new List<int>();
while (true)
{
    int length = Ask("Length of a piece (0 to finish)", 0, board);
    if (length == 0) break;
    int count = Ask("Quantity", 1, 500);
    pieces.AddRange(Enumerable.Repeat(length, count));
}

// "First fit decreasing": longest pieces first, each one in the first board with enough room.
// Fast and usually good, but not guaranteed to be optimal.
var boards = new List<Board>();
foreach (int piece in pieces.OrderByDescending(p => p))
{
    Board? target = boards.FirstOrDefault(b => b.Remaining >= piece);
    if (target is null)
    {
        target = new Board { Remaining = board };
        boards.Add(target);
    }
    target.Pieces.Add(piece);
    target.Remaining = Math.Max(0, target.Remaining - piece - kerf);
}

Console.WriteLine($"\nBoards to buy: {boards.Count}");
for (int i = 0; i < boards.Count; i++)
    Console.WriteLine($"  {i + 1}. {string.Join(" + ", boards[i].Pieces)}  (offcut: {boards[i].Remaining} mm)");

static int Ask(string label, int min, int max)
{
    while (true)
    {
        Console.Write($"{label}: ");
        string? line = Console.ReadLine();
        if (line is null) Environment.Exit(1);
        if (int.TryParse(line.Trim(), out int value) && value >= min && value <= max)
            return value;
        Console.WriteLine($"Enter a whole number between {min} and {max}.");
    }
}

class Board
{
    public int Remaining;
    public List<int> Pieces = new();
}
