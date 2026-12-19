# Unit 9: hands-on notes (hosting and deployment)

We haven't deployed the `learning` app yet, so every topic here is still ⏳ (to do). The examples use a fresh MVC app called **CollegeApp** (the same template as `learning`). It was really published with `dotnet publish` and run from the output folder, so the folder listings and log lines below are real. IIS, Nginx, Docker and Azure were **not** run here; those parts are marked. The full theory is in [1-guide.md](1-guide.md); the harder practice set is in [3-mock-questions.md](3-mock-questions.md).

**Marks:** ✅ must know · 👍 should know · 🙂 good to know · ⏭️ beyond the exam.

Only 2 teaching hours, but a question comes **every year**, usually "steps to deploy" or Docker.

**Laravel mental model:** you already know `browser → Nginx → php-fpm → Laravel`. ASP.NET Core is `browser → Nginx → Kestrel → your app`. The big difference: **the web server is inside your app** (Kestrel), and the app is a long-running process, not a script started per request.

## Contents

1. [Web servers: Kestrel, IIS, Nginx, reverse proxy](#1-web-servers-kestrel-iis-nginx-reverse-proxy-) ✅
2. [The two hosting models: in-process vs out-of-process](#2-the-two-hosting-models-in-process-vs-out-of-process-) ✅
3. [ASP.NET Core Module (ANCM)](#3-aspnet-core-module-ancm-) 👍
4. [Deployment steps with `dotnet publish`](#4-deployment-steps-with-dotnet-publish-) ✅
5. [Docker and containerization](#5-docker-and-containerization-) ✅
6. [Virtual machine vs container](#6-virtual-machine-vs-container-) ✅
7. [Publishing to Azure](#7-publishing-to-azure-) 🙂
8. [Past questions, year by year](#8-past-questions-year-by-year)

---

## 1. Web servers: Kestrel, IIS, Nginx, reverse proxy ⏳

> **Exam:** ✅. 2081 B8 (part, Kestrel), Model A3 (part, hosting with IIS, Nginx, Kestrel and Docker). Learn what Kestrel is, why a reverse proxy sits in front of it, and the flow diagram.

### Concepts

#### Kestrel: the server inside your app

When you run `dotnet run` on `learning`, you see `Now listening on: http://localhost:5004`. Nothing else was started: **Kestrel**, the web server, is part of the app. `WebApplication.CreateBuilder(args)` sets it up for you.

**Seen when run** (the published CollegeApp, started with `dotnet CollegeApp.dll --urls http://localhost:5894`):

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5894
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
```

`curl http://localhost:5894/` → `200`. Note **Production**: a published app isn't in Development unless you set `ASPNETCORE_ENVIRONMENT`.

| Kestrel fact | |
|---|---|
| What | the default, **cross-platform** web server built into ASP.NET Core |
| Runs on | Windows, Linux, macOS, inside containers |
| Supports | HTTP/1.1, HTTP/2, HTTP/3, HTTPS, WebSockets |
| Strength | very fast, lightweight, async I/O |
| Lacks (compared with IIS/Nginx) | port sharing between many sites on 80/443, central certificate handling, static-file caching, load balancing |

Choosing the address (three ways; the first and the `Kestrel` setting were tried here):

```bash
dotnet CollegeApp.dll --urls http://localhost:5894            # command-line
ASPNETCORE_URLS=http://0.0.0.0:5000 dotnet CollegeApp.dll      # environment variable
```

```json
// appsettings.json
"Kestrel": {
  "Endpoints": {
    "Http": { "Url": "http://localhost:5000" }
  }
}
```

(The same setting as an environment variable, `Kestrel__Endpoints__Http__Url=http://localhost:5895`, was run and worked.)

#### The other servers

| Server | OS | Role with ASP.NET Core | Laravel equivalent |
|---|---|---|---|
| **Kestrel** | any | runs the app, always present | php-fpm (runs the PHP) |
| **IIS** | Windows | reverse proxy, or hosts the app **in its own process** (§2) | (IIS + FastCGI for PHP) |
| **Nginx** | Linux | reverse proxy in front of Kestrel | Nginx in front of php-fpm |
| **Apache** | Linux/Windows | reverse proxy (`mod_proxy`) | Apache + `mod_php` |
| HTTP.sys | Windows | alternative to Kestrel 🙂 | |

#### Reverse proxy

A **reverse proxy** is a server that receives requests from the internet and forwards them to the app server behind it.

```
Browser ──HTTPS:443──▶ Nginx / IIS / Apache ──HTTP:5000──▶ Kestrel ──▶ ASP.NET Core app
                      (reverse proxy)                     (localhost only)
```

**Why use one when Kestrel can face the internet:**
1. **Many sites on one IP/port 80/443** (Kestrel can't share a port with other apps).
2. **HTTPS termination:** certificates managed in one place (e.g. Let's Encrypt with Nginx).
3. **Load balancing** across several Kestrel instances.
4. **Static file caching and compression.**
5. **Extra security layer:** request limits, filtering; Kestrel isn't exposed.
6. Process management (IIS restarts a crashed app).

**The proxy side effect:** Kestrel now sees every request coming from the proxy over HTTP. The fix is the **forwarded headers** middleware, which reads `X-Forwarded-For` / `X-Forwarded-Proto` that the proxy adds:

```csharp
using Microsoft.AspNetCore.HttpOverrides;

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
});

var app = builder.Build();
app.UseForwardedHeaders();        // first in the pipeline
```

**Seen when run** (a test endpoint printing `Request.Scheme` and the client IP):

```
curl /whoami                                                    → http ::1
curl -H "X-Forwarded-Proto: https" -H "X-Forwarded-For: 203.0.113.7" /whoami  → https 203.0.113.7
```

(By default it only trusts these headers from a proxy on the same machine (loopback), which is the usual Nginx setup.)

**Exam lines:**
- *Kestrel is the default, cross-platform, high-performance web server built into ASP.NET Core; it can serve requests directly or run behind a reverse proxy such as IIS, Nginx or Apache.*
- *A reverse proxy is a server that accepts client requests and forwards them to the application server, adding HTTPS termination, load balancing, caching and security.*

### Questions on this topic

**Quick checks**

1. Which server is in the process when you `dotnet run` the `learning` app?
   <details><summary>Answer</summary>Kestrel, built into the app.</details>
2. Give two reasons to put Nginx in front of Kestrel.
   <details><summary>Answer</summary>Any two: HTTPS/certificate handling, several sites on port 80/443, load balancing, static file caching, extra security layer.</details>
3. After adding Nginx, the app logs every client IP as 127.0.0.1. Why, and what's the fix?
   <details><summary>Answer</summary>Kestrel's direct client is Nginx. Have Nginx send <code>X-Forwarded-For</code> / <code>X-Forwarded-Proto</code> and call <code>app.UseForwardedHeaders()</code>.</details>

**Exam-style**

- **2081 B8 (part):** Explain the Kestrel web server. (2–3 marks)
  <details><summary>Model answer</summary>

  Kestrel is the **default, open-source, cross-platform web server** included in every ASP.NET Core app. It is created by `WebApplication.CreateBuilder()`, so `dotnet run` starts the app and its server together. It is lightweight and fast (async I/O) and supports HTTP/1.1, HTTP/2, HTTP/3, HTTPS and WebSockets. It can be used:
  - **alone (edge server):** directly facing the internet, or
  - **behind a reverse proxy** (IIS, Nginx, Apache), which handles HTTPS, load balancing, caching and port sharing, and forwards requests to Kestrel.
  ```
  Browser → (Nginx/IIS) → Kestrel → app
  ```
  Its URL is set with `--urls`, `ASPNETCORE_URLS` or the `Kestrel` section of `appsettings.json`.
  </details>

- **Model A3 (part, long):** Explain hosting an ASP.NET Core app with IIS, Nginx, Kestrel and Docker. (≈5 marks of the long question)
  <details><summary>Model answer</summary>

  - **Kestrel** is always the app's own web server; every option below runs it (except IIS in-process).
  - **IIS (Windows):** install the .NET Hosting Bundle (it adds ANCM). Either **in-process** (app runs inside `w3wp.exe` with IIS HTTP Server) or **out-of-process** (IIS forwards to Kestrel). Configured by `web.config` (§2, §3).
  - **Nginx (Linux):** a `systemd` service keeps `dotnet App.dll` (Kestrel on `localhost:5000`) running; Nginx listens on 80/443 and `proxy_pass`es to it (§4).
  - **Docker:** a Dockerfile builds an image containing the runtime and the published app; the container runs Kestrel on port 8080, mapped with `docker run -p 80:8080` (§5). It can still sit behind Nginx or a cloud load balancer.

  Diagram: `Browser → IIS / Nginx (reverse proxy) → Kestrel → App`, or `Browser → Docker host :80 → container :8080 (Kestrel) → App`.
  </details>

**Hard**

- Kestrel can serve HTTPS itself. A student says "so a reverse proxy is pointless". Give one case where a proxy is needed and one where Kestrel alone is fine.
  <details><summary>Answer</summary>Needed: one server hosting three sites on port 443 with different domains (Kestrel can't share the port with other processes; Nginx routes by <code>server_name</code>). Fine alone: a single app in a container behind a cloud load balancer that already terminates HTTPS, or an internal service.</details>

---

## 2. The two hosting models: in-process vs out-of-process ⏳

> **Exam:** ✅. 2079 A3 (part, long), 2079 B5 (part). This is **IIS-specific**. Learn the comparison table and a diagram for each.

### Concepts

When ASP.NET Core runs on **IIS**, there are two ways to connect them:

```
IN-PROCESS (default)
Browser → IIS ┌───────────── w3wp.exe (IIS worker) ─────────────┐
              │ ANCM → IIS HTTP Server → your app (.NET runtime) │
              └──────────────────────────────────────────────────┘

OUT-OF-PROCESS
Browser → IIS ┌── w3wp.exe ──┐   HTTP    ┌──── dotnet.exe ────┐
              │     ANCM     │ ────────▶ │ Kestrel → your app │
              └──────────────┘ localhost └────────────────────┘
```

| | In-process | Out-of-process |
|---|---|---|
| Where the app runs | **inside** the IIS worker process `w3wp.exe` | in a **separate** `dotnet` process |
| Server that handles the request | **IIS HTTP Server** (`IISHttpServer`), not Kestrel | **Kestrel** |
| IIS's role | host | reverse proxy |
| Network hop | none | IIS → Kestrel over localhost |
| Performance | **faster** (higher throughput) | slower (extra hop) |
| Default? | **yes**, since ASP.NET Core 3.0 | must be set |
| Apps per app pool | only one | several can share a pool |
| Crash | takes down the worker; IIS restarts it | ANCM restarts the `dotnet` process |
| Same idea elsewhere | IIS only | like Nginx/Apache + Kestrel |

#### How to choose it

In the `.csproj`:

```xml
<PropertyGroup>
  <AspNetCoreHostingModel>OutOfProcess</AspNetCoreHostingModel>   <!-- or InProcess -->
</PropertyGroup>
```

It ends up in the `web.config` that `dotnet publish` generates.

**Seen when run** (CollegeApp published twice):

```xml
<!-- default publish -->
<aspNetCore processPath="dotnet" arguments=".\CollegeApp.dll" stdoutLogEnabled="false"
            stdoutLogFile=".\logs\stdout" hostingModel="inprocess" />

<!-- dotnet publish -c Release -o ./publish-oop -p:AspNetCoreHostingModel=OutOfProcess -->
<aspNetCore processPath="dotnet" arguments=".\CollegeApp.dll" stdoutLogEnabled="false"
            stdoutLogFile=".\logs\stdout" hostingModel="OutOfProcess" />
```

**Laravel:** `mod_php` (PHP inside the Apache process) vs php-fpm (a separate process that Nginx talks to) is the same in-process vs out-of-process idea.

**Exam line:** *In the in-process hosting model the ASP.NET Core app runs inside the IIS worker process (`w3wp.exe`) using the IIS HTTP Server, giving the best performance; in the out-of-process model it runs in a separate `dotnet` process on Kestrel and IIS acts as a reverse proxy forwarding requests to it. In-process is the default.*

### Questions on this topic

**Quick checks**

1. In in-process hosting, does Kestrel handle the request?
   <details><summary>Answer</summary>No. The IIS HTTP Server (<code>IISHttpServer</code>) inside <code>w3wp.exe</code> does. Kestrel is used in out-of-process.</details>
2. Which file tells IIS which model to use?
   <details><summary>Answer</summary><code>web.config</code> (<code>hostingModel</code> attribute of <code>&lt;aspNetCore&gt;</code>), generated from <code>&lt;AspNetCoreHostingModel&gt;</code> in the <code>.csproj</code>.</details>

**Exam-style**

- **2079 B5 (part)** and **2079 A3 (part, long):** Explain the two hosting models of an ASP.NET Core application. (3–5 marks)
  <details><summary>Model answer</summary>

  ASP.NET Core can be hosted on IIS in two ways, both managed by the **ASP.NET Core Module (ANCM)**.

  **1. In-process hosting (default):** the app is loaded **inside the IIS worker process** `w3wp.exe`. ANCM loads the .NET runtime into it, and requests go to the **IIS HTTP Server** and then the app's pipeline. No network hop, so it gives the best performance.

  **2. Out-of-process hosting:** the app runs in its **own `dotnet` process** using **Kestrel**. IIS (through ANCM) acts as a **reverse proxy**: it starts the process, forwards each request to Kestrel on a local port, and restarts the process if it fails. Slower because of the extra hop, but the same architecture as Nginx/Apache + Kestrel.

  (Draw both diagrams and the comparison table.)

  Set with `<AspNetCoreHostingModel>InProcess</AspNetCoreHostingModel>` (or `OutOfProcess`) in the `.csproj`; `dotnet publish` writes it to `web.config` as `hostingModel="inprocess"`.
  </details>

**Hard**

- An app works with `dotnet run` but under IIS in-process it can't find a file at `Directory.GetCurrentDirectory() + "/data.json"`. It works after switching to out-of-process. Why?
  <details><summary>Answer</summary>In-process, the current directory belongs to the IIS worker process (<code>w3wp.exe</code>, typically <code>C:\Windows\System32\inetsrv</code>), not your app folder. Out-of-process, ANCM starts <code>dotnet</code> in the app's folder. Fix: use <code>IWebHostEnvironment.ContentRootPath</code> or <code>AppContext.BaseDirectory</code>, not the current directory.</details>

---

## 3. ASP.NET Core Module (ANCM) ⏳

> **Exam:** 👍. Model B13 (ASP.NET Core Module and IIS). Learn what it is, what it does in each hosting model, and how it gets installed.

### Concepts

IIS was built for .NET Framework and native modules; it doesn't know how to run a .NET Core app by itself. **ANCM is the bridge.**

| Fact | |
|---|---|
| What | a **native IIS module** (`AspNetCoreModuleV2`) that plugs ASP.NET Core apps into the IIS pipeline |
| Installed by | the **.NET Hosting Bundle** (runtime + ASP.NET Core runtime + ANCM) |
| Configured in | `web.config`: the `<handlers>` entry and the `<aspNetCore>` element |
| In-process | loads the .NET runtime into `w3wp.exe` and calls the app directly |
| Out-of-process | starts `dotnet App.dll`, picks a port, forwards requests to Kestrel, restarts it on crash |
| Also | captures startup errors (stdout log), sets environment variables, supports `app_offline.htm` |

**Seen when run:** this is the `web.config` that `dotnet publish` wrote for CollegeApp:

```xml
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <handlers>
        <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
      </handlers>
      <aspNetCore processPath="dotnet" arguments=".\CollegeApp.dll" stdoutLogEnabled="false"
                  stdoutLogFile=".\logs\stdout" hostingModel="inprocess" />
    </system.webServer>
  </location>
</configuration>
```

Read it line by line:
- `<add ... modules="AspNetCoreModuleV2" path="*">`: send **every** request to ANCM.
- `processPath="dotnet" arguments=".\CollegeApp.dll"`: how to start the app.
- `stdoutLogEnabled`: set `true` to write console output to `.\logs\stdout_*.log`, which is the first place to look when IIS shows **500.30** (app failed to start).
- `hostingModel`: §2.

🙂 **`app_offline.htm`:** drop a file with this name in the site folder and ANCM shuts the app down and shows that page. Delete it after copying new files: a simple "under maintenance" switch (like `php artisan down`).

**Laravel:** the nearest thing is the FastCGI handler mapping that tells IIS to pass `.php` requests to `php-cgi.exe`.

**Exam line:** *The ASP.NET Core Module (ANCM) is a native IIS module, installed with the .NET Hosting Bundle and configured in `web.config`, that lets IIS host ASP.NET Core apps: in-process it loads the app into the IIS worker process; out-of-process it starts and monitors the `dotnet` process and forwards requests to Kestrel.*

### Questions on this topic

**Quick checks**

1. A fresh IIS server shows HTTP Error 500.19 for a new ASP.NET Core site. What's most likely missing?
   <details><summary>Answer</summary>The .NET Hosting Bundle, so <code>AspNetCoreModuleV2</code> isn't installed and IIS can't understand the <code>&lt;aspNetCore&gt;</code> section in <code>web.config</code>. Install it and restart IIS.</details>
2. What does ANCM do in out-of-process mode that it doesn't in in-process?
   <details><summary>Answer</summary>Starts and monitors a separate <code>dotnet</code> process and forwards HTTP requests to its Kestrel server.</details>

**Exam-style**

- **Model B13:** Explain the ASP.NET Core Module and how it works with IIS. (5 marks)
  <details><summary>Model answer</summary>

  The **ASP.NET Core Module (ANCM)** is a native IIS module that connects IIS to ASP.NET Core apps. It is installed with the **.NET Core Hosting Bundle** and is configured by the `web.config` file that `dotnet publish` generates:
  ```xml
  <handlers>
    <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
  </handlers>
  <aspNetCore processPath="dotnet" arguments=".\MyApp.dll" hostingModel="inprocess" />
  ```
  **Working:**
  - **In-process:** ANCM loads the CoreCLR into the IIS worker process `w3wp.exe`; requests pass from IIS to the app through the IIS HTTP Server. Fastest.
  - **Out-of-process:** ANCM starts `dotnet MyApp.dll`, assigns a port, forwards requests to Kestrel (IIS acts as reverse proxy) and restarts the process if it crashes.

  It also writes stdout logs for startup failures, passes environment variables, and honours `app_offline.htm`.

  **IIS setup in short:** enable IIS → install Hosting Bundle → `iisreset` → publish → create site pointing to the folder → app pool ".NET CLR version: No Managed Code".
  </details>

**Hard**

- Why is the application pool set to "No Managed Code" for an ASP.NET Core site, when the app is clearly .NET?
  <details><summary>Answer</summary>"Managed code" in the app pool means loading the old <b>.NET Framework</b> CLR. ASP.NET Core uses the .NET (Core) runtime, which ANCM loads itself (in-process) or runs in <code>dotnet.exe</code> (out-of-process). IIS doesn't need to load the Framework.</details>

---

## 4. Deployment steps with `dotnet publish` ⏳

> **Exam:** ✅. 2078 A2 (part, long), 2078 B11, 2080 A3 (part, long), 2081 B4: **four times**. Learn the IIS steps and the Linux + Nginx steps, with the commands.

### Concepts

#### Build vs publish

| Command | Produces | Use |
|---|---|---|
| `dotnet build` | compiled DLLs in `bin/Debug/net10.0/` | development |
| `dotnet run` | build + start Kestrel | development |
| `dotnet publish -c Release -o ./publish` | **everything needed to run** the app, in one folder, optimised | deployment |

**Seen when run:**

```
$ dotnet publish -c Release -o ./publish
  CollegeApp -> .../CollegeApp/bin/Release/net10.0/CollegeApp.dll
  CollegeApp -> .../CollegeApp/publish/

$ ls publish
appsettings.Development.json
appsettings.json
CollegeApp                               ← native launcher (CollegeApp.exe on Windows)
CollegeApp.deps.json                     ← list of dependencies
CollegeApp.dll                           ← your code, INCLUDING the compiled Razor views
CollegeApp.pdb                           ← debug symbols
CollegeApp.runtimeconfig.json            ← which runtime: Microsoft.AspNetCore.App 10.0.0
CollegeApp.staticwebassets.endpoints.json
web.config                               ← for IIS (§3)
wwwroot/                                 ← CSS, JS, images (+ .gz/.br pre-compressed copies)
```

Note what's **missing**: no `.cs` files, no `Controllers/` or `Views/` folders. Views are compiled into `CollegeApp.dll`. The whole folder was 14 MB, mostly `wwwroot/lib` (Bootstrap, jQuery).

Then `cd publish && dotnet CollegeApp.dll` ran the site (output in §1). That one command is what IIS, systemd and Docker all do in the end.

(Since .NET 8, `dotnet publish` uses Release even without `-c Release`: a plain `dotnet publish -o out` built into `bin/Release/net10.0/`.)

#### Framework-dependent vs self-contained 👍

| Framework-dependent (default) | Self-contained |
|---|---|
| `dotnet publish -c Release` | `dotnet publish -c Release -r linux-x64 --self-contained` |
| server must have the **.NET runtime** installed | runtime is **inside** the folder |
| small (14 MB here) | larger (adds the runtime) |
| started with `dotnet App.dll` | started with `./App` |
<!-- self-contained publish not run (it downloads the runtime pack) -->

**Laravel:** `dotnet publish` ≈ `composer install --no-dev --optimize-autoloader` + `npm run build` + `php artisan config:cache`, all producing a deployable folder. The difference: PHP ships **source**; .NET ships **compiled DLLs**.

#### Steps on IIS (Windows)

1. **Build and test:** `dotnet build`, `dotnet test`.
2. **Publish:** `dotnet publish -c Release -o ./publish`.
3. **Enable IIS:** Windows Features → Internet Information Services.
4. **Install the .NET Hosting Bundle** (runtime + ANCM), then `iisreset`.
5. **Copy** the publish folder to the server, e.g. `C:\inetpub\CollegeApp`.
6. **IIS Manager → Add Website:** name, physical path = that folder, binding (port 80/443, host name).
7. **Application pool:** ".NET CLR version" = **No Managed Code**; give the pool's identity read access to the folder.
8. **Configure:** production connection string (environment variable or `appsettings.Production.json`), HTTPS certificate binding.
9. **Browse** and check; if 500.30, enable `stdoutLogEnabled` in `web.config`.

Visual Studio's **Publish → Folder / IIS / Web Deploy** does steps 2 and 5 for you.

#### Steps on Linux with Nginx

<!-- not run: needs a Linux server with root, Nginx and a systemd service -->

1. Install the **ASP.NET Core runtime** and **Nginx** on the server.
2. Publish locally and copy: `scp -r publish/* user@server:/var/www/collegeapp/`.
3. Create a **systemd service** so the app starts on boot and restarts on crash: `/etc/systemd/system/collegeapp.service`

```ini
[Unit]
Description=CollegeApp ASP.NET Core

[Service]
WorkingDirectory=/var/www/collegeapp
ExecStart=/usr/bin/dotnet /var/www/collegeapp/CollegeApp.dll
Restart=always
RestartSec=10
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://localhost:5000

[Install]
WantedBy=multi-user.target
```

```bash
sudo systemctl enable collegeapp
sudo systemctl start collegeapp
sudo systemctl status collegeapp
```

4. Configure **Nginx** as reverse proxy (`/etc/nginx/sites-available/collegeapp`):

```nginx
server {
    listen 80;
    server_name college.example.com;
    location / {
        proxy_pass         http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header   Host $host;
        proxy_set_header   X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header   X-Forwarded-Proto $scheme;
    }
}
```

5. `sudo nginx -t && sudo systemctl reload nginx`; add HTTPS (e.g. `certbot --nginx`); add `app.UseForwardedHeaders()` (§1).

**Laravel side by side:**

| Laravel on Nginx | ASP.NET Core on Nginx |
|---|---|
| `composer install --no-dev` on the server | `dotnet publish` (usually on the build machine) |
| php-fpm service (always running) | `systemd` service running `dotnet App.dll` |
| `fastcgi_pass unix:/run/php/php8.3-fpm.sock;` | `proxy_pass http://localhost:5000;` |
| `.env` | environment variables / `appsettings.Production.json` |
| `php artisan migrate --force` | `dotnet ef database update` or a migration bundle |
| Forge / Vapor automate it | Azure App Service automates it (§7) |

**Exam line:** *Deploying an ASP.NET Core app means publishing it with `dotnet publish -c Release`, copying the output to a server that has the runtime (or a self-contained build), and running it behind a web server: on Windows through IIS with the Hosting Bundle and ANCM, on Linux as a systemd service behind an Nginx/Apache reverse proxy, or in a Docker container.*

### Questions on this topic

**Quick checks**

1. What does `dotnet publish` produce that `dotnet build` doesn't?
   <details><summary>Answer</summary>A single folder with everything the server needs: the app DLL with compiled views, all dependency DLLs, <code>wwwroot</code>, config files and <code>web.config</code>. Optimised (Release).</details>
2. Why is there no `Views` folder in the publish output?
   <details><summary>Answer</summary>Razor views are compiled into <code>CollegeApp.dll</code> at build time.</details>
3. What is the `systemd` service for in the Linux deployment?
   <details><summary>Answer</summary>It keeps <code>dotnet App.dll</code> (Kestrel) running: starts it at boot and restarts it if it crashes. Nginx only forwards requests; it doesn't start the app.</details>

**Exam-style**

- **2081 B4** / **2078 B11:** Explain the procedure to deploy a .NET Core application. (5 marks)
  <details><summary>Model answer</summary>

  **1. Prepare:** set production configuration (connection string, `ASPNETCORE_ENVIRONMENT=Production`), run `dotnet build` and `dotnet test`.
  **2. Publish:** `dotnet publish -c Release -o ./publish` produces the DLLs (with compiled views), dependencies, `wwwroot`, `appsettings.json` and `web.config`. Framework-dependent by default; add `-r linux-x64 --self-contained` to include the runtime.
  **3. Prepare the server (IIS):** enable IIS, install the **.NET Hosting Bundle** (runtime + ANCM), `iisreset`.
  **4. Copy** the publish folder to the server.
  **5. Create the site** in IIS Manager pointing to the folder, with bindings; set the app pool to **No Managed Code**.
  **6. Configure** HTTPS, the database connection and folder permissions.
  **7. Browse and verify**; check stdout logs if the app fails to start.

  **On Linux instead:** install the runtime and Nginx → copy files to `/var/www/app` → create a `systemd` service running `dotnet App.dll` → configure Nginx `proxy_pass http://localhost:5000` → reload Nginx.
  ```
  Browser → IIS/Nginx → Kestrel → App
  ```
  </details>

- **2080 A3 (part, long):** Write the steps to deploy a .NET Core application. (≈4 marks of the long question)
  <details><summary>Model answer</summary>

  Use the 2081 B4 answer above, cut to the numbered steps with the two key commands (`dotnet publish -c Release -o ./publish` and the Nginx `proxy_pass` or IIS "No Managed Code" step), plus the one-line flow `Browser → reverse proxy → Kestrel → app`.
  </details>

- **2078 A2 (part, long):** Describe the procedure to build, run and deploy a .NET Core application. (≈5 marks of the long question)
  <details><summary>Model answer</summary>

  **Build and run (.NET CLI, Unit 2):**
  ```bash
  dotnet new mvc -n CollegeApp      # create
  cd CollegeApp
  dotnet restore                    # download NuGet packages (also done by build)
  dotnet build                      # compile → bin/Debug/net10.0/
  dotnet run                        # build + start Kestrel: "Now listening on: http://localhost:5xxx"
  dotnet test                       # run unit tests (in a test project)
  ```
  **Deploy:**
  ```bash
  dotnet publish -c Release -o ./publish
  ```
  Copy `publish/` to the server. On **IIS**: install the Hosting Bundle, create a site pointing to the folder, app pool "No Managed Code". On **Linux**: install the runtime, run `dotnet CollegeApp.dll` as a `systemd` service, and put Nginx in front with `proxy_pass http://localhost:5000`. Or build a **Docker** image from the published output and run it as a container.
  </details>

**Hard**

- The site works with `dotnet run` but after deployment the CSS is missing, the login page says it can't reach the database, and Nginx returns 502 after a server reboot. Give the likely cause of each.
  <details><summary>Answer</summary>(1) CSS: files weren't copied (only the DLL was copied, not <code>wwwroot</code>), or <code>app.MapStaticAssets()</code>/<code>UseStaticFiles()</code> removed. (2) Database: the connection string still points at the development server, or the production value/environment variable isn't set. (3) 502: Nginx is up but nothing is listening on port 5000; the app was started by hand, not as an enabled <code>systemd</code> service, so it didn't restart after the reboot.</details>

---

## 5. Docker and containerization ⏳

> **Exam:** ✅. 2078 B4 (part), 2079 B12 (short note); also part of Model A3 (§1). Learn the four terms, the benefits and a multi-stage Dockerfile.

### Concepts

#### The idea

**Containerization** packs the app **together with its runtime, libraries and settings** into one unit, a **container**, that runs the same on any machine with a container engine. "It works on my machine" becomes "it ships my machine".

**Analogy:** a shipping container. The ship doesn't care what's inside; any port with a crane can load it.

| Term | Meaning | Laravel/PHP world |
|---|---|---|
| **Dockerfile** | text recipe for building an image | same (e.g. `FROM php:8.3-fpm`) |
| **Image** | read-only template: OS files + runtime + app | |
| **Container** | a **running instance** of an image (isolated process) | |
| **Registry** | store for images: Docker Hub, Microsoft's `mcr.microsoft.com`, Azure Container Registry | |
| **Docker Engine** | the service that builds and runs containers | |

Image → container is like **class → object**: one image, many containers.

#### A Dockerfile for CollegeApp (multi-stage)

<!-- not run: building would download the ~1 GB .NET SDK image; the docker CLI exists here but the image wasn't built -->

```dockerfile
# Stage 1: build, using the big SDK image
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY CollegeApp.csproj .
RUN dotnet restore                       # cached unless the .csproj changes
COPY . .
RUN dotnet publish -c Release -o /app/publish

# Stage 2: run, using the small runtime-only image
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "CollegeApp.dll"]
```

Line by line:
- `FROM ... sdk` : start from an image with the .NET SDK (needed to compile).
- `AS build` : name this stage so the next one can copy from it.
- `COPY *.csproj` then `restore` **before** copying the code: Docker caches each step, so changing a `.cs` file doesn't re-download packages.
- `RUN dotnet publish` : the same command as §4, inside the container.
- Second `FROM ... aspnet` : a fresh, much smaller image with only the ASP.NET Core runtime. The SDK and source code are **not** in the final image.
- `COPY --from=build` : take only the publish output.
- `EXPOSE 8080` : documents the port. Since .NET 8 the official images make Kestrel listen on **8080** (`ASPNETCORE_HTTP_PORTS=8080`), not 80.
- `ENTRYPOINT` : the command that runs when the container starts: `dotnet CollegeApp.dll`, exactly what we ran by hand.

A `.dockerignore` keeps junk out of the build: `bin/`, `obj/`, `.git/`.

```bash
docker build -t collegeapp .                 # Dockerfile → image
docker run -d -p 8080:8080 --name college collegeapp     # image → container; host 8080 → container 8080
docker ps                                    # list running containers
docker logs college                          # the app's console output (startup log, errors)
docker push myregistry.azurecr.io/collegeapp # share via a registry
```

🙂 .NET can also build an image **without a Dockerfile**: `dotnet publish -t:PublishContainer`.

**Benefits:** consistency across dev/test/prod; isolation (each app has its own dependencies); fast start (seconds); lightweight (many per host); easy scaling and orchestration (Kubernetes); suits microservices and CI/CD; easy rollback (run the previous image tag).

**Laravel:** same idea as Laravel Sail or a `php:8.3-fpm` + Nginx `docker-compose.yml`. The ASP.NET image is simpler: one process (Kestrel) instead of php-fpm + Nginx.

**Exam line:** *Containerization is packaging an application with its runtime, libraries and configuration into a lightweight, isolated container that shares the host OS kernel and runs identically on any machine. Docker builds images from a Dockerfile, stores them in registries, and runs them as containers.*

### Questions on this topic

**Quick checks**

1. Image vs container in one line.
   <details><summary>Answer</summary>An image is the read-only template built from a Dockerfile; a container is a running instance of it (like class vs object).</details>
2. Why two `FROM` lines?
   <details><summary>Answer</summary>Multi-stage build: compile with the large SDK image, then copy only the published output into the small <code>aspnet</code> runtime image, so the final image is smaller and contains no SDK or source.</details>
3. `docker run -p 80:8080 collegeapp`: which number is the container's port?
   <details><summary>Answer</summary>8080 (host:container). Requests to the host's port 80 reach Kestrel on 8080 inside the container.</details>

**Exam-style**

- **2079 B12:** Write a short note on containerization using Docker. (5 marks)
  <details><summary>Model answer</summary>

  **Containerization** packages an app with everything it needs (runtime, libraries, configuration) into a **container**: an isolated process that shares the host's OS kernel. It runs the same on a laptop, a test server or the cloud.

  **Docker** is the most widely used container platform. Key parts: **Dockerfile** (build instructions), **image** (read-only template), **container** (running instance), **registry** (Docker Hub, ACR) and **Docker Engine**.

  **Dockerfile for ASP.NET Core:**
  ```dockerfile
  FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
  WORKDIR /src
  COPY . .
  RUN dotnet publish -c Release -o /app
  FROM mcr.microsoft.com/dotnet/aspnet:10.0
  WORKDIR /app
  COPY --from=build /app .
  ENTRYPOINT ["dotnet", "CollegeApp.dll"]
  ```
  `docker build -t collegeapp .` then `docker run -p 8080:8080 collegeapp`.

  **Benefits:** consistent environments, isolation, fast start-up, small size compared to VMs, easy scaling and orchestration (Kubernetes), ideal for microservices and CI/CD.
  </details>

- **2078 B4 (part):** Explain Docker and containerization. (2–3 marks)
  <details><summary>Model answer</summary>

  Containerization bundles an application and its dependencies into a portable, isolated unit that shares the host kernel. Docker is the tool that builds **images** from a **Dockerfile** and runs them as **containers**, pulling/pushing images from a **registry**. For ASP.NET Core, the `sdk` image compiles the app and the `aspnet` image runs it (`ENTRYPOINT ["dotnet", "App.dll"]`). Benefits: same behaviour everywhere, fast start, light weight, easy scaling.
  </details>

**Hard**

- This Dockerfile makes a ~1 GB image and re-downloads every NuGet package whenever one line of C# changes. Fix both problems.
  ```dockerfile
  FROM mcr.microsoft.com/dotnet/sdk:10.0
  COPY . .
  RUN dotnet publish -c Release -o /app
  ENTRYPOINT ["dotnet", "/app/CollegeApp.dll"]
  ```
  <details><summary>Answer</summary>(1) Size: the final image is the full SDK. Use a <b>multi-stage</b> build and copy only <code>/app</code> into <code>mcr.microsoft.com/dotnet/aspnet:10.0</code>. (2) Rebuild time: <code>COPY . .</code> before restore means any change invalidates the cache. Copy the <code>.csproj</code> first, <code>RUN dotnet restore</code>, then <code>COPY . .</code> and publish. Add a <code>.dockerignore</code> for <code>bin/</code> and <code>obj/</code>. (The CollegeApp Dockerfile above does all three.)</details>

---

## 6. Virtual machine vs container ⏳

> **Exam:** ✅. 2082 B11 (core differences). Learn the table and the stack diagram; the key word is **kernel**.

### Concepts

```
   VIRTUAL MACHINES                     CONTAINERS
┌───────┐ ┌───────┐                ┌───────┐ ┌───────┐ ┌───────┐
│ App A │ │ App B │                │ App A │ │ App B │ │ App C │
│ Libs  │ │ Libs  │                │ Libs  │ │ Libs  │ │ Libs  │
│Guest OS│ │Guest OS│              └───────┘ └───────┘ └───────┘
└───────┘ └───────┘                ┌───────────────────────────┐
┌──────────────────┐               │      Docker Engine        │
│    Hypervisor    │               ├───────────────────────────┤
├──────────────────┤               │  Host OS (ONE shared kernel)│
│ Host OS / hardware│              ├───────────────────────────┤
└──────────────────┘               │         Hardware          │
                                   └───────────────────────────┘
```

| | Virtual machine | Container |
|---|---|---|
| Virtualizes | **hardware** | **the operating system** |
| OS | each VM has a **full guest OS** (own kernel) | **shares the host kernel** |
| Managed by | hypervisor (VMware, Hyper-V, VirtualBox, KVM) | container engine (Docker) |
| Size | GBs | MBs |
| Start time | minutes (boots an OS) | seconds (starts a process) |
| Resource use | heavy (RAM reserved per VM) | light |
| Density | few per host | many per host |
| Isolation | **strong** (separate kernels) | weaker (kernel is shared) |
| Different OS? | yes: Windows VM on a Linux host | no: Linux containers need a Linux kernel |
| Portability | VM images are big, hypervisor-specific | images run on any Docker host |
| Best for | different OSes, untrusted tenants, legacy apps | microservices, CI/CD, scaling one app |

They're often **combined**: cloud providers run your containers inside VMs.

**Laravel:** a Homestead VirtualBox VM (full Ubuntu) vs Laravel Sail (Docker containers): the same trade-off you've probably felt as start-up time.

**Exam line:** *A virtual machine virtualizes hardware and runs a complete guest operating system on a hypervisor, while a container virtualizes the operating system, sharing the host kernel and packaging only the app and its dependencies, so containers are much smaller and faster to start but less strongly isolated.*

### Questions on this topic

**Quick checks**

1. Why does a container start in seconds and a VM in minutes?
   <details><summary>Answer</summary>A VM boots a whole guest OS; a container is just an isolated process on the already-running host kernel.</details>
2. Can you run a Windows-only app in a Linux container on a Linux host?
   <details><summary>Answer</summary>No. Containers share the host kernel, so a Linux host runs Linux containers. Use a VM for a different OS.</details>

**Exam-style**

- **2082 B11:** What are the core differences between a virtual machine and a Docker container? (5 marks)
  <details><summary>Model answer</summary>

  A **virtual machine** emulates a whole computer: a **hypervisor** divides the hardware, and each VM runs its **own guest OS** with its own kernel, plus the app. A **Docker container** packages only the app and its libraries and runs as an isolated process that **shares the host OS kernel**, managed by the Docker Engine.

  (Draw the two stacks, then the table: virtualizes hardware vs OS; full guest OS vs shared kernel; hypervisor vs Docker Engine; GB vs MB; minutes vs seconds; strong vs lighter isolation; few vs many per host; any OS vs same-kernel OS; best for different OSes/untrusted workloads vs microservices/CI/CD.)

  **Conclusion:** containers are lighter, faster and more portable; VMs give stronger isolation and allow different operating systems. In practice containers are often run inside VMs.
  </details>

**Hard**

- Choose VM, container, or both: (a) one server must run a Windows-only app and a Linux app (b) 20 microservices that scale up quickly at exam-result time (c) hosting code from customers who don't trust each other.
  <details><summary>Answer</summary>(a) VMs: different kernels are needed. (b) Containers: seconds to start, small, orchestrated by Kubernetes. (c) Both: a separate VM (strong kernel isolation) per customer, containers inside each, because a kernel bug could let one container reach another on a shared kernel.</details>

---

## 7. Publishing to Azure ⏳

> **Exam:** 🙂. Model B14 (short note). Not asked in a real paper yet. Learn the five Visual Studio steps and the one CLI command.

### Concepts

**Azure App Service** is Microsoft's managed web hosting (**PaaS**: platform as a service). You give it your app; Azure runs the server, OS updates, load balancer and HTTPS. You don't manage IIS or Nginx yourself.

<!-- not run: needs an Azure subscription and Visual Studio -->

| Term | Meaning |
|---|---|
| **Resource group** | a folder for related Azure resources |
| **App Service plan** | the machines (size, price tier, Windows/Linux) your apps run on |
| **App Service (Web App)** | your site, at `https://<name>.azurewebsites.net` |
| **Deployment slot** | a second copy (e.g. "staging") you can swap with production, for no-downtime releases |

**From Visual Studio:**
1. Right-click the project → **Publish**.
2. Target **Azure** → **Azure App Service (Windows or Linux)**.
3. Sign in, then pick or **create** the App Service, resource group and plan.
4. Click **Publish**: VS runs `dotnet publish` and uploads the output.
5. The browser opens `https://<name>.azurewebsites.net`.

**From the command line (Azure CLI):**

```bash
az login
az webapp up --name collegeapp-demo --resource-group college-rg --runtime "DOTNETCORE:8.0"
```

`az webapp up` creates the group, plan and app if needed, then publishes and deploys. (`az webapp list-runtimes` shows the valid `--runtime` values; pick the .NET version your app targets.)

**After publishing (in the Azure portal):** set connection strings and app settings (they become environment variables, overriding `appsettings.json`), scale up/out, add a custom domain and HTTPS, view logs (Log stream, Application Insights), use deployment slots, or set up CI/CD from GitHub.

**Laravel:** App Service is to ASP.NET Core what **Laravel Forge** (managed servers) / **Vapor** (serverless) or Heroku is to Laravel.

**Exam line:** *Publishing to Azure deploys an ASP.NET Core app to Azure App Service, a managed PaaS host: from Visual Studio's Publish wizard or `az webapp up`, the app is published and uploaded to an App Service in a resource group and plan, and served at an `azurewebsites.net` address with scaling, HTTPS and monitoring handled by Azure.*

### Questions on this topic

**Quick checks**

1. What is an App Service plan?
   <details><summary>Answer</summary>The set of compute resources (VM size, OS, pricing tier) that one or more App Service apps run on.</details>
2. Where should the production connection string go on Azure?
   <details><summary>Answer</summary>In the App Service's Configuration (connection strings / app settings), not in <code>appsettings.json</code> in the repository. ASP.NET Core reads them as environment variables.</details>

**Exam-style**

- **Model B14:** Write a short note on publishing an ASP.NET Core app to Azure. (5 marks)
  <details><summary>Model answer</summary>

  **Azure App Service** is a fully managed platform (PaaS) for hosting web apps on Windows or Linux. Azure manages the servers, OS, runtime patches, load balancing and certificates.

  **Steps (Visual Studio):**
  1. Create an Azure account / subscription.
  2. Right-click the project → **Publish** → **Azure** → **Azure App Service**.
  3. Sign in; create or choose the **App Service**, **resource group** and **App Service plan** (region, pricing tier).
  4. Click **Publish**: the app is built in Release, published, and uploaded (zip deploy / Web Deploy).
  5. The site opens at `https://<appname>.azurewebsites.net`.

  **CLI:** `az login`, then `az webapp up --name <app> --runtime "DOTNETCORE:8.0"`.

  **After deployment:** set connection strings and app settings in the portal, scale up (bigger plan) or out (more instances), map a custom domain with HTTPS, monitor with Application Insights and log streaming, use **deployment slots** for staging and zero-downtime swaps, and set up CI/CD from GitHub Actions or Azure DevOps.
  </details>

**Hard**

- Releasing a new version to App Service causes 30 seconds of errors while files are copied. How do deployment slots fix this?
  <details><summary>Answer</summary>Deploy to a <b>staging slot</b> (a separate copy of the app), warm it up and test it, then <b>swap</b> it with production. The swap just redirects traffic, so users never hit a half-copied app, and swapping back is an instant rollback.</details>

---

## 8. Past questions, year by year

Full theory: [1-guide.md](1-guide.md). The last column says where it's answered **in this file**.

| Year | Q | Type | Question | Here |
|---|---|---|---|---|
| **2082** | B11 | Short | Core differences between a VM and a Docker container. | §6 |
| **2081** | B4 | Short | Procedure to deploy a .NET Core application. | §4 |
| 2081 | B8 (part) | Short | Kestrel web server. | §1 |
| **2080** | A3 (part) | Long | Steps to deploy a .NET Core application. | §4 |
| **2079** | A3 (part) | Long | Two hosting models for a core application. | §2 |
| 2079 | B5 (part) | Short | Two ASP.NET hosting models. | §2 |
| 2079 | B12 | Short note | Containerization using Docker. | §5 |
| **2078** | A2 (part) | Long | Procedure to build, run and deploy .NET Core apps. | §4 |
| 2078 | B4 (part) | Short | Docker and containerization. | §5 |
| 2078 | B11 | Short | Process to deploy a core application. | §4 |
| **Model** | A3 (part) | Long | Hosting with IIS, Nginx, Kestrel and Docker. | §1 |
| Model | B13 | Short | ASP.NET Core Module and IIS. | §3 |
| Model | B14 | Short note | Publishing to Azure. | §7 |

**Most repeated:** deployment steps (4 questions, 4 papers) → Docker/containers incl. VM vs container (3 years) → hosting models (2079, twice) → Kestrel (1).
