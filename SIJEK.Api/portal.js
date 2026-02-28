const AUTH_KEY = "sijek.auth";
const loginForm = document.querySelector("[data-login-form]");
const roleSelector = document.querySelector("[data-role-selector]");
const loginError = document.querySelector("[data-login-error]");
const logoutButtons = document.querySelectorAll("[data-logout]");
const rolePickButtons = document.querySelectorAll("[data-role-pick]");
const registrationForm = document.querySelector("[data-registration-form]");
const registrationStatus = document.querySelector("[data-registration-status]");
const registrationStepPanes = document.querySelectorAll("[data-step-pane]");
const registrationStepIndex = document.querySelector("[data-step-index]");
const registrationStepStage = document.querySelector("[data-step-stage]");
const registrationClientCodeDisplay = document.querySelector("[data-registration-client-code-display]");
const registrationLoadCodeInput = document.querySelector("[data-registration-load-code]");
const registrationSaveDraftButton = document.querySelector("[data-registration-save-draft]");
const registrationLoadDraftButton = document.querySelector("[data-registration-load-draft]");
const registrationDraftsList = document.querySelector("[data-registration-drafts-list]");
const registrationDraftsStatus = document.querySelector("[data-registration-drafts-status]");
const registrationDraftsRefreshButton = document.querySelector("[data-registration-drafts-refresh]");
const gpsButton = document.querySelector("[data-get-gps]");
const gpsStatus = document.querySelector("[data-gps-status]");
const reportButtons = document.querySelectorAll("[data-report-download]");
const reportStatus = document.querySelector("[data-report-status]");
const adminUserForm = document.querySelector("[data-admin-user-form]");
const adminUserStatus = document.querySelector("[data-admin-user-status]");
const adminUsersList = document.querySelector("[data-admin-users-list]");
const adminUserSearchInput = document.querySelector("[data-admin-user-search]");
const adminRefreshButton = document.querySelector("[data-admin-refresh]");
const adminBulkForm = document.querySelector("[data-admin-bulk-form]");
const adminBulkStatus = document.querySelector("[data-admin-bulk-status]");
const adminClientLoadButton = document.querySelector("[data-admin-client-load]");
const adminClientCreateButton = document.querySelector("[data-admin-client-create]");
const adminClientCandidates = document.querySelector("[data-admin-client-candidates]");
const adminClientStatus = document.querySelector("[data-admin-client-status]");
const adminClientSelectAll = document.querySelector("[data-admin-client-select-all]");
const adminClientDomainInput = document.querySelector("[data-admin-client-domain]");
const adminDashboardLoadButton = document.querySelector("[data-admin-dashboard-load]");
const adminDashboardFromInput = document.querySelector("[data-admin-dashboard-from]");
const adminDashboardToInput = document.querySelector("[data-admin-dashboard-to]");
const adminDashboardStatus = document.querySelector("[data-admin-dashboard-status]");
const adminAgentChart = document.querySelector("[data-admin-agent-chart]");
const adminAgentLatest = document.querySelector("[data-admin-agent-latest]");
const adminFormCreditRequestIdInput = document.querySelector("[data-admin-form-credit-request-id]");
const adminFormButtons = document.querySelectorAll("[data-form-download]");
const adminFormStatus = document.querySelector("[data-admin-form-status]");
const adminFormFieldInputs = document.querySelectorAll("[data-admin-form-field]");
const registrationFeedList = document.querySelector("[data-registration-feed-list]");
const registrationFeedStatus = document.querySelector("[data-registration-feed-status]");
const sekreteClientCodeInput = document.querySelector("[data-sekrete-client-code]");
const sekretePenaltyPerDayInput = document.querySelector("[data-sekrete-penalty-per-day]");
const sekreteClientLoadButton = document.querySelector("[data-sekrete-client-load]");
const sekreteCreditDetail = document.querySelector("[data-sekrete-credit-detail]");
const sekretePaymentStatus = document.querySelector("[data-sekrete-payment-status]");
const sekreteBalanceStatus = document.querySelector("[data-sekrete-balance-status]");
const sekreteClientStatus = document.querySelector("[data-sekrete-client-status]");
const sekreteClientMessage = document.querySelector("[data-sekrete-client-message]");
const sekreteClientPhone = document.querySelector("[data-sekrete-client-phone]");
const sekreteCopyMessageButton = document.querySelector("[data-sekrete-copy-message]");
const sekreteSendWhatsappButton = document.querySelector("[data-sekrete-send-whatsapp]");
const sekreteSendSmsButton = document.querySelector("[data-sekrete-send-sms]");
const sekreteMessageStatus = document.querySelector("[data-sekrete-message-status]");
const clientCodeInput = document.querySelector("[data-client-code]");
const penaltyPerDayInput = document.querySelector("[data-penalty-per-day]");
const clientLoadButton = document.querySelector("[data-client-load]");
const clientStatus = document.querySelector("[data-client-status]");
const kpiBalance = document.querySelector("[data-kpi-balance]");
const kpiDueDays = document.querySelector("[data-kpi-due-days]");
const kpiPenalty = document.querySelector("[data-kpi-penalty]");
const kpiPayToday = document.querySelector("[data-kpi-pay-today]");
const clientCreditDetail = document.querySelector("[data-client-credit-detail]");
const clientReminder = document.querySelector("[data-client-reminder]");
const clientPenaltyReport = document.querySelector("[data-client-penalty-report]");
const clientTodayReport = document.querySelector("[data-client-today-report]");
const clientLastPayment = document.querySelector("[data-client-last-payment]");
const clientNotifyStatus = document.querySelector("[data-client-notify-status]");
const defaultAdminRoles = [
    "Admin",
    "Ajan Kredi",
    "Sekrete Kredi",
    "Kliyan",
    "Direkte Kredi",
    "Direkte Jeneral",
    "Kontab",
    "Rekouvreman"
];
let availableAdminRoles = [...defaultAdminRoles];
let adminUsersCache = [];
let clientSummaryPollHandle = null;
let registrationFeedPollHandle = null;
let registrationFeedInitialized = false;
const registrationFeedSeenIds = new Set();
const clientNotificationState = {
    lastPaymentId: null,
    lastReminderKey: null
};
let currentDraftClientCode = null;
let currentRegistrationStep = 0;

function formatDateInput(dateObj) {
    const date = new Date(dateObj);
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");
    return `${year}-${month}-${day}`;
}

function drawAdminAgentChart(items) {
    if (!adminAgentChart) return;
    const ctx = adminAgentChart.getContext("2d");
    if (!ctx) return;

    const width = adminAgentChart.clientWidth || 900;
    const height = 220;
    adminAgentChart.width = width;
    adminAgentChart.height = height;

    ctx.clearRect(0, 0, width, height);
    ctx.fillStyle = "#f8fbfa";
    ctx.fillRect(0, 0, width, height);

    if (!items.length) {
        ctx.fillStyle = "#5b6472";
        ctx.font = "14px Manrope";
        ctx.fillText("Pa gen done anrejistreman pou peryod sa a.", 16, 36);
        return;
    }

    const maxCount = Math.max(...items.map((x) => Number(x.count || 0)), 1);
    const barGap = 10;
    const top = 20;
    const left = 46;
    const bottom = 34;
    const chartHeight = height - top - bottom;
    const chartWidth = width - left - 14;
    const barWidth = Math.max(16, (chartWidth - (items.length - 1) * barGap) / items.length);

    ctx.strokeStyle = "rgba(16,23,37,0.2)";
    ctx.lineWidth = 1;
    ctx.beginPath();
    ctx.moveTo(left, top);
    ctx.lineTo(left, height - bottom);
    ctx.lineTo(width - 10, height - bottom);
    ctx.stroke();

    items.forEach((item, index) => {
        const count = Number(item.count || 0);
        const barHeight = (count / maxCount) * chartHeight;
        const x = left + index * (barWidth + barGap);
        const y = height - bottom - barHeight;

        ctx.fillStyle = "#0b6e5f";
        ctx.fillRect(x, y, barWidth, barHeight);

        ctx.fillStyle = "#101725";
        ctx.font = "11px Manrope";
        ctx.fillText(String(count), x, y - 5);

        const label = (item.agent || "N/A").toString().slice(0, 6);
        ctx.fillStyle = "#5b6472";
        ctx.fillText(label, x, height - 14);
    });
}

function renderAdminAgentLatest(items) {
    if (!adminAgentLatest) return;
    adminAgentLatest.innerHTML = "";

    if (!Array.isArray(items) || !items.length) {
        adminAgentLatest.innerHTML = '<div class="user-item">Pa gen nouvo kliyan pou afiche.</div>';
        return;
    }

    items.forEach((item) => {
        const row = document.createElement("div");
        row.className = "user-item";

        const main = document.createElement("div");
        main.className = "user-main";
        main.textContent = `${item.clientName || "N/A"} (${item.clientCode || "N/A"})`;
        row.appendChild(main);

        const sub = document.createElement("div");
        sub.className = "user-sub";
        const dateText = item.createdAt ? new Date(item.createdAt).toLocaleString() : "N/A";
        sub.textContent = `Ajan: ${item.agent || "N/A"} | Montan: ${formatMoney(item.loanAmount)} | Dat: ${dateText}`;
        row.appendChild(sub);

        adminAgentLatest.appendChild(row);
    });
}

