window.upkeep = {
    async resizePhoto(bytes, contentType) {
        const bitmap = await createImageBitmap(new Blob([bytes], { type: contentType }));
        const scale = Math.min(1, 1280 / Math.max(bitmap.width, bitmap.height));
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
        return canvas.toDataURL("image/jpeg", 0.75);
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
    clearFileInput(id) {
        const input = document.getElementById(id);
        if (input) {
            input.value = "";
        }
    }
};
