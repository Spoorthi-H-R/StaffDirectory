# StaffDirectory FullStack (Backend + React Frontend)

This package contains a ready-made backend (ASP.NET Core Web API) and a React frontend (Vite) that demonstrates:
- JWT authentication (register/login)
- Protected CRUD endpoints for Staff
- Simple React pages for login and managing staff

## Run backend
See `StaffDirectory.API/README.md`

## Run frontend (client)
1. Install Node 18+ and npm.
2. `cd StaffDirectory.Client`
3. `npm install`
4. `npm run dev`

The client expects the API at `https://localhost:5001` or adjust `vite/config` / fetch base URL.