async function loadAdminAgentDashboard() {
    const session = readSession();
    if (!session?.token) {
        window.location.href = "login.html";
        return;
    }

    const from = (adminDashboardFromInput?.value || "").trim();
    const to = (adminDashboardToInput?.value || "").trim();
    const query = new URLSearchParams();
    if (from) query.set("from", from);
    if (to) query.set("to", to);

    try {
        if (adminDashboardStatus) adminDashboardStatus.textContent = "Ap chaje dashboard ajan yo...";
        const response = await fetch(`/api/reports/registrations/agent-dashboard?${query.toString()}`, {
            headers: { Authorization: `Bearer ${session.token}` }
        });
        if (!response.ok) {
            const message = await response.text();
            throw new Error(message || "Pa kapab chaje dashboard la.");
        }

        const data = await response.json();
        const totals = Array.isArray(data.totalsByAgent) ? data.totalsByAgent : [];
        const latest = Array.isArray(data.latest) ? data.latest : [];

        drawAdminAgentChart(
            totals.map((item) => ({
                agent: item.agent,
                count: item.count
            }))
        );
        renderAdminAgentLatest(latest);

        if (adminDashboardStatus) {
            adminDashboardStatus.textContent =
                `Total nouvo kliyan: ${data.totalRegistrations || 0} | Ajan aktif: ${totals.length || 0}`;
        }
    } catch (error) {
        if (adminDashboardStatus) adminDashboardStatus.textContent = error.message || "Gen yon pwoblèm.";
    }
}

function showGenericBrowserNotification(title, message) {
    if (!("Notification" in window)) return;
    if (Notification.permission === "granted") {
        new Notification(title, { body: message });
        return;
    }
    if (Notification.permission !== "denied") {
        Notification.requestPermission().then((permission) => {
            if (permission === "granted") {
                new Notification(title, { body: message });
            }
        });
    }
}

function renderRegistrationFeed(items) {
    if (!registrationFeedList) return;
    registrationFeedList.innerHTML = "";

    if (!Array.isArray(items) || !items.length) {
        registrationFeedList.innerHTML = '<div class="user-item">Pa gen nouvo dosye kounye a.</div>';
        return;
    }

    items.forEach((item) => {
        const row = document.createElement("div");
        row.className = "user-item";

        const main = document.createElement("div");
        main.className = "user-main";
        main.textContent = `${item.clientName || "N/A"} (${item.clientCode || "N/A"})`;
        row.appendChild(main);

        const sub = document.createElement("div");
        sub.className = "user-sub";
        const dateText = item.createdAt ? new Date(item.createdAt).toLocaleString() : "N/A";
        sub.textContent = `Ajan: ${item.agent || "N/A"} | Montan: ${formatMoney(item.loanAmount)} | Dat: ${dateText}`;
        row.appendChild(sub);

        registrationFeedList.appendChild(row);
    });
}

async function loadRegistrationFeed(options = {}) {
    if (!registrationFeedList) return;
    const silent = Boolean(options.silent);

    const session = readSession();
    if (!session?.token) return;

    try {
        if (!silent && registrationFeedStatus) {
            registrationFeedStatus.textContent = "Ap verifye nouvo dosye yo...";
        }

        const query = new URLSearchParams();
        query.set("limit", "20");

        const response = await fetch(`/api/registrations/feed?${query.toString()}`, {
            headers: { Authorization: `Bearer ${session.token}` }
        });

        if (!response.ok) {
            const message = await response.text();
            throw new Error(message || "Pa kapab verifye notifikasyon yo.");
        }

        const data = await response.json();
        const items = Array.isArray(data.items) ? data.items : [];

        if (items.length) {
            const freshIds = items
                .map((item) => Number(item.id || 0))
                .filter((id) => id > 0 && !registrationFeedSeenIds.has(id));

            if (registrationFeedInitialized && freshIds.length) {
                const count = freshIds.length;
                showGenericBrowserNotification(
                    "SIJEK - Nouvo dosye senkronize",
                    `${count} nouvo dosye antre pou admin ak sekrete.`
                );
            }

            items.forEach((item) => {
                const id = Number(item.id || 0);
                if (id > 0) registrationFeedSeenIds.add(id);
            });
            if (registrationFeedSeenIds.size > 400) {
                registrationFeedSeenIds.clear();
            }

            renderRegistrationFeed(items);
        } else if (!registrationFeedInitialized) {
            renderRegistrationFeed([]);
        }

        registrationFeedInitialized = true;
        if (registrationFeedStatus) {
            registrationFeedStatus.textContent = items.length
                ? `${items.length} nouvo dosye resevwa.`
                : "Pa gen nouvo dosye depi dènye verifikasyon an.";
        }
    } catch (error) {
        if (registrationFeedStatus) {
            registrationFeedStatus.textContent = error.message || "Gen yon pwoblèm pandan notifikasyon an.";
        }
    }
}

function bindRegistrationFeed() {
    const page = document.body.dataset.page;
    if (page !== "admin" && page !== "sekrete") return;
    if (!registrationFeedList) return;

    loadRegistrationFeed();
    if (!registrationFeedPollHandle) {
        registrationFeedPollHandle = window.setInterval(() => {
            loadRegistrationFeed({ silent: true });
        }, 5000);
    }
}

const pageRoleMap = {
    admin: ["admin"],
    ajan: ["ajan kredi", "ajan"],
    sekrete: ["sekrete kredi", "sekrete"],
    envestise: ["envestise", "investor"],
    kliyan: ["kliyan", "client"],
    bank: ["bank", "admin"]
};

const roleRouteMap = [
    { match: ["admin"], page: "admin.html" },
    { match: ["ajan kredi", "ajan"], page: "ajan.html" },
    { match: ["sekrete kredi", "sekrete"], page: "sekrete.html" },
    { match: ["envestise", "investor"], page: "envestise.html" },
    { match: ["kliyan", "client"], page: "kliyan.html" },
    { match: ["bank"], page: "bank.html" },
    { match: ["kont", "accounts"], page: "accounts.html" },
    { match: ["transaksyon", "transactions"], page: "transactions.html" },
    { match: ["kat", "cards"], page: "cards.html" },
    { match: ["vireman", "transfers"], page: "transfers.html" },
    { match: ["branch", "branches"], page: "branches.html" }
];

function normalize(value) {
    return (value || "").toString().trim().toLowerCase();
}

function formatMoney(value) {
    const numberValue = Number(value || 0);
    return `$${numberValue.toFixed(2)}`;
}

function readSession() {
    try {
        return JSON.parse(localStorage.getItem(AUTH_KEY) || "null");
    } catch {
        return null;
    }
}

function writeSession(payload) {
    localStorage.setItem(AUTH_KEY, JSON.stringify(payload));
}

function clearSession() {
    localStorage.removeItem(AUTH_KEY);
}

function extractRoles(user) {
    const roles = user?.Roles || user?.roles || [];
    return Array.isArray(roles) ? roles.map(normalize) : [];
}

function routeForRoles(roles) {
    for (const item of roleRouteMap) {
        if (roles.some((role) => item.match.includes(role))) {
            return item.page;
        }
    }
    return "login.html";
}

function canAccessPage(page, roles) {
    const allowed = pageRoleMap[page];
    if (!allowed || !allowed.length) return true;
    return roles.some((role) => allowed.includes(role));
}

async function handleLoginSubmit(event) {
    event.preventDefault();
    const formData = new FormData(loginForm);
    const email = (formData.get("email") || "").toString().trim();
    const password = (formData.get("password") || "").toString();

    if (!email || !password) {
        if (loginError) loginError.textContent = "Antre imel ak modpas.";
        return;
    }

    try {
        if (loginError) loginError.textContent = "";
        const response = await fetch("/api/auth/login", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ email, password })
        });

        if (!response.ok) {
            const message = await response.text();
            throw new Error(message || "Login echwe.");
        }

        const payload = await response.json();
        const roles = extractRoles(payload.user);

        writeSession({
            token: payload.token,
            user: payload.user,
            roles,
            selectedRole: normalize(roleSelector?.value),
            loginAt: new Date().toISOString()
        });

        const selected = normalize(roleSelector?.value);
        const selectedPage = selected ? selected + ".html" : null;
        const fallbackPage = routeForRoles(roles);
        const targetPage = selectedPage && canAccessPage(selected, roles) ? selectedPage : fallbackPage;
        window.location.href = targetPage;
    } catch (error) {
        if (loginError) loginError.textContent = error.message || "Gen yon pwoblèm pandan koneksyon.";
    }
}

function protectRolePage() {
    const page = document.body.dataset.page;
    if (!page || page === "login") return;
    if (page === "bank") return;

    const session = readSession();
    if (!session?.token) {
        window.location.href = "login.html";
        return;
    }

    const roles = Array.isArray(session.roles) ? session.roles : [];
    if (!canAccessPage(page, roles)) {
        window.location.href = routeForRoles(roles);
    }
}

function bindLogout() {
    logoutButtons.forEach((button) => {
        button.addEventListener("click", (event) => {
            event.preventDefault();
            clearSession();
            window.location.href = "login.html";
        });
    });
}

function bindRolePicker() {
    if (!rolePickButtons.length || !roleSelector) return;
    rolePickButtons.forEach((button) => {
        button.addEventListener("click", () => {
            const value = normalize(button.dataset.rolePick);
            roleSelector.value = value;
            rolePickButtons.forEach((btn) => {
                btn.classList.toggle("active", btn === button);
            });
        });
    });
}

function getRegistrationFile(formData, fieldName) {
    const file = formData.get(fieldName);
    if (file instanceof File && file.size > 0) {
        return file;
    }
    return null;
}

