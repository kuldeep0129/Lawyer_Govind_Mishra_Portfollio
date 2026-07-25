(() => {
  const header = document.getElementById("site-header");
  const nav = document.getElementById("site-nav");
  const toggle = document.querySelector(".nav-toggle");
  const toTop = document.getElementById("to-top");
  const progress = document.getElementById("scroll-progress");
  const sections = [...document.querySelectorAll("section[id]")];
  const navLinks = [...document.querySelectorAll("[data-nav]")];
  const canMotion = !window.matchMedia("(prefers-reduced-motion: reduce)").matches;

  /* Header scroll + hero contrast + progress */
  const onScroll = () => {
    const y = window.scrollY;
    const docH = document.documentElement.scrollHeight - window.innerHeight;
    const pct = docH > 0 ? (y / docH) * 100 : 0;
    if (progress) progress.style.width = `${pct}%`;

    header?.classList.toggle("is-scrolled", y > 24);
    header?.classList.toggle("is-hero", y < window.innerHeight * 0.72);
    toTop?.classList.toggle("is-visible", y > 500);

    let current = "top";
    for (const section of sections) {
      if (section.getBoundingClientRect().top - 120 <= 0) {
        current = section.id;
      }
    }
    navLinks.forEach((link) => {
      const href = link.getAttribute("href")?.replace("#", "");
      link.classList.toggle("is-active", href === current);
    });
  };

  window.addEventListener("scroll", onScroll, { passive: true });
  onScroll();

  /* Mobile nav */
  toggle?.addEventListener("click", () => {
    const open = toggle.getAttribute("aria-expanded") === "true";
    toggle.setAttribute("aria-expanded", String(!open));
    nav?.classList.toggle("is-open", !open);
  });

  navLinks.forEach((link) => {
    link.addEventListener("click", () => {
      toggle?.setAttribute("aria-expanded", "false");
      nav?.classList.remove("is-open");
    });
  });

  toTop?.addEventListener("click", () => {
    window.scrollTo({ top: 0, behavior: "smooth" });
  });

  /* Reveal on scroll */
  const reveals = document.querySelectorAll(".reveal");
  if ("IntersectionObserver" in window) {
    const io = new IntersectionObserver(
      (entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            entry.target.classList.add("is-visible");
            io.unobserve(entry.target);
          }
        });
      },
      { threshold: 0.12, rootMargin: "0px 0px -40px 0px" }
    );
    reveals.forEach((el) => io.observe(el));
  } else {
    reveals.forEach((el) => el.classList.add("is-visible"));
  }

  /* Stats counter */
  const counters = document.querySelectorAll(".counter");
  const animateCounter = (el) => {
    const target = Number(el.dataset.target || 0);
    const duration = 1600;
    const start = performance.now();
    const step = (now) => {
      const progressValue = Math.min((now - start) / duration, 1);
      const eased = 1 - Math.pow(1 - progressValue, 3);
      el.textContent = Math.floor(target * eased).toString();
      if (progressValue < 1) requestAnimationFrame(step);
      else el.textContent = target.toString();
    };
    requestAnimationFrame(step);
  };

  const stats = document.getElementById("stats");
  if (stats && "IntersectionObserver" in window) {
    const statsIo = new IntersectionObserver(
      (entries) => {
        if (entries.some((e) => e.isIntersecting)) {
          counters.forEach(animateCounter);
          statsIo.disconnect();
        }
      },
      { threshold: 0.35 }
    );
    statsIo.observe(stats);
  } else {
    counters.forEach(animateCounter);
  }

  /* Professional tabs with sliding glider */
  const tabsRoot = document.querySelector("[data-tabs]");
  const tabBtns = [...document.querySelectorAll(".pro-tabs__btn")];
  const cases = document.querySelectorAll(".case-item");
  const casesGrid = document.querySelector("[data-tab-panels]");
  const glider = tabsRoot?.querySelector(".pro-tabs__glider");

  const moveGlider = (btn) => {
    if (!glider || !btn || !tabsRoot) return;
    const track = tabsRoot.querySelector(".pro-tabs__track");
    if (!track) return;
    const trackRect = track.getBoundingClientRect();
    const btnRect = btn.getBoundingClientRect();
    glider.style.width = `${btnRect.width}px`;
    glider.style.transform = `translateX(${btnRect.left - trackRect.left}px)`;
  };

  const activateTab = (btn) => {
    tabBtns.forEach((b) => {
      b.classList.remove("is-active");
      b.setAttribute("aria-selected", "false");
    });
    btn.classList.add("is-active");
    btn.setAttribute("aria-selected", "true");
    moveGlider(btn);

    const filter = btn.getAttribute("data-filter");
    casesGrid?.classList.add("is-filtering");
    cases.forEach((item) => {
      const match = filter === "all" || item.getAttribute("data-category") === filter;
      item.classList.toggle("is-hidden", !match);
    });
    window.setTimeout(() => casesGrid?.classList.remove("is-filtering"), 480);
  };

  tabBtns.forEach((btn) => {
    btn.addEventListener("click", () => activateTab(btn));
  });

  if (tabBtns.length) {
    requestAnimationFrame(() =>
      moveGlider(tabBtns.find((b) => b.classList.contains("is-active")) || tabBtns[0])
    );
    window.addEventListener("resize", () => {
      const active = tabBtns.find((b) => b.classList.contains("is-active"));
      if (active) moveGlider(active);
    });
  }

  /* Testimonial slider */
  const slider = document.querySelector("[data-slider]");
  if (slider) {
    const track = slider.querySelector(".slider__track");
    const slides = [...slider.querySelectorAll(".slide")];
    const dotsWrap = slider.querySelector("[data-dots]");
    const prev = slider.querySelector("[data-prev]");
    const next = slider.querySelector("[data-next]");
    let index = 0;
    let timer;

    slides.forEach((_, i) => {
      const dot = document.createElement("button");
      dot.type = "button";
      dot.setAttribute("aria-label", `Go to testimonial ${i + 1}`);
      if (i === 0) dot.classList.add("is-active");
      dot.addEventListener("click", () => goTo(i));
      dotsWrap?.appendChild(dot);
    });

    const dots = [...(dotsWrap?.querySelectorAll("button") || [])];

    const goTo = (i) => {
      index = (i + slides.length) % slides.length;
      track.style.transform = `translateX(-${index * 100}%)`;
      dots.forEach((d, di) => d.classList.toggle("is-active", di === index));
      restart();
    };

    const restart = () => {
      clearInterval(timer);
      timer = setInterval(() => goTo(index + 1), 6500);
    };

    prev?.addEventListener("click", () => goTo(index - 1));
    next?.addEventListener("click", () => goTo(index + 1));
    restart();
  }

  /* Professional accordion */
  document.querySelectorAll("[data-accordion] .pro-accordion__item").forEach((item) => {
    const trigger = item.querySelector(".pro-accordion__trigger");
    trigger?.addEventListener("click", () => {
      const open = item.classList.contains("is-open");
      item.parentElement?.querySelectorAll(".pro-accordion__item").forEach((other) => {
        other.classList.remove("is-open");
        other.querySelector(".pro-accordion__trigger")?.setAttribute("aria-expanded", "false");
      });
      if (!open) {
        item.classList.add("is-open");
        trigger.setAttribute("aria-expanded", "true");
      }
    });
  });

  /* Button ripple follow cursor */
  document.querySelectorAll(".btn--ripple").forEach((btn) => {
    btn.addEventListener("pointermove", (e) => {
      const rect = btn.getBoundingClientRect();
      btn.style.setProperty("--x", `${((e.clientX - rect.left) / rect.width) * 100}%`);
      btn.style.setProperty("--y", `${((e.clientY - rect.top) / rect.height) * 100}%`);
    });
  });

  /* AJAX contact form */
  const form = document.getElementById("consultation-form");
  const ajaxSuccess = document.getElementById("ajax-success");
  const ajaxError = document.getElementById("ajax-error");
  const submitBtn = document.getElementById("submit-btn");
  const submitBtnText = document.getElementById("submit-btn-text");

  form?.addEventListener("submit", async (e) => {
    e.preventDefault();

    document.querySelectorAll(".field-error").forEach((el) => {
      el.textContent = "";
    });
    ajaxError?.classList.add("is-hidden");
    if (ajaxError) ajaxError.textContent = "";

    if (window.jQuery && window.jQuery.validator) {
      const $form = window.jQuery(form);
      if (!$form.valid()) return;
    }

    const token = form.querySelector('input[name="__RequestVerificationToken"]')?.value;
    const data = new FormData(form);

    submitBtn.disabled = true;
    if (submitBtnText) submitBtnText.textContent = "Sending…";
    else submitBtn.textContent = "Sending…";

    try {
      const res = await fetch("/Home/ContactAjax", {
        method: "POST",
        headers: token ? { RequestVerificationToken: token } : {},
        body: data,
        credentials: "same-origin",
      });

      const payload = await res.json().catch(() => ({}));

      if (!res.ok) {
        if (payload.errors) {
          Object.entries(payload.errors).forEach(([key, messages]) => {
            if (!Array.isArray(messages) || !messages.length) return;
            const keys = key.startsWith("Contact.") ? [key] : [`Contact.${key}`, key];
            for (const name of keys) {
              const input = form.querySelector(`[name="${name}"]`);
              const err = input?.closest(".field")?.querySelector(".field-error");
              if (err) {
                err.textContent = messages[0];
                break;
              }
            }
          });
        }

        const msg =
          payload.message ||
          "We could not send your request right now. Please try again or call chambers directly.";
        if (ajaxError) {
          ajaxError.textContent = msg;
          ajaxError.classList.remove("is-hidden");
        }
        throw new Error(msg);
      }

      if (payload.success) {
        form.reset();
        if (ajaxSuccess) {
          ajaxSuccess.textContent = payload.message;
          ajaxSuccess.classList.remove("is-hidden");
        }
        document.getElementById("form-success")?.remove();
        ajaxSuccess?.scrollIntoView({ behavior: "smooth", block: "center" });
      }
    } catch (err) {
      if (!ajaxError?.textContent) console.warn(err);
    } finally {
      submitBtn.disabled = false;
      if (submitBtnText) submitBtnText.textContent = "Send Consultation Request";
      else submitBtn.textContent = "Send Consultation Request";
    }
  });

  if (
    window.location.hash === "#contact" ||
    document.querySelector(".field-error:not(:empty)") ||
    document.getElementById("form-success")
  ) {
    document.getElementById("contact")?.scrollIntoView({ behavior: "smooth" });
  }
})();
