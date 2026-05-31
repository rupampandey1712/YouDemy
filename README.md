# Youdemy

Youdemy is a full-stack online learning platform inspired by Udemy. Course videos are embedded from YouTube by video ID; the application stores metadata, course structure, progress, notes, quizzes, reviews, and AI conversation history in SQL Server. It does not download, rehost, or bypass YouTube videos.

## Stack

- Backend: ASP.NET Core Web API, Entity Framework Core, SQL Server, JWT, Swagger
- AI: NVIDIA NIM through backend-only agents
- Frontend: Next.js, React, TypeScript, Tailwind CSS

## Backend Setup

```powershell
cd YoudemyBackend
dotnet restore
dotnet ef database update
dotnet run
```

Configuration can be supplied through environment variables, .NET user secrets, or `appsettings.Development.json`.

Required/optional keys:

- `ConnectionStrings__DefaultConnection`
- `Jwt__Secret`
- `Jwt__Issuer`
- `Jwt__Audience`
- `Jwt__AccessTokenExpireMinutes`
- `Nvidia__ApiKey` or `NVIDIA_API_KEY`
- `Nvidia__BaseUrl` optional, defaults to `https://integrate.api.nvidia.com/v1`
- `Nvidia__Model` optional, defaults to `moonshotai/kimi-k2.6`
- `YouTube__ApiKey` optional
- `FrontendUrl`

Seed users:

- `admin@youdemy.local` / `Password123!`
- `instructor@youdemy.local` / `Password123!`
- `student@youdemy.local` / `Password123!`

Swagger UI is available at `/swagger` in development. The raw OpenAPI document is available at `/openapi/v1.json`.

## Frontend Setup

```powershell
cd frontend
npm install
npm run dev
```

Create `.env.local` from `.env.example` and set:

```env
NEXT_PUBLIC_API_URL=http://localhost:5112
```

## YouTube Policy

Youdemy accepts YouTube URLs, extracts video IDs, stores metadata, and renders iframe embeds. It never downloads, pirates, rehosts, or bypasses YouTube ads, restrictions, or access controls.