function fileToDataUrl(file) {
    return new Promise((resolve, reject) => {
        const reader = new FileReader();
        reader.onload = () => resolve(typeof reader.result === "string" ? reader.result : null);
        reader.onerror = () => reject(new Error("Foto a pa ka li."));
        reader.readAsDataURL(file);
    });
}

function parseNullableNumber(rawValue) {
    const text = (rawValue || "").toString().trim();
    if (!text) return null;
    const num = Number(text);
    return Number.isFinite(num) ? num : null;
}

function parseNullableInt(rawValue) {
    const num = parseNullableNumber(rawValue);
    return num === null ? null : Math.trunc(num);
}

function parseNullableDate(rawValue) {
    const text = (rawValue || "").toString().trim();
    return text || null;
}

function parseCheckbox(formData, fieldName) {
    return formData.get(fieldName) === "on";
}

function bindRegistrationSteps() {
    if (!registrationForm || !registrationStepPanes.length || !registrationStepStage) return;

    let currentStep = 0;
    const totalSteps = registrationStepPanes.length;

    function updateStepLabel() {
        if (registrationStepIndex) {
            registrationStepIndex.textContent = `Etap ${currentStep + 1}/${totalSteps}`;
        }
    }

    function resizeStageToPane(pane) {
        if (!pane) return;
        const height = pane.scrollHeight;
        registrationStepStage.style.height = `${Math.max(320, height)}px`;
    }

    function showStep(index, direction = 1) {
        const nextStep = Math.max(0, Math.min(index, totalSteps - 1));
        if (nextStep === currentStep) {
            resizeStageToPane(registrationStepPanes[currentStep]);
            updateStepLabel();
            return;
        }

        const currentPane = registrationStepPanes[currentStep];
        const nextPane = registrationStepPanes[nextStep];
        currentPane.classList.remove("active", "anim-left", "anim-right");
        nextPane.classList.remove("anim-left", "anim-right");
        nextPane.classList.add("active", direction > 0 ? "anim-right" : "anim-left");
        resizeStageToPane(nextPane);

        currentStep = nextStep;
        currentRegistrationStep = currentStep;
        updateStepLabel();
    }

    function validateCurrentStep() {
        const pane = registrationStepPanes[currentStep];
        if (!pane) return true;
        const fields = pane.querySelectorAll("input, select, textarea");
        for (const field of fields) {
            const type = (field.getAttribute("type") || "").toLowerCase();
            if (type === "hidden" || type === "button" || type === "submit") continue;
            if (!field.checkValidity()) {
                field.reportValidity();
                return false;
            }
        }
        return true;
    }

    registrationForm.querySelectorAll("[data-step-next]").forEach((button) => {
        button.addEventListener("click", async () => {
            if (!validateCurrentStep()) return;
            showStep(currentStep + 1, 1);
            await saveDraftFromForm(false, false);
        });
    });

    registrationForm.querySelectorAll("[data-step-prev]").forEach((button) => {
        button.addEventListener("click", () => showStep(currentStep - 1, -1));
    });

    registrationStepPanes.forEach((pane, index) => {
        pane.classList.toggle("active", index === 0);
        pane.classList.remove("anim-left", "anim-right");
    });
    currentRegistrationStep = 0;
    resizeStageToPane(registrationStepPanes[0]);
    updateStepLabel();
}

function bindGpsCapture() {
    if (!gpsButton) return;
    gpsButton.addEventListener("click", () => {
        if (!navigator.geolocation) {
            if (gpsStatus) gpsStatus.textContent = "Aparey sa pa sipote GPS.";
            return;
        }
        if (gpsStatus) gpsStatus.textContent = "Ap pran pwen GPS...";
        navigator.geolocation.getCurrentPosition(
            (position) => {
                if (!registrationForm) return;
                const latField = registrationForm.querySelector("input[name='gpsLatitude']");
                const lngField = registrationForm.querySelector("input[name='gpsLongitude']");
                if (latField) latField.value = String(position.coords.latitude);
                if (lngField) lngField.value = String(position.coords.longitude);
                if (gpsStatus) {
                    gpsStatus.textContent = `GPS pran: ${position.coords.latitude.toFixed(6)}, ${position.coords.longitude.toFixed(6)}`;
                }
            },
            (error) => {
                if (gpsStatus) {
                    gpsStatus.textContent = error.message || "GPS pa disponib.";
                }
            },
            { enableHighAccuracy: true, timeout: 10000, maximumAge: 0 }
        );
    });
}

function triggerFileDownload(blob, fileName) {
    const url = URL.createObjectURL(blob);
    const a = document.createElement("a");
    a.href = url;
    a.download = fileName;
    document.body.appendChild(a);
    a.click();
    a.remove();
    URL.revokeObjectURL(url);
}

async function downloadReport(button) {
    const session = readSession();
    if (!session?.token) {
        window.location.href = "login.html";
        return;
    }

    const endpoint = button.dataset.endpoint;
    const fileName = button.dataset.filename || "rapo.xlsx";
    if (!endpoint) return;

    try {
        if (reportStatus) reportStatus.textContent = "Ap prepare telechajman...";
        const response = await fetch(endpoint, {
            method: "GET",
            headers: {
                Authorization: `Bearer ${session.token}`
            }
        });

        if (!response.ok) {
            const message = await response.text();
            throw new Error(message || "Telechajman rapò a pa pase.");
        }

        const blob = await response.blob();
        triggerFileDownload(blob, fileName);
        if (reportStatus) reportStatus.textContent = "Rapò telechaje ak siksè.";
    } catch (error) {
        if (reportStatus) {
            reportStatus.textContent = error.message || "Erè pandan telechajman rapò.";
        }
    }
}

function bindReportDownloads() {
    if (!reportButtons.length) return;
    reportButtons.forEach((button) => {
        button.addEventListener("click", () => downloadReport(button));
    });
}

async function downloadAdminForm(button) {
    const session = readSession();
    if (!session?.token) {
        window.location.href = "login.html";
        return;
    }

    const rawId = (adminFormCreditRequestIdInput?.value || "").toString().trim();
    const creditRequestId = Number(rawId);
    if (!Number.isInteger(creditRequestId) || creditRequestId <= 0) {
        if (adminFormStatus) adminFormStatus.textContent = "Antre yon creditRequestId ki valid.";
        return;
    }

    const kind = (button.dataset.formKind || "").toString().trim().toLowerCase();
    const action = (button.dataset.formAction || "download").toString().trim().toLowerCase();
    if (!kind) return;

    const query = new URLSearchParams();
    query.set("creditRequestId", String(creditRequestId));
    adminFormFieldInputs.forEach((input) => {
        const key = (input.dataset.adminFormField || "").toString().trim();
        const value = (input.value || "").toString().trim();
        if (key && value) query.set(key, value);
    });

    const endpoint = `/api/reports/forms/${encodeURIComponent(kind)}?${query.toString()}`;
    const fileName = `fom_${kind}_${creditRequestId}.pdf`;

    try {
        if (adminFormStatus) adminFormStatus.textContent = "Ap prepare fomile a...";
        const response = await fetch(endpoint, {
            method: "GET",
            headers: {
                Authorization: `Bearer ${session.token}`
            }
        });

        if (!response.ok) {
            const message = await response.text();
            throw new Error(message || "Telechajman fomile a pa pase.");
        }

        const blob = await response.blob();
        if (action === "preview") {
            const url = URL.createObjectURL(blob);
            const opened = window.open(url, "_blank", "noopener,noreferrer");
            if (!opened) {
                triggerFileDownload(blob, fileName);
                if (adminFormStatus) adminFormStatus.textContent = "Preview bloke; fomile a telechaje dir ek.";
            } else {
                if (adminFormStatus) adminFormStatus.textContent = "Preview pare nan nouvo fenet la.";
            }
            window.setTimeout(() => URL.revokeObjectURL(url), 120000);
            return;
        }

        triggerFileDownload(blob, fileName);
        if (adminFormStatus) adminFormStatus.textContent = "Fomile a telechaje ak sikse.";
    } catch (error) {
        if (adminFormStatus) {
            adminFormStatus.textContent = error.message || "Ere pandan telechajman fomile a.";
        }
    }
}

function bindAdminFormDownloads() {
    if (!adminFormButtons.length) return;
    adminFormButtons.forEach((button) => {
        button.addEventListener("click", () => downloadAdminForm(button));
    });
}

function showBrowserReminder(title, message) {
    if (!("Notification" in window)) return;
    if (Notification.permission === "granted") {
        new Notification(title, { body: message });
        return;
    }
    if (Notification.permission !== "denied") {
        Notification.requestPermission().then((permission) => {
            if (permission === "granted") {
                new Notification(title, { body: message });
            }
            if (clientNotifyStatus) {
                clientNotifyStatus.textContent =
                    permission === "granted"
                        ? "Notifikasyon aktive sou browser la."
                        : "Notifikasyon pa aktive (permission pa aksepte).";
            }
        });
        return;
    }
    if (clientNotifyStatus) {
        clientNotifyStatus.textContent = "Notifikasyon browser yo bloke (denied).";
    }
}

