(function () {
    const productContainerId = 'productContainer';
    const searchFormId = 'productSearchForm';

    async function loadProducts(page) {
        const form = document.getElementById(searchFormId);
        const container = document.getElementById(productContainerId);

        if (!form || !container) {
            return;
        }

        const baseUrl = form.dataset.productsUrl || form.getAttribute('action') || window.location.pathname;
        const searchInput = form.querySelector('[name="searchString"]');
        const url = new URL(baseUrl, window.location.origin);

        url.searchParams.set('pg', page || 1);
        url.searchParams.set('searchString', searchInput ? searchInput.value : '');

        container.classList.add('is-loading');

        try {
            const response = await fetch(url.toString(), {
                headers: {
                    'X-Requested-With': 'XMLHttpRequest'
                }
            });

            if (!response.ok) {
                throw new Error('Neuspjelo učitavanje proizvoda.');
            }

            container.innerHTML = await response.text();
            window.history.replaceState({}, '', url.toString());
            container.scrollIntoView({ behavior: 'smooth', block: 'start' });
        } catch (error) {
            console.error(error);
        } finally {
            container.classList.remove('is-loading');
        }
    }

    document.addEventListener('DOMContentLoaded', function () {
        const form = document.getElementById(searchFormId);

        if (form) {
            form.addEventListener('submit', function (event) {
                event.preventDefault();
                loadProducts(1);
            });
        }

        document.addEventListener('click', function (event) {
            const link = event.target.closest('.product-page-link');

            if (!link || link.closest('.disabled')) {
                return;
            }

            event.preventDefault();
            loadProducts(link.dataset.page);
        });
    });
}());
