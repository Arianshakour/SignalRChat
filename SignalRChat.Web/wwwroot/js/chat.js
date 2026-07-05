//اینجا فقط کانکشن را میسازیم
const connection = new signalR.HubConnectionBuilder()//یک کانکشن جدید برای SignalR بساز.
    .withUrl("/chatHub")//به این هاب وصل شو در program.cs هم نوشتیم
    .withAutomaticReconnect()//اگر قطع شد خودش وصل میشه
    .build();

//متغیر برای اینکه پابلیک باشه چتمان یا پرایوت
let selectedConnectionId = null;

let myConnectionId = "";


//این تابع هر وقت سرور
// منطورم همون کلاس chatHub.cs
//سرور گفتش ReceiveMessage
//تابع زیر اجرا میشه
//در واقع اینجا از سرور میریم به کلاینت
//connection.on("ReceiveMessage", function (message) {

//    const li = document.createElement("li");

//    li.textContent = message;

//    document.getElementById("messages").appendChild(li);

//});
//شد این
connection.on("ReceiveMessage", function (message) {

    const li = document.createElement("li");

    li.innerHTML = `<b>#${message.id}</b> ${message.text} <small>${message.time}</small>`;

    document.getElementById("messages").appendChild(li);

});

//این تابع اصلی است وقتی کانکشن وصل شد مینویسد Connected در غیر این صورت خطا در کنسول مینویسد
connection.start()
    .then(function () {

        document.getElementById("status").innerHTML = "✅ Connected";

    })
    .catch(function (err) {

        console.error(err);

    });

//میگه دکمه ارسال که میزنه برو داخل کلاس Hub
//متد SendMessage را اجرا کن
//در واقع اینجا از کلاینت میریم به سرور
document.getElementById("sendBtn").addEventListener("click", function () {

    const message =
        document.getElementById("message").value;

    const dto = {

        message: message,

        receiverConnectionId: selectedConnectionId

    };

    connection.invoke("SendMessage", dto);

});

document.getElementById("connectBtn")
    .addEventListener("click", function () {

        const name =
            document.getElementById("userName").value;

        connection.invoke("Join", name);
        

    });

connection.on("UserJoined", function (name) {

    const li = document.createElement("li");

    li.innerHTML = "<b>" + name + "</b> وارد چت شد.";

    document.getElementById("messages")
        .appendChild(li);

});

connection.on("UserLeft", function (name) {

    const li = document.createElement("li");

    li.innerHTML = "<span style='color:red'>" + name + " از چت خارج شد.</span>";

    document.getElementById("messages").appendChild(li);

});


connection.on("OnlineUsers", function (users) {
    const ul = document.getElementById("onlineUsers");
    ul.innerHTML = "";

    users.forEach(function (user) {

        const li =
            document.createElement("li");

        li.innerHTML =
            "🟢 " + user.userName;

        li.dataset.id = user.connectionId;

        li.addEventListener("click", function () {
            selectedConnectionId = this.dataset.id;
        });

        ul.appendChild(li);

    });

});

