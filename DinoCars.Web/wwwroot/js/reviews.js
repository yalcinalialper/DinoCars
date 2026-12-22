// "Lees verder" on long Google reviews: shows or hides the rest of the text.
// One delegated listener on the document keeps working after Blazor's enhanced navigation and for
// reviews that stream in after the page. Without JavaScript the full text stays visible (see the CSS).
document.addEventListener('click', (event) => {
    const toggle = event.target.closest('.review-toggle');
    if (!toggle) {
        return;
    }

    const text = document.getElementById(toggle.getAttribute('aria-controls'));
    if (!text) {
        return;
    }

    const expand = toggle.getAttribute('aria-expanded') !== 'true';
    text.classList.toggle('is-open', expand);
    toggle.setAttribute('aria-expanded', String(expand));
    toggle.textContent = expand ? toggle.dataset.less : toggle.dataset.more; // texts in the page's language
});
