# Unit 9 (Hosting and deployment): exam answers only

No concepts here, only **what to write**. Every Unit 9 question from 2078–2082 plus the model paper, with the answer ready to reproduce. For explanations, see [Unit 9 notes](../../Unit-9-Hosting-Deployment/7-hands-on-notes.md).

**Priority:** 🔴 asked 3+ times · 🟠 asked twice · 🟢 asked once or only in the model paper.

---

## How to score from this unit

| Paper | Type | Question |
|---|---|---|
| 2081 B4 | Short | Procedure to deploy a .NET Core application |
| 2080 A3 (part) | Long | Steps to deploy a .NET Core application |
| 2078 B11 | Short | Process to deploy a core application |
| 2078 A2 (part) | Long | Procedure to build, run and deploy .NET Core apps (+ Unit 2) |
| 2082 B11 | Short | Core differences between a VM and a Docker container |
| 2079 B12 | Short note | Containerization using Docker |
| 2078 B4 (part) | Short | Docker and containerization |
| 2079 A3 (part) | Long | Two hosting models for a core application |
| 2079 B5 (part) | Short | Two ASP.NET hosting models |
| 2081 B8 (part) | Short | Kestrel web server |
| Model A3 (part) | Long | Hosting with IIS, Nginx, Kestrel and Docker |
| Model B13 | Short | ASP.NET Core Module and IIS |
| Model B14 | Short note | Publishing to Azure |

| Topic | Times | Priority |
|---|---|---|
| **Deployment steps** | **4** (78 ×2, 80, 81) | 🔴 the most-asked topic in Units 2 and 9 |
| **Docker / VM vs container** | **3** (78, 79, 82) | 🔴 2082 asked VM vs container for the first time |
| **Hosting models** (in-process / out-of-process) | **2** (79 ×2) | 🟠 also part of a long question |
| **Kestrel** | 1 + model | 🟠 often paired with hosting models |
| ANCM, Azure | model only | 🟢 one paragraph each |

**What to expect in 2083:**
- **Almost certain:** one question from **deployment steps**, **Docker**, or **VM vs container**. One of these has appeared every year: as a short question in 2078, 2079, 2081 and 2082, and inside a long question in 2080.
- **Likely:** **hosting models + Kestrel**.
- **Possible long-question part:** "build, run and deploy" (Units 2 + 9 together, as in 2078 A2).

**Learn in this order:** deployment → Docker / VM vs container → hosting models / Kestrel → the rest.

---

## The past questions, with answers

### 2081 B4, 2080 A3, 2078 B11, 2078 A2: *Procedure / steps to deploy a .NET Core application.* 🔴

(For 2078 A2, the **build and run** part with the CLI is in [Unit 2: exam answers](unit-2.md), under "2078 A2". Write that first, then this.)

> *Deployment means publishing the application into a self-contained folder of compiled files and hosting it on a server so users can access it.*

**Step 1: test and build**
```bash
dotnet build
dotnet test
```

**Step 2: publish** (produces everything needed to run, in one folder)
```bash
dotnet publish -c Release -o ./publish
```
The folder contains the compiled `MyApp.dll` (including the Razor views), `appsettings.json`, `wwwroot/` (CSS, JS), `web.config` (for IIS), and `MyApp.runtimeconfig.json`. **No `.cs` source files.**

| Framework-dependent (default) | Self-contained |
|---|---|
| `dotnet publish -c Release` | `dotnet publish -c Release -r linux-x64 --self-contained` |
| server needs the .NET runtime | runtime is inside the folder |
| small | larger |

**Step 3: host it.** Pick one.

**(a) IIS on Windows**
1. Enable IIS (Windows Features).
2. Install the **.NET Hosting Bundle** (runtime + ASP.NET Core Module), then `iisreset`.
3. Copy the publish folder to the server (e.g. `C:\inetpub\MyApp`).
4. IIS Manager → **Add Website**: name, physical path, binding (port/host).
5. Application pool → .NET CLR version = **No Managed Code**.
6. Browse to the site.

**(b) Linux with Nginx**
1. Install the ASP.NET Core runtime and Nginx.
2. Copy the publish folder (`scp -r publish/* user@server:/var/www/myapp`).
3. Create a **systemd service** so the app starts on boot and restarts on crash:
```ini
[Service]
WorkingDirectory=/var/www/myapp
ExecStart=/usr/bin/dotnet /var/www/myapp/MyApp.dll
Restart=always
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://localhost:5000
```
4. Configure **Nginx as a reverse proxy** to Kestrel:
```nginx
location / {
    proxy_pass http://localhost:5000;
}
```
5. `sudo systemctl enable --now myapp` and reload Nginx.

