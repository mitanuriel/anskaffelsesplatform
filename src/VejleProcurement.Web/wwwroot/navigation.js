// Move focus as well as scrolling when Blazor handles the fragment link.
document.addEventListener("click", (event) => {
    if (!event.target.closest("a.skip-link") || event.altKey || event.ctrlKey || event.metaKey || event.shiftKey) {
        return;
    }

    event.preventDefault();
    document.getElementById("main-content").focus();
}, { capture: true });

// Keep native link behavior for Enter, pointer events, and modified keys.
document.addEventListener("keydown", (event) => {
    if (event.key !== " " || event.altKey || event.ctrlKey || event.metaKey || event.shiftKey) {
        return;
    }

    const card = event.target.closest("a.task-card");
    if (card) {
        event.preventDefault();
        if (!event.repeat) {
            card.click();
        }
    }
});
