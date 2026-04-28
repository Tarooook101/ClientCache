function isQuotaError(e) {
    return (
        e instanceof DOMException &&
        (e.name === 'QuotaExceededError' ||
            e.name === 'NS_ERROR_DOM_QUOTA_REACHED' ||
            e.code === 22 ||
            e.code === 1014)
    );
}

function quotaError(storeName, key, valueLength) {
    return new DOMException(
        `QuotaExceededError: ${storeName} quota exceeded while writing key ` +
        `"${key}" (${valueLength.toLocaleString()} chars). ` +
        `Clear storage or reduce payload size.`,
        'QuotaExceededError'
    );
}

// ── 1. localStorage ───────────────────────────────────────────────────────────

export function localStorageWrite(key, value) {
    const start = performance.now();
    try {
        localStorage.setItem(key, value);
    } catch (e) {
        if (isQuotaError(e)) return -1;
        throw e;
    }
    return performance.now() - start;
}

export function localStorageRead(key) {
    const start = performance.now();
    const value = localStorage.getItem(key);
    return { value, elapsedMs: performance.now() - start };
}

export function localStorageRemove(key) { localStorage.removeItem(key); }
export function localStorageClear() { localStorage.clear(); }

// ── 2. sessionStorage ─────────────────────────────────────────────────────────

export function sessionStorageWrite(key, value) {
    const start = performance.now();
    try {
        sessionStorage.setItem(key, value);
    } catch (e) {
        if (isQuotaError(e)) return -1;
        throw e;
    }
    return performance.now() - start;
}

export function sessionStorageRead(key) {
    const start = performance.now();
    const value = sessionStorage.getItem(key);
    return { value, elapsedMs: performance.now() - start };
}

export function sessionStorageRemove(key) { sessionStorage.removeItem(key); }
export function sessionStorageClear() { sessionStorage.clear(); }

// ── 3. IndexedDB ──────────────────────────────────────────────────────────────

function openIndexedDb(dbName, storeName) {
    return new Promise((resolve, reject) => {
        const request = indexedDB.open(dbName, 1);
        request.onupgradeneeded = () => {
            const db = request.result;
            if (!db.objectStoreNames.contains(storeName))
                db.createObjectStore(storeName);
        };
        request.onsuccess = () => resolve(request.result);
        request.onerror = () => reject(request.error);
    });
}

export async function indexedDbWrite(dbName, storeName, key, value) {
    const start = performance.now();
    const db = await openIndexedDb(dbName, storeName);
    await new Promise((resolve, reject) => {
        const req = db.transaction(storeName, 'readwrite')
            .objectStore(storeName)
            .put(value, key);
        req.onsuccess = () => resolve();
        req.onerror = () => reject(req.error);
    });
    db.close();
    return performance.now() - start;
}

export async function indexedDbRead(dbName, storeName, key) {
    const db = await openIndexedDb(dbName, storeName);
    const start = performance.now();
    const value = await new Promise((resolve, reject) => {
        const req = db.transaction(storeName, 'readonly')
            .objectStore(storeName)
            .get(key);
        req.onsuccess = () => resolve(req.result);
        req.onerror = () => reject(req.error);
    });
    db.close();
    return { value: value ?? null, elapsedMs: performance.now() - start };
}

export async function indexedDbRemove(dbName, storeName, key) {
    const db = await openIndexedDb(dbName, storeName);
    await new Promise((resolve, reject) => {
        const req = db.transaction(storeName, 'readwrite')
            .objectStore(storeName)
            .delete(key);
        req.onsuccess = () => resolve();
        req.onerror = () => reject(req.error);
    });
    db.close();
}

export async function indexedDbClear(dbName, storeName) {
    const db = await openIndexedDb(dbName, storeName);
    await new Promise((resolve, reject) => {
        const req = db.transaction(storeName, 'readwrite')
            .objectStore(storeName)
            .clear();
        req.onsuccess = () => resolve();
        req.onerror = () => reject(req.error);
    });
    db.close();
}

