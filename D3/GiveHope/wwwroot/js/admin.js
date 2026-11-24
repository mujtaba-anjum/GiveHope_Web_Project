$(function () {

    $(".btn-ngo-action").on("click", function () {
        var button = $(this);
        var row = button.closest("tr");
        var token = $("#antiForgeryForm input[name='__RequestVerificationToken']").val();

        $.post(
            button.data("url"),
            {
                id: button.data("id"),
                status: button.data("status"),
                __RequestVerificationToken: token
            },
            function (res) {
                if (res.success) {
                    row.fadeOut(300, function () { $(this).remove(); });
                    $("#adminMessage").text(res.message).removeClass("d-none");
                } else {
                    alert(res.message);
                }
            }
        );
    });
});
