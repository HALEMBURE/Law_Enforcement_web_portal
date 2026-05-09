using System.Security.Claims;
using LawEnforcementWebPortal.Data;
using LawEnforcementWebPortal.Models;
using LawEnforcementWebPortal.Services;
using LawEnforcementWebPortal.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LawEnforcementWebPortal.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordValidator _passwordValidator;
    private readonly IPasswordService _passwordService;

    public AccountController(
        ApplicationDbContext context,
        IPasswordValidator passwordValidator,
        IPasswordService passwordService)
    {
        _context = context;
        _passwordValidator = passwordValidator;
        _passwordService = passwordService;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var passwordValidation = _passwordValidator.ValidatePassword(model.Password);
        if (!passwordValidation.IsValid)
        {
            ModelState.AddModelError(nameof(model.Password), passwordValidation.ErrorMessage);
            return View(model);
        }

        var normalizedEmail = NormalizeEmail(model.Email);
        var emailExists = await _context.Citizens.AnyAsync(c => c.Email == normalizedEmail);
        if (emailExists)
        {
            ModelState.AddModelError(nameof(model.Email), "Email is already registered.");
            return View(model);
        }

        var citizen = new Citizen
        {
            FullName = model.FullName,
            Email = normalizedEmail,
            PhoneNumber = model.PhoneNumber,
            PasswordHash = _passwordService.HashPassword(model.Password)
        };

        _context.Citizens.Add(citizen);
        await _context.SaveChangesAsync();

        await SignInUserAsync(citizen.Id, citizen.FullName, citizen.Email, UserRoles.Citizen);
        return RedirectToAction("Track", "Complaint");
    }

    [HttpGet]
    public IActionResult Login(bool admin = false)
    {
        return View(new LoginViewModel { IsAdminLogin = admin });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var normalizedEmail = NormalizeEmail(model.Email);

        if (model.IsAdminLogin)
        {
            var admin = await _context.Admins.FirstOrDefaultAsync(a => a.Email == normalizedEmail);
            if (admin is null || !await VerifyAndUpgradeAdminPasswordAsync(admin, model.Password))
            {
                ModelState.AddModelError(string.Empty, "Invalid admin credentials.");
                return View(model);
            }

            await SignInUserAsync(admin.Id, admin.Name, admin.Email, UserRoles.Admin);
            return RedirectToAction("Dashboard", "Admin");
        }

        var citizen = await _context.Citizens.FirstOrDefaultAsync(c => c.Email == normalizedEmail);
        if (citizen is null || !await VerifyAndUpgradeCitizenPasswordAsync(citizen, model.Password))
        {
            ModelState.AddModelError(string.Empty, "Invalid citizen credentials.");
            return View(model);
        }

        await SignInUserAsync(citizen.Id, citizen.FullName, citizen.Email, UserRoles.Citizen);
        return RedirectToAction("Track", "Complaint");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    private async Task SignInUserAsync(int id, string name, string email, string role)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, id.ToString()),
            new(ClaimTypes.Name, name),
            new(ClaimTypes.Email, email),
            new(ClaimTypes.Role, role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
    }

    private async Task<bool> VerifyAndUpgradeCitizenPasswordAsync(Citizen citizen, string password)
    {
        var verified = _passwordService.VerifyPassword(password, citizen.PasswordHash, out var upgradedHash);
        if (verified && upgradedHash is not null)
        {
            citizen.PasswordHash = upgradedHash;
            await _context.SaveChangesAsync();
        }

        return verified;
    }

    private async Task<bool> VerifyAndUpgradeAdminPasswordAsync(Admin admin, string password)
    {
        var verified = _passwordService.VerifyPassword(password, admin.PasswordHash, out var upgradedHash);
        if (verified && upgradedHash is not null)
        {
            admin.PasswordHash = upgradedHash;
            await _context.SaveChangesAsync();
        }

        return verified;
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}
