// Counts down to the deadline of a quiz attempt. The page renders
// <span id="cbtimer" data-deadline="2026-12-03T12:00:00Z"></span> and a submit button with id "cb-submit".
// At zero the answers are submitted. The server also enforces the deadline.
(function () {
    var running = null;

    function pad(n) { return n < 10 ? '0' + n : '' + n; }

    function start() {
        var el = document.getElementById('cbtimer');
        if (!el || el.dataset.ready) return;
        el.dataset.ready = '1';
        var end = new Date(el.dataset.deadline).getTime();
        if (isNaN(end)) return;
        if (running) clearInterval(running);
        running = setInterval(function () {
            var left = Math.max(0, Math.floor((end - Date.now()) / 1000));
            el.textContent = pad(Math.floor(left / 3600)) + ':' + pad(Math.floor(left / 60) % 60) + ':' + pad(left % 60);
            if (left === 0) {
                clearInterval(running);
                var b = document.getElementById('cb-submit');
                if (b) b.click();
            }
        }, 500);
    }

    new MutationObserver(start).observe(document.documentElement, { childList: true, subtree: true });
    document.addEventListener('DOMContentLoaded', start);
})();