function renderClientSummary(data) {
    if (kpiBalance) kpiBalance.textContent = formatMoney(data.outstandingBalance);
    if (kpiDueDays) kpiDueDays.textContent = String(data.daysToNextDue ?? 0);
    if (kpiPenalty) kpiPenalty.textContent = formatMoney(data.penaltyAmount);
    if (kpiPayToday) kpiPayToday.textContent = formatMoney(data.paidToday);

    if (clientCreditDetail) {
        clientCreditDetail.textContent =
            `Kliyan: ${data.clientName} | Kredi #${data.creditRequestId} | Nimewo pre: ${data.loanNumber || "N/A"} | Montan inisyal: ${formatMoney(data.principalAmount)} | Vesman: ${formatMoney(data.installmentAmount)} | Next due: ${data.nextDueDate || "N/A"}`;
    }
    if (clientReminder) {
        clientReminder.textContent = data.reminderMessage || "Pa gen rapel.";
    }
    if (clientPenaltyReport) {
        clientPenaltyReport.textContent =
            `Reta: ${data.lateDays} jou | Penalite pa jou: ${formatMoney(data.penaltyPerLateDay)} | Total penalite: ${formatMoney(data.penaltyAmount)} | Total pou peye jodi a: ${formatMoney(data.amountToPayToday)}`;
    }
    if (clientTodayReport) {
        clientTodayReport.textContent =
            `Jodi a ou deja peye: ${formatMoney(data.paidToday)}. Balans ki rete: ${formatMoney(data.outstandingBalance)}.`;
    }
    if (clientLastPayment) {
        if (data.lastPaymentId) {
            const dateText = data.lastPaymentDate ? new Date(data.lastPaymentDate).toLocaleString() : "N/A";
            clientLastPayment.textContent =
                `Denye peman: ${formatMoney(data.lastPaymentAmount)} | Dat: ${dateText} | Total peman: ${data.paymentCount || 0}`;
        } else {
            clientLastPayment.textContent = "Poko gen peman anrejistre pou kredi sa a.";
        }
    }
    if (clientNotifyStatus && Notification.permission === "granted") {
        clientNotifyStatus.textContent = "Notifikasyon aktive sou browser la.";
    }
}

function buildSekreteClientMessage(data) {
    const paidToday = Number(data.paidToday || 0);
    const isPaidToday = paidToday > 0;
    const unpaidToday = Math.max(0, Number(data.amountToPayToday || 0) - paidToday);
    const statusLabel = isPaidToday
        ? `Nou konfime ou peye ${formatMoney(paidToday)} jodi a.`
        : "Jiskaprezan nou poko resevwa peman jodi a.";
    const dueInfo = data.nextDueDate ? `Pwochen dat peman: ${data.nextDueDate}.` : "Pa gen dat peman defini.";
    const lateInfo = Number(data.lateDays || 0) > 0
        ? `Ou an reta depi ${data.lateDays} jou. Penalite aktyèl: ${formatMoney(data.penaltyAmount)}.`
        : "Ou pa an reta kounye a.";

    return `Bonjou ${data.clientName || "Kliyan"}, `
        + `${statusLabel} `
        + `Balans kredi ou rete: ${formatMoney(data.outstandingBalance)}. `
        + `${lateInfo} `
        + `Montan nou atann pou jodi a: ${formatMoney(data.amountToPayToday)}`
        + (unpaidToday > 0 ? ` (rete ${formatMoney(unpaidToday)} pou regle jodi a). ` : ". ")
        + `${dueInfo}`;
}

async function loadSekreteClientSummary() {
    const session = readSession();
    if (!session?.token) {
        window.location.href = "login.html";
        return;
    }
    const clientCode = (sekreteClientCodeInput?.value || "").toString().trim();
    if (!clientCode) {
        if (sekreteClientStatus) sekreteClientStatus.textContent = "Antre client code kliyan an.";
        return;
    }
    const penalty = (sekretePenaltyPerDayInput?.value || "75").toString().trim();
    const query = new URLSearchParams({
        clientCode,
        penaltyPerLateDay: penalty || "75"
    });

    try {
        if (sekreteClientStatus) sekreteClientStatus.textContent = "Ap chaje dosye kliyan an...";
        const response = await fetch(`/api/client-portal/summary?${query.toString()}`, {
            headers: { Authorization: `Bearer ${session.token}` }
        });
        if (!response.ok) {
            const message = await response.text();
            throw new Error(message || "Pa kapab chaje dosye kliyan an.");
        }
        const data = await response.json();

        if (sekreteCreditDetail) {
            sekreteCreditDetail.textContent =
                `Kliyan: ${data.clientName} | ClientCode: ${data.clientCode} | Kredi #${data.creditRequestId} | Nimewo pre: ${data.loanNumber || "N/A"} | Montan inisyal: ${formatMoney(data.principalAmount)} | Vesman: ${formatMoney(data.installmentAmount)} | Dat pwochen peman: ${data.nextDueDate || "N/A"}`;
        }
        if (sekretePaymentStatus) {
            sekretePaymentStatus.textContent =
                `Jodi a li peye: ${formatMoney(data.paidToday)} | Montan pou peye jodi a: ${formatMoney(data.amountToPayToday)} | Estati: ${Number(data.paidToday || 0) > 0 ? "Li peye" : "Li poko peye"}`;
        }
        if (sekreteBalanceStatus) {
            sekreteBalanceStatus.textContent =
                `Balans: ${formatMoney(data.outstandingBalance)} | Reta: ${data.lateDays || 0} jou | Penalite: ${formatMoney(data.penaltyAmount)}`;
        }
        if (sekreteClientMessage) {
            sekreteClientMessage.value = buildSekreteClientMessage(data);
        }
        if (sekreteClientPhone) {
            sekreteClientPhone.value = (data.clientPhone || "").toString().trim();
        }
        if (sekreteClientStatus) sekreteClientStatus.textContent = "Dosye kliyan an chaje.";
    } catch (error) {
        if (sekreteClientStatus) sekreteClientStatus.textContent = error.message || "Gen yon pwoblèm.";
    }
}

async function copySekreteMessage() {
    const message = (sekreteClientMessage?.value || "").toString().trim();
    if (!message) {
        if (sekreteMessageStatus) sekreteMessageStatus.textContent = "Pa gen mesaj pou kopye.";
        return;
    }

    try {
        await navigator.clipboard.writeText(message);
        if (sekreteMessageStatus) sekreteMessageStatus.textContent = "Mesaj la kopye. Ou ka voye li bay kliyan an.";
    } catch {
        if (sekreteMessageStatus) sekreteMessageStatus.textContent = "Kopye otomatik pa mache. Kopye manyelman.";
    }
}

function normalizePhoneForLink(rawPhone) {
    const text = (rawPhone || "").toString().trim();
    if (!text) return "";
    const keepPlus = text.startsWith("+");
    const digits = text.replace(/\D/g, "");
    return keepPlus ? `+${digits}` : digits;
}

function sendSekreteWhatsappMessage() {
    const phone = normalizePhoneForLink(sekreteClientPhone?.value || "");
    const message = (sekreteClientMessage?.value || "").toString().trim();
    if (!phone || !message) {
        if (sekreteMessageStatus) sekreteMessageStatus.textContent = "Mete telefòn kliyan an ak mesaj la avan.";
        return;
    }

    const waPhone = phone.replace("+", "");
    const url = `https://wa.me/${encodeURIComponent(waPhone)}?text=${encodeURIComponent(message)}`;
    window.open(url, "_blank", "noopener,noreferrer");
    if (sekreteMessageStatus) sekreteMessageStatus.textContent = "WhatsApp ouvri ak mesaj prepare.";
}

function sendSekreteSmsMessage() {
    const phone = normalizePhoneForLink(sekreteClientPhone?.value || "");
    const message = (sekreteClientMessage?.value || "").toString().trim();
    if (!phone || !message) {
        if (sekreteMessageStatus) sekreteMessageStatus.textContent = "Mete telefòn kliyan an ak mesaj la avan.";
        return;
    }

    const smsUrl = `sms:${encodeURIComponent(phone)}?body=${encodeURIComponent(message)}`;
    window.location.href = smsUrl;
    if (sekreteMessageStatus) sekreteMessageStatus.textContent = "SMS ouvri ak mesaj prepare.";
}

function bindSekreteTools() {
    if (sekreteClientLoadButton) {
        sekreteClientLoadButton.addEventListener("click", loadSekreteClientSummary);
    }
    if (sekreteCopyMessageButton) {
        sekreteCopyMessageButton.addEventListener("click", copySekreteMessage);
    }
    if (sekreteSendWhatsappButton) {
        sekreteSendWhatsappButton.addEventListener("click", sendSekreteWhatsappMessage);
    }
    if (sekreteSendSmsButton) {
        sekreteSendSmsButton.addEventListener("click", sendSekreteSmsMessage);
    }
}

function maybeNotifyClientSummary(data) {
    const needsReminder =
        Number(data.lateDays || 0) > 0 ||
        (Number(data.daysToNextDue || 999) >= 0 && Number(data.daysToNextDue || 999) <= 3);
    const reminderKey = `${data.creditRequestId || 0}|${data.nextDueDate || ""}|${data.daysToNextDue || 0}|${data.lateDays || 0}`;
    if (needsReminder && clientNotificationState.lastReminderKey !== reminderKey) {
        showBrowserReminder("SIJEK Rapel Kredi", data.reminderMessage || "Ou gen yon peman kredi k ap vini.");
        clientNotificationState.lastReminderKey = reminderKey;
    }

    const incomingPaymentId = Number(data.lastPaymentId || 0);
    if (incomingPaymentId > 0) {
        const previousPaymentId = Number(clientNotificationState.lastPaymentId || 0);
        if (previousPaymentId > 0 && incomingPaymentId !== previousPaymentId) {
            showBrowserReminder(
                "SIJEK Konfimasyon Peman",
                `Nou resevwa peman ou: ${formatMoney(data.lastPaymentAmount)}. Balans rete: ${formatMoney(data.outstandingBalance)}.`
            );
        }
        clientNotificationState.lastPaymentId = incomingPaymentId;
    }
}

