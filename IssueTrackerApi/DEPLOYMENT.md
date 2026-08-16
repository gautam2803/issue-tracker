# Deployment Guide — 100% Free Tier

Two paths below. **Path A (Azure)** matches your resume's "SQL Server" claim exactly and is the one I'd recommend if you're applying to .NET-heavy roles. **Path B (Render + Postgres)** is a faster fallback if Azure signup gives you friction (it sometimes asks for a card even on free tier, though it won't charge you).

Either way, do this first:

## Step 0 — Push the project to GitHub

```bash
cd IssueTrackerApi
git init
git add .
git commit -m "Initial commit: Issue Tracker API"

# Create a new repo on github.com first (no README/gitignore — you already have them), then:
git remote add origin https://github.com/<your-username>/issue-tracker-api.git
git branch -M main
git push -u origin main
```

**Important:** `appsettings.json` in this project has placeholder values (`REPLACE_VIA_ENV_VAR...`) — real secrets are never committed. You'll set the real connection strings and JWT key as environment variables on whichever host you pick below.

---

## Path A — Azure (App Service + Azure SQL + Upstash Redis)

### A1. Create a free Azure SQL Database

1. Go to [portal.azure.com](https://portal.azure.com) → **Create a resource** → **SQL Database**.
2. When choosing compute/storage, select **"Free offer"** (Azure gives one free serverless SQL DB per subscription — up to 100,000 vCore-seconds/month and 32GB storage, no cost as long as you stay under that).
3. Set an admin username/password — **save these**, you'll need them in the connection string.
4. Under **Networking**, allow "Azure services and resources to access this server" — needed so App Service can reach it.
5. Once created, go to the database → **Connection strings** → copy the ADO.NET connection string, and fill in your password.

### A2. Create a free Redis cache via Upstash (not Azure — Azure Redis has no permanent free tier)

1. Go to [upstash.com](https://upstash.com) → sign up free → **Create Database** → choose **Redis**, region close to your Azure region.
2. Copy the connection string shown (format: `redis-cli` connection string or the `host:port,password=...` style — StackExchange.Redis wants `host:port,password=yourpassword,ssl=True`).

### A3. Create the free App Service (hosts your API)

1. Azure Portal → **Create a resource** → **Web App**.
2. Publish: **Docker Container**. Region: same as your SQL DB.
3. Pricing plan: select **F1 (Free)**.
4. After creation, go to **Deployment Center** → connect it to your GitHub repo (`issue-tracker-api`), branch `main`. Azure will build the Dockerfile automatically on every push.

### A4. Set environment variables (App Service → Configuration → Application settings)

| Name | Value |
|---|---|
| `ConnectionStrings__DefaultConnection` | your Azure SQL connection string from A1 |
| `ConnectionStrings__Redis` | your Upstash connection string from A2 |
| `Jwt__Key` | a long random string, e.g. generate with `openssl rand -base64 32` |
| `DatabaseProvider` | `SqlServer` |

Save → App Service will restart. Your API is live at `https://<your-app-name>.azurewebsites.net/swagger`.

**Free tier limits to know:** F1 App Service gives 60 CPU-minutes/day and sleeps when idle (a cold request can take a few seconds to wake it) — totally fine for a portfolio demo link.

---

## Path B — Render.com + Neon Postgres + Upstash Redis (faster to set up)

### B1. Free Postgres via Neon

1. [neon.tech](https://neon.tech) → sign up free → create a project.
2. Copy the connection string shown (starts with `postgresql://...`).

### B2. Free Redis via Upstash

Same as Path A2 above.

### B3. Deploy the API to Render

1. [render.com](https://render.com) → sign up free (GitHub login is easiest) → **New +** → **Web Service**.
2. Connect your `issue-tracker-api` GitHub repo.
3. Environment: **Docker** (Render auto-detects your `Dockerfile`).
4. Instance type: **Free**.
5. Under **Environment Variables**, add:

| Name | Value |
|---|---|
| `ConnectionStrings__DefaultConnection` | your Neon connection string from B1 |
| `ConnectionStrings__Redis` | your Upstash connection string from B2 |
| `Jwt__Key` | a long random string |
| `DatabaseProvider` | `Postgres` |

6. Click **Create Web Service**. Render builds your Dockerfile and deploys — you'll get a URL like `https://issue-tracker-api.onrender.com/swagger`.

**Free tier limits to know:** Render free web services spin down after 15 minutes of inactivity and take ~30-60 seconds to wake on the next request. Mention this if you link it in your portfolio ("first load may take a moment — free tier spins down when idle").

---

## After Deployment — Make It Portfolio-Ready

1. **Add the live Swagger link and GitHub repo link to your resume/portfolio site.**
2. **Record a 60-90 second demo GIF or Loom video** showing: register → login → create an issue → change status → see it cached (fast second load). This is genuinely more persuasive to a recruiter than a link alone, since free-tier cold starts can be slow.
3. **Pin the repo on your GitHub profile** and write a clean repo description ("ASP.NET Core Web API with JWT auth, RBAC, Redis caching, and dual SQL Server/PostgreSQL support").
4. Optionally add a `docs/architecture-diagram.png` — even a simple boxes-and-arrows diagram of Controller → Service → Repository → DB/Redis makes the repo look more polished at a glance.

## Updating Your Resume Bullet (now that it's real)

Once deployed, you can honestly say something like:

> "Built and deployed a full backend issue-tracking service (ASP.NET Core Web API, EF Core, SQL Server/PostgreSQL, Redis) with JWT authentication and role-based access control across 3 roles; live demo and source on GitHub."

Swap in your actual GitHub/live URL wherever you list projects.
