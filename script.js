let mapRows = [];

let playerRow = 1;
let playerCol = 1;

let score = 0;
let gameOver = false;

let enemies = [
    { row: 5, col: 14, direction: 1 },
    { row: 15, col: 38, direction: -1 }
];

fetch("maze.txt")
.then(response => response.text())
.then(text =>
{
    mapRows = text.split("\n");

    drawMaze();
});

function drawMaze()
{
    // Make a copy of the maze
    let display = mapRows.map(row => row.split(""));

    // Draw the player
    display[playerRow][playerCol] = "@";

    // Draw enemies
    for (let enemy of enemies)
    {
        display[enemy.row][enemy.col] = "%";
    }

    // Show the maze
    document.getElementById("maze").textContent =
        display.map(row => row.join("")).join("\n");

    // Update score
    document.getElementById("score").textContent =
        "Score: " + score;
}

document.addEventListener("keydown", function(event)
{
    let newRow = playerRow;
    let newCol = playerCol;

    if (event.key == "ArrowUp") newRow--;
    if (event.key == "ArrowDown") newRow++;
    if (event.key == "ArrowLeft") newCol--;
    if (event.key == "ArrowRight") newCol++;

    // Don't walk through walls
   // Prevent walking through walls
if (mapRows[newRow][newCol] != "*" && 
    !(mapRows[newRow][newCol] == "|" && score < 1000))
{
    // Collect coins
    // Collect coins
if (mapRows[newRow][newCol] == "^")
{
    score += 100;
openGate();
    let row = mapRows[newRow].split("");
    row[newCol] = " ";
    mapRows[newRow] = row.join("");
}

// Collect gems
if (mapRows[newRow][newCol] == "$")
{
    score += 200;
openGate();
    let row = mapRows[newRow].split("");
    row[newCol] = " ";
    mapRows[newRow] = row.join("");
}

// Open gate
if (mapRows[newRow][newCol] == "|" && score >= 1000)
{
    let row = mapRows[newRow].split("");
    row[newCol] = " ";
    mapRows[newRow] = row.join("");
}

    playerRow = newRow;
    playerCol = newCol;

    // Check if player walked into an enemy
for (let enemy of enemies)
{
    if (enemy.row == playerRow &&
        enemy.col == playerCol)
    {
        alert("Game Over! The bad guy caught you!");
        location.reload();
    }
}

    // Win condition
// Win condition
if (mapRows[playerRow][playerCol] == "#")
{
    gameOver = true;
    alert("You Win! 🎉");
    location.reload();
}
}
    moveEnemies();
    function openGate()
{
    for (let r = 0; r < mapRows.length; r++)
    {
        let row = mapRows[r].split("");

        for (let c = 0; c < row.length; c++)
        {
            if (row[c] == "|" && score >= 1000)
            {
                row[c] = " ";
                mapRows[r] = row.join("");
            }
        }
    }
}
    drawMaze();
});

function moveEnemies()
{
    for (let enemy of enemies)
    {
        let newRow = enemy.row + enemy.direction;

        // If enemy hits a wall, turn around
        if (mapRows[newRow][enemy.col] == "*" ||
            mapRows[newRow][enemy.col] == "|")
        {
            enemy.direction *= -1;
            newRow = enemy.row + enemy.direction;
        }

        // Move enemy
        enemy.row = newRow;

        // Enemy caught player
        if (enemy.row == playerRow &&
            enemy.col == playerCol)
        {
            alert("Game Over! The bad guy caught you!");
            location.reload();
        }
    }
}