async function loadClientSummary(options = {}) {
    const silent = Boolean(options.silent);
    const session = readSession();
    if (!session?.token) {
        window.location.href = "login.html";
        return;
    }
    const sessionClientCode =
        (session?.user?.clientCode || session?.user?.ClientCode || "").toString().trim();
    const clientCode = (clientCodeInput?.value || sessionClientCode).trim();
    if (!clientCode) {
        if (clientStatus) clientStatus.textContent = "Kont kliyan sa a pa gen client code mare.";
        return;
    }
    const penalty = (penaltyPerDayInput?.value || "75").toString().trim();
    const query = new URLSearchParams({
        clientCode,
        penaltyPerLateDay: penalty || "75"
    });
    try {
        if (!silent && clientStatus) clientStatus.textContent = "Ap chaje rapò kliyan an...";
        const response = await fetch(`/api/client-portal/summary?${query.toString()}`, {
            headers: { Authorization: `Bearer ${session.token}` }
        });
        if (!response.ok) {
            const message = await response.text();
            throw new Error(message || "Pa kapab chaje rapò kliyan an.");
        }
        const data = await response.json();
        renderClientSummary(data);
        maybeNotifyClientSummary(data);
        if (!silent && clientStatus) clientStatus.textContent = "Rapo kliyan chaje.";
    } catch (error) {
        if (!silent && clientStatus) clientStatus.textContent = error.message || "Gen yon pwoblèm.";
    }
}

function bindClientSummary() {
    const session = readSession();
    const sessionClientCode =
        (session?.user?.clientCode || session?.user?.ClientCode || "").toString().trim();

    if (clientCodeInput && sessionClientCode) {
        clientCodeInput.value = sessionClientCode;
        clientCodeInput.readOnly = true;
    }
    if (clientNotifyStatus) {
        if (Notification.permission === "granted") {
            clientNotifyStatus.textContent = "Notifikasyon aktive sou browser la.";
        } else if (Notification.permission === "denied") {
            clientNotifyStatus.textContent = "Notifikasyon browser yo bloke (denied).";
        } else {
            clientNotifyStatus.textContent = "Notifikasyon yo ap mande otorizasyon le sa nesese.";
        }
    }
    if (clientLoadButton) {
        clientLoadButton.addEventListener("click", async () => {
            await loadClientSummary();
            if (!clientSummaryPollHandle) {
                clientSummaryPollHandle = window.setInterval(() => {
                    loadClientSummary({ silent: true });
                }, 45000);
            }
        });
    }
    if (sessionClientCode) {
        loadClientSummary();
        if (!clientSummaryPollHandle) {
            clientSummaryPollHandle = window.setInterval(() => {
                loadClientSummary({ silent: true });
            }, 45000);
        }
    }
}

async function loadAdminUsers() {
    if (!adminUsersList) return;
    const session = readSession();
    if (!session?.token) return;

    try {
        const response = await fetch("/api/users", {
            headers: { Authorization: `Bearer ${session.token}` }
        });
        if (!response.ok) {
            const message = await response.text();
            throw new Error(message || "Pa ka chaje lis itilizatè yo.");
        }

        const users = await response.json();
        adminUsersCache = Array.isArray(users) ? users : [];
        renderAdminUsers(adminUsersCache);
    } catch (error) {
        adminUsersList.innerHTML = `<div class="user-item">${error.message || "Gen yon pwoblèm."}</div>`;
    }
}

function renderAdminUsers(users) {
    if (!adminUsersList) return;
    adminUsersList.innerHTML = "";

    if (!users.length) {
        adminUsersList.innerHTML = '<div class="user-item">Pa gen itilizatè pou afiche.</div>';
        return;
    }

    users.forEach((user) => {
        const userId = user.id ?? user.Id;
        const fullName = user.fullName ?? user.FullName ?? "";
        const email = user.email ?? user.Email ?? "";
        const clientCode = user.clientCode ?? user.ClientCode ?? "";
        const roles = Array.isArray(user.roles ?? user.Roles) ? (user.roles ?? user.Roles) : [];
        const currentRole = roles.length ? roles[0] : "";
        const isActive = Boolean(user.isActive ?? user.IsActive);

        const row = document.createElement("div");
        row.className = "user-item";

        const main = document.createElement("div");
        main.className = "user-main";
        main.textContent = `${fullName} (${email})`;
        row.appendChild(main);

        const sub = document.createElement("div");
        sub.className = "user-sub";
        sub.textContent = `Wòl aktyèl: ${roles.join(", ") || "Pa defini"} | Kòd kliyan: ${clientCode || "N/A"} | Estati: ${isActive ? "Aktif" : "Inaktif"}`;
        row.appendChild(sub);

        const controls = document.createElement("div");
        controls.className = "user-controls";

        const roleSelect = document.createElement("select");
        const rolesForRow = Array.from(new Set([...availableAdminRoles, ...roles]));
        const emptyOption = document.createElement("option");
        emptyOption.value = "";
        emptyOption.textContent = "Chwazi wol";
        roleSelect.appendChild(emptyOption);
        rolesForRow.forEach((roleName) => {
            const option = document.createElement("option");
            option.value = roleName;
            option.textContent = roleName;
            if (roleName === currentRole) option.selected = true;
            roleSelect.appendChild(option);
        });

        const activeLabel = document.createElement("label");
        const activeCheckbox = document.createElement("input");
        activeCheckbox.type = "checkbox";
        activeCheckbox.checked = isActive;
        activeLabel.appendChild(activeCheckbox);
        activeLabel.appendChild(document.createTextNode("Aktif"));

        const clientCodeInputEdit = document.createElement("input");
        clientCodeInputEdit.type = "text";
        clientCodeInputEdit.placeholder = "ClientCode (pou Kliyan)";
        clientCodeInputEdit.value = clientCode;

        const saveButton = document.createElement("button");
        saveButton.className = "btn";
        saveButton.type = "button";
        saveButton.textContent = "Save";
        saveButton.addEventListener("click", async () => {
            await saveAdminUserUpdate({
                id: userId,
                fullName,
                isActive: activeCheckbox.checked,
                role: roleSelect.value,
                clientCode: clientCodeInputEdit.value.trim()
            });
        });

        controls.appendChild(roleSelect);
        controls.appendChild(clientCodeInputEdit);
        controls.appendChild(activeLabel);
        controls.appendChild(saveButton);
        row.appendChild(controls);
        adminUsersList.appendChild(row);
    });
}

function applyAdminUsersFilter() {
    if (!adminUserSearchInput) return;
    const search = normalize(adminUserSearchInput.value);
    if (!search) {
        renderAdminUsers(adminUsersCache);
        return;
    }

    const filtered = adminUsersCache.filter((user) => {
        const fullName = (user.fullName ?? user.FullName ?? "").toString();
        const email = (user.email ?? user.Email ?? "").toString();
        const clientCode = (user.clientCode ?? user.ClientCode ?? "").toString();
        const roles = Array.isArray(user.roles ?? user.Roles) ? (user.roles ?? user.Roles).join(" ") : "";
        const haystack = normalize(`${fullName} ${email} ${clientCode} ${roles}`);
        return haystack.includes(search);
    });

    renderAdminUsers(filtered);
}

function bindAdminTools() {
    if (adminUserSearchInput) {
        adminUserSearchInput.addEventListener("input", applyAdminUsersFilter);
    }
    if (adminRefreshButton) {
        adminRefreshButton.addEventListener("click", loadAdminUsers);
    }
}

function parseBulkUserLine(line) {
    const parts = line.split(",").map((part) => part.trim());
    const fullName = parts[0] || "";
    const email = parts[1] || "";
    const role = parts[2] || "";
    const clientCode = parts[3] || "";
    const password = parts[4] || "";

    return {
        fullName,
        email,
        clientCode: clientCode || null,
        password: password || null,
        roles: role ? [role] : []
    };
}

async function handleAdminBulkSubmit(event) {
    event.preventDefault();
    const session = readSession();
    if (!session?.token) {
        window.location.href = "login.html";
        return;
    }
    if (!adminBulkForm) return;

    const formData = new FormData(adminBulkForm);
    const rowsRaw = (formData.get("rows") || "").toString();
    const lines = rowsRaw
        .split(/\r?\n/)
        .map((line) => line.trim())
        .filter(Boolean);

    if (!lines.length) {
        if (adminBulkStatus) adminBulkStatus.textContent = "Mete omwen 1 liy.";
        return;
    }

    const users = lines.map(parseBulkUserLine);
    if (users.some((user) => !user.fullName || !user.email || !user.roles.length)) {
        if (adminBulkStatus) {
            adminBulkStatus.textContent = "Fomat valid: Non, imel, wol, clientCode(opsyonel), modpas(opsyonel).";
        }
        return;
    }

    try {
        if (adminBulkStatus) adminBulkStatus.textContent = "Ap kreye plizye pwofil...";
        const response = await fetch("/api/users/bulk", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                Authorization: `Bearer ${session.token}`
            },
            body: JSON.stringify({ users })
        });
        if (!response.ok) {
            const message = await response.text();
            throw new Error(message || "Bulk create echwe.");
        }

        const result = await response.json();
        const sampleErrors = Array.isArray(result.items)
            ? result.items.filter((x) => !x.created && x.error).slice(0, 2).map((x) => x.error).join(" | ")
            : "";

        if (adminBulkStatus) {
            adminBulkStatus.textContent =
                `Total: ${result.total || 0} | Kreye: ${result.createdCount || 0} | Echwe: ${result.failedCount || 0}` +
                (sampleErrors ? ` | Detay: ${sampleErrors}` : "");
        }
        adminBulkForm.reset();
        await loadAdminUsers();
    } catch (error) {
        if (adminBulkStatus) adminBulkStatus.textContent = error.message || "Gen yon pwoblèm.";
    }
}

