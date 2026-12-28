// The photos of lines in the ground. localStorage is too small for them, so they are kept in IndexedDB.
const upkeepPhotos = {
    open() {
        return new Promise((resolve, reject) => {
            const request = indexedDB.open("upkeep", 1);
            request.onupgradeneeded = () => request.result.createObjectStore("photos", { keyPath: "id" });
            request.onsuccess = () => resolve(request.result);
            request.onerror = () => reject(request.error);
        });
    },
    // Everything the action asks for is one transaction: all of it is done, or nothing.
    async run(mode, action) {
        const database = await upkeepPhotos.open();
        try {
            return await new Promise((resolve, reject) => {
                const transaction = database.transaction("photos", mode);
                transaction.oncomplete = () => resolve(requests.map(request => request.result));
                transaction.onabort = () => reject(transaction.error || new Error("The photos could not be stored."));
                const requests = action(transaction.objectStore("photos"));
            });
        } finally {
            database.close();
        }
    },
    async load(ids) {
        const photos = await upkeepPhotos.run("readonly", store => ids.map(id => store.get(id)));
        return photos.filter(photo => photo);
    },
    async save(photos) {
        if (photos.length === 0) {
            return;
        }

        // Asks the browser not to clear the data when the device runs low on space.
        navigator.storage?.persist?.().catch(() => { });
        await upkeepPhotos.run("readwrite", store => photos.map(photo => store.put(photo)));
    },
    async remove(ids) {
        if (ids.length > 0) {
            await upkeepPhotos.run("readwrite", store => ids.map(id => store.delete(id)));
        }
    }
};

window.upkeep = {
    photos: upkeepPhotos,
    // Before Blazor starts, so that every page opens in the chosen theme.
    applyTheme() {
        const theme = localStorage.getItem("upkeep-theme") === "dark" ? "dark" : "light";
        document.documentElement.setAttribute("data-theme", theme);
        document.documentElement.setAttribute("data-stil-theme", theme);
    },
    // Counts a page view or an event with GoatCounter, without cookies. Only the Plus page uses it.
    count(url, name, isEvent) {
        if (!url || navigator.webdriver) {
            return;
        }

        const query = new URLSearchParams({ p: name, e: isEvent, rnd: Math.random().toString(36).slice(2) });
        const source = new URLSearchParams(location.search).get("utm_source");
        if (source) {
            query.set("q", new URLSearchParams({ utm_source: source }).toString());
        }
        fetch(`${url}?${query}`, { mode: "no-cors", keepalive: true, credentials: "omit", referrerPolicy: "origin" })
            .catch(() => { });
    },
    registerServiceWorkerUpdates() {
        if (!("serviceWorker" in navigator)) {
            return;
        }

        const notice = document.getElementById("app-update-notice");
        const reloadButton = document.getElementById("app-update-reload");
        if (!notice || !reloadButton) {
            console.error("PWA update notice elements are missing.");
            return;
        }

        let registration;
        let isReloading = false;
        const showNotice = () => {
            notice.hidden = false;
        };

        navigator.serviceWorker.addEventListener("controllerchange", () => {
            if (isReloading) {
                window.location.reload();
            }
        });

        reloadButton.addEventListener("click", () => {
            if (isReloading) {
                return;
            }

            isReloading = true;
            const waitingWorker = registration && registration.waiting;
            if (!waitingWorker) {
                window.location.reload();
                return;
            }

            try {
                waitingWorker.postMessage({ type: "SKIP_WAITING" });
            } catch (error) {
                isReloading = false;
                console.error("Could not activate the pending PWA update.", error);
            }
        });

        navigator.serviceWorker.register("service-worker.js", { updateViaCache: "none" })
            .then(currentRegistration => {
                registration = currentRegistration;
                if (registration.waiting && navigator.serviceWorker.controller) {
                    showNotice();
                }

                registration.addEventListener("updatefound", () => {
                    const installingWorker = registration.installing;
                    if (!installingWorker) {
                        return;
                    }

                    installingWorker.addEventListener("statechange", () => {
                        if (installingWorker.state === "installed" && navigator.serviceWorker.controller) {
                            showNotice();
                        }
                    });
                });

                return registration.update();
            })
            .catch(error => {
                console.error("Could not check for a PWA update.", error);
            });
    },
    async resizePhoto(bytes, contentType) {
        return (await window.upkeep.preparePhoto(bytes, contentType, 1280, 0.75)).dataUrl;
    },
    async preparePhoto(bytes, contentType, maxSide, quality) {
        const bitmap = await createImageBitmap(new Blob([bytes], { type: contentType }));
        const scale = Math.min(1, maxSide / Math.max(bitmap.width, bitmap.height));
        const canvas = document.createElement("canvas");
        canvas.width = Math.max(1, Math.round(bitmap.width * scale));
        canvas.height = Math.max(1, Math.round(bitmap.height * scale));
        const context = canvas.getContext("2d");
        if (!context) {
            bitmap.close();
            throw new Error("Could not prepare the image canvas.");
        }

        context.fillStyle = "#fff";
        context.fillRect(0, 0, canvas.width, canvas.height);
        context.drawImage(bitmap, 0, 0, canvas.width, canvas.height);
        bitmap.close();
        return { dataUrl: canvas.toDataURL("image/jpeg", quality), width: canvas.width, height: canvas.height };
    },
    downloadFile(filename, content, contentType = "application/json;charset=utf-8") {
        const blob = new Blob([content], { type: contentType });
        const url = URL.createObjectURL(blob);
        const link = document.createElement("a");
        link.href = url;
        link.download = filename;
        link.click();
        window.setTimeout(() => URL.revokeObjectURL(url), 1000);
    },
    openFilePicker(id) {
        document.getElementById(id)?.click();
    },
    clearFileInput(id) {
        const input = document.getElementById(id);
        if (input) {
            input.value = "";
        }
    }
};
