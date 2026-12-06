const fs = require("node:fs");

if (process.argv.length < 3) return;

const data = "" + fs.readFileSync(process.argv[2], 'utf8')

// Parse commands part
var commands = [...data.matchAll(/\[[\/\*]?[\d\w\->]+\]/g)]; // one of / or * or none, followed by any number/letter/-/> character (one or more), between []. 
                                                             // Technically this catches invalid commands like [abc123] but there's none.

commands = commands.map(c => c[0].substring(1, c[0].length-1));

// Run commands function. basically an emulator #real
function runCommands(cmds){
    var screen = "0"
    for (var i = 0; i < cmds.length; i++){
        var cmd = "" + cmds[i]; // hahahaaahahaaaaaa i hate javascript i need types but typescript in a single file gives me error so i need hacks like this for proper autocomplete fuuuuuuuuu
        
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
    }

    return screen;
}

// Time for the ugly ass algorithm
var numberSet = new Set();
numberSet.add("0"); // 0 presses

for (var i = 0; i < commands.length; i++){
    numberSet.add(runCommands([commands[i]])) // 1 press
    for (var j = 0; j < commands.length; j++){
        numberSet.add(runCommands([commands[i], commands[j]])) // 2 presses
        for (var k = 0; k < commands.length; k++){
            numberSet.add(runCommands([commands[i], commands[j], commands[k]])) // 3 presses
        }
    }
}

console.log(numberSet);
console.log("Total numbers : " + numberSet.size + " | Sum : " + [...numberSet].reduce((p, c) => p+parseInt(c), 0))