function renderClientCandidates(items) {
    if (!adminClientCandidates) return;
    adminClientCandidates.innerHTML = "";

    if (!Array.isArray(items) || !items.length) {
        adminClientCandidates.innerHTML = '<div class="user-item">Pa gen kliyan disponib.</div>';
        return;
    }

    items.forEach((item) => {
        const row = document.createElement("div");
        row.className = "user-item";

        const main = document.createElement("div");
        main.className = "user-main";
        const checkbox = document.createElement("input");
        checkbox.type = "checkbox";
        checkbox.dataset.clientCode = item.clientCode || "";
        checkbox.checked = !item.hasAccount;
        checkbox.disabled = Boolean(item.hasAccount);
        main.appendChild(checkbox);
        main.appendChild(document.createTextNode(`${item.fullName} (${item.clientCode})`));
        row.appendChild(main);

        const sub = document.createElement("div");
        sub.className = "user-sub";
        sub.textContent = `Gen pre: ${item.hasLoan ? "Wi" : "Non"} | Kont deja: ${item.hasAccount ? "Wi" : "Non"}`;
        row.appendChild(sub);

        adminClientCandidates.appendChild(row);
    });

    if (adminClientSelectAll) {
        adminClientSelectAll.checked = false;
    }
}

function toggleAllClientCandidates(checked) {
    if (!adminClientCandidates) return;
    const boxes = adminClientCandidates.querySelectorAll("input[type='checkbox']");
    boxes.forEach((box) => {
        if (box.disabled) return;
        box.checked = checked;
    });
}

async function loadClientAccountCandidates() {
    const session = readSession();
    if (!session?.token) {
        window.location.href = "login.html";
        return;
    }

    try {
        if (adminClientStatus) adminClientStatus.textContent = "Ap chaje kliyan yo...";
        const response = await fetch("/api/users/client-candidates?withoutAccountOnly=false", {
            headers: { Authorization: `Bearer ${session.token}` }
        });
        if (!response.ok) {
            const message = await response.text();
            throw new Error(message || "Pa ka chaje kliyan yo.");
        }
        const items = await response.json();
        renderClientCandidates(items);
        if (adminClientStatus) adminClientStatus.textContent = `${items.length || 0} kliyan jwenn.`;
    } catch (error) {
        if (adminClientStatus) adminClientStatus.textContent = error.message || "Gen yon pwoblèm.";
    }
}

async function createClientAccounts() {
    const session = readSession();
    if (!session?.token) {
        window.location.href = "login.html";
        return;
    }
    if (!adminClientCandidates) return;

    const selectedCodes = Array.from(adminClientCandidates.querySelectorAll("input[type='checkbox']:checked"))
        .map((input) => input.dataset.clientCode || "")
        .filter(Boolean);
    const emailDomain = (adminClientDomainInput?.value || "client.sijek.local").toString().trim();

    if (!selectedCodes.length) {
        if (adminClientStatus) adminClientStatus.textContent = "Chwazi omwen 1 kliyan.";
        return;
    }

    try {
        if (adminClientStatus) adminClientStatus.textContent = "Ap kreye kont kliyan yo...";
        const response = await fetch("/api/users/client-accounts", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                Authorization: `Bearer ${session.token}`
            },
            body: JSON.stringify({ clientCodes: selectedCodes, role: "Kliyan", emailDomain })
        });
        if (!response.ok) {
            const message = await response.text();
            throw new Error(message || "Kreyasyon kont kliyan echwe.");
        }
        const result = await response.json();
        if (adminClientStatus) {
            adminClientStatus.textContent =
                `Total: ${result.total || 0} | Kreye: ${result.createdCount || 0} | Sote: ${result.skippedCount || 0} | Echwe: ${result.failedCount || 0}`;
        }
        await Promise.all([loadAdminUsers(), loadClientAccountCandidates()]);
    } catch (error) {
        if (adminClientStatus) adminClientStatus.textContent = error.message || "Gen yon pwoblèm.";
    }
}

function bindAdminExtendedActions() {
    if (adminBulkForm) {
        adminBulkForm.addEventListener("submit", handleAdminBulkSubmit);
    }
    if (adminClientLoadButton) {
        adminClientLoadButton.addEventListener("click", loadClientAccountCandidates);
    }
    if (adminClientCreateButton) {
        adminClientCreateButton.addEventListener("click", createClientAccounts);
    }
    if (adminClientSelectAll) {
        adminClientSelectAll.addEventListener("change", () => {
            toggleAllClientCandidates(adminClientSelectAll.checked);
        });
    }
    if (adminDashboardLoadButton) {
        adminDashboardLoadButton.addEventListener("click", loadAdminAgentDashboard);
    }
    if (adminDashboardFromInput && !adminDashboardFromInput.value) {
        const from = new Date();
        from.setDate(from.getDate() - 30);
        adminDashboardFromInput.value = formatDateInput(from);
    }
    if (adminDashboardToInput && !adminDashboardToInput.value) {
        adminDashboardToInput.value = formatDateInput(new Date());
    }
    if (adminDashboardLoadButton || adminAgentChart || adminAgentLatest) {
        loadAdminAgentDashboard();
    }
}

async function loadAdminRoles() {
    const session = readSession();
    if (!session?.token) return;
    try {
        const response = await fetch("/api/roles", {
            headers: { Authorization: `Bearer ${session.token}` }
        });
        if (!response.ok) return;
        const roles = await response.json();
        const names = roles
            .map((r) => r.name ?? r.Name)
            .filter((name) => typeof name === "string" && name.trim().length > 0);
        if (names.length) {
            availableAdminRoles = Array.from(new Set(names));
        }
    } catch {
        availableAdminRoles = [...defaultAdminRoles];
    }
}

async function saveAdminUserUpdate({ id, fullName, isActive, role, clientCode }) {
    const session = readSession();
    if (!session?.token) {
        window.location.href = "login.html";
        return;
    }
    if (!id) return;

    try {
        if (adminUserStatus) adminUserStatus.textContent = "Ap mete ajou pwofil itilizatè a...";
        const updateUserResponse = await fetch(`/api/users/${id}`, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json",
                Authorization: `Bearer ${session.token}`
            },
            body: JSON.stringify({ fullName, clientCode: clientCode || null, isActive })
        });
        if (!updateUserResponse.ok) {
            const message = await updateUserResponse.text();
            throw new Error(message || "Mizajou estati itilizatè a echwe.");
        }

        if (role) {
            const roleResponse = await fetch(`/api/users/${id}/roles`, {
                method: "PUT",
                headers: {
                    "Content-Type": "application/json",
                    Authorization: `Bearer ${session.token}`
                },
                body: JSON.stringify({ roles: [role] })
            });
            if (!roleResponse.ok) {
                const roleMessage = await roleResponse.text();
                throw new Error(roleMessage || "Mizajou wòl itilizatè a echwe.");
            }
        }

        if (adminUserStatus) adminUserStatus.textContent = "Pwofil itilizatè a mete ajou.";
        await loadAdminUsers();
    } catch (error) {
        if (adminUserStatus) adminUserStatus.textContent = error.message || "Gen yon pwoblèm.";
    }
}

async function handleAdminUserSubmit(event) {
    event.preventDefault();
    const session = readSession();
    if (!session?.token) {
        window.location.href = "login.html";
        return;
    }

    const formData = new FormData(adminUserForm);
    const fullName = (formData.get("fullName") || "").toString().trim();
    const email = (formData.get("email") || "").toString().trim();
    const clientCode = (formData.get("clientCode") || "").toString().trim();
    const password = (formData.get("password") || "").toString();
    const role = (formData.get("role") || "").toString().trim();

    if (!fullName || !email || !role) {
        if (adminUserStatus) adminUserStatus.textContent = "Ranpli non, imel, ak wol.";
        return;
    }

    const payload = {
        fullName,
        email,
        clientCode: clientCode || null,
        password: password || null,
        roles: [role]
    };

    try {
        if (adminUserStatus) adminUserStatus.textContent = "Ap kreye pwofil la...";
        const response = await fetch("/api/users", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                Authorization: `Bearer ${session.token}`
            },
            body: JSON.stringify(payload)
        });
        if (!response.ok) {
            const message = await response.text();
            throw new Error(message || "Kreyasyon pwofil la echwe.");
        }

        if (adminUserStatus) adminUserStatus.textContent = "Pwofil itilizatè kreye ak siksè.";
        adminUserForm.reset();
        await loadAdminUsers();
    } catch (error) {
        if (adminUserStatus) adminUserStatus.textContent = error.message || "Gen yon pwoblèm.";
    }
}

