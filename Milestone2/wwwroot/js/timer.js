let startTime;
let timerInterval;
let passedTime;

function startStopwatch() {
    startTime = Date.now();

    // get the passed time from the model
    passedTime = document.getElementById("internalStopwatchTime").value;

    console.log(Math.round(passedTime / 1000));

    // set value and text content
    document.getElementById("internalStopwatchTime").setAttribute("value", passedTime);
    document.getElementById("stopwatch").textContent = Math.round(passedTime / 1000) + "s";

    timerInterval = setInterval(updateDisplay, 250); // Update every 1/4 second
}

function updateDisplay() {
    const elapsedTime = (Date.now() - startTime);

    console.log(elapsedTime)

    // get rounded values
    const displaySeconds = (Math.round(elapsedTime / 1000)) + (Math.round(passedTime / 1000));
    const seconds = (Math.round(elapsedTime / 250) * 250) + (Math.round(passedTime / 250) * 250);

    document.getElementById("stopwatch").textContent = displaySeconds + "s";
    document.getElementById("internalStopwatchTime").setAttribute("value", seconds);
}

startStopwatch();