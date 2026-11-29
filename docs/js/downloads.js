/* Contatori scaricamenti: legge solo data/downloads.json (stessa origine).
   Nessuna chiamata a api.github.com, nessun tracker, nessun cookie.
   Se il JSON o lo script falliscono, i blocchi restano nascosti. */
(function () {
  "use strict";

  var nodes = document.querySelectorAll(".dl-counter[data-product]");
  if (!nodes.length) return;

  function hideAll() {
    for (var i = 0; i < nodes.length; i++) nodes[i].hidden = true;
  }

  function fmtInt(n) {
    return new Intl.NumberFormat("it-IT").format(n);
  }

  function fmtDate(iso) {
    var d = new Date(iso);
    if (isNaN(d.getTime())) return "";
    var s = new Intl.DateTimeFormat("it-IT", {
      timeZone: "Europe/Rome",
      day: "numeric",
      month: "long",
      year: "numeric",
      hour: "2-digit",
      minute: "2-digit",
      hour12: false
    }).format(d);
    return s + " (Europe/Rome)";
  }

  function noun(n) {
    return n === 1 ? "scaricamento" : "scaricamenti";
  }

  function fillUpdated(root, iso) {
    var t = root.querySelector('[data-role="updated"]');
    if (!t) return;
    var label = fmtDate(iso);
    if (!label) return;
    t.setAttribute("datetime", iso);
    t.textContent = label;
  }

  function fillProduct(el, product, updated) {
    if (!product || typeof product !== "object") return false;
    var totalEl = el.querySelector('[data-role="total"]');
    var labelEl = el.querySelector('[data-role="total-label"]');
    var sub = el.querySelector(".dl-counter-sub");
    var note = el.querySelector(".dl-note");
    var latestEl = el.querySelector('[data-role="latest"]');
    var tagEl = el.querySelector('[data-role="latest-tag"]');

    if (product.status === "coming") {
      if (totalEl) totalEl.textContent = "In arrivo";
      if (labelEl) labelEl.textContent = "";
      if (sub) sub.hidden = true;
      if (note) note.hidden = true;
      fillUpdated(el, updated);
      el.hidden = false;
      return true;
    }

    if (product.status !== "available" || typeof product.total !== "number") return false;

    if (totalEl) totalEl.textContent = fmtInt(product.total);
    if (labelEl) labelEl.textContent = noun(product.total);

    if (sub) {
      var releases = Array.isArray(product.releases) ? product.releases : [];
      var latest = releases[0];
      if (latest && (latestEl || tagEl)) {
        if (latestEl) latestEl.textContent = fmtInt(latest.download_count);
        if (tagEl) tagEl.textContent = latest.tag;
        sub.hidden = false;
      } else {
        sub.hidden = true;
      }
    }
    if (note) note.hidden = false;
    fillUpdated(el, updated);
    el.hidden = false;
    return true;
  }

  function fillSite(el, data) {
    var products = data.products || {};
    var sum = 0;
    var any = false;
    var keys = Object.keys(products);
    for (var i = 0; i < keys.length; i++) {
      var p = products[keys[i]];
      if (p && p.status === "available" && typeof p.total === "number") {
        sum += p.total;
        any = true;
      }
    }
    if (!any) return false;
    var totalEl = el.querySelector('[data-role="total"]');
    var labelEl = el.querySelector('[data-role="total-label"]');
    if (totalEl) totalEl.textContent = fmtInt(sum);
    if (labelEl) labelEl.textContent = noun(sum) + " complessivi";
    fillUpdated(el, data.updated_at);
    el.hidden = false;
    return true;
  }

  fetch("data/downloads.json", { cache: "no-cache", credentials: "same-origin" })
    .then(function (res) {
      if (!res.ok) throw new Error("json");
      return res.json();
    })
    .then(function (data) {
      if (!data || typeof data !== "object") throw new Error("shape");
      for (var i = 0; i < nodes.length; i++) {
        var el = nodes[i];
        var id = el.getAttribute("data-product");
        var shown = false;
        try {
          if (id === "site") shown = fillSite(el, data);
          else shown = fillProduct(el, (data.products || {})[id], data.updated_at);
        } catch (e) {
          shown = false;
        }
        if (!shown) el.hidden = true;
      }
    })
    .catch(function () {
      hideAll();
    });
})();