async function buildRegistrationPayload() {
    if (!registrationForm) {
        throw new Error("Fom anrejistreman an pa disponib.");
    }

    const formData = new FormData(registrationForm);
    const lastName = (formData.get("lastName") || "").toString().trim();
    const firstName = (formData.get("firstName") || "").toString().trim();
    const birthDate = (formData.get("birthDate") || "").toString();
    const amount = Number((formData.get("amount") || "").toString());
    const gpsLatitude = parseNullableNumber(formData.get("gpsLatitude"));
    const gpsLongitude = parseNullableNumber(formData.get("gpsLongitude"));
    const loanNumber = (formData.get("loanNumber") || "").toString().trim() || null;
    const previousLoanCount = parseNullableInt(formData.get("previousLoanCount"));
    const interestRate = parseNullableNumber(formData.get("interestRate"));
    const interestRateType = (formData.get("interestRateType") || "").toString().trim() || null;
    const loanStartDate = parseNullableDate(formData.get("loanStartDate"));
    const firstPaymentDate = parseNullableDate(formData.get("firstPaymentDate"));
    const loanEndDate = parseNullableDate(formData.get("loanEndDate"));
    const durationMonths = parseNullableInt(formData.get("durationMonths"));
    const purpose = (formData.get("purpose") || "").toString().trim() || null;
    const loanProgramType = (formData.get("loanProgramType") || "endividyel").toString().trim().toLowerCase();
    const groupName = (formData.get("groupName") || "").toString().trim() || null;
    const groupLeader = (formData.get("groupLeader") || "").toString().trim() || null;
    const groupMemberCount = parseNullableInt(formData.get("groupMemberCount"));
    const guaranteeDescription = (formData.get("guaranteeDescription") || "").toString().trim();
    const guaranteeEstimatedValue = parseNullableNumber(formData.get("guaranteeEstimatedValue"));
    const coSignerName = (formData.get("coSignerName") || "").toString().trim();
    const coSignerPhone = (formData.get("coSignerPhone") || "").toString().trim() || null;
    const proofResidencePath = (formData.get("proofResidencePath") || "").toString().trim() || null;
    const coSigner2Name = (formData.get("coSigner2Name") || "").toString().trim();
    const coSigner2Phone = (formData.get("coSigner2Phone") || "").toString().trim() || null;
    const coSignerAddress = (formData.get("coSignerAddress") || "").toString().trim() || null;
    const coSignerIdNumber = (formData.get("coSignerIdNumber") || "").toString().trim() || null;
    const dailySales = parseNullableNumber(formData.get("dailySales"));
    const weeklySales = parseNullableNumber(formData.get("weeklySales"));
    const monthlySales = parseNullableNumber(formData.get("monthlySales"));
    const otherIncome = parseNullableNumber(formData.get("otherIncome"));
    const familyExpenses = parseNullableNumber(formData.get("familyExpenses"));
    const totalInventory = parseNullableNumber(formData.get("totalInventory"));
    const cashOnHand = parseNullableNumber(formData.get("cashOnHand"));
    const accountsReceivable = parseNullableNumber(formData.get("accountsReceivable"));
    const otherDebts = parseNullableNumber(formData.get("otherDebts"));
    const proofResidencePath2 = (formData.get("proofResidencePath2") || "").toString().trim() || null;
    const proofResidenceNotes = (formData.get("proofResidenceNotes") || "").toString().trim() || null;
    const decisionLocation = (formData.get("decisionLocation") || "").toString().trim() || null;
    const decisionSignatureName = (formData.get("decisionSignatureName") || "").toString().trim() || null;
    const decisionSignatureDate = parseNullableDate(formData.get("decisionSignatureDate"));
    const contractDate = parseNullableDate(formData.get("contractDate"));
    const paymentSchedule = (formData.get("paymentSchedule") || "").toString().trim() || null;
    const contractNotesRaw = (formData.get("contractNotes") || "").toString().trim() || null;
    const clientDeclarationAccepted = parseCheckbox(formData, "clientDeclarationAccepted");
    const contractSigned = parseCheckbox(formData, "contractSigned");
    const clientDeclarationDate = clientDeclarationAccepted ? new Date().toISOString() : null;
    const fullName = (lastName + " " + firstName).trim();
    const profilePhotoFile = getRegistrationFile(formData, "profilePhoto");
    const idPhotoFile = getRegistrationFile(formData, "idPhoto");
    const garanties = guaranteeDescription
        ? [{ description: guaranteeDescription, estimatedValue: guaranteeEstimatedValue }]
        : [];
    const avaliseurs = [];
    if (coSignerName) {
        avaliseurs.push({ fullName: coSignerName, phone: coSignerPhone });
    }
    if (coSigner2Name) {
        avaliseurs.push({ fullName: coSigner2Name, phone: coSigner2Phone });
    }
    const proofResidences = [];
    if (proofResidencePath) proofResidences.push({ documentPath: proofResidencePath });
    if (proofResidencePath2) proofResidences.push({ documentPath: proofResidencePath2 });
    if (proofResidenceNotes) proofResidences.push({ documentPath: proofResidenceNotes });

    const coSignerMeta = [coSignerAddress, coSignerIdNumber].filter(Boolean).join(" | ");
    const isGroupLoan = loanProgramType === "gwoup_asosyatif";
    const groupMeta = isGroupLoan
        ? [
            "Tip kredi: Gwoup/Asosyatif",
            groupName ? `Gwoup/Asosyasyon: ${groupName}` : null,
            groupLeader ? `Responsab gwoup: ${groupLeader}` : null,
            groupMemberCount ? `Kantite manm: ${groupMemberCount}` : null
        ].filter(Boolean).join(" | ")
        : "Tip kredi: Endividyel";
    const purposeFinal = isGroupLoan
        ? (purpose ? `[Kredi Gwoup] ${purpose}` : "Kredi Gwoup/Asosyatif")
        : purpose;
    const contractNotes = [contractNotesRaw, coSignerMeta ? `Detay avalize: ${coSignerMeta}` : null, groupMeta]
        .filter(Boolean)
        .join(" | ") || null;

    let profilePhotoDataUrl = null;
    let idPhotoDataUrl = null;
    if (profilePhotoFile && profilePhotoFile.size > 4 * 1024 * 1024) {
        throw new Error("Foto kliyan an two gwo. Limite: 4MB.");
    }
    if (idPhotoFile && idPhotoFile.size > 4 * 1024 * 1024) {
        throw new Error("Foto pyes la two gwo. Limite: 4MB.");
    }
    if (profilePhotoFile) profilePhotoDataUrl = await fileToDataUrl(profilePhotoFile);
    if (idPhotoFile) idPhotoDataUrl = await fileToDataUrl(idPhotoFile);

    return {
        fullName,
        birthDate,
        amount,
        payload: {
            clientCode: currentDraftClientCode,
            currentStep: `Etap ${currentRegistrationStep + 1}/${registrationStepPanes.length}`,
            client: {
                fullName,
                birthDate,
                birthPlace: (formData.get("birthPlace") || "").toString().trim() || null,
                address: (formData.get("address") || "").toString().trim() || null,
                businessAddress: (formData.get("businessAddress") || "").toString().trim() || null,
                profilePhotoDataUrl,
                idPhotoDataUrl,
                gpsLatitude,
                gpsLongitude
            },
            creditRequest: {
                amount: Number.isFinite(amount) ? amount : 0,
                clientFileNumber: (formData.get("clientFileNumber") || "").toString().trim() || null,
                loanNumber,
                previousLoanCount,
                interestRate,
                interestRateType,
                loanStartDate,
                firstPaymentDate,
                loanEndDate,
                durationMonths,
                purpose: purposeFinal,
                paymentSchedule,
                decisionLocation,
                decisionSignatureName,
                decisionSignatureDate,
                clientDeclarationAccepted,
                clientDeclarationDate,
                contractSigned,
                contractDate,
                contractNotes,
                status: "An etid",
                garanties,
                avaliseurs,
                proofResidences
            },
            evaluation: {
                dailySales,
                weeklySales,
                monthlySales,
                totalInventory,
                otherIncome,
                cashOnHand,
                familyExpenses,
                accountsReceivable,
                otherDebts,
                inventoryItems: [],
                salesCycleEntries: []
            }
        }
    };
}

async function saveDraftFromForm(finalize = false, showMessage = true) {
    const session = readSession();
    if (!session?.token) {
        window.location.href = "login.html";
        return null;
    }

    try {
        const { fullName, birthDate, amount, payload } = await buildRegistrationPayload();
        if (!fullName || !birthDate || !Number.isFinite(amount) || amount <= 0) {
            if (registrationStatus && showMessage) {
                registrationStatus.textContent = "Verifye non, dat nesans, ak montan pre a.";
            }
            return null;
        }

        payload.clientCode = currentDraftClientCode;
        payload.finalize = finalize;
        if (registrationStatus && showMessage) {
            registrationStatus.textContent = finalize ? "Ap finalize dosye a..." : "Ap sove draft la...";
        }
        const response = await fetch("/api/registrations/draft", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                Authorization: `Bearer ${session.token}`
            },
            body: JSON.stringify(payload)
        });

        if (!response.ok) {
            const message = await response.text();
            throw new Error(message || "Operasyon dosye a pa pase.");
        }

        const result = await response.json();
        const code = result?.clientCode || result?.registration?.client?.clientCode || "";
        if (code) {
            currentDraftClientCode = code;
            if (registrationClientCodeDisplay) {
                registrationClientCodeDisplay.value = code;
            }
        }
        if (registrationStatus && showMessage) {
            registrationStatus.textContent = finalize
                ? `Dosye finalize. KOd kliyan: ${code || "N/A"}`
                : `Draft sove. KOd kliyan: ${code || "N/A"}`;
        }
        await loadRegistrationDrafts();
        return result;
    } catch (error) {
        if (registrationStatus && showMessage) {
            registrationStatus.textContent = error.message || "Ere pandan anrejistreman.";
        }
        return null;
    }
}

