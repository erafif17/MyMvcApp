document.body.addEventListener('htmx:after:swap', (e) => {
    const trigger = e.target.closest?.('[data-open-modal]');
    if (!trigger) {
        return;
    }

    const modal = document.getElementById(trigger.dataset.openModal);
    if (modal instanceof HTMLDialogElement) {
        modal.showModal();
    }
});

document.addEventListener('click', (e) => {
    const closer = e.target.closest('[data-close-modal]');
    if (!closer) {
        return;
    }

    const modal = document.getElementById(closer.dataset.closeModal);
    if (modal instanceof HTMLDialogElement) {
        modal.close();
    }
});