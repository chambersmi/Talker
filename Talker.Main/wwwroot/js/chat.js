document.addEventListener("DOMContentLoaded", () => {
    const terminal = document.getElementById("terminalOutput");
    const input = document.getElementById("messageInput");
    const prompt = document.getElementById("prompt");

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/talker")
        .withAutomaticReconnect()
        .build();

    // Receive Engine Response
    connection.on("ReceiveResponse", function (response) {
        appendLine(response.senderMessage);
        input.value = "";
        input.focus();
    });

    // Send Message
    input.addEventListener("keydown", async function (event) {
        if (event.key !== "Enter") {
            return;
        }

        event.preventDefault();

        const message = input.value.trim();

        if (message.length === 0) {
            return;
        }

        try {
            await connection.invoke("ProcessInput", message);
        }
        catch (err) {
            console.err(`InputEventListener_ERROR: ${err}`);
        }
    });

    async function start() {
        try {
            await connection.start();
            input.focus();
        }
        catch {
            setTimeout(start, 5000);
        }
    }

    // Helper
    function appendLine(text) {
        const line = document.createElement("div");
        line.className = "line";
        line.textContent = text;
        terminal.appendChild(line);
        terminal.scrollTop = terminal.scrollHeight;
    }

    start();
});