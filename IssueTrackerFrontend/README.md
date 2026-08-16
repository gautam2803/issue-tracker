# Issue Tracker — React Frontend

A React (Vite) frontend for the [Issue Tracker API](../IssueTrackerApi). Login/register, browse and filter issues, view an issue with its comments, and (depending on your role) change status, assign, or delete.

## Features

- **JWT auth** — login/register, token stored in `localStorage`, automatically attached to every API request, automatic redirect to login on a 401
- **Issue list** — filterable by status/priority, paginated
- **Issue detail** — full description, comment thread, add a comment
- **Role-aware UI** — status-change dropdown only shows for Developer/Admin; delete button only shows for Admin; matches the backend's RBAC exactly (the backend still enforces this server-side regardless — the frontend just hides controls a user can't use)
- Clean, consistent visual theme matching the resume/PDF/portfolio branding (navy `#1F3864`)

## Prerequisites

- **Node.js 18+** — download from https://nodejs.org (LTS version). Verify with `node --version`.
- The **Issue Tracker API** running locally (see that project's own setup guide) — this frontend is useless without it.

## Setup

```bash
cd IssueTrackerFrontend
npm install
cp .env.example .env
```

Open `.env` and confirm `VITE_API_BASE_URL` matches whatever URL your backend is actually running on (check the `dotnet run` output — commonly `https://localhost:5001/api`).

```bash
npm run dev
```

Open the URL it prints (usually `http://localhost:5173`).

## First Run Checklist

1. Make sure the **backend is running first** — this app has nothing to show without it.
2. If your backend uses a self-signed HTTPS dev certificate and you see network errors in the browser console, open the backend's Swagger URL directly once (`https://localhost:5001/swagger`) and accept the certificate warning in your browser — then reload the frontend.
3. Register a new account from the frontend's Register page, or reuse one you already made via Swagger.
4. New accounts default to the `Reporter` role on the backend. To test Developer/Admin-only actions (status change, delete), either register through Swagger with a specific role, or promote your account directly in the database:
   ```sql
   UPDATE Users SET Role = 2 WHERE Username = 'yourusername'; -- 2 = Admin, 1 = Developer, 0 = Reporter
   ```

## Project Structure

```
src/
  api/            → axios client + typed API call functions
  context/         → AuthContext (login state, role checks)
  components/      → Navbar, badges, ProtectedRoute
  pages/           → one component per route
  styles/          → global.css (single stylesheet, CSS variables for theming)
```

## Build for Production

```bash
npm run build
```
Outputs static files to `dist/` — deployable to any static host (Netlify, Vercel, Azure Static Web Apps, GitHub Pages, or served directly from the same container as the API).

## Known Gaps / Good Next Steps to Extend Yourself

- **Assign issue** — the API call (`assignIssue`) is already wired in `api/issuesApi.js`, but there's no UI for it yet (would need a user picker). Good next feature to add and talk about in an interview.
- **Edit issue** (title/description/priority) — same story, `updateIssue` exists in the API layer, no form built yet.
- No automated tests yet — a good next step would be adding Vitest + React Testing Library for the components and a couple of integration tests against a mocked API.
