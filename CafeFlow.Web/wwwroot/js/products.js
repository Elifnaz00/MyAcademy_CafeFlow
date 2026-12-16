/* =========================================================
   CafeFlow — Homepage Interactions
   ========================================================= */
document.addEventListener("DOMContentLoaded", () => {
  /* ---------- Navbar: shrink on scroll ---------- */
  const nav = document.getElementById("mainNav");
  const onScroll = () => nav.classList.toggle("scrolled", window.scrollY > 30);
  onScroll();
  window.addEventListener("scroll", onScroll, { passive: true });

  /* ---------- Close mobile menu after clicking a link ---------- */
  const navCollapse = document.getElementById("navLinks");
  document.querySelectorAll("#navLinks .nav-link").forEach((link) => {
    link.addEventListener("click", () => {
      if (navCollapse.classList.contains("show")) {
        bootstrap.Collapse.getOrCreateInstance(navCollapse).hide();
      }
    });
  });

  /* ---------- Image fallback (if a placeholder image fails to load) ---------- */
  const fallbackIcons = {
    coffee: "bi-cup-hot",
    drink: "bi-cup-straw",
    cake: "bi-cake2",
    pastry: "bi-basket",
    cafe: "bi-shop",
  };
  document.querySelectorAll("img[data-fallback]").forEach((img) => {
    const swap = () => {
      const div = document.createElement("div");
      div.className = "cf-img-fallback";
      div.setAttribute("role", "img");
      div.setAttribute("aria-label", img.alt);
      div.innerHTML = `<i class="bi ${fallbackIcons[img.dataset.fallback] || "bi-heart"}"></i>`;
      img.replaceWith(div);
    };
    if (img.complete && img.naturalWidth === 0) swap();
    else img.addEventListener("error", swap, { once: true });
  });

  /* ---------- Reveal on scroll ---------- */
  const revealEls = document.querySelectorAll(".reveal");
  if ("IntersectionObserver" in window) {
    const io = new IntersectionObserver(
      (entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            entry.target.classList.add("visible");
            io.unobserve(entry.target);
          }
        });
      },
      { threshold: 0.12, rootMargin: "0px 0px -40px 0px" }
    );
    revealEls.forEach((el, i) => {
      el.style.transitionDelay = `${(i % 4) * 80}ms`;
      io.observe(el);
    });
  } else {
    revealEls.forEach((el) => el.classList.add("visible"));
  }

  const newsletter = document.getElementById("newsletterForm");
  newsletter?.addEventListener("submit", (event) => {
    event.preventDefault();
    alert("Newsletter subscriptions are not available yet.");
  });
});
