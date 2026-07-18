document.addEventListener("DOMContentLoaded", () => {
    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/talker")
        .withAutomaticReconnect()
        .build();

    // connection.on("ReceiveResponse", (output) => {
    //     console.log(`Response: ${response.senderMessage}`);

    //     const li = document.createElement("li");
    //     li.textContent = `${output}`;

    //     document.getElementById("messageList").appendChild(li);
    // });

    connection.on("ReceiveResponse", function (response) {

        console.log(response.senderMessage);

        const li = document.createElement("li");
        li.textContent = response.senderMessage;

        document
            .getElementById("messageList")
            .appendChild(li);

          

    });

    document.getElementById("send").addEventListener("click", async () => {
        //const user = document.getElementById("userInput").value;
        const message = document.getElementById("messageInput").value;
        try {
            await connection.invoke("ProcessInput", message);
           
        } catch (err) {
            console.log("Error in Send Message: " + err);
        }
    });

    async function start() {
        try {
            await connection.start();
            console.log("SignalR Connected.");
        } catch (err) {
            console.log(err);
            setTimeout(start, 5000);
        }
    }

    start();
});

           