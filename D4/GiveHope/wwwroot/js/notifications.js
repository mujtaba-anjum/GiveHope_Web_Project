$(function () {

    if (typeof signalR === "undefined" || $("#notifBell").length === 0) {
        return;
    }

    var form = $("#notifForm");
    var unread = parseInt($("#notifBadge").text(), 10) || 0;

    function post(url) {
        $.post(url, {
            __RequestVerificationToken: form.find("input[name='__RequestVerificationToken']").val()
        });
    }

    function setUnread(count) {
        unread = count;
        $("#notifBadge").text(count).toggleClass("d-none", count === 0);
    }

    function addItem(n) {
        var item = $('<div class="notif-item"></div>');
        item.append($("<div class='fw-semibold small'></div>").text(n.title));
        item.append($("<div class='small'></div>").text(n.message));
        item.append($("<div class='small text-muted'></div>").text(n.time));

        $("#notifEmpty").remove();
        $("#notifList").prepend(item);
        $("#notifList .notif-item").slice(10).remove();
    }

    function showToast(n) {
        var toast = $('<div class="toast border-0 shadow" role="alert">' +
            '<div class="toast-header"><strong class="me-auto"></strong><small></small>' +
            '<button type="button" class="btn-close" data-bs-dismiss="toast"></button></div>' +
            '<div class="toast-body"></div></div>');

        toast.find("strong").text(n.title);
        toast.find("small").text(n.time);
        toast.find(".toast-body").text(n.message);

        $("#toastArea").append(toast);

        var instance = new bootstrap.Toast(toast[0], { delay: 7000 });
        toast.on("hidden.bs.toast", function () { toast.remove(); });
        instance.show();
    }

    $("#notifBell").on("click", function () {
        if (unread > 0) {
            setUnread(0);
            post(form.data("read-url"));
        }
    });

    $("#notifClear").on("click", function () {
        $("#notifList").html('<p class="text-muted small px-3 py-3 mb-0" id="notifEmpty">No notifications yet.</p>');
        setUnread(0);
        post(form.data("clear-url"));
    });

    var connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/notifications")
        .withAutomaticReconnect()
        .build();

    connection.on("ReceiveNotification", function (n) {
        addItem(n);
        setUnread(unread + 1);
        showToast(n);
    });

    connection.start().catch(function (err) {
        console.error("SignalR connection failed: " + err);
    });
});
