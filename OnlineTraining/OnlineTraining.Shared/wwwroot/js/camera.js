window.openNativeCamera = (inputId) => {
    const input = document.getElementById(inputId);
    if (!input) return;

    input.setAttribute("capture", "environment");
    input.click();
};

window.triggerInput = (element) => {
    element.click();
};
