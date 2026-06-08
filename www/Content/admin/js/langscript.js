$("#Language").change(function () {
    $.ajax({
        url: "/management/_language/langchange",
        type: "post",
        dataType: "json",
        data: {
            "lng_ID": $("#Language").val(),
            "pglnk": $(location).attr("href")
        }
    });
});
