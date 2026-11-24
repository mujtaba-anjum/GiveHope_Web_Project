$(function () {
    var timer;

    $("#searchBox").on("keyup", function () {
        var box = $(this);

        clearTimeout(timer);
        timer = setTimeout(function () {
            $.get(box.data("url"), { term: box.val() }, function (html) {
                $("#campaignList").html(html);
            });
        }, 300);
    });
});