**(c) Docker:** build an image and run a container (see 2079 B12 below).

**(d) Azure:** Visual Studio → Publish → Azure App Service (see Model B14 below).

**Step 4: configure and verify:** production connection string, HTTPS certificate, `ASPNETCORE_ENVIRONMENT=Production`, then browse and check the logs.

**Exam flow to draw:**
```
code → dotnet build → dotnet test → dotnet publish → copy to server → IIS / Nginx+Kestrel / Docker / Azure → browse
```

---

### 2079 B12 and 2078 B4: *Containerization using Docker.* 🔴

> *Containerization packages an application together with its runtime, libraries and settings into a container that runs the same way on any machine with a container engine. Docker is the most widely used containerization platform.*

| Term | Meaning |
|---|---|
| **Dockerfile** | a text recipe for building an image |
| **Image** | a read-only template: base OS files + runtime + app |
| **Container** | a **running instance** of an image (image → container is like class → object) |
| **Registry** | a store for images: Docker Hub, `mcr.microsoft.com`, Azure Container Registry |
| **Docker Engine** | the service that builds and runs containers |

**Dockerfile for an ASP.NET Core app (multi-stage):**
```dockerfile
# Stage 1: build with the SDK image
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app/publish

# Stage 2: run with the small runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "MyApp.dll"]
```

**Commands:**
```bash
docker build -t myapp .               # Dockerfile → image
docker run -d -p 8080:8080 myapp      # image → running container (host port : container port)
docker ps                             # list running containers
docker push <registry>/myapp          # share the image
```

**Benefits:**
1. **Consistency:** it runs the same in development, testing and production ("works on my machine" is solved)
2. **Isolation:** each app has its own dependencies
3. **Lightweight and fast:** starts in seconds, MBs in size
4. **Scalability:** run many copies; orchestration with Kubernetes
5. **Suits microservices and CI/CD**; easy rollback to the previous image

---

### 2082 B11 (short, 5 marks): *Core differences between a VM and a Docker container.* 🔴

```
   VIRTUAL MACHINES                 CONTAINERS
┌────────┐ ┌────────┐          ┌───────┐ ┌───────┐ ┌───────┐
│ App A  │ │ App B  │          │ App A │ │ App B │ │ App C │
│ Libs   │ │ Libs   │          │ Libs  │ │ Libs  │ │ Libs  │
│Guest OS│ │Guest OS│          └───────┘ └───────┘ └───────┘
└────────┘ └────────┘          ┌─────────────────────────────┐
┌───────────────────┐          │       Docker Engine         │
│    Hypervisor     │          ├─────────────────────────────┤
├───────────────────┤          │ Host OS (one shared kernel) │
│ Host OS/hardware  │          ├─────────────────────────────┤
└───────────────────┘          │          Hardware           │
                               └─────────────────────────────┘
```

| | Virtual machine | Container |
|---|---|---|
| Virtualizes | **hardware** | **the operating system** |
| OS | each VM has a **full guest OS** | **shares the host kernel** |
| Managed by | hypervisor (VMware, Hyper-V, VirtualBox) | container engine (Docker) |
| Size | GBs | MBs |
| Start time | minutes | seconds |
| Resources | heavy (RAM reserved per VM) | light |
| Per host | few | many |
| Isolation | **strong** (separate kernels) | weaker (shared kernel) |
| Different OS | yes (a Windows VM on a Linux host) | no (Linux containers need a Linux kernel) |
| Best for | different OSes, strong isolation, legacy apps | microservices, CI/CD, scaling |

> *A VM virtualizes hardware and runs a complete guest OS on a hypervisor; a container virtualizes the OS, sharing the host kernel and packaging only the app and its dependencies, so it is smaller and starts faster but is less strongly isolated.*

---

### 2079 A3 and 2079 B5: *The two hosting models.* 🟠

These apply when ASP.NET Core runs on **IIS**.

```
IN-PROCESS (default)
Browser → IIS ┌────────── w3wp.exe (IIS worker) ──────────┐
              │ ANCM → IIS HTTP Server → your app         │
              └───────────────────────────────────────────┘

OUT-OF-PROCESS
Browser → IIS ┌─ w3wp.exe ─┐  HTTP   ┌─── dotnet.exe ────┐
              │    ANCM    │ ──────▶ │ Kestrel → your app│
              └────────────┘         └───────────────────┘
```

| | In-process | Out-of-process |
|---|---|---|
| App runs | **inside** the IIS worker process `w3wp.exe` | in a **separate** `dotnet` process |
| Server handling requests | IIS HTTP Server | **Kestrel** |
| IIS's role | host | reverse proxy |
| Performance | **faster** (no extra hop) | slower (IIS → Kestrel over localhost) |
| Default | **yes** (since ASP.NET Core 3.0) | must be set |
| On crash | the worker restarts | ANCM restarts the `dotnet` process |

