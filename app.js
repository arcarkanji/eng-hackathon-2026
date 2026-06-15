/**
 * Hackathon 2026 – Project Showcase
 * Pure-frontend single-page app.  No build step required.
 */

/* ── Data ─────────────────────────────────────────────────────────────── */

const PROJECTS = [
  {
    id: 1,
    emoji: "🤖",
    title: "MindBridge",
    category: "AI/ML",
    description:
      "Real-time sign-language translation using on-device ML. Point your camera at someone signing and get live captions—no internet needed.",
    longDescription:
      "MindBridge leverages MediaPipe Holistic and a custom LSTM model (< 5 MB) to recognize 500+ ASL signs at 30 fps entirely in the browser via WebAssembly. Accuracy tops 94% across our test corpus. Future roadmap includes BSL and JSL.",
    team: ["Anika Patel", "Jordan Wu", "Elias Osei"],
    demoUrl: "#",
    repoUrl: "#",
    createdAt: "2026-06-14",
  },
  {
    id: 2,
    emoji: "🌱",
    title: "CarbonLens",
    category: "Sustainability",
    description:
      "Scan any product barcode and instantly see its lifecycle carbon footprint, sourced from a crowd-verified open database.",
    longDescription:
      "CarbonLens combines Open Food Facts, the Ecoinvent database, and community contributions to surface CO₂e estimates. The PWA works offline using a compressed SQLite snapshot synced weekly. Users can submit corrections backed by citations.",
    team: ["Sofia Mendes", "Riku Tanaka"],
    demoUrl: "#",
    repoUrl: "#",
    createdAt: "2026-06-13",
  },
  {
    id: 3,
    emoji: "🛠️",
    title: "DevDash",
    category: "DevTools",
    description:
      "A self-hosted developer dashboard that aggregates PRs, CI status, on-call alerts, and incident timelines in a single tab.",
    longDescription:
      "DevDash connects to GitHub, GitLab, PagerDuty, and Datadog via OAuth tokens stored locally. A drag-and-drop widget system lets teams customise their layout. Widgets are iframe-sandboxed plugins loaded from a registry.",
    team: ["Marcus Lee", "Priya Shah", "Noah Bergström"],
    demoUrl: "#",
    repoUrl: "#",
    createdAt: "2026-06-14",
  },
  {
    id: 4,
    emoji: "📱",
    title: "PocketCoach",
    category: "Mobile",
    description:
      "AI-powered fitness coach that generates personalised weekly plans and adapts them based on your recovery scores and mood.",
    longDescription:
      "PocketCoach uses a fine-tuned Llama-3-8B model served via a serverless edge function to craft periodised training blocks. It ingests data from Apple Health / Google Fit and applies the Banister impulse-response model to predict fatigue.",
    team: ["Chloe Kim", "Alejandro Reyes"],
    demoUrl: "#",
    repoUrl: "#",
    createdAt: "2026-06-12",
  },
  {
    id: 5,
    emoji: "🌐",
    title: "LocalFirst Sync",
    category: "Web",
    description:
      "A tiny (<4 KB) library that adds conflict-free real-time collaboration to any existing web app using CRDTs and WebSockets.",
    longDescription:
      "LocalFirst Sync wraps Automerge's WASM build with a zero-config server relay. Drop in one `<script>` tag, annotate your elements with `data-sync-id`, and your app gains Google-Docs-style multiplayer. Works with React, Vue, or vanilla JS.",
    team: ["Ingrid Larsson", "Kwame Adjei", "Yuki Hayashi"],
    demoUrl: "#",
    repoUrl: "#",
    createdAt: "2026-06-15",
  },
  {
    id: 6,
    emoji: "🔍",
    title: "SemanticSearch CLI",
    category: "DevTools",
    description:
      "Search your entire codebase by meaning, not just keywords. Runs locally, indexes in < 10 s, answers in < 200 ms.",
    longDescription:
      "SemanticSearch CLI embeds code chunks using nomic-embed-code (fully local) and stores vectors in a SQLite-VSS database. A natural language query like \u201Chow does auth work?\u201D returns the ten most relevant file sections ranked by cosine similarity.",
    team: ["Fatima Al-Hassan"],
    demoUrl: "#",
    repoUrl: "#",
    createdAt: "2026-06-11",
  },
];

/* ── State ────────────────────────────────────────────────────────────── */

const state = {
  votes: loadVotes(),
  query: "",
  category: "",
  sortBy: "votes",
};

function loadVotes() {
  try {
    return JSON.parse(localStorage.getItem("hk2026_votes") || "{}");
  } catch {
    return {};
  }
}

function saveVotes() {
  localStorage.setItem("hk2026_votes", JSON.stringify(state.votes));
}

/* ── DOM helpers ──────────────────────────────────────────────────────── */

const grid = document.getElementById("project-grid");
const resultCount = document.getElementById("result-count");
const modal = document.getElementById("project-modal");
const modalBody = document.getElementById("modal-body");
const modalClose = document.getElementById("modal-close");

/* ── Rendering ────────────────────────────────────────────────────────── */

