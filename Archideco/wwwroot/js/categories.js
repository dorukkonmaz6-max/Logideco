window.addEventListener('DOMContentLoaded', () => {
    new Sortable(document.getElementById('sortable-list-1'), {
        animation: 150,
        handle: '.fa-bars',
        ghostClass: 'sortable-ghost'
    });

    new Sortable(document.getElementById('sortable-list-2'), {
        animation: 150,
        handle: '.fa-bars',
        ghostClass: 'sortable-ghost'
    });

    new Sortable(document.getElementById('sortable-list-3'), {
        animation: 150,
        handle: '.fa-bars',
        ghostClass: 'sortable-ghost'
    });
});