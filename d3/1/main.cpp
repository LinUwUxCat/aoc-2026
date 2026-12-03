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

    // so the goal is basically to loop the lines
    // then for each #, we loop the current line starting at the current index
    // for each # later, we check for a # lower at the same distance, if there's one we check for the 4th #, if so we add +1 to square number
    // I *think* this should work

    for (int l = 0; l < forest.size(); l++){ // l = line
        for (int c = 0; c < forest[l].size(); c++){ // c = char
            if (forest[l][c] == '#') {
                // We go again
                // Start after the current char
                for (int c2 = c+1; c2 < forest[l].size(); c2++){ // I ran out of good variable names
                    if (forest[l][c2] == '#'){ // 2 corners
                        int distance = c2-c;
                        if (l+distance >= forest.size()) continue; // Don't wanna check out of bounds
                        if (forest[l+distance][c] == '#' && forest[l+distance][c2] == '#'){ // Easy check actually
                            squareCount++;
                        }
                    }
                }
            }
        }
    }

    printf("Found %lld squares!\n", squareCount);
}
