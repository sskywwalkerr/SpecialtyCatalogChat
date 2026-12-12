const statusElement = document.getElementById("status");
const messagesElement = document.getElementById("messages");
const sendButton = document.getElementById("send");
// Не добавляем одно сообщение повторно при загрузке истории.
const seen = new Set();
const connection = new signalR.HubConnectionBuilder()
    .withUrl(apiUrl.replace(/\/$/, "") + "/hubs/chat")
    .withAutomaticReconnect().build();

function displayMessage(message) {
    if (seen.has(message.id)) return;
    seen.add(message.id);
    const item = document.createElement("li");
    item.className = "list-group-item";
    item.dataset.id = message.id;
    item.textContent = `${message.author} (${new Date(message.sentAt).toLocaleString()}): ${message.text}`;
    const next = [...messagesElement.children].find(element => Number(element.dataset.id) > message.id);
    messagesElement.insertBefore(item, next || null);
}
connection.on("ReceiveMessage", displayMessage);
connection.on("ReceiveHistory", messages => {
    messages.forEach(displayMessage);
});
async function connected() {
    // После подключения (и переподключения) вступаем в группу специальности.
    await connection.invoke("JoinDiscussion", specialtyId);
    statusElement.textContent = "Подключено";
    sendButton.disabled = false;
}
connection.onreconnecting(() => { statusElement.textContent = "Восстановление соединения..."; sendButton.disabled = true; });
connection.onreconnected(async () => { try { await connected(); } catch { statusElement.textContent = "Не удалось загрузить историю."; } });
connection.onclose(() => { statusElement.textContent = "Соединение потеряно. Обновите страницу."; sendButton.disabled = true; });
connection.start().then(connected).catch(() => { statusElement.textContent = "Не удалось подключиться. Проверьте запуск API и обновите страницу."; });
document.getElementById("chat-form").addEventListener("submit", async event => {
    event.preventDefault();
    const author = document.getElementById("author");
    const message = document.getElementById("message");
    try {
        await connection.invoke("SendMessage", specialtyId, author.value, message.value);
        message.value = "";
    } catch { statusElement.textContent = "Не удалось отправить сообщение. Проверьте соединение и введённые данные."; }
});
