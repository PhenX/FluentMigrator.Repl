import { PGlite } from 'https://cdn.jsdelivr.net/npm/@electric-sql/pglite/dist/index.js'

/** @type {PGlite|null} */
let pg; // singleton

// Expose for debugging
window.pg = null;

async function init() {
    if (pg) return;
    console.log('🚀 Initializing PGlite (Postgres WASM)...');
    // Persist to IndexedDB (creates db if missing)
    pg = new PGlite('idb://fluentmigrator');
    window.pg = pg;
    console.log('✅ PGlite ready');
}

export async function queryJson(sql) {
    if (!pg) await init();
    try {
        const res = await pg.query(sql);
        return JSON.stringify(res.rows || []);
    } catch (e) {
        console.error('❌ PGlite query failed:', e);
        throw e;
    }
}

globalThis.PGliteInterop = {
    queryJson,
};