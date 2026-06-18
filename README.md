# 🚀 Hackathon 2026 – Project Showcase

A lightweight, zero-dependency single-page app for browsing and voting on
hackathon projects.  No build step, no framework, no server — just open
`index.html` in a browser.

## Features

- **Project cards** with description, category badge, and team members
- **Search** by title, description, or team member name
- **Filter** by category (AI/ML, Web, Mobile, DevTools, Sustainability)
- **Sort** by most votes, name, or newest first
- **Voting** — votes persist in `localStorage` across page reloads
- **Detail modal** with extended description, team list, and links
- **🤖 AI Assistant** — ask the DeepSeek model questions about the projects
- **Accessible** — keyboard navigation, ARIA labels, live region for results
- **Dark-mode first** responsive design

## Running locally

```bash
# Any static file server works, e.g.:
npx serve .
# Then open http://localhost:3000
```

Or simply open `index.html` directly in your browser (no server required).

## AI Assistant setup (Azure AI Foundry + DeepSeek)

The 🤖 button in the bottom-right corner opens an AI chat panel powered by
your DeepSeek deployment on Azure AI Foundry.

### 1 — Get your credentials from Azure AI Foundry

In the [Azure AI Foundry portal](https://ai.azure.com):

1. Open your project → **Models + endpoints**.
2. Select your **DeepSeek** deployment.
3. Copy the **Target URI** (e.g. `https://<project>.services.ai.azure.com/models`) and the **Key**.

### 2 — Configure the assistant

Click the **🤖** button → **⚙️ Settings**, then fill in:

| Field | Example value |
|---|---|
| Endpoint URL | `https://<project>.services.ai.azure.com/models` |
| API Key | `your-key-here` |
| Model / Deployment name | `deepseek-r1` |

Click **Save**. Settings are stored in `localStorage` — they survive page
reloads and are never sent anywhere except your own Azure endpoint.

### 3 — Ask away

Type a question such as:

- *"Which projects use machine learning?"*
- *"Tell me about the sustainability projects."*
- *"Who built DevDash?"*

The model receives the full project catalogue as a system prompt, so it can
answer questions about any project accurately.

### How it works

```
Browser → POST https://<endpoint>/chat/completions?api-version=2024-05-01-preview
          Headers: { "api-key": "<your-key>", "Content-Type": "application/json" }
          Body:    { model, messages: [system + history], max_tokens, … }
```

The Azure AI Foundry inference API is OpenAI-compatible, so the same code
works with any model deployed there (GPT-4o, Phi-4, Mistral, etc.) — just
change the deployment name in Settings.

## Project structure

```
index.html   # markup & shell (project grid + chat panel)
styles.css   # dark-mode design system
app.js       # data, state, rendering, and AI chat logic
```

## Adding a project

Edit the `PROJECTS` array at the top of `app.js`:

```js
{
  id: 7,
  emoji: "✨",
  title: "My Project",
  category: "Web",           // AI/ML | Web | Mobile | DevTools | Sustainability
  description: "Short one-liner shown on the card.",
  longDescription: "Full description shown in the detail modal.",
  team: ["Alice", "Bob"],
  demoUrl: "https://example.com",
  repoUrl: "https://github.com/example/repo",
  createdAt: "2026-06-15",
}
```