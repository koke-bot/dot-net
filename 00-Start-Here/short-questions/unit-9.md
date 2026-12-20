# Unit 9 (Hosting and deployment): must-see short questions

Section B only (about 5 marks, about 13 minutes each). Full answers: [exam answers, Unit 9](../exam-answers/unit-9.md) · long questions: [9-long-questions.md](../9-long-questions.md).

Every paper since 2078 has had a deployment or Docker question; usually it's a short one, and in 2080 it was inside a long question. No program needed, only steps, tables and a Dockerfile.

---

## Must-see list

| Rank | Question | Papers | Times asked |
|---|---|---|---|
| 🔴 1 | **Deployment steps** for a .NET Core app | 2081 B4, 2078 B11 (+ long 2080 A3, 2078 A2) | 4 |
| 🔴 2 | **Docker and containerization** | 2079 B12, 2078 B4 | 2 |
| 🔴 3 | **VM vs Docker container** | 2082 B11 | 1 (newest) |
| 🟠 4 | **Two hosting models** (in-process / out-of-process) | 2079 B5 (+ long 2079 A3) | 2 |
| 🟠 5 | **Kestrel web server** | 2081 B8 (part) | 1 |
| 🟢 6 | ASP.NET Core Module (ANCM) and IIS | Model B13 | model |
| 🟢 7 | Publishing to Azure | Model B14 | model |
| 🟢 8 | *Likely:* reverse proxy | not asked alone | 0 |
| 🟢 9 | *Likely:* framework-dependent vs self-contained | not asked yet | 0 |

---

## 1. Deployment steps 🔴 (2081 B4, 2078 B11)

> *Deployment is publishing the application into a folder of compiled files and hosting it on a server so users can access it.*

```
code → dotnet build → dotnet test → dotnet publish → copy to server → host (IIS / Nginx + Kestrel / Docker / Azure) → browse
```

1. **Build and test:** `dotnet build`, `dotnet test`
2. **Publish:** `dotnet publish -c Release -o ./publish` (the compiled DLL including views, `appsettings.json`, `wwwroot/`, `web.config`; no `.cs` files)
3. **Host on IIS:** enable IIS → install the **.NET Hosting Bundle** (includes ANCM) → copy the folder → IIS Manager **Add Website** → app pool **No Managed Code** → browse
4. **Or Linux:** install the runtime → copy the files → **systemd** service (`ExecStart=/usr/bin/dotnet /var/www/myapp/MyApp.dll`, `Restart=always`) → **Nginx** reverse proxy (`proxy_pass http://localhost:5000;`)
5. **Configure:** production connection string, HTTPS, `ASPNETCORE_ENVIRONMENT=Production`, then check the logs

---

## 2. Docker and containerization 🔴 (2079 B12, 2078 B4)

> *Containerization packages an app together with its runtime, libraries and settings into a container that runs the same on any machine with a container engine. Docker is the most used platform.*

