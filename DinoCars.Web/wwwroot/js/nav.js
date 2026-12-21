// Closes the mobile menu after a link or button inside it is tapped.
// One delegated listener on the document, so it keeps working after Blazor's
// enhanced navigation replaces the page content.
document.addEventListener('click', (event) => {
    if (!event.target.closest('.main-nav a, .main-nav button, .nav-cta')) {
        return;
    }

    const toggle = document.getElementById('nav-toggle');
    if (toggle) {
        toggle.checked = false;
    }
});

// The header dropdowns (<details>: language, staff) open and close by themselves; this closes an open one on a click outside it
// or on Escape, like any menu.
document.addEventListener('click', (event) => {
    document.querySelectorAll('details.nav-dropdown[open]').forEach((menu) => {
        if (!menu.contains(event.target)) {
            menu.open = false;
        }
    });
});

document.addEventListener('keydown', (event) => {
    if (event.key !== 'Escape') {
        return;
    }

    document.querySelectorAll('details.nav-dropdown[open]').forEach((menu) => {
        menu.open = false;
        menu.querySelector('summary')?.focus();
    });
});
