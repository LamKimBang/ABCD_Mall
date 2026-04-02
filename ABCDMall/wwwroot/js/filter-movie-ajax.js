$(function () {
    $("#genreFilterButton").on("click", function () {
        var genreId = $("#genreFilterInput").val();
        $.ajax({
            type: "GET",
            url: "/customer/movie/find-by-genre",
            data: {
                genreId: genreId
            },
            success: function (movies) {
                var result = "";
                for (var i = 0; i < movies.length; i++) {
                    result += "<div class='col-sm-6 col-md-3 col-lg-3' style='height:500px'>"
                    result += "<div class='shop-item'>"
                    result += "<div class='shop-item-image'>"
                    result += "<img src='/images/movie/poster/" + movies[i].moviePoster + "' alt='" + movies[i].movieName + "' style='aspect-ratio:71/105' />"
                    result += "<div class='shop-item-detail'><a class='btn btn-round btn-b' href='/customer/movie/details?movieId=" + movies[i].movieId + "'><span class='icon-video'> More Details</span></a></div>"
                    result += "</div>"
                    result += "<h4 class='shop-item-title font-alt'><a href='#'>" + movies[i].movieName + "</a></h4>"
                    result += "</div>"
                    result += "</div>"
                }
                $("#movieList").html(result);
            }
        });
    });
});