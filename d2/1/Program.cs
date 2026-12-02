const string pattern = "roygbv";
if (args.Length < 1) return;
int distance = 0;
char current = 'r';

string input = File.ReadAllText(args[0]);

foreach (char c in input) {
    if (c == current) { // Technically, the code below this block also works if c == current.
        distance += pattern.Length; // However, doing 2x indexof plus a comparison is more expensive than just a comparison.
        continue; // So this block here is just to save on processing power. Completely useless on modern computers, but i don't care
    }

    int currentPos = pattern.IndexOf(current); // Example : y = 2
    int targetPos = pattern.IndexOf(c); // Example b = 4, or o = 1
    if (currentPos == -1 || targetPos == -1) continue; // ignore misc characters
    if (targetPos < currentPos) targetPos += pattern.Length; // o < y, so now o = 7
    distance += targetPos - currentPos; // distance += b - y (4 - 2) or o - y (7 - 2)

    // Console.WriteLine("We're at " + current + ", going to " + c + ", distance between them is " + (targetPos - currentPos));

    current = c;
}

Console.WriteLine("Distance travelled : " + distance);