function filteredProjects() {
  const q = state.query.toLowerCase();
  return PROJECTS.filter((p) => {
    const matchesQuery =
      !q ||
      p.title.toLowerCase().includes(q) ||
      p.description.toLowerCase().includes(q) ||
      p.team.some((m) => m.toLowerCase().includes(q));
    const matchesCategory = !state.category || p.category === state.category;
    return matchesQuery && matchesCategory;
  }).sort((a, b) => {
    if (state.sortBy === "votes") {
      return (state.votes[b.id] || 0) - (state.votes[a.id] || 0);
    }
    if (state.sortBy === "name") {
      return a.title.localeCompare(b.title);
    }
    // newest first
    return new Date(b.createdAt) - new Date(a.createdAt);
  });
}

function renderGrid() {
  const projects = filteredProjects();
  resultCount.textContent = `Showing ${projects.length} of ${PROJECTS.length} project${PROJECTS.length !== 1 ? "s" : ""}`;

  if (projects.length === 0) {
    grid.innerHTML = `
      <div class="empty-state">
        <span>🔭</span>
        No projects match your search. Try a different query or category.
      </div>`;
    return;
  }

  grid.innerHTML = projects.map(cardHTML).join("");

  // Attach vote button listeners
  grid.querySelectorAll(".vote-btn").forEach((btn) => {
    btn.addEventListener("click", (e) => {
      e.stopPropagation();
      toggleVote(Number(btn.dataset.id));
    });
  });

  // Attach card click for modal
  grid.querySelectorAll(".card").forEach((card) => {
    card.addEventListener("click", () => openModal(Number(card.dataset.id)));
  });
}

function cardHTML(project) {
  const voteCount = state.votes[project.id] || 0;
  const voted = voteCount > 0;
  return `
    <article class="card" data-id="${project.id}" role="button" tabindex="0"
             aria-label="View details for ${escapeHtml(project.title)}">
      <div class="card-emoji" aria-hidden="true">${project.emoji}</div>
      <h2 class="card-title">${escapeHtml(project.title)}</h2>
      <p class="card-desc">${escapeHtml(project.description)}</p>
      <div class="card-meta">
        <span class="badge">${escapeHtml(project.category)}</span>
        <button class="vote-btn${voted ? " voted" : ""}" data-id="${project.id}"
                aria-label="${voted ? "Remove vote from" : "Vote for"} ${escapeHtml(project.title)}"
                aria-pressed="${voted}">
          ❤️ ${voteCount}
        </button>
      </div>
    </article>`;
}

/* ── Voting ───────────────────────────────────────────────────────────── */

function toggleVote(id) {
  if (state.votes[id]) {
    delete state.votes[id];
  } else {
    state.votes[id] = 1;
  }
  saveVotes();
  renderGrid();
}

/* ── Modal ────────────────────────────────────────────────────────────── */

function openModal(id) {
  const project = PROJECTS.find((p) => p.id === id);
  if (!project) return;

  const teamHTML = project.team
    .map((m) => `<span>${escapeHtml(m)}</span>`)
    .join("");

  modalBody.innerHTML = `
    <div style="font-size:3rem;margin-bottom:.75rem" aria-hidden="true">${project.emoji}</div>
    <h2>${escapeHtml(project.title)}</h2>
    <span class="badge" style="margin-bottom:1rem;display:inline-block">${escapeHtml(project.category)}</span>
    <p>${escapeHtml(project.longDescription)}</p>
    <div class="modal-team">${teamHTML}</div>
    <div class="modal-links">
      <a class="link-demo" href="${escapeHtml(project.demoUrl)}" target="_blank" rel="noopener">Live Demo</a>
      <a class="link-repo" href="${escapeHtml(project.repoUrl)}" target="_blank" rel="noopener">Source Code</a>
    </div>`;

  modal.showModal();
}

function closeModal() {
  modal.close();
}

modalClose.addEventListener("click", closeModal);

modal.addEventListener("click", (e) => {
  // Close when clicking the backdrop
  if (e.target === modal) closeModal();
});

document.addEventListener("keydown", (e) => {
  if (e.key === "Escape" && modal.open) closeModal();
});

// Keyboard accessibility for cards
grid.addEventListener("keydown", (e) => {
  if (e.key === "Enter" || e.key === " ") {
    const card = e.target.closest(".card");
    if (card) {
      e.preventDefault();
      openModal(Number(card.dataset.id));
    }
  }
});

/* ── Controls ─────────────────────────────────────────────────────────── */

document.getElementById("search").addEventListener("input", (e) => {
  state.query = e.target.value;
  renderGrid();
});

document.getElementById("filter-category").addEventListener("change", (e) => {
  state.category = e.target.value;
  renderGrid();
});

document.getElementById("sort-by").addEventListener("change", (e) => {
  state.sortBy = e.target.value;
  renderGrid();
});

/* ── Utilities ────────────────────────────────────────────────────────── */

function escapeHtml(str) {
  return String(str)
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
    .replace(/>/g, "&gt;")
    .replace(/"/g, "&quot;")
    .replace(/'/g, "&#39;");
}

/* ── Boot ─────────────────────────────────────────────────────────────── */

renderGrid();
