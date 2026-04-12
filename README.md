🚀 Google OAuth + JWT Authentication (.NET)

A secure authentication system built using ASP.NET Core MVC that integrates Google OAuth login with JWT-based API authorization.

🎯 What This Project Does <br>
🔐 Login using Google (no password handling) <br>
🎫 Generate JWT token after login <br>
🔒 Secure APIs using [Authorize] <br>
👤 Display user info in dashboard <br>
🚪 Logout support <br> <br>

🤔 Why This Approach? <br>
No need to manage user passwords ,Uses trusted third-party authentication,Scalable & industry-standard solution <br>
Clean separation:
OAuth → Authentication
JWT → Authorization <br> <br>

⚙️ Implementation Overview
Create ASP.NET Core MVC project
 <br>Configure Google OAuth (ClientId & Secret)
 <br>Setup authentication in Program.cs
 <br>Cookie (for Google login)
 <br>Google OAuth
 <br>JWT Bearer
 <br>Handle login & callback in controller
 <br>Generate JWT from user claims
 <br>Create secure API using [Authorize]
 <br>Build UI (Login + Dashboard) <br> <br>
 
Implement logout
⚠️ Issues Faced & Fixes
 <br>❌ OAuth error (invalid_client)
✅ Fixed by correct ClientId/Secret
 <br>❌ Consent screen not configured
✅ Completed OAuth setup
 <br>❌ Redirect URI error
✅ Used /signin-google correctly
 <br>❌ No DefaultSignInScheme
✅ Set Cookie as default scheme
 <br>❌ JWT key size error
✅ Used 32+ character secret key
 <br>❌ Same account auto-login
✅ Forced account selection <br> <br>

🔄 Application Flow <br>
User → Google Login → Callback (/signin-google) 
     → Extract Claims → Generate JWT 
     → Dashboard → Access Secure API (with token) <br> <br>
     
🔐 Key Concepts
OAuth 2.0
JWT Authentication
Cookie Authentication
Claims-based Identity <br> <br>

🏁 Summary <br>
Google OAuth handles user login, and JWT secures API access — together forming a modern, secure authentication system.
 <br> <br>


 # 🚀 GoogleAuthDemo - Docker Setup Guide (.NET 8 MVC)

---

## 📌 Overview

This project demonstrates how to:

* Containerize a **.NET 8 MVC Application**
* Run it using **Docker**
* Fix common issues (Ports, OAuth, Linux/Windows mismatch)
* Configure **Google OAuth inside Docker**

---

## 🧠 What We Achieved

✅ Built Docker image
✅ Ran container successfully
✅ Fixed port mapping issues
✅ Fixed Linux vs Windows container issue
✅ Fixed Google OAuth redirect issue

---

# 🛠️ Step-by-Step Implementation

---

## 🔹 Step 1: Create Dockerfile

```dockerfile
# Base runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["GoogleAuthDemo.csproj", "."]
RUN dotnet restore "./GoogleAuthDemo.csproj"
COPY . .
RUN dotnet build "GoogleAuthDemo.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "GoogleAuthDemo.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GoogleAuthDemo.dll"]
```

---

## 🔹 Step 2: Build Docker Image

```bash
docker build -t googleauth-app .
```

---

## 🔹 Step 3: Run Docker Container

```bash
docker run -d -p 5000:8080 googleauth-app
```

👉 Open in browser:
**http://localhost:5000**

---

## 🔹 Step 4: Verify Running Container

```bash
docker ps
```

---

## 🔹 Step 5: Stop & Remove Container

```bash
docker stop <container_id>
docker rm <container_id>
```

Example:

```bash
docker stop 76bfdd55a733
docker rm 76bfdd55a733
```

---

# ⚠️ Issues Faced & Solutions

---

## ❌ Issue 1: Linux vs Windows Container

**Error:**

```
InvalidBaseImagePlatform
```

**Cause:** Used Windows image (`nanoserver`)

**Fix:**

