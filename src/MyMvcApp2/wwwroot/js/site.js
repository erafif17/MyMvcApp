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
    const closer = e.target.closest('[data-close]');
    if (!closer) return;

    const target = document.getElementById(closer.dataset.close);
    if (!target) return;

    if (target instanceof HTMLDialogElement) {
        target.close();
    } else if (target.classList.contains('toast')) {
        // Keep the empty container so future htmx <hx-partial id="app-toast"> swaps still work
        target.replaceChildren();
    } else {
        target.hidden = true;
    }
});

document.body.addEventListener('htmx:after:swap', () => {
    const toast = document.querySelector('#app-toast .alert');
    if (!toast) {
        return;
    }

    // Two rAFs so the initial opacity: 0 is painted before adding the class
    requestAnimationFrame(() => {
        requestAnimationFrame(() => toast.classList.add('is-visible'));
    });

    // Fade out, then remove from the DOM
    setTimeout(() => {
        toast.classList.remove('is-visible');

        toast.addEventListener('transitionend', () => toast.remove(), { once: true });
        setTimeout(() => toast.remove(), 400); // fallback if transitionend never fires
    }, 3000);
});