// Filter forms marked with data-auto-submit send themselves as soon as a choice changes.
// Kept out of the HTML (no onchange="..."), so the Content Security Policy can forbid inline scripts.
// One delegated listener on the document keeps working after Blazor's enhanced navigation.
document.addEventListener('change', (event) => {
    const form = event.target.closest('form[data-auto-submit]');

    if (form && event.target.matches('select')) {
        form.requestSubmit();
    }
});
