document.addEventListener("DOMContentLoaded", () => {
    const terminal = document.getElementById("terminalOutput");
    const input = document.getElementById("messageInput");
    const prompt = document.getElementById("prompt");
    const loginButton = document.getElementById("loginButton");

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

    connection.on("LoginSuccessful", function () {
        document.getElementById("loginBar").style.display = "none";
        input.focus();
    });

    connection.on("LoginFailed", function (reason) {
        alert(reason);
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
            console.error(`InputEventListener_ERROR: ${err}`);
        }
    });

    loginButton.addEventListener("click", async () => {
        const username = document.getElementById("username").value;
        const password = document.getElementById("password").value;

        try {
            await connection.invoke("Login", username, password);
        }
        catch (err) {
            console.error(`Error During Login Process: ${err}`);
        }
    })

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

        const typeClass = terminalSendType ? terminalSendType.toLowerCase() : "system";

        div.classList.add("line", `line-${typeClass}`);

        if (text === "") {
            div.innerHTML = "&nbsp;";
        }
        else
        {
            div.textContent = text;
        }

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