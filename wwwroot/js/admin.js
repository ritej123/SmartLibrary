(() => {
    const counters = document.querySelectorAll("[data-count-up]");
    const numberFormat = new Intl.NumberFormat("fr-FR");
    const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    const animateCounter = (element) => {
        const target = Number.parseInt(element.dataset.countUp, 10);
        if (!Number.isFinite(target) || target < 0) {
            return;
        }

        if (reduceMotion || target === 0) {
            element.textContent = numberFormat.format(target);
            return;
        }

        const duration = 900;
        const start = performance.now();
        const update = (now) => {
            const progress = Math.min((now - start) / duration, 1);
            const easedProgress = 1 - Math.pow(1 - progress, 3);
            element.textContent = numberFormat.format(Math.round(target * easedProgress));

            if (progress < 1) {
                window.requestAnimationFrame(update);
            }
        };

        window.requestAnimationFrame(update);
    };

    if (!("IntersectionObserver" in window)) {
        counters.forEach(animateCounter);
        return;
    }

    const observer = new IntersectionObserver((entries, currentObserver) => {
        entries.forEach((entry) => {
            if (entry.isIntersecting) {
                animateCounter(entry.target);
                currentObserver.unobserve(entry.target);
            }
        });
    }, { threshold: 0.35 });

    counters.forEach((counter) => observer.observe(counter));
})();
