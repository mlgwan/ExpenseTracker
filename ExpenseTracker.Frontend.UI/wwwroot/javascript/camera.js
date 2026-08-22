let stream = null;
function computeScaledDimensions(width, height, maxWidth, maxHeight) {
    const scale = Math.min(maxWidth / width, maxHeight / height, 1); // never upscale
    return {
        width: Math.round(width * scale),
        height: Math.round(height * scale)
    };
}

export async function startCamera(videoElementId) {
    const video = document.getElementById(videoElementId);
    try {
        stream = await navigator.mediaDevices.getUserMedia({
            video: { facingMode: "environment" },
            audio: false
        });
        video.srcObject = stream;
        await video.play();
        return { success: true };
    } catch (err) {
        return { success: false, error: err.name + ": " + err.message };
    }
}

async function waitForVideoReady(video) {
    if (video.videoWidth > 0 && video.videoHeight > 0) return;
    await new Promise(resolve => {
        const check = () => {
            if (video.videoWidth > 0 && video.videoHeight > 0) resolve();
            else requestAnimationFrame(check);
        };
        check();
    });
}

export async function capturePhoto(videoElementId, canvasElementId, maxWidth, maxHeight) {
    const video = document.getElementById(videoElementId);
    const canvas = document.getElementById(canvasElementId);

    await waitForVideoReady(video);

    const { width, height } = computeScaledDimensions(video.videoWidth, video.videoHeight, maxWidth, maxHeight);

    canvas.width = width;
    canvas.height = height;
    canvas.getContext("2d").drawImage(video, 0, 0, width, height);

    const blob = await new Promise(resolve => canvas.toBlob(resolve, "image/jpeg", 0.9));
    if (!blob) {
        throw new Error("Canvas produced an empty image — capture failed.");
    }

    return blob; // framework auto-wraps this into IJSStreamReference on the .NET side
}

export function stopCamera() {
    if (stream) {
        stream.getTracks().forEach(t => t.stop());
        stream = null;
    }
}