| Term | Meaning |
|---|---|
| **Dockerfile** | the recipe for building an image |
| **Image** | read-only template: OS files + runtime + app |
| **Container** | a running instance of an image (image : container = class : object) |
| **Registry** | stores images (Docker Hub, `mcr.microsoft.com`) |

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MyApp.dll"]
```
`docker build -t myapp .` → `docker run -d -p 8080:8080 myapp`

**Benefits:** consistency across environments ("works on my machine" solved) · isolation · lightweight and fast (MBs, seconds) · easy scaling (Kubernetes) · suits microservices and CI/CD.

---

## 3. VM vs Docker container 🔴 (2082 B11)

```
VM:         App | Libs | Guest OS  →  Hypervisor  →  Host / hardware
Container:  App | Libs             →  Docker Engine → Host OS (one shared kernel) → hardware
```

| | Virtual machine | Container |
|---|---|---|
| Virtualizes | **hardware** | **operating system** |
| OS | full **guest OS** each | **shares the host kernel** |
| Managed by | hypervisor (VMware, Hyper-V, VirtualBox) | Docker Engine |
| Size | GBs | MBs |
| Start | minutes | seconds |
| Per host | few | many |
| Isolation | strong | weaker (shared kernel) |
| Different OS | yes | no (Linux containers need a Linux kernel) |

> *A VM virtualizes hardware and runs a full guest OS; a container virtualizes the OS and shares the host kernel, so it is smaller and faster but less isolated.*

---

## 4. Two hosting models 🟠 (2079 B5)

These apply when ASP.NET Core runs on **IIS**.

```
In-process:      Browser → IIS [ w3wp.exe: ANCM → IIS HTTP Server → app ]
Out-of-process:  Browser → IIS [ w3wp.exe: ANCM ] ──HTTP──► [ dotnet.exe: Kestrel → app ]
```

| | In-process | Out-of-process |
|---|---|---|
| App runs | **inside** IIS's `w3wp.exe` | **separate** `dotnet` process |
| Server | IIS HTTP Server | **Kestrel** |
| IIS role | host | reverse proxy |
| Speed | **faster** | slower (extra hop) |
| Default | **yes** | must be set |

Set it with `<AspNetCoreHostingModel>InProcess</AspNetCoreHostingModel>` (or `OutOfProcess`) in the `.csproj`.

---

## 5. Kestrel 🟠 (2081 B8)

> *Kestrel is the default, cross-platform, lightweight, high-performance web server built into ASP.NET Core; it starts with the app ("Now listening on http://localhost:5000").*

- runs on Windows, Linux, macOS and in containers
- HTTP/1.1, HTTP/2, HTTP/3, HTTPS, WebSockets
- in production it sits **behind a reverse proxy**: `Browser → Nginx/IIS → Kestrel → app`
- the proxy adds port sharing, HTTPS certificates, load balancing, static file caching, security

---

## 6. ANCM and IIS (Model B13) 🟢

> *The ASP.NET Core Module is a native IIS module, installed by the Hosting Bundle, that connects IIS to ASP.NET Core apps. In-process it loads the app into `w3wp.exe`; out-of-process it starts `dotnet MyApp.dll`, forwards requests to Kestrel and restarts it if it crashes. It's configured in `web.config` (`modules="AspNetCoreModuleV2"`, `hostingModel="inprocess"`).*

## 7. Publishing to Azure (Model B14) 🟢

> *Azure App Service is managed (PaaS) web hosting: Azure runs the servers, OS updates, scaling and HTTPS.*

Visual Studio: right-click → **Publish** → **Azure** → **App Service** → sign in, create or pick the app, resource group and plan → **Publish** → `https://<name>.azurewebsites.net`. CLI: `az webapp up --name myapp --resource-group my-rg`.

## 8. Likely: reverse proxy 🟢

> *A reverse proxy (Nginx, IIS, Apache) receives requests from the internet and forwards them to the app server (Kestrel) behind it.*

Why: many sites on ports 80/443 · HTTPS termination · load balancing · static file caching and compression · Kestrel not exposed directly.

## 9. Likely: framework-dependent vs self-contained 🟢

| Framework-dependent (default) | Self-contained |
|---|---|
| `dotnet publish -c Release` | `dotnet publish -c Release -r linux-x64 --self-contained` |
| server must have the .NET runtime | runtime is inside the folder |
| small | larger |
| `dotnet MyApp.dll` | `./MyApp` |

---

## 60-second card

- **Deploy:** build → test → **publish** → copy → IIS (Hosting Bundle, No Managed Code) / systemd + Nginx / Docker / Azure
- **Docker:** Dockerfile → image → container; registry; `docker build -t`, `docker run -p`
- **VM vs container:** hardware vs OS; guest OS vs **shared kernel**; GBs/minutes vs MBs/seconds
- **In-process** = inside `w3wp.exe`, fastest, default · **out-of-process** = Kestrel, IIS as reverse proxy
- **Kestrel:** built-in cross-platform server, behind a reverse proxy in production
- **ANCM:** IIS module from the Hosting Bundle, configured in `web.config`
