const fs = require("node:fs");

if (process.argv.length < 3) return;

const data = "" + fs.readFileSync(process.argv[2], 'utf8')

// Parse commands part
var commands = [...data.matchAll(/\[[\/\*]?[\d\w\->]+\]/g)]; // one of / or * or none, followed by any number/letter/-/> character (one or more), between []. 
                                                             // Technically this catches invalid commands like [abc123] but there's none.

commands = commands.map(c => c[0].substring(1, c[0].length-1));

// Quick comment here.
// My first thought was doing all permutations (i deleted it instead of commenting my failure)
// That didnt work because it was missing repeating the same key multiple times

var numberSet = new Set();
numberSet.add("0")

function runSingleCommand(cmd, screen){
    if (cmd == "bksp"){ // [bksp]
        if (screen.length == 1) screen = "0";
        else screen = screen.substring(0, screen.length-1);
    } else if (cmd == "oct") { // [oct]
        screen = parseInt(screen).toString(8);
    } else if (cmd.includes("->")){ // [A->B]
        var nA = cmd[0];
        var nB = cmd[cmd.length-1];
        screen = screen.replaceAll(nA, nB);
    } else if (cmd.startsWith("/")){ // [/A]
        var sc = parseInt(screen);
        var num = parseInt(cmd.substring(1));
        screen = "" + Math.floor(sc/num);
    } else if (cmd.startsWith("*")){ // [*A]
        var sc = parseInt(screen);
        var num = parseInt(cmd.substring(1));
        screen = "" + (sc*num);
    } else if (cmd.length == 1) {// [A]
        if (screen == "0") screen = cmd;
        else screen += cmd;
    } else throw new Error("What");

    return screen;
}


// not a lotta comments in this file. tbf it took me a while to figure this out
// The funniest thing is having to change node's stack size, else i do too much recursion. oops!
// This is overall a pretty simple function all things considered.
// it just tries all possible commands on the current number, and if that number isnt already in the set (and under 5 chars), then it calls itself on the new number
// A possible simplification (that maybe could avoid unnecessary recursion, but not too sure about that) :
// Instead of calling foreach on the results, make a set of the results before.
// This would avoid duplicates.
// The reason it's not done below is because this works and it's 3:30am
function recursiveShit(cmds, screen){
    numberSet.add(screen);

    var results = cmds.map(c => runSingleCommand(c, screen))
    results.forEach(r => {
        if (r.length <= 4 && !numberSet.has(r)) recursiveShit(cmds, r);
    })
}

console.time('recursion');
recursiveShit(commands, "0")
console.timeEnd('recursion');

// console.log(numberSet);
console.log("Total numbers : " + numberSet.size + " | Sum : " + [...numberSet].reduce((p, c) => p+parseInt(c), 0))