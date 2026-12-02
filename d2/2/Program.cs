const string pattern = "roygbv";
if (args.Length < 1) return;
int distance = 0;
char current = 'r';

string input = File.ReadAllText(args[0]);

while (input.Length > 0) {
    int bestCandidate = -1;
    int bestDist = -1;
    int removeAt = -1;

    for (int i = 0; i < input.Length; i++) {
        if (input[i] == current) { // Going to a same-colored station will always be the option that adds the most distance
            bestCandidate = i;
            bestDist = pattern.Length;
            break;
        }

        int currentPos = pattern.IndexOf(current);
        int targetPos = pattern.IndexOf(input[i]);
        // Cheap "remove non-patterned characters" trick
        if (targetPos == -1) {
            removeAt = i;
        }
        if (targetPos < currentPos) targetPos += pattern.Length;
        if (targetPos - currentPos > bestDist) {
            bestDist = targetPos - currentPos;
            bestCandidate = i;
        }
    }

    if (removeAt != -1) {
        // Console.WriteLine("Removed " + input[removeAt]);
        input = input.Remove(removeAt, 1);
        continue;
    }

    if (bestDist > -1) {
        distance += bestDist;
        // Console.WriteLine("Going from " + current + " to " + input[bestCandidate] + " in " + bestDist);
        current = input[bestCandidate];
        input = input.Remove(bestCandidate, 1);
    }
}

Console.WriteLine(distance);