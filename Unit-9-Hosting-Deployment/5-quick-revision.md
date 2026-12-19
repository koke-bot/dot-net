# Unit 9: quick revision

Read this the night before and on exam morning.

- **Kestrel** = built-in, cross-platform web server. **IIS, Nginx, Apache** = reverse proxies in front of it.
- **Flow:** browser → reverse proxy → Kestrel → app.
- **In-process:** inside `w3wp.exe`, faster, IIS only. **Out-of-process:** separate `dotnet` process with Kestrel.
- **ANCM** = IIS module that loads or starts the app; comes with the Hosting Bundle.
- **IIS steps:** test → publish → enable IIS → install Hosting Bundle → copy files → add site → pool "No Managed Code" → configure and browse.
- **Linux steps:** runtime → copy files → `systemd` service → Nginx config → restart.
- **Docker:** Dockerfile → image → container. Registry stores images.
- **Commands:** `docker build -t app .`, `docker run -p 8080:8080 app`.
- **VM** = own OS, GBs, minutes. **Container** = shared kernel, MBs, seconds.
- **Azure:** App Service, from Visual Studio Publish or `az webapp up`.