// ── 4. Cache API ──────────────────────────────────────────────────────────────

export async function cacheApiWrite(cacheName, url, value) {
    const start = performance.now();
    const cache = await caches.open(cacheName);
    const response = new Response(value, { headers: { 'Content-Type': 'text/plain' } });
    await cache.put(new Request(url), response);
    return performance.now() - start;
}

export async function cacheApiRead(cacheName, url) {
    const cache = await caches.open(cacheName);
    const start = performance.now();
    const response = await cache.match(new Request(url));
    const value = response ? await response.text() : null;
    return { value, elapsedMs: performance.now() - start };
}

export async function cacheApiRemove(cacheName, url) {
    const cache = await caches.open(cacheName);
    await cache.delete(new Request(url));
}

export async function cacheApiClear(cacheName) {
    await caches.delete(cacheName);
}

// ── 5. Cookie Storage ─────────────────────────────────────────────────────────

export function cookieWrite(name, value, days) {
    const start = performance.now();
    const expires = days
        ? '; expires=' + new Date(Date.now() + days * 864e5).toUTCString()
        : '';
    document.cookie = `${name}=${encodeURIComponent(value)}${expires}; path=/`;
    return performance.now() - start;
}

export function cookieRead(name) {
    const start = performance.now();
    const match = document.cookie.split(';')
        .map(c => c.trim())
        .find(c => c.startsWith(name + '='));
    const value = match ? decodeURIComponent(match.slice(name.length + 1)) : null;
    return { value, elapsedMs: performance.now() - start };
}

export function cookieRemove(name) {
    document.cookie = `${name}=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;`;
}

export function cookieClear() {
    document.cookie.split(';').forEach(c => {
        const name = c.split('=')[0].trim();
        if (name) document.cookie = `${name}=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;`;
    });
}

// ── Storage Inspector Snapshots (✨ Feature 1) ────────────────────────────────

export function getLocalStorageSnapshot(prefix) {
    const items = {};
    for (let i = 0; i < localStorage.length; i++) {
        const key = localStorage.key(i);
        if (key && (!prefix || key.startsWith(prefix)))
            items[key] = localStorage.getItem(key) ?? '';
    }
    return items;
}

export function getSessionStorageSnapshot(prefix) {
    const items = {};
    for (let i = 0; i < sessionStorage.length; i++) {
        const key = sessionStorage.key(i);
        if (key && (!prefix || key.startsWith(prefix)))
            items[key] = sessionStorage.getItem(key) ?? '';
    }
    return items;
}

export async function getIndexedDbSnapshot(dbName, storeName) {
    const db = await openIndexedDb(dbName, storeName);
    return new Promise((resolve, reject) => {
        const items = {};
        const req = db.transaction(storeName, 'readonly')
            .objectStore(storeName)
            .openCursor();
        req.onsuccess = (e) => {
            const cursor = e.target.result;
            if (cursor) {
                items[String(cursor.key)] = String(cursor.value ?? '');
                cursor.continue();
            } else {
                db.close();
                resolve(items);
            }
        };
        req.onerror = () => { db.close(); reject(req.error); };
    });
}

export async function getCacheApiSnapshot(cacheName) {
    if (!('caches' in self)) return {};
    try {
        const cache = await caches.open(cacheName);
        const requests = await cache.keys();
        const items = {};
        for (const req of requests) {
            const res = await cache.match(req);
            items[req.url] = res ? await res.text() : '';
        }
        return items;
    } catch { return {}; }
}

export function getCookieSnapshot() {
    const items = {};
    document.cookie.split(';').forEach(c => {
        const idx = c.indexOf('=');
        if (idx === -1) return;
        const name = c.slice(0, idx).trim();
        const value = c.slice(idx + 1).trim();
        if (name) items[name] = decodeURIComponent(value);
    });
    return items;
}