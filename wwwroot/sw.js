// APalavra — sw.js
// Estratégia:
//   • Cache First para recursos estáticos (CSS, ícones, manifest)
//   • Network First para navegação (páginas), com fallback para /offline.html
// Versão: incrementar CACHE_VER a cada deploy para forçar atualização.

const CACHE_VER   = 'apalavra-v2';
const CACHE_STATIC = `${CACHE_VER}-static`;
const CACHE_PAGES  = `${CACHE_VER}-pages`;

const STATIC_ASSETS = [
  '/css/app.css',
  '/manifest.json',
  '/icons/icon-192x192.png',
  '/icons/icon-512x512.png',
  '/offline.html'
];

const NAV_PAGES = ['/', '/Palavra', '/Livro'];

// ── Install: pré-carrega recursos estáticos e páginas principais ──────────
self.addEventListener('install', event => {
  event.waitUntil(
    Promise.all([
      caches.open(CACHE_STATIC).then(c => c.addAll(STATIC_ASSETS)),
      caches.open(CACHE_PAGES).then(c => c.addAll(NAV_PAGES))
    ]).then(() => self.skipWaiting())
  );
});

// ── Activate: remove caches de versões antigas ────────────────────────────
self.addEventListener('activate', event => {
  event.waitUntil(
    caches.keys().then(keys =>
      Promise.all(
        keys
          .filter(k => k !== CACHE_STATIC && k !== CACHE_PAGES)
          .map(k => caches.delete(k))
      )
    ).then(() => self.clients.claim())
  );
});

// ── Fetch ─────────────────────────────────────────────────────────────────
self.addEventListener('fetch', event => {
  const { request } = event;
  const url = new URL(request.url);

  // Ignora requisições não-HTTP e de outros origins
  if (!url.protocol.startsWith('http')) return;
  if (url.origin !== self.location.origin) return;

  // Recursos estáticos → Cache First
  const isStatic =
    url.pathname.startsWith('/css/') ||
    url.pathname.startsWith('/js/') ||
    url.pathname.startsWith('/icons/') ||
    url.pathname === '/manifest.json';

  if (isStatic) {
    event.respondWith(
      caches.match(request).then(cached =>
        cached || fetch(request).then(res => {
          const clone = res.clone();
          caches.open(CACHE_STATIC).then(c => c.put(request, clone));
          return res;
        })
      )
    );
    return;
  }

  // Páginas de navegação → Network First, fallback cache, fallback offline
  if (request.mode === 'navigate') {
    event.respondWith(
      fetch(request)
        .then(res => {
          const clone = res.clone();
          caches.open(CACHE_PAGES).then(c => c.put(request, clone));
          return res;
        })
        .catch(() =>
          caches.match(request).then(cached =>
            cached || caches.match('/offline.html')
          )
        )
    );
    return;
  }
});
