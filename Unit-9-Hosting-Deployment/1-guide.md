# Unit 9: Hosting and deployment (2 hrs)

This unit has only 2 teaching hours but is asked in every paper. The deployment steps, hosting models and Docker table are enough.

## Web servers

- **Kestrel (2081 B8):** the default, cross-platform web server inside every ASP.NET Core app. It is fast and lightweight, and supports HTTPS, HTTP/2 and WebSockets. It can face the internet directly or sit behind a reverse proxy.
- **IIS:** Microsoft's web server for Windows.
- **Nginx and Apache:** common Linux servers, used as reverse proxies in front of Kestrel.
- **Reverse proxy:** receives requests from the internet and forwards them to Kestrel. It adds load balancing, HTTPS handling, static file caching and an extra security layer.

Draw this flow: `Browser → Nginx / IIS / Apache (reverse proxy) → Kestrel → ASP.NET Core app`

## Two hosting models (2079 A3, 2079 B5)

| In-process | Out-of-process |
| --- | --- |
| App runs inside the IIS worker process (`w3wp.exe`) | App runs in its own `dotnet` process |
| Uses IIS HTTP Server | Uses Kestrel, IIS forwards requests |
| Faster, no extra network hop | Slower, because of the proxy step |
| Default with IIS since .NET Core 3.0 | Must be chosen |
| IIS only | Same idea works with Nginx and Apache |

```xml
<PropertyGroup>
  <AspNetCoreHostingModel>InProcess</AspNetCoreHostingModel>
</PropertyGroup>
```

## ASP.NET Core Module, ANCM (Model B13)

ANCM is a native IIS module that connects IIS to an ASP.NET Core app.

- **In-process:** it loads the .NET runtime inside `w3wp.exe` and passes requests to the app.
- **Out-of-process:** it starts the `dotnet` process, forwards requests to Kestrel and restarts it if it crashes.
- It is installed with the .NET Hosting Bundle and configured in `web.config`.

## Deployment steps (2078 A2, 2078 B11, 2080 A3, 2081 B4)

**On IIS (Windows)**

1. Build and test: `dotnet build`, `dotnet test`.
2. Publish: `dotnet publish -c Release -o ./publish`.
3. Turn on IIS in Windows Features.
4. Install the .NET Hosting Bundle and restart IIS.
5. Copy the published files to the server.
6. In IIS Manager, add a website that points to that folder.
7. Set the application pool to "No Managed Code".
8. Set the production connection string and browse the site.

**On Linux with Nginx**

1. Install the .NET runtime and Nginx.
2. Publish and copy files to `/var/www/myapp`.
3. Create a `systemd` service that runs `dotnet MyApp.dll`.
4. Configure Nginx to forward to Kestrel:

```nginx
server {
    listen 80;
    server_name example.com;
    location / {
        proxy_pass http://localhost:5000;
        proxy_set_header Host $host;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

5. Restart Nginx and open the site.

## Docker and containerization (2078 B4, 2079 B12)

Containerization packs an app with its runtime, libraries and settings into one unit that runs the same everywhere. Docker is the most popular tool for it.

- **Dockerfile:** text file with build instructions.
- **Image:** read-only template built from the Dockerfile.
- **Container:** a running instance of an image.
- **Registry:** a store for images, such as Docker Hub.

**Benefits:** same behaviour on every machine, fast start, isolation, easy scaling, suits microservices.

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "MyApp.dll"]
```

```bash
docker build -t myapp .
docker run -p 8080:8080 myapp
```

## Virtual machine vs container (2082 B11)

| Virtual machine | Docker container |
| --- | --- |
| Virtualizes hardware | Virtualizes the operating system |
| Has a full guest OS | Shares the host kernel |
| Runs on a hypervisor | Runs on the Docker engine |
| Size in GB | Size usually in MB |
| Starts in minutes | Starts in seconds |
| Stronger isolation | Lighter isolation |
| Few per host | Many per host |
| Use for different OSes | Use for microservices and CI/CD |

## Publishing to Azure (Model B14)

1. Create an Azure account and sign in.
2. In Visual Studio, right-click the project and choose Publish.
3. Choose Azure, then Azure App Service.
4. Create or select the App Service, resource group and plan.
5. Click Publish, and the site opens at an `azurewebsites.net` address.

From the command line, run `az login`, then `az webapp up --name myapp --runtime "DOTNETCORE:8.0"`. The portal also offers scaling, HTTPS, logs and deployment slots.
