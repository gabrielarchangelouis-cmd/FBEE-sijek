const navToggle = document.querySelector("[data-nav-toggle]");
const navLinks = document.querySelector("[data-nav-links]");
const year = document.querySelector("#year");
const counters = document.querySelectorAll("[data-count]");
const reveals = document.querySelectorAll(".reveal");

const testimonials = [
    {
        text: "\"Nou bese dosye an reta yo depi premye mwa aplikasyon SIJEK.\"",
        name: "Marie C.",
        role: "Responsab Kredi, Kredi Lakay"
    },
    {
        text: "\"Dashboard SIJEK la ban nou vizibilite sou tout branch san retad.\"",
        name: "Jean R.",
        role: "Direkte Operasyon, MicroCredit Plus"
    },
    {
        text: "\"Workflow apwobasyon an fe ekip nou pran desizyon kredi pi vit.\"",
        name: "Lina P.",
        role: "Risk Manager, KoopSolid"
    }
];

let currentTestimonial = 0;

const testimonialText = document.querySelector("#testimonial-text");
const testimonialName = document.querySelector("#testimonial-name");
const testimonialRole = document.querySelector("#testimonial-role");
const dotsContainer = document.querySelector("[data-dots]");
const columnMenuContainer = document.querySelector("[data-column-menu]");

const dataColumns = [
    "Nimewo",
    "Siyati Kliyan",
    "Non kliyan",
    "Dat li fet",
    "Kote li fet",
    "Seks",
    "Nimewo dosye a",
    "Kijan dekèsman an fèt",
    "Nimewo chèk oswa kont bankè a",
    "Non bank transfer a fet sou li a",
    "Dire premye pre a",
    "Dat dekèsman premye prè a",
    "Adres kay kliyan an",
    "Adrès komès kliyan an",
    "Estati premye pre a",
    "Montan denye pre a",
    "Dire denye pre a / mwa",
    "Nimewo prè a",
    "Montan vesman chak mwa yo",
    "Dat dekèsman kòb la",
    "Kantite jou pre a ap dire",
    "Dat peman",
    "Kantite jou reta ki kalkile sou pre a",
    "Previzyon fre penalite reta yo",
    "Montan fre penalite reyel ki peye",
    "Non avalize kliyan an",
    "Estati kliyan an nan FBEE",
    "Aktif"
];

function toggleNav() {
    if (!navLinks || !navToggle) return;
    const isOpen = navLinks.classList.toggle("open");
    navToggle.setAttribute("aria-expanded", isOpen.toString());
}

function updateYear() {
    if (year) {
        year.textContent = new Date().getFullYear().toString();
    }
}

function countUp(element) {
    const target = Number(element.dataset.count || 0);
    let current = 0;
    const increment = Math.max(1, Math.floor(target / 60));
    const timer = setInterval(() => {
        current += increment;
        if (current >= target) {
            current = target;
            clearInterval(timer);
        }
        element.textContent = current.toString();
    }, 20);
}

function buildDots() {
    if (!dotsContainer) return;
    dotsContainer.innerHTML = "";
    testimonials.forEach((_, index) => {
        const dot = document.createElement("button");
        dot.type = "button";
        dot.addEventListener("click", () => setTestimonial(index));
        dotsContainer.appendChild(dot);
    });
}

function setTestimonial(index) {
    currentTestimonial = index;
    const item = testimonials[index];
    if (testimonialText) testimonialText.textContent = item.text;
    if (testimonialName) testimonialName.textContent = item.name;
    if (testimonialRole) testimonialRole.textContent = item.role;
    if (dotsContainer) {
        Array.from(dotsContainer.children).forEach((dot, idx) => {
            dot.classList.toggle("active", idx === index);
        });
    }
}

function cycleTestimonials() {
    setInterval(() => {
        const next = (currentTestimonial + 1) % testimonials.length;
        setTestimonial(next);
    }, 5000);
}

function buildColumnMenu() {
    if (!columnMenuContainer) return;
    columnMenuContainer.innerHTML = "";
    dataColumns.forEach((columnName) => {
        const link = document.createElement("a");
        link.href = "#columns-menu";
        link.textContent = columnName;
        columnMenuContainer.appendChild(link);
    });
}

function setupReveal() {
    if (!reveals.length) return;
    const observer = new IntersectionObserver(
        (entries) => {
            entries.forEach((entry) => {
                if (entry.isIntersecting) {
                    entry.target.classList.add("is-visible");
                    observer.unobserve(entry.target);
                }
            });
        },
        { threshold: 0.2 }
    );
    reveals.forEach((el) => observer.observe(el));
}

function setupCounters() {
    const counterObserver = new IntersectionObserver(
        (entries, observer) => {
            entries.forEach((entry) => {
                if (entry.isIntersecting) {
                    countUp(entry.target);
                    observer.unobserve(entry.target);
                }
            });
        },
        { threshold: 1 }
    );
    counters.forEach((el) => counterObserver.observe(el));
}

if (navToggle) {
    navToggle.addEventListener("click", toggleNav);
}

buildDots();
buildColumnMenu();
setTestimonial(0);
cycleTestimonials();
updateYear();
setupReveal();
setupCounters();
