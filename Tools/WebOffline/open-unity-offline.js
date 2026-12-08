(() => {
  'use strict';

  const manifest = globalThis.ruralOfflineManifest;
  delete globalThis.ruralOfflineManifest;

  const loaderBase = new URL('.', document.currentScript.src);
  const canvas = document.getElementById('unity-canvas');
  canvas.addEventListener('contextmenu', event => event.preventDefault());
  const launchOverlay = document.getElementById('launch-overlay');
  const launchStatus = document.getElementById('launch-status');
  const progressBar = document.getElementById('launch-progress');
  const progressNote = document.getElementById('launch-percentage');
  const launchDetails = document.getElementById('launch-details');
  const setupNote = document.getElementById('setup-note');
  const errorPanel = document.getElementById('launch-error');
  const progressNotes = document.getElementById('progress-notes');
  const blobUrls = [];

  function showError(error) {
    launchStatus.textContent = '试玩启动失败';
    launchDetails.textContent = String(error?.message || error || '');
    setupNote.hidden = false;
    errorPanel.hidden = false;
    progressNotes.hidden = true;
    launchOverlay.setAttribute('aria-busy', 'false');
  }

  function loadScript(name) {
    return new Promise((resolve, reject) => {
      const script = document.createElement('script');
      script.src = new URL(name, loaderBase).href;
      script.onload = () => { script.remove(); resolve(); };
      script.onerror = () => { script.remove(); reject(new Error('无法读取 WebOffline/' + name)); };
      document.head.append(script);
    });
  }

  function decodeBase64(text) {
    if (typeof Uint8Array.fromBase64 === 'function') return Uint8Array.fromBase64(text);
    const binary = atob(text);
    const bytes = new Uint8Array(binary.length);
    for (let i = 0; i < binary.length; i++) bytes[i] = binary.charCodeAt(i);
    return bytes;
  }

  async function checkDigest(bytes, expected, name) {
    const digest = await crypto.subtle.digest('SHA-256', bytes);
    const hex = Array.from(new Uint8Array(digest), value => value.toString(16).padStart(2, '0')).join('');
    if (hex !== expected) throw new Error('文件校验失败，请重新解压 WebOffline/' + name);
  }

  async function readAsset(key, advance) {
    const { mime, size, chunks } = manifest[key];
    const parts = [];
    let record = null;
    globalThis.ruralOfflineChunk = (chunkKey, index, value) => {
      if (chunkKey === key && index === parts.length && record === null) record = value;
    };
    try {
      for (const chunk of chunks) {
        await loadScript(chunk.name);
        if (typeof record !== 'string') throw new Error('资源损坏：WebOffline/' + chunk.name);
        const bytes = decodeBase64(record);
        record = null;
        if (bytes.byteLength !== chunk.bytes) throw new Error('文件大小错误：WebOffline/' + chunk.name);
        await checkDigest(bytes, chunk.sha256, chunk.name);
        parts.push(bytes);
        advance();
      }
    } finally {
      delete globalThis.ruralOfflineChunk;
    }
    const compressed = new Blob(parts, { type: 'application/gzip' });
    parts.length = 0;
    const rawStream = compressed.stream().pipeThrough(new DecompressionStream('gzip'));
    const raw = await new Response(rawStream, { headers: { 'Content-Type': mime } }).blob();
    if (raw.size !== size) throw new Error('解压后的 ' + key + ' 文件大小不正确');
    const url = URL.createObjectURL(raw);
    blobUrls.push(url);
    return url;
  }

  function progress(value) {
    const percent = Math.min(100, Math.round(value * 100));
    progressBar.value = percent;
    progressNote.textContent = percent + '%';
  }

  async function play() {
    if (!globalThis.WebAssembly || !globalThis.DecompressionStream || !globalThis.crypto?.subtle) {
      throw new Error('当前浏览器缺少 WebAssembly、解压或文件校验支持。请使用最新版 Edge 或 Chrome。');
    }
    const required = ['data', 'framework', 'code'];
    const chunks = required.reduce((total, key) => total + manifest[key].chunks.length, 0);
    let loaded = 0;
    const advance = () => progress(++loaded / chunks * 0.48);
    const url = {};
    for (const key of required) url[key] = await readAsset(key, advance);
    await loadScript('loader.js');

    launchStatus.textContent = '正在启动 Unity 场景';
    await globalThis.createUnityInstance(canvas, {
      dataUrl: url.data,
      frameworkUrl: url.framework,
      codeUrl: url.code,
      companyName: 'Rural Culture Studio',
      productName: '溪桥古村',
      productVersion: '0.1.0',
      webglContextAttributes: { preserveDrawingBuffer: false },
      showBanner(message, type) {
        if (type === 'error') showError(message);
        else if (type === 'warning') console.warn(message);
      },
    }, value => progress(0.48 + value * 0.52));
    progress(1);
    if (errorPanel.hidden) launchOverlay.hidden = true;
    canvas.focus();
  }

  function releaseBlobUrls() {
    for (const url of blobUrls.splice(0)) URL.revokeObjectURL(url);
  }

  window.addEventListener('pagehide', event => {
    if (!event.persisted) releaseBlobUrls();
  });
  play().catch(showError).finally(releaseBlobUrls);
})();
