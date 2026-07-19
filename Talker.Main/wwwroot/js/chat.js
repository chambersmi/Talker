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
        console.log(response);
        appendResponse(response);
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

    // Helper Functions

    function appendLine(text, terminalSendType) {
        const div = document.createElement("div");
        div.classList.add("line");

        switch (terminalSendType) {
            case "System":
                div.classList.add("system");
                break;
            case "Chat":
                div.classList.add("chat");
                break;
            case "Room":
                div.classList.add("room");
                break;

            case "RoomDescription":
                div.classList.add("room-description");
                break;

            case "User":
                div.classList.add("user");
                break;

            case "Exit":
                div.classList.add("exit");
                break;

            case "Error":
                div.classList.add("error");
                break;

            case "Prompt":
                div.classList.add("prompt");
                break;

            default:
                div.classList.add("system");
                break;
        }

        div.textContent = text;
        terminal.appendChild(div);
        terminal.scrollTop = terminal.scrollHeight;
    }

    function appendResponse(response) {
        const lines = response.senderMessage.split(/\r?\n/);

        for (const text of lines) {
            appendLine(text, response.terminalSendType);
        }
    }    

    start();
});