$(function () {
    $("#brandFilterButton").on("click", function () {
        var floorId = $("#floorFilterInput").val();
        var brandTypeId = $("#brandTypeFilterInput").val();
        $.ajax({
            type: "GET",
            url: "/brand/filter",
            data: {
                brandTypeId: brandTypeId,
                floorId: floorId
            },
            success: function (brands) {
                var result = "";
                for (var i = 0; i < brands.length; i++) {
                    result += "<div class='col-sm-6 col-md-3 col-lg-3' style='height: 500px'>";
                    result += "<div class='shop-item'>";
                    result += "<div class='shop-item-image'>";
                    result += "<img src='/assets/images/brands/" + brands[i].brandImage + "' style='aspect-ratio:70/100' />";
                    result += "<div class='shop-item-detail'><a class='btn btn-round btn-b' href='/brand/details?id=" + brands[i].brandId + "'><span class='icon-basket'>See more</span></a></div>";
                    result += "</div>";
                    result += "<h4 class='shop-item-title font-alt'><a href='/brand/details?id=" + brands[i].brandId + "'>" + brands[i].brandName + "</a></h4>";
                    result += "</div>";
                    result += "</div>";
                }
                $("#brandList").html(result);
            }
        });
    });
});