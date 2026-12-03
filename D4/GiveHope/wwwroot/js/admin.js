$(function () {

    $(document).on("click", ".btn-admin-action", function () {
        var button = $(this);

        var confirmText = button.data("confirm");
        if (confirmText && !window.confirm(confirmText)) {
            return;
        }

        var data = {
            id: button.data("id"),
            __RequestVerificationToken: $("#antiForgeryForm input[name='__RequestVerificationToken']").val()
        };

        if (button.data("status")) {
            data.status = button.data("status");
        }

        button.prop("disabled", true);

        $.post(button.data("url"), data, function (res) {
            $("#adminMessage")
                .removeClass("d-none alert-success alert-danger")
                .addClass(res.success ? "alert-success" : "alert-danger")
                .text(res.message);

            if (!res.success) {
                button.prop("disabled", false);
                return;
            }

            if (button.data("after") === "remove") {
                button.closest("tr").fadeOut(300, function () { $(this).remove(); });
            } else {
                setTimeout(function () { location.reload(); }, 700);
            }
        }).fail(function () {
            button.prop("disabled", false);
            alert("Something went wrong. Please try again.");
        });
    });
});
