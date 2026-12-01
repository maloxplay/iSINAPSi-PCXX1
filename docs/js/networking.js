/* iSINAPSi networKING – animazioni leggere della pagina. Nessuna risorsa esterna, nessun tracciamento. */
(function () {
  'use strict';
  var reduce = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

  /* Terminale che «digita» */
  var term = document.getElementById('nk-term');
  if (term) {
    var full = term.textContent;
    var colorize = function (s) {
      return s.replace(/&/g, '&amp;').replace(/</g, '&lt;')
        .replace(/^\[ok\]/gm, '<span class="ok">[ok]</span>')
        .replace(/^\[UAC\]/gm, '<span class="warn">[UAC]</span>')
        .replace(/^\[dati\]/gm, '<span class="info">[dati]</span>');
    };
    if (reduce) { term.innerHTML = colorize(full); }
    else {
      var i = 0; term.textContent = '';
      var tick = function () {
        i += full.charAt(i) === '\n' ? 1 : 2;
        term.innerHTML = colorize(full.slice(0, i)) + (i < full.length ? '<span class="ok">█</span>' : '');
        if (i < full.length) setTimeout(tick, full.charAt(i - 1) === '\n' ? 140 : 18);
      };
      setTimeout(tick, 400);
    }
  }

  /* Comparsa delle sezioni */
  if (!reduce && 'IntersectionObserver' in window) {
    var els = document.querySelectorAll('.nk-mod, .nk-stat, .nk-tools li, .nk-fact');
    var io = new IntersectionObserver(function (en) {
      en.forEach(function (e) { if (e.isIntersecting) { e.target.classList.add('nk-in'); io.unobserve(e.target); } });
    }, { rootMargin: '0px 0px -8% 0px' });
    els.forEach(function (el) { el.classList.add('nk-reveal'); io.observe(el); });
  }

  /* Contatori dei numeri «sotto il cofano» (il valore finale è già nell'HTML) */
  if (!reduce && 'IntersectionObserver' in window) {
    var fmt = function (n) { return n.toLocaleString('it-IT'); };
    document.querySelectorAll('[data-count]').forEach(function (b) { b.textContent = fmt(+b.dataset.count); });
    var co = new IntersectionObserver(function (en) {
      en.forEach(function (e) {
        if (!e.isIntersecting) return; co.unobserve(e.target);
        var el = e.target, end = +el.dataset.count, t0 = performance.now(), d = 1100;
        var step = function (t) { var p = Math.min(1, (t - t0) / d); el.textContent = fmt(Math.round(end * (1 - Math.pow(1 - p, 3)))); if (p < 1) requestAnimationFrame(step); };
        requestAnimationFrame(step);
      });
    });
    document.querySelectorAll('[data-count]').forEach(function (b) { co.observe(b); });
  }

  /* Easter egg: pioggia Matrix (pulsante, codice Konami o «matrix»; Esc per uscire) */
  var cv = null, raf = 0, stopT = 0, hint = null;
  function stopRain() {
    if (!cv) return; cancelAnimationFrame(raf); clearTimeout(stopT);
    cv.classList.remove('on'); var c = cv; cv = null; setTimeout(function () { c.remove(); }, 600);
    if (hint) { hint.remove(); hint = null; }
  }
  function startRain() {
    if (cv) { stopRain(); return; }
    cv = document.createElement('canvas'); cv.id = 'nk-rain'; cv.setAttribute('aria-hidden', 'true');
    document.body.appendChild(cv);
    hint = document.createElement('div'); hint.className = 'nk-rain-hint'; hint.setAttribute('role', 'status');
    hint.textContent = 'Wake up, tecnico… (Esc per uscire)'; document.body.appendChild(hint);
    var ctx = cv.getContext('2d'), fs = 16, cols, drops;
    var chars = 'アイウエオカキクケコサシスセソ0123456789ABCDEF:./<>{}=+*iSINAPSinetworKING';
    function size() { cv.width = innerWidth; cv.height = innerHeight; cols = Math.ceil(cv.width / fs); drops = []; for (var k = 0; k < cols; k++) drops[k] = Math.random() * -50; }
    size(); addEventListener('resize', size);
    requestAnimationFrame(function () { if (cv) cv.classList.add('on'); });
    var last = 0;
    (function draw(t) {
      if (!cv) return; raf = requestAnimationFrame(draw);
      if (t - last < 45) return; last = t;
      ctx.fillStyle = 'rgba(0,0,0,0.09)'; ctx.fillRect(0, 0, cv.width, cv.height);
      ctx.font = fs + 'px monospace';
      for (var k = 0; k < cols; k++) {
        var ch = chars.charAt(Math.floor(Math.random() * chars.length));
        ctx.fillStyle = Math.random() < 0.03 ? '#A78BFA' : (Math.random() < 0.1 ? '#B0FF00' : '#00FF41');
        ctx.fillText(ch, k * fs, drops[k] * fs);
        if (drops[k] * fs > cv.height && Math.random() > 0.975) drops[k] = 0;
        drops[k] += 1;
      }
    })(0);
    stopT = setTimeout(stopRain, reduce ? 3000 : 15000);
  }
  var btn = document.getElementById('nk-egg');
  if (btn) btn.addEventListener('click', startRain);
  var seq = [], konami = 'ArrowUp,ArrowUp,ArrowDown,ArrowDown,ArrowLeft,ArrowRight,ArrowLeft,ArrowRight,b,a', typed = '';
  addEventListener('keydown', function (e) {
    if (e.key === 'Escape') { stopRain(); return; }
    var tg = e.target && e.target.tagName; if (tg === 'INPUT' || tg === 'TEXTAREA') return;
    seq.push(e.key); seq = seq.slice(-10); if (seq.join(',') === konami) startRain();
    if (e.key && e.key.length === 1) { typed = (typed + e.key.toLowerCase()).slice(-6); if (typed === 'matrix') startRain(); }
  });
})();
