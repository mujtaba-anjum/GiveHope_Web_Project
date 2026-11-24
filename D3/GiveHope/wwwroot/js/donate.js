$(function () {

    $(document).on("click", ".btn-donate", function () {
        $("#donateCampaignId").val($(this).data("id"));
        $("#donateCampaignTitle").text($(this).data("title"));
        $("#donateMessage").addClass("d-none").text("");
    });

    $("#donateForm").on("submit", function (e) {
        e.preventDefault();

        var form = $(this);
        var campaignId = $("#donateCampaignId").val();
        var message = $("#donateMessage");

        $.ajax({
            type: "POST",
            url: form.data("url"),
            data: form.serialize(),     
            success: function (res) {
                message.removeClass("d-none text-success text-danger");

                if (res.success) {
                    message.addClass("text-success").text(res.message);

                    var card = $('.campaign-card[data-id="' + campaignId + '"]');
                    card.find(".progress-bar").css("width", res.percent + "%");
                    card.find(".raised-text").text("Rs. " + Number(res.raised).toLocaleString() + " raised");

                    if (res.status === "Completed") {
                        card.find(".donate-area").html('<span class="tag tag-peach">Completed</span>');
                    }

                    setTimeout(function () {
                        bootstrap.Modal.getInstance(document.getElementById("donateModal")).hide();
                        form[0].reset();
                        message.addClass("d-none");

                        if ($("#donationHistory").length) {
                            location.reload();
                        }
                    }, 1200);
                } else {
                    message.addClass("text-danger").text(res.message || "Please login again.");
                }
            },
            error: function () {
                message.removeClass("d-none text-success").addClass("text-danger")
                       .text("Something went wrong. Please try again.");
            }
        });
    });
});
