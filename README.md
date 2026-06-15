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
- **Accessible** — keyboard navigation, ARIA labels, live region for results
- **Dark-mode first** responsive design

## Running locally

```bash
# Any static file server works, e.g.:
npx serve .
# Then open http://localhost:3000
```

Or simply open `index.html` directly in your browser (no server required).

## Project structure

```
index.html   # markup & shell
styles.css   # dark-mode design system
app.js       # data, state, and rendering logic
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