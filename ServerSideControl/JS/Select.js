// Usamos una función anónima para evitar conflictos de variables globales.
(function () {
    document.addEventListener('DOMContentLoaded', function () {
        let containers = document.querySelectorAll('.zr-select');
        containers.forEach(container => {
            container.dataset.jsInitialized = true;
        });
    });
})();
