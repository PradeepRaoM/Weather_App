window.checkMapContainerExists = function () {
    return !!document.getElementById("weatherMap");
};

window.initializeMap = function (apiKey, layerName) {
    const mapContainer = document.getElementById("weatherMap");

    if (!mapContainer) {
        console.error("Map container not found");
        return;
    }

    // Clean up old map if exists
    if (window.weatherMapInstance) {
        window.weatherMapInstance.remove();
        window.weatherMapInstance = null;
        window.currentOverlayLayer = null;
    }

    const map = L.map(mapContainer).setView([20.5937, 78.9629], 5);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 18,
        attribution: '&copy; OpenStreetMap contributors'
    }).addTo(map);

    const overlay = L.tileLayer(`https://tile.openweathermap.org/map/${layerName}/{z}/{x}/{y}.png?appid=${apiKey}`, {
        maxZoom: 18,
        attribution: '&copy; <a href="https://openweathermap.org/">OpenWeatherMap</a>'
    }).addTo(map);

    window.weatherMapInstance = map;
    window.currentOverlayLayer = overlay;

    console.log(" Map initialized with overlay:", layerName);
};

window.changeOverlay = function (layerName, apiKey) {
    if (!window.weatherMapInstance) {
        console.warn(" Map not initialized yet");
        return;
    }

    if (window.currentOverlayLayer) {
        window.weatherMapInstance.removeLayer(window.currentOverlayLayer);
    }

    const newOverlay = L.tileLayer(`https://tile.openweathermap.org/map/${layerName}/{z}/{x}/{y}.png?appid=${apiKey}`, {
        maxZoom: 18,
        attribution: '&copy; <a href="https://openweathermap.org/">OpenWeatherMap</a>'
    });

    newOverlay.addTo(window.weatherMapInstance);
    window.currentOverlayLayer = newOverlay;

    console.log(" Map overlay changed to:", layerName);
};
