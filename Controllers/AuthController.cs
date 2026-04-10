using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;

public class AuthController : Controller
{
    private readonly JwtService _jwtService;

    public AuthController(JwtService jwtService)
    {
        _jwtService = jwtService;
    }
    public async Task<IActionResult> GoogleResponse()
    {
        var result = await HttpContext.AuthenticateAsync();

        var claims = result.Principal.Identities
            .FirstOrDefault()?.Claims;

        var email = claims.FirstOrDefault(c => c.Type.Contains("email"))?.Value;
        var name = claims.FirstOrDefault(c => c.Type.Contains("name"))?.Value;
        var fullname = claims.FirstOrDefault(c => c.Type.Contains("givenname"))?.Value + " "+ claims.FirstOrDefault(c => c.Type.Contains("surname"))?.Value;

        var token = _jwtService.GenerateToken(email, name);

        //return Json(new
        //{
        //    message = "Login Successful",
        //    token = token
        //});
        // Pass data to View
        ViewBag.Name = fullname;
        ViewBag.Email = email;
        ViewBag.Token = token;

        return View("Dashboard");
    }
    public IActionResult Login()
    {
        var redirectUrl = Url.Action("GoogleResponse", "Auth");
        var properties = new AuthenticationProperties
        {
            RedirectUri = redirectUrl
        };

        return Challenge(properties, GoogleDefaults.AuthenticationScheme);
    }
    public async Task<IActionResult> Logout()
    {
        // 🔥 Clear cookie (Google session in your app)
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Index", "Home");
    }

}