Set it in the `.csproj`:
```xml
<AspNetCoreHostingModel>InProcess</AspNetCoreHostingModel>   <!-- or OutOfProcess -->
```

> *In the in-process model the app runs inside the IIS worker process for the best performance; in the out-of-process model it runs on Kestrel in a separate process and IIS forwards requests to it as a reverse proxy.*

---

### 2081 B8 (part): *Kestrel web server.* 🟠

> *Kestrel is the default, cross-platform, lightweight and high-performance web server built into ASP.NET Core. It starts with the app (`dotnet run` → "Now listening on http://localhost:5000").*

- Runs on Windows, Linux, macOS and in containers.
- Supports HTTP/1.1, HTTP/2, HTTP/3, HTTPS and WebSockets.
- In production it usually sits **behind a reverse proxy** (IIS, Nginx, Apache):
```
Browser ──HTTPS──▶ Nginx / IIS (reverse proxy) ──HTTP──▶ Kestrel ──▶ app
```
**Why use a reverse proxy:** many sites on port 80/443, HTTPS certificates in one place, load balancing, static file caching, an extra security layer, process management.

---

### Model A3 (part): *Hosting with IIS, Nginx, Kestrel and Docker.* 🟢

Combine the answers above:
1. **Kestrel** (2081 B8): the server inside the app, always present.
2. **IIS:** in-process or out-of-process (2079 A3), via ANCM (Model B13); deployment steps (a) above.
3. **Nginx:** reverse proxy to Kestrel on Linux, with a systemd service; deployment steps (b) above.
4. **Docker:** Dockerfile → image → container (2079 B12).

```
Browser → IIS (ANCM) → app (in-process) or Kestrel (out-of-process)
Browser → Nginx → Kestrel → app            (Linux)
Browser → Docker container (Kestrel inside, port 8080) → app
```

---

### Model B13: *ASP.NET Core Module and IIS.* 🟢

> *ANCM is a native IIS module, installed by the .NET Hosting Bundle, that plugs ASP.NET Core apps into IIS. In-process it loads the app into `w3wp.exe`; out-of-process it starts the `dotnet` process, forwards requests to Kestrel and restarts it on crash. It is configured in the `web.config` that `dotnet publish` generates.*

---

### Model B14: *Publishing to Azure.* 🟢

> *Azure App Service is Microsoft's managed (PaaS) web hosting: Azure manages the servers, OS updates, scaling and HTTPS.*

Visual Studio: right-click the project → **Publish** → **Azure** → **Azure App Service** → sign in and create or pick the app, resource group and plan → **Publish** → the site opens at `https://<name>.azurewebsites.net`.
CLI: `az login`, then `az webapp up --name myapp --resource-group my-rg`.

---

## If they ask something new

- **Reverse proxy:** a server (IIS, Nginx, Apache) that receives requests from the internet and forwards them to Kestrel behind it; it handles HTTPS certificates, many sites on port 80/443, load balancing, static file caching and adds a security layer.
- **Framework-dependent vs self-contained:** framework-dependent publish output is small but needs the .NET runtime on the server (`dotnet MyApp.dll`); self-contained output carries the runtime for one platform (`-r linux-x64 --self-contained`), is larger, and runs with `./MyApp`.
- **Environment variables:** `ASPNETCORE_ENVIRONMENT=Production` selects `appsettings.Production.json` and production behaviour (a published app runs as Production unless told otherwise); `ASPNETCORE_URLS=http://localhost:5000` sets Kestrel's address; connection strings can be overridden the same way instead of being stored in files.

---

## Last-minute card

- **Deploy:** build → test → **publish** → copy → IIS (Hosting Bundle, No Managed Code) / Nginx + systemd / Docker / Azure → browse
- **Publish:** framework-dependent (small, needs runtime) vs self-contained (carries runtime)
- **Docker:** Dockerfile → image → container; registry; `docker build -t`, `docker run -p`
- **VM vs container:** hardware vs OS virtualization; guest OS vs **shared kernel**; GBs/minutes vs MBs/seconds
- **Hosting models:** in-process (inside `w3wp.exe`, fast, default) vs out-of-process (Kestrel, IIS = reverse proxy)
- **Kestrel:** built-in, cross-platform server; behind a reverse proxy in production
- **ANCM:** IIS module from the Hosting Bundle, configured in `web.config`
- **Azure:** App Service (PaaS); VS Publish or `az webapp up`
