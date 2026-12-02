const fs = require("node:fs");

if (process.argv.length < 3) return;

let dict = {};

fs.readFile(process.argv[2], 'utf8', (err, data) => {
    let lines = data.split("\n");
    lines.forEach(line => {
        if (line != "") {
            if (dict[line] != undefined) dict[line]++;
            else dict[line] = 0;
        }
    });

    let top = Object.entries(dict).sort((a, b) => b[1]-a[1]).slice(0,3);
    let result = top.reduce((p,v) => p*parseInt(v[0]), 1);
    console.log(result)
});