function fillRegistrationFormFromDraft(result) {
    if (!registrationForm || !result?.registration) return;
    const data = result.registration;
    const client = data.client || {};
    const credit = data.creditRequest || {};
    const evalData = data.evaluation || {};

    const names = (client.fullName || "").trim().split(/\s+/);
    const firstName = names.length > 1 ? names.slice(1).join(" ") : (names[0] || "");
    const lastName = names.length > 1 ? names[0] : "";

    const set = (name, value) => {
        const el = registrationForm.querySelector(`[name='${name}']`);
        if (!el) return;
        el.value = value ?? "";
    };
    const setCheck = (name, checked) => {
        const el = registrationForm.querySelector(`[name='${name}']`);
        if (!el) return;
        el.checked = Boolean(checked);
    };

    set("lastName", lastName);
    set("firstName", firstName);
    set("birthDate", client.birthDate ? client.birthDate.slice(0, 10) : "");
    set("birthPlace", client.birthPlace);
    set("address", client.address);
    set("businessAddress", client.businessAddress);
    set("clientFileNumber", credit.clientFileNumber);
    set("amount", credit.amount);
    set("loanNumber", credit.loanNumber);
    set("previousLoanCount", credit.previousLoanCount);
    set("interestRate", credit.interestRate);
    set("interestRateType", credit.interestRateType);
    set("loanStartDate", credit.loanStartDate ? credit.loanStartDate.slice(0, 10) : "");
    set("firstPaymentDate", credit.firstPaymentDate ? credit.firstPaymentDate.slice(0, 10) : "");
    set("loanEndDate", credit.loanEndDate ? credit.loanEndDate.slice(0, 10) : "");
    set("durationMonths", credit.durationMonths);
    set("purpose", credit.purpose);
    set("paymentSchedule", credit.paymentSchedule);
    set("decisionLocation", credit.decisionLocation);
    set("decisionSignatureName", credit.decisionSignatureName);
    set("decisionSignatureDate", credit.decisionSignatureDate ? credit.decisionSignatureDate.slice(0, 10) : "");
    set("contractDate", credit.contractDate ? credit.contractDate.slice(0, 10) : "");
    set("contractNotes", credit.contractNotes);
    setCheck("clientDeclarationAccepted", credit.clientDeclarationAccepted);
    setCheck("contractSigned", credit.contractSigned);
    set("dailySales", evalData.dailySales);
    set("weeklySales", evalData.weeklySales);
    set("monthlySales", evalData.monthlySales);
    set("totalInventory", evalData.totalInventory);
    set("otherIncome", evalData.otherIncome);
    set("cashOnHand", evalData.cashOnHand);
    set("familyExpenses", evalData.familyExpenses);
    set("accountsReceivable", evalData.accountsReceivable);
    set("otherDebts", evalData.otherDebts);

    const avalize1 = Array.isArray(credit.avaliseurs) ? credit.avaliseurs[0] : null;
    const avalize2 = Array.isArray(credit.avaliseurs) ? credit.avaliseurs[1] : null;
    if (avalize1) {
        set("coSignerName", avalize1.fullName);
        set("coSignerPhone", avalize1.phone);
    }
    if (avalize2) {
        set("coSigner2Name", avalize2.fullName);
        set("coSigner2Phone", avalize2.phone);
    }

    const garanti = Array.isArray(credit.garanties) ? credit.garanties[0] : null;
    if (garanti) {
        set("guaranteeDescription", garanti.description);
        set("guaranteeEstimatedValue", garanti.estimatedValue);
    }

    const proofs = Array.isArray(credit.proofResidences) ? credit.proofResidences : [];
    if (proofs[0]) set("proofResidencePath", proofs[0].documentPath);
    if (proofs[1]) set("proofResidencePath2", proofs[1].documentPath);
    if (proofs[2]) set("proofResidenceNotes", proofs[2].documentPath);
}

async function loadDraftByCode() {
    const session = readSession();
    if (!session?.token) {
        window.location.href = "login.html";
        return;
    }
    const code = (registrationLoadCodeInput?.value || "").toString().trim();
    if (!code) {
        if (registrationStatus) registrationStatus.textContent = "Antre KOd kliyan an.";
        return;
    }

    try {
        if (registrationStatus) registrationStatus.textContent = "Ap chaje dosye draft la...";
        const response = await fetch(`/api/registrations/draft/${encodeURIComponent(code)}`, {
            headers: { Authorization: `Bearer ${session.token}` }
        });
        if (!response.ok) {
            const message = await response.text();
            throw new Error(message || "Dosye a pa jwenn.");
        }
        const result = await response.json();
        currentDraftClientCode = result?.clientCode || code;
        if (registrationClientCodeDisplay) {
            registrationClientCodeDisplay.value = currentDraftClientCode;
        }
        fillRegistrationFormFromDraft(result);
        if (registrationStatus) registrationStatus.textContent = `Dosye a chaje: ${currentDraftClientCode}`;
        await loadRegistrationDrafts();
    } catch (error) {
        if (registrationStatus) {
            registrationStatus.textContent = error.message || "Pa kapab chaje dosye a.";
        }
    }
}

function renderRegistrationDrafts(items) {
    if (!registrationDraftsList) return;
    registrationDraftsList.innerHTML = "";

    if (!Array.isArray(items) || !items.length) {
        registrationDraftsList.innerHTML = '<div class="user-item">Pa gen draft pou ajan sa a.</div>';
        return;
    }

    items.forEach((item) => {
        const row = document.createElement("div");
        row.className = "user-item";

        const main = document.createElement("div");
        main.className = "user-main";
        main.textContent = `${item.clientName || "N/A"} (${item.clientCode || "N/A"})`;
        row.appendChild(main);

        const sub = document.createElement("div");
        sub.className = "user-sub";
        const step = item.currentStep || "Etap pa presize";
        const dateText = item.lastSavedAt ? new Date(item.lastSavedAt).toLocaleString() : "N/A";
        sub.textContent = `Etap: ${step} | Montan: ${formatMoney(item.amount)} | Dènye save: ${dateText}`;
        row.appendChild(sub);

        const controls = document.createElement("div");
        controls.className = "user-controls";
        const btn = document.createElement("button");
        btn.type = "button";
        btn.className = "btn btn-soft";
        btn.textContent = "Kontinye Dosye";
        btn.addEventListener("click", async () => {
            if (registrationLoadCodeInput) registrationLoadCodeInput.value = item.clientCode || "";
            await loadDraftByCode();
        });
        controls.appendChild(btn);
        row.appendChild(controls);

        registrationDraftsList.appendChild(row);
    });
}

async function loadRegistrationDrafts() {
    const session = readSession();
    if (!session?.token) return;
    if (!registrationDraftsList) return;

    try {
        if (registrationDraftsStatus) registrationDraftsStatus.textContent = "Ap chaje draft yo...";
        const response = await fetch("/api/registrations/drafts?limit=20", {
            headers: { Authorization: `Bearer ${session.token}` }
        });
        if (!response.ok) {
            const message = await response.text();
            throw new Error(message || "Pa ka chaje draft yo.");
        }
        const items = await response.json();
        renderRegistrationDrafts(items);
        if (registrationDraftsStatus) {
            registrationDraftsStatus.textContent = `${Array.isArray(items) ? items.length : 0} draft jwenn.`;
        }
    } catch (error) {
        if (registrationDraftsStatus) {
            registrationDraftsStatus.textContent = error.message || "Gen yon pwoblem pandan chajman draft yo.";
        }
    }
}

async function handleRegistrationSubmit(event) {
    event.preventDefault();
    const result = await saveDraftFromForm(true, true);
    if (result && registrationForm) {
        registrationForm.reset();
        currentDraftClientCode = null;
        if (registrationClientCodeDisplay) registrationClientCodeDisplay.value = "";
        if (gpsStatus) gpsStatus.textContent = "GPS poko pran.";
    }
}

if (loginForm) {
    loginForm.addEventListener("submit", handleLoginSubmit);
}
if (registrationForm) {
    registrationForm.addEventListener("submit", handleRegistrationSubmit);
}
if (registrationSaveDraftButton) {
    registrationSaveDraftButton.addEventListener("click", async () => {
        await saveDraftFromForm(false, true);
    });
}
if (registrationLoadDraftButton) {
    registrationLoadDraftButton.addEventListener("click", loadDraftByCode);
}
if (registrationDraftsRefreshButton) {
    registrationDraftsRefreshButton.addEventListener("click", loadRegistrationDrafts);
}
if (adminUserForm) {
    adminUserForm.addEventListener("submit", handleAdminUserSubmit);
}

protectRolePage();
bindLogout();
bindRolePicker();
bindReportDownloads();
bindAdminFormDownloads();
bindGpsCapture();
bindClientSummary();
bindRegistrationSteps();
bindAdminTools();
bindAdminExtendedActions();
bindSekreteTools();
bindRegistrationFeed();
loadAdminRoles().then(loadAdminUsers);
loadRegistrationDrafts();

