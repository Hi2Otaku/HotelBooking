// room-list.js 
function autoSubmitSearch(input) {
    clearTimeout(input.searchTimeout);
    input.searchTimeout = setTimeout(() => {
        const form = input.closest('form');
        if (form) {
            let pageNumberInput = form.querySelector('input[name="PageNumber"]');
            if (!pageNumberInput) {
                pageNumberInput = document.createElement('input');
                pageNumberInput.type = 'hidden';
                pageNumberInput.name = 'PageNumber';
                form.appendChild(pageNumberInput);
            }
            pageNumberInput.value = '1';

            form.submit();
        }
    }, 500);
}

document.addEventListener('DOMContentLoaded', function () {
    const applyButton = document.querySelector('.filter-section button[type="submit"]');
    if (applyButton) {
        applyButton.addEventListener('click', function (e) {
            e.preventDefault();
            const form = document.getElementById('filterForm');
            if (form) {
                let pageNumberInput = form.querySelector('input[name="PageNumber"]');
                if (pageNumberInput) {
                    pageNumberInput.value = '1';
                }
                form.submit();
            }
        });
    }

    const sortSelects = document.querySelectorAll('.stats-bar select');
    sortSelects.forEach(select => {
        select.addEventListener('change', function () {
            const currentUrl = new URL(window.location);
            const params = new URLSearchParams(currentUrl.search);

            params.set(this.name, this.value);

            if (this.name === 'SortBy' || this.name === 'SortDirection' || this.name === 'PageSize') {
                params.set('PageNumber', '1');
            }

            window.location.href = currentUrl.pathname + '?' + params.toString();
        });
    });
});