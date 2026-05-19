using HospitalManagement.DTOs;
using HospitalManagement.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Controllers {
    public class AuthController : Controller {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService) {
            _authService = authService;
            }

        

        [HttpGet]
        public IActionResult Register() {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            return View(new RegisterDto());
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto dto) {
            if (!ModelState.IsValid) return View(dto);

            var callbackUrl = Url.Action("ConfirmEmail", "Auth",
                values: null, protocol: Request.Scheme)!;

            var (success, error) = await _authService.RegisterAsync(dto, callbackUrl);

            if (!success) {
                ModelState.AddModelError("", error);
                return View(dto);
                }

            return RedirectToAction(nameof(RegisterConfirmation), new { email = dto.Email });
            }

        [HttpGet]
        public IActionResult RegisterConfirmation(string email) {
            ViewBag.Email = email;
            return View();
            }

        
        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string userId, string token) {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
                return RedirectToAction(nameof(Login));

            var (success, error, userEmail) = await _authService.ConfirmEmailAsync(userId, token);
            ViewBag.Success = success;
            ViewBag.Error = error;
            ViewBag.UserEmail = userEmail;   
            return View();
            }

        [HttpGet]
        public IActionResult ResendConfirmation(string? email = null) {
            ViewBag.Email = email;           
            return View();
            }

        

        

        [HttpGet]
        public IActionResult Login(string? returnUrl = null) {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginDto());
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto dto, string? returnUrl = null) {
            if (!ModelState.IsValid) return View(dto);

            var (success, error) = await _authService.LoginAsync(dto);

            if (!success) {
                ModelState.AddModelError("", error);
                return View(dto);
                }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
            }

         

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout() {
            await _authService.LogoutAsync();
            return RedirectToAction(nameof(Login));
            }

       

        [HttpGet]
        public IActionResult ForgotPassword() => View(new ForgotPasswordDto());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto) {
            if (!ModelState.IsValid) return View(dto);

            var callbackUrl = Url.Action("ResetPassword", "Auth",
                values: null, protocol: Request.Scheme)!;

            await _authService.ForgotPasswordAsync(dto.Email, callbackUrl);

            
            return RedirectToAction(nameof(ForgotPasswordConfirmation),
                new { email = dto.Email });
            }
        
        [HttpGet]
        public IActionResult ForgotPasswordConfirmation(string email) {
            ViewBag.Email = email;
            return View();
            }

        
        
        [HttpGet]
        public IActionResult ResetPassword(string userId, string token) {
            return View(new ResetPasswordDto { UserId = userId, Token = token });
            }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto) {
            if (!ModelState.IsValid) return View(dto);

            var (success, error) = await _authService.ResetPasswordAsync(dto);

            if (!success) { 
                ModelState.AddModelError("", error);
                return View(dto);
                }

            return RedirectToAction(nameof(ResetPasswordConfirmation));
            }

        [HttpGet]
        public IActionResult ResetPasswordConfirmation() => View();
        }
    }