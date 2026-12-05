using System.Reflection.Metadata.Ecma335;
using System.Text.RegularExpressions;

if (args.Length < 1) return;

string input = File.ReadAllText(args[0]);
List<string> barcodes = [.. input.Split("\n")];

// Figuring shit out stage
// Some examples : 
/*
bb? -> b
g????g? -> g
gy? -> gy
b??bv -> bvr
????? -> r
??vb?r?? -> rrvb
*/
// Bro what
// First thought : Amount of chars different than '?' == 0 -> r
//                                                    == 1 -> repeat that char
// The problem is now i need a catch-all solution for the rest
// Random thought: try to match long string to short string granted chars match. e.g. : 
// Collect all strings -> "b??bv" becomes {b, 0}, {bv, 3}
// bv.length < bv.pos - b.pos, and since they start with the same letter you can match bv to b
// it becomes bv?bv 
// Then, take the first string with the following '?', replace them with 'r', check
// This works in that scenario but prob not everywhere lol
// ??vb?r?? -> nothing can be matched
// rrvbrrrr -> stupid
// UNLESS
// ??vb?r?? -> r?vb?r??
// Same size we do nothing??? idk
// r?vb?r?? -> rrvb?r??
// match rrvb to r
// rrvb?rrv
// rrvbrrrv -> rrvbr
// Not the right solution. fuck
//
// I am genuinely lost
// Ok i mean like
// ??vb?r??
// for each char
// if it's a '?' replace with roygbv in order
// Then test possibility
// ??vb?r?? -> rrvbrrrr -> yes but 6-pattern (rrvbrr)
// -> rrvbrrro -> yes but longer (rrvbrrro) so thats ass
// You could even simplify actually by only including letters that are in the string
// ??vb?r?? -> replace with vbr
// ??vb?r?? -> vvvbvrvv -> vvvbvr
// ??vb?r?? -> vvvbvrvb -> bla bla bla
// THIS IS SO ASSSSSS
// Also need to write code to figure out the shortest pattern in there........ shit sucks man
// ^(.+?)(?=\1*$) -> magic fucking regex that does shit on its own
// Thank you gods of regex
// NEVER FUCKING MIND
// I forgot about that part but we have to ignore the rest of the fucking string
// e.g. rgbrgbrgbr -> rgb is shortest but regex doesnt gimme that
// Well whatever.
// Shortest pattern = r
// str[1] == r ? false
// shortest pattern = rg
// str[2] == r ? false
// shortest pattern = rgb
// str[3] == r ? true
// str[4] == g ? true
// etc
// This is gonna take a WHILE to compute

// Vars
int instructions = 0;

// UTILITY 1 : CharCount
static string charCount(string code) {
    string chars = "";
    foreach (char c in code) {
        if (c != '?' && !chars.Contains(c)) {
            chars += c;
        }
    }
    return chars;
}

// UTILITY 2 : getShortestPAttern. to get the shortest pattern
static int getShortestPattern(string code) {
    string bestPatt = code;
    for (int i = 1; i < code.Length; i++) {
        string patt = code[..i];
        bool valid = false;
        for (int j = i; j < code.Length; j++) {
            if (code[j] != patt[j%patt.Length]) break;
            if (j == code.Length-1) valid = true;
        }
        if (valid && bestPatt.Length > patt.Length) bestPatt = patt;
    }
    return bestPatt.Length;
}

foreach (string code in barcodes) {
    // Fuck you newline
    if (code.Trim() == "" || code.Trim() == "\n") {
        continue;
    }

    var chars = charCount(code);
    if (chars.Length < 2) {
        instructions++; // We don't really care about fixing the instruction here, we can just +1 and move on
        Console.WriteLine(code + " -> +1");
        continue;
    }

    // TODO : ignore codes with no "?"

    int qmarks = code.Count('?');

    if (qmarks == 0) {
        int toAdd = getShortestPattern(code);
        instructions += toAdd;
        Console.WriteLine("Added " + toAdd + " instructions for " + code);
        continue;
    }

    int rolls = (int)Math.Pow(chars.Length, qmarks);
    int bestResult = int.MaxValue;
    string dbgBestCode = "";
    string repairedCode = code.Replace('?', chars[0]);

    for (int i = 0; i < rolls; i++) {

        int lastPos = code.Length - 1;
        while (code[lastPos] != '?') lastPos--;

        int currentChar = chars.IndexOf(repairedCode[lastPos]);
        if (currentChar == chars.Length - 1) {
            int r = lastPos;
            while (r > -1) { // Fuck i fell in this trap im stupid i had this at 0
                if (code[r] != '?') {
                    r--;
                    continue;
                }
                if (repairedCode[r] == chars[^1]) {
                    repairedCode = repairedCode.Substring(0, r) + chars[0] + repairedCode.Substring(r+1);
                    r--;
                } else {
                    repairedCode = repairedCode.Substring(0, r) + chars[chars.IndexOf(repairedCode[r]) + 1] + repairedCode.Substring(r+1);
                    r = -1;
                }
            }
        } else {
            repairedCode = repairedCode.Substring(0, lastPos) + chars[currentChar+1] + repairedCode.Substring(lastPos+1);
        }

        int currentStatus = getShortestPattern(repairedCode);
        
        // Console.WriteLine("Tried " + repairedCode + " - gave " + currentStatus + " instructions");

        if (currentStatus < bestResult){
            bestResult = currentStatus;
            dbgBestCode = repairedCode;
        }
    }

    Console.WriteLine("Converted " + code + " to " + dbgBestCode + ", takes " + bestResult + " instructions");
    instructions+=bestResult;
}

Console.WriteLine("TOTAL : " + instructions);