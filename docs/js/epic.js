/* iSINAPSi – comparsa delle sezioni in stile epico. Nessuna risorsa esterna, nessun tracciamento. */
(function () {
  'use strict';
  if (window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;
  if (!('IntersectionObserver' in window)) return;
  var els = document.querySelectorAll('.epic-fact, .card, .gallery figure, .nk-mod, .nk-fact');
  if (!els.length) return;
  var io = new IntersectionObserver(function (en) {
    en.forEach(function (e) {
      if (e.isIntersecting) { e.target.classList.add('epic-in'); io.unobserve(e.target); }
    });
  }, { rootMargin: '0px 0px -8% 0px' });
  els.forEach(function (el) { el.classList.add('epic-reveal'); io.observe(el); });
})();
