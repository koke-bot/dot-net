# Unit 9: hard mock questions

6 questions, 35 marks, suggested time 105 minutes. These are original questions, harder than the usual paper. Write each answer by hand, then check [4-mock-answers.md](4-mock-answers.md).

## Q1. Diagnose deployment errors (5 marks)

Give the likely cause and fix: (a) IIS shows 500.19 right after deployment (b) IIS shows 500.30 (c) Nginx shows 502 Bad Gateway (d) the site works locally but cannot reach the database on the server (e) CSS is missing after publish.

---

## Q2. Optimise a Dockerfile (5 marks)

This image is close to 1 GB and rebuilds slowly. Explain and improve it.

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0
COPY . .
RUN dotnet publish -c Release -o /app
ENTRYPOINT ["dotnet", "/app/MyApp.dll"]
```

---

## Q3. Why put a proxy in front of Kestrel? (5 marks)

Kestrel can serve the internet directly. Give reasons to still use Nginx. After adding it, the app sees every client IP as 127.0.0.1 and creates `http` links. Why, and what is the fix?

---

## Q4. VM, container or both? (5 marks)

Choose for: (a) running a Windows-only app and a Linux app on one server (b) 20 microservices that scale quickly (c) hosting customers who do not trust each other. Explain using the kernel.

---

## Q5. Configuration for each environment (5 marks)

A developer put the production database password in `appsettings.json` and pushed it to GitHub. What should be done now? Show how ASP.NET Core should handle settings per environment.

---

## Q6. Complete deployment plan (10 marks)

Deploy an MVC app with SQL Server for a college on a Linux server with HTTPS. Give (a) the architecture diagram, (b) every step with commands and the service file, (c) how to update without long downtime, (d) how this would differ with Docker.
