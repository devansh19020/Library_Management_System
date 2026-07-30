function readNewspaper(name) {
    alert("Opening " + name + " for reading.");
}


function searchTable(inputId, tableId) {

    const input = document.getElementById(inputId);

    if (!input) {
        return;
    }

    const filter = input.value.toLowerCase();

    const table = document.getElementById(tableId);

    if (!table) {
        return;
    }

    const rows = table
        .getElementsByTagName("tbody")[0]
        .getElementsByTagName("tr");


    for (let i = 0; i < rows.length; i++) {

        const text = rows[i].innerText.toLowerCase();

        if (text.includes(filter)) {
            rows[i].style.display = "";
        }
        else {
            rows[i].style.display = "none";
        }
    }
}


function filterCategory(category, button) {

    const table = document.getElementById("booksTable");

    if (!table) {
        return;
    }

    const rows = table
        .getElementsByTagName("tbody")[0]
        .getElementsByTagName("tr");


    for (let i = 0; i < rows.length; i++) {

        const rowCategory =
            rows[i].getAttribute("data-category");

        if (
            category === "all" ||
            rowCategory === category
        ) {
            rows[i].style.display = "";
        }
        else {
            rows[i].style.display = "none";
        }
    }


    const buttons =
        document.querySelectorAll(".category");


    buttons.forEach(function (item) {
        item.classList.remove("active");
    });


    button.classList.add("active");
}