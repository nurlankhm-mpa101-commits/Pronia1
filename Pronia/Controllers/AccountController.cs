using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pronia.Contexts;
using Pronia.Models;
using Pronia.ViewModels.UserViewModels;
using System.ComponentModel.DataAnnotations;


namespace Pronia.Controllers;

public class AccountController(UserManager<AppUser> _userManager, SignInManager<AppUser> _signInManager) : Controller
{
    // GET
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterVM vm, [FromServices] IEmailService _emailService)
    {
        if (!ModelState.IsValid) return View(vm);

        var existUser = await _userManager.FindByNameAsync(vm.UserName);
        if (existUser is { })
        {
            ModelState.AddModelError("UserName", "This username is already exist");
            return View(vm);
        }

        existUser = await _userManager.FindByEmailAsync(vm.EmailAddress);
        if (existUser is { })
        {
            ModelState.AddModelError(nameof(vm.EmailAddress), "This email is already exist");
            return View(vm);
        }

        AppUser newUser = new()
        {
            FullName = vm.FirstName + " " + vm.LastName,
            Email = vm.EmailAddress,
            UserName = vm.UserName
        };

        var result = await _userManager.CreateAsync(newUser, vm.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
            return View(vm);
        }

        // --- НОВАЯ ЧАСТЬ: Email Verification ---
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(newUser);
        var link = Url.Action("ConfirmEmail", "Account", new { userId = newUser.Id, token = token }, Request.Scheme);
    
        await _emailService.SendEmailAsync(newUser.Email, "Confirm Email", $"Please click <a href='{link}'>here</a>");
        // ---------------------------------------

        return RedirectToAction(nameof(Login)); 
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginVM vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await _userManager.FindByEmailAsync(vm.EmailAddress);

        if (user is null)
        {
            ModelState.AddModelError("", "Email or password is incorrect");
            return View(vm);
        }

        // Проверяем пароль
        bool isPasswordCorrect = await _userManager.CheckPasswordAsync(user, vm.Password);
        if (!isPasswordCorrect) 
        {
            ModelState.AddModelError("", "Email or password is incorrect");
            return View(vm);
        }

        
        if (!await _userManager.IsEmailConfirmedAsync(user))
        {
            ModelState.AddModelError("", "Please confirm your email first.");
            return View(vm);
        }
        

        await _signInManager.PasswordSignInAsync(user, vm.Password, vm.RememberMe, false);
        return RedirectToAction("Index", "Home");
    }
    
    public async Task<IActionResult> ConfirmEmail(string userId, string token)
    {
        if (userId == null || token == null) return BadRequest();
    
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        var result = await _userManager.ConfirmEmailAsync(user, token);
        if (result.Succeeded) return Ok("Email confirmed! Now you can Login.");
    
        return BadRequest("Error confirming email.");
    }

    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }
}



