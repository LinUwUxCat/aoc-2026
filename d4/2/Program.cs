if (args.Length < 1) return;

string input = File.ReadAllText(args[0]);
List<string> barcodes = [.. input.Split("\n")];

// Hi this is john part2 here
// I removed this bigass comment but cba doing the others
// Turns out this part is giga free i just need to concat all the barcodes
// ^ So thought me from 5 minutes ago
// Unfortunately my implementation is so ass that i need to run a for loop 2e10353 times 
// That is a bit too much even for modern computing
// @sam altman please send me some petabytes of ram and a xeon
// Ok here's a thought
// If the code is big like that, then we can maybe assume that it does not have any repeating pattern (#horriblethinking)
// So what if : 
string giantAssCode = string.Join("", barcodes).Trim();
//Console.WriteLine(giantAssCode.Trim().Length);
//return;
// Right that woulda been too easy wouldnt it
// Gonna go sleep here's a thought for tomorrow.
// Get the longest string in there. like the longest non-?-interrupted string
// Try to match a pattern on it, then check with the rest
// This is genuinely the best idea i have so far. Help

// 1day later i had an epiphany while in the bathroom
// lets take this code : rbg??or?????
// we take r, try to match it to b, doesn't work
// then we take rb, try to match it to g?, doesn't work
// skip ahead, rbg? -> ?or? doesnt work
// skip ahead, rbg??o -> r????? works!
// now the code is longer, say, rbg??or?????gbrro 
// shit code i made it up. but the point is : we compare to r?????, then if it works we compare to gbrro, which doesn't work here
// then we just upgrade a letter, now we compare rbg??or to the rest, etc etc
// the point is that by going forward 1 letter at a time we can have a cheaper algo because we can end early whenever we don't match
// the matching part is easy. 
// str = rbg, rest = code[str.len:], cur = 0
// so in this case rest = rbg??or????? 
// so for this iteration of str :
// while (compare(str, rest[cur:cur+str.len]))  // in this case, ??o. remember to do a min(cur+str.len, rest.len) also, and to add an exit fallback
// check if we're at the end of rest. if so then the code is fucking valid
// else, cur += str.len
// endwhile
// compare is easy to do. check if the chars are equal. a '?' is equal to whatever, so it's like,
/// for each char => the char from str == '?' or the char from rest == '?' or the char from str == the char from rest
// if you get a false you end early, else you check the rest
// this should work
// ALSO : we're looking for the minimum instructions.
// So since we start at the beginning (and not at the end of the string like in p1, I AM SO FUCKING STUPID)
// We can just insta end the program once we find a suitable code

// UTILITY 1 (3 but whatev)
static bool compare(string pattern, string code) {
    for (int c = 0; c < code.Length; c++) { // pattern.Length is always >= code.Length. So we stop at code.Length
        if (pattern[c] == '?' || code[c] == '?' || code[c] == pattern[c]) continue;
        // We can do some kinda matrix to illustrate
        // ?br???o?
        // ?b?r??v?
        // TTTTTTFT
        // And in this function we stop instantly once we get false
        else return false;
    }

    return true;
}

int currentChar = 1; 
string str = giantAssCode[..currentChar]; 

while (str.Length < giantAssCode.Length) {
    
    string rest = giantAssCode[str.Length..];
    int cur = 0;
    //Console.WriteLine("str is " + str);
    while (cur < rest.Length && compare(str, rest[cur..Math.Min(rest.Length-1, cur+str.Length)])) {
        cur += str.Length;
        if (cur >= rest.Length) {
            // fucking valid
            Console.WriteLine("Found candidate with " + str.Length + " chars : " + str);
            return; // Exit early
        }
    }

    currentChar++;
    str = giantAssCode[..currentChar]; 
}