```dockerfile
mcr.microsoft.com/dotnet/aspnet:8.0
mcr.microsoft.com/dotnet/sdk:8.0
```

---

## ❌ Issue 2: Missing Stage Name

**Error:**

```
pull access denied for base
```

**Cause:**

```dockerfile
FROM base
```

**Fix:**

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
```

---

## ❌ Issue 3: Port Already Allocated

**Error:**

```
port is already allocated
```

**Fix:**

```bash
docker stop <container_id>
docker rm <container_id>
```

---

## ❌ Issue 4: App Not Opening

**Error:**

```
ERR_EMPTY_RESPONSE
```

**Cause:** Port mismatch

**Fix:**

```bash
docker run -d -p 5000:8080 googleauth-app
```

---

## ❌ Issue 5: OAuth Error

**Error:**

```
redirect_uri_mismatch
```

**Cause:** URL mismatch

---

### ✅ Fix in Google Cloud Console

**Authorized JavaScript origins:**

```
http://localhost:5000
```

**Authorized redirect URIs:**

```
http://localhost:5000/signin-google
```

---

## 🔹 Important Commands

```bash
docker build -t <image> .
docker run -d -p host:container <image>
docker ps
docker ps -a
docker stop <id>
docker rm <id>
docker logs <id>
```

---

# 💡 One-Line Summary

> Docker = Run your app anywhere without issues

---

# 🌍 Exposing Application to Public URL (Free using Ngrok)

---

## 📌 Overview

If you want to make your local Docker application accessible **publicly over the internet (without domain or cloud hosting)**, you can use **Ngrok**.

---

## 🚀 Steps to Run Application on Public URL

---

### 🔹 Step 1: Install Ngrok

Download Ngrok from the official website:

👉 https://ngrok.com/download

---

### 🔹 Step 2: Create Ngrok Account

* Sign up/login here:
  👉 https://dashboard.ngrok.com/signup

* Get your **Auth Token** from:
  👉 https://dashboard.ngrok.com/get-started/your-authtoken

---

### 🔹 Step 3: Configure Ngrok

Open terminal in your project folder and run:

```bash id="o1q8lm"
ngrok config add-authtoken YOUR_TOKEN_HERE
```

---

### 🔹 Step 4: Start Ngrok Tunnel

Make sure your Docker app is running on port **5000**, then run:

```bash id="4y3u1r"
ngrok http 5000
```

---

### 🔹 Step 5: Get Public URL

Ngrok will generate a public URL like:

```text id="l3qk2x"
https://your-random-url.ngrok-free.dev
```

👉 Example:

```text id="c3rmnh"
https://thwarting-shadily-subtype.ngrok-free.dev
```

Now your application is accessible publicly 🌍

---

## ⚠️ Important (OAuth Fix)

If your application uses Google OAuth, you must update the redirect URL.

---

### 🔹 Go to Google Cloud Console

👉 https://console.cloud.google.com/apis/credentials

---

### 🔹 Update OAuth 2.0 Client

Navigate to:

```text id="zvjq7k"
Google Cloud → APIs & Services → Credentials → OAuth 2.0 Client IDs → Your App
```

---

### 🔹 Add the following

#### ✅ Authorized JavaScript origins

```text id="y6ldxt"
https://your-random-url.ngrok-free.dev
```

#### ✅ Authorized redirect URIs

```text id="dr4s0r"
https://your-random-url.ngrok-free.dev/signin-google
```

---

## ⚠️ Notes

* Use **HTTPS URL only** (provided by Ngrok)
* No trailing `/`
* URL must match exactly
* Every time Ngrok restarts → URL changes

---

## 🧠 Key Concept

```text id="d7n9bi"
Local App → Docker → Ngrok → Public Internet 🌍
```

---

## 🎯 Conclusion

Ngrok allows you to:

* Expose local apps to the internet
* Share your application without deployment
* Test OAuth and external integrations easily

---

## 💡 One-Line Summary

> Ngrok helps you make your local Docker application publicly accessible without any cloud or domain setup.

---
