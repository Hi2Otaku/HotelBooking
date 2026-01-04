document.addEventListener("DOMContentLoaded", function () {
    const priceInput = document.getElementById('priceInput');
    const form = document.getElementById('myForm');

    if (!priceInput || !form) return;

    function formatCurrencyVND(value) {
        const number = value.replace(/[^\d]/g, '');
        return number.replace(/\B(?=(\d{3})+(?!\d))/g, ".");
    }

    priceInput.addEventListener('input', function () {
        const rawValue = priceInput.value.replace(/\./g, '');
        const formatted = formatCurrencyVND(rawValue);

        const cursorPosition = priceInput.selectionStart;
        const oldLength = priceInput.value.length;
        priceInput.value = formatted;
        const newLength = formatted.length;
        const diff = newLength - oldLength;

        priceInput.setSelectionRange(cursorPosition + diff, cursorPosition + diff);
    });

    priceInput.value = formatCurrencyVND(priceInput.value.replace(/\./g, ''));

    form.addEventListener('submit', function (e) {
        e.preventDefault();
        priceInput.value = priceInput.value.replace(/\./g, '');
        Swal.fire({
            title: "Do you want to save the changes?",
            showCancelButton: true,
            confirmButtonText: "Save",
        }).then((result) => {
            if (result.isConfirmed) {          
                Swal.fire("Saved!", "", "success").then(() => {
                    form.submit(); 
                });
            } else if (result.isDenied) {
                Swal.fire("Changes are not saved", "", "info");
            }
        });
    });
});
