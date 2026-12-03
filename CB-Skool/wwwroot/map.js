// Draws the group map (G7). The page renders <div id="cbmap" data-points='[{"lat":..,"lng":..,"label":".."}]'>.
// Leaflet is loaded only when such a div appears, so other pages stay light.
(function () {
    var leafletLoading = false;

    function load(cb) {
        if (window.L) { cb(); return; }
        if (leafletLoading) { setTimeout(function () { load(cb); }, 100); return; }
        leafletLoading = true;
        var css = document.createElement('link');
        css.rel = 'stylesheet';
        css.href = 'https://unpkg.com/leaflet@1.9.4/dist/leaflet.css';
        document.head.appendChild(css);
        var js = document.createElement('script');
        js.src = 'https://unpkg.com/leaflet@1.9.4/dist/leaflet.js';
        js.onload = cb;
        document.head.appendChild(js);
    }

    function draw() {
        var el = document.getElementById('cbmap');
        if (!el || el.dataset.ready) return;
        el.dataset.ready = '1';
        var points = [];
        try { points = JSON.parse(el.dataset.points || '[]'); } catch (e) { }
        load(function () {
            var map = L.map(el).setView([26.8, 30.8], 5);
            L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
                maxZoom: 18,
                attribution: '&copy; OpenStreetMap contributors'
            }).addTo(map);
            var bounds = [];
            points.forEach(function (p) {
                L.marker([p.lat, p.lng]).addTo(map).bindPopup(p.label);
                bounds.push([p.lat, p.lng]);
            });
            if (bounds.length > 0) map.fitBounds(bounds, { padding: [30, 30], maxZoom: 9 });
        });
    }

    // Pages change without a full reload (enhanced navigation), so watch for the map div.
    new MutationObserver(draw).observe(document.documentElement, { childList: true, subtree: true });
    document.addEventListener('DOMContentLoaded', draw);
})();
