document.addEventListener("DOMContentLoaded", () => {
    const alerts = document.querySelectorAll(".alert");

    alerts.forEach((alert) => {
        window.setTimeout(() => {
            alert.style.transition = "opacity .3s ease";
            alert.style.opacity = "0";
        }, 4500);
    });
});
