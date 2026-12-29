function showAppModal() {
    const modal = document.getElementById('app-modal');
    if (modal instanceof HTMLDialogElement) {
        modal.showModal();
    }
}

function closeAppModal() {
    const modal = document.getElementById('app-modal');
    if (modal instanceof HTMLDialogElement) {
        modal.close();
    }
}

document.body.addEventListener('htmx:after:swap', (e) => {
    const trigger = e.target.closest?.('[data-open-modal]');
    if (!trigger) return;

    const modal = document.getElementById(trigger.dataset.openModal);
    if (modal instanceof HTMLDialogElement) {
        modal.showModal();
    }
});