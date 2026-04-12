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
 
