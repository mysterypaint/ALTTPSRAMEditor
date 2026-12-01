window.alttpSramEditor = {
    downloadFile: function (fileName, bytes) {
        const blob = new Blob([bytes], { type: "application/octet-stream" });
        const link = document.createElement("a");
        const url = URL.createObjectURL(blob);
        link.download = fileName;
        link.href = url;

        try {
            document.body.appendChild(link);
            link.click();
        } finally {
            link.remove();
            // Give the browser time to start reading the blob before revoking the URL.
            setTimeout(() => URL.revokeObjectURL(url), 1000);
        }
    }
};
