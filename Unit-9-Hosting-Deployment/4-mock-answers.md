# Unit 9: mock answers

Try [3-mock-questions.md](3-mock-questions.md) first.

## Q1. Diagnose deployment errors (5 marks)

| Symptom | Likely cause | Fix |
| --- | --- | --- |
| (a) 500.19 | Hosting Bundle missing, so IIS cannot read the ANCM section in `web.config` | Install the Hosting Bundle, restart IIS |
| (b) 500.30 | In-process app crashed at startup, such as a bad connection string | Check the Event Log, turn on stdout logging, run the DLL by hand |
| (c) 502 | Kestrel is not running, or the port is wrong | Check `systemctl status`, match `proxy_pass` to the port |
| (d) No database | `localhost` or Windows login used in the connection string, or a firewall | Set the production connection string and open the port |
| (e) No CSS | `UseStaticFiles()` missing, or the `wwwroot` folder or path case is wrong on Linux | Add the middleware, publish `wwwroot`, match letter case |

---

## Q2. Optimise a Dockerfile (5 marks)

- **Large:** the final image holds the whole SDK and source code. Running needs only the runtime.
- **Slow:** any code change breaks the cache at `COPY . .`, so all packages are downloaded again.
- **Less safe:** source code and build tools are in production, and it runs as root.

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY MyApp.csproj .
RUN dotnet restore                 # cached until packages change
COPY . .
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
USER app
EXPOSE 8080
ENTRYPOINT ["dotnet", "MyApp.dll"]
```

This is a **multi-stage build**. Only the last stage is shipped. Add a `.dockerignore` with `bin/` and `obj/`.

---

## Q3. Why put a proxy in front of Kestrel? (5 marks)

**Reasons**

- Several sites can share ports 80 and 443 on one server.
- HTTPS certificates are managed in one place.
- Load balancing across app instances.
- Static files, compression and caching.
- Request limits and an extra security layer.

**Problem:** Nginx opens its own plain HTTP connection to Kestrel, so the app sees Nginx as the client.

**Fix:** Nginx sends the original details in headers, and the app reads them.

```nginx
proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
proxy_set_header X-Forwarded-Proto $scheme;
```

```csharp
using Microsoft.AspNetCore.HttpOverrides;

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});   // place first in the pipeline
```

Accept these headers only from known proxies, because a client can fake them.

---

## Q4. VM, container or both? (5 marks)

- (a) **VMs:** each VM has its own kernel, so Windows and Linux can run side by side. Containers share the host kernel, so a Linux host cannot run Windows containers.
- (b) **Containers:** they have no guest OS to start, so they start in seconds and many fit on one host.
- (c) **VMs:** a kernel bug could let one container reach the others, because they share that kernel. A hypervisor gives stronger isolation.

**Both:** cloud providers run containers inside VMs. The VM separates customers, and the containers give fast deployment within it.

Docker Desktop on Windows runs Linux containers the same way, inside a small Linux VM.

---

## Q5. Configuration for each environment (5 marks)

**Now**

1. Change the password at once. Deleting the file is not enough, because it stays in Git history.
2. Remove the secret from the code, and clean the history if possible.
3. Check the database logs for misuse.

**Order of settings (later overrides earlier)**

1. `appsettings.json`
2. `appsettings.{Environment}.json`
3. User secrets (Development only)
4. Environment variables
5. Command-line arguments

```bash
# Development
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Server=.;Database=Dev;..."

# Production
export ASPNETCORE_ENVIRONMENT=Production
export ConnectionStrings__Default="Server=db;Database=Prod;..."
```

```csharp
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");   // no details shown to users
    app.UseHsts();
}
```

The double underscore `__` stands for `:` in environment variables. Large systems use a vault such as Azure Key Vault.

---

## Q6. Complete deployment plan (10 marks)

**(a)** `Browser → HTTPS 443 → Nginx → http://localhost:5000 → Kestrel + MVC app → SQL Server`

**(b)**

1. Test and publish on the developer's machine:

```bash
dotnet test
dotnet publish -c Release -o out
```

2. Install the runtime and Nginx on the server:

```bash
sudo apt update
sudo apt install -y aspnetcore-runtime-8.0 nginx
```

3. Copy the files:

```bash
scp -r out/* user@server:/var/www/college
```

4. Create `/etc/systemd/system/college.service` so that the app starts on boot and restarts after a crash:

```ini
[Unit]
Description=College MVC app

[Service]
WorkingDirectory=/var/www/college
ExecStart=/usr/bin/dotnet /var/www/college/College.dll
Restart=always
RestartSec=10
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://localhost:5000

[Install]
WantedBy=multi-user.target
```

5. Start it:

```bash
sudo systemctl enable --now college
sudo systemctl status college
```

6. Configure Nginx with `proxy_pass http://localhost:5000;` and the forwarded headers, then run `sudo nginx -t` and `sudo systemctl reload nginx`.
7. Add HTTPS with `sudo certbot --nginx -d college.edu.np`.
8. Apply database migrations, open ports 80 and 443 only, and test the site.

**(c)** Run two copies on ports 5000 and 5001. Deploy the new version to the idle copy, test it, point Nginx to it and reload. Keep the old copy for a quick rollback. This is **blue-green deployment**. Database changes must work with both versions.

**(d) With Docker**

| Without Docker | With Docker |
| --- | --- |
| Install the runtime on the server | Runtime is inside the image |
| Copy files | Push and pull an image |
| `systemd` restarts the app | Docker restart policy |
| "Works on my machine" problems | Same image everywhere |
| Roll back by copying old files | Run the previous image tag |

Nginx and the database are still needed, and can also run as containers.

**Marking guide:** diagram 1, steps 5, update plan 2, Docker comparison 2.
