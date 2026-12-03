// Why am i doing this in cpp help
#include <cstdio>
#include <fstream>
#include <string>
#include <iostream>
#include <vector>


int main(int argc, char** argv){
    if (argc < 2) return 0;

    //Readfile
    std::ifstream stream(argv[1]);
    if(!stream) throw std::runtime_error("Failed to open file.");

    std::vector<std::string> forest;
    std::string line = "";
    while (std::getline(stream, line)) {
        forest.push_back(line);
    }

    long long squareCount = 0LL; // long long is a funny type ngl

    // Rotated squares are a pain but i have a solution i think
    // Let's take this example (O = #)
    /**
..#....
....#..
.#....#
...O...
#....#.
..#....
....#..
    */
    // The solution to get squares is to take the leftmost corner ONLY
    // Take the # marked O, if we fall on it we check everything above it and to the right, one column after
    // We find the topright # at Y+2 X+1, so we go at Y-1 X+2 (todo : compute this) to check for the next, which exists, then we go to Y-2 X+1 from that to find the last one, gg
    // We can also get the rightmost square at Y+1 X+3, but Y-3 X+1 is oob, so no square
    // Only checking topright allows to avoid duplicates, for instance if we got the topright # we dont make a square with the O and the other #s because we'll make it later
    // This works for aligned squares also because we check the right, so say at Y+0 X+5, we then check at Y-5 X+0 starting from that, then Y+0 X-5 from that
    // The only hard part will be remembering how to rotate a vector lol help

    for (int l = 0; l < forest.size(); l++){ // l = line
        for (int c = 0; c < forest[l].size(); c++){ // c = char
            if (forest[l][c] == '#') {
                // Ok here we goooo
                for (int l2 = 0; l2 <= l; l2++){ // Line 2
                    for (int c2 = c+1; c2 < forest[l2].size(); c2++){ // Char 2. Don't forget +1 to not end up on the same column!!
                        if (forest[l2][c2] == '#'){ // # found in topright of current char
                            int y = l - l2;
                            if (y < 0) continue; // What?
                            int x = c2 - c;
                            if (x < 0) continue; // What?

                            int l3 = l2+x;
                            int c3 = c2+y;
                            if (l3 < forest.size() && c3 < forest[l2].size() && forest[l3][c3] == '#'){
                                // 3rd corner found, let's check for the last one
                                int c4 = c3 - x;
                                int l4 = l3 + y;
                                if (l4 < forest.size() && c4 < forest[l2].size() && forest[l4][c4] == '#'){
                                    squareCount++; // I think that's it?
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    // This is ugly as shit

    printf("Found %lld squares!\n", squareCount);
}
 