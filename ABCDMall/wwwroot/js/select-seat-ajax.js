$(function () {
    let pending = false;
    $("button.seat").on("click", function () {
        if (pending) return;

        if ($(this).hasClass("unavailable")) return;

        pending = true;

        var seatId = $(this).data("id");
        var select = ($(this).hasClass("selected") ? false : true);
        $.ajax({
            type: "GET",
            url: "/customer/room/select-seat",
            data: {
                seatId: seatId,
                select: select
            },
            success: function (response) {

            }
        }).always(() => pending = false);
    });
});