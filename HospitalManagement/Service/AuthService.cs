// Service/AuthService.cs
using HospitalManagement.DTOs;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace HospitalManagement.Service {
    public class AuthService : IAuthService {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailService emailService) {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            }

        public async Task<(bool Success, string Error)> RegisterAsync(
            RegisterDto dto, string confirmCallbackUrl) {

            var existing = await _userManager.FindByEmailAsync(dto.Email);
            if (existing != null)
                return (false, "An account with this email already exists.");

            var user = new ApplicationUser
                {
                FullName = dto.FullName,
                Email = dto.Email,
                UserName = dto.Email,
                CreatedAt = DateTime.Now
                };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return (false, string.Join(", ", result.Errors.Select(e => e.Description)));

            // Generate and send confirmation email
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var confirmUrl = $"{confirmCallbackUrl}?userId={user.Id}&token={encodedToken}";

            await _emailService.SendEmailAsync(
                user.Email,
                "Confirm your email — HospitalManagement",
                BuildConfirmEmail(user.FullName, confirmUrl));

            return (true, string.Empty);
            }

        public async Task<(bool Success, string Error)> LoginAsync(LoginDto dto) {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return (false, "Invalid email or password.");

            if (!await _userManager.IsEmailConfirmedAsync(user))
                return (false, "Please confirm your email before logging in.");

            var result = await _signInManager.PasswordSignInAsync(
                dto.Email, dto.Password, dto.RememberMe, lockoutOnFailure: true);

            if (result.IsLockedOut)
                return (false, "Account locked. Try again in 5 minutes.");

            if (!result.Succeeded)
                return (false, "Invalid email or password.");

            return (true, string.Empty);
            }

        public async Task<(bool Success, string Error, string? UserEmail)> ConfirmEmailAsync(
   string userId, string token) {

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return (false, "Invalid confirmation link.", null);

            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);

            if (!result.Succeeded)
                return (false, "Your confirmation link has expired.", user.Email);

            return (true, string.Empty, null);
            }

        public async Task<(bool Success, string Error)> ResendConfirmationAsync(
            string email, string callbackUrl) {

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return (false, "No account found with this email.");

            if (await _userManager.IsEmailConfirmedAsync(user))
                return (false, "This email is already confirmed.");

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var confirmUrl = $"{callbackUrl}?userId={user.Id}&token={encodedToken}";

            await _emailService.SendEmailAsync(
                user.Email!,
                "Confirm your email — HospitalManagement",
                BuildConfirmEmail(user.FullName, confirmUrl));

            return (true, string.Empty);
            }

        public async Task<(bool Success, string Error)> ForgotPasswordAsync(
            string email, string resetCallbackUrl) {

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || !await _userManager.IsEmailConfirmedAsync(user))
                return (true, string.Empty); // Silent — don't reveal if email exists

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var resetUrl = $"{resetCallbackUrl}?userId={user.Id}&token={encodedToken}";

            await _emailService.SendEmailAsync(
                user.Email!,
                "Reset your password — HospitalManagement",
                BuildResetEmail(user.FullName, resetUrl));

            return (true, string.Empty);
            }

        public async Task<(bool Success, string Error)> ResetPasswordAsync(ResetPasswordDto dto) {
            var user = await _userManager.FindByIdAsync(dto.UserId);
            if (user == null)
                return (false, "Invalid reset link.");

            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(dto.Token));
            var result = await _userManager.ResetPasswordAsync(user, decodedToken, dto.NewPassword);

            if (!result.Succeeded)
                return (false, string.Join(", ", result.Errors.Select(e => e.Description)));

            return (true, string.Empty);
            }

        public async Task LogoutAsync() {
            await _signInManager.SignOutAsync();
            }

      

        // ── Email Templates ──────────────────────────────────

        private static string BuildConfirmEmail(string name, string url) => $"""
            <!DOCTYPE html>
            <html>
            <head><meta charset="utf-8"/></head>
            <body style="margin:0;padding:0;background:#080c10;font-family:'Segoe UI',sans-serif;">
              <div style="max-width:560px;margin:40px auto;background:#0f1723;border:1px solid rgba(255,255,255,0.06);border-radius:16px;overflow:hidden;">
                <div style="background:linear-gradient(135deg,rgba(0,200,180,0.15),rgba(0,120,255,0.1));padding:40px;text-align:center;border-bottom:1px solid rgba(255,255,255,0.06);">
                  <div style="font-size:36px;margin-bottom:12px;">⚕</div>
                  <h1 style="font-size:22px;font-weight:800;color:#f1f5f9;margin:0;">Hospital<span style="color:#00c8b4;">Mgmt</span></h1>
                </div>
                <div style="padding:40px;">
                  <p style="font-size:16px;color:#94a3b8;margin-bottom:16px;">Hello, {name} 👋</p>
                  <p style="font-size:14px;color:#64748b;line-height:1.7;margin-bottom:32px;">
                    Thanks for registering. Please confirm your email address by clicking the button below.
                    This link expires in <strong style="color:#e2e8f0;">24 hours</strong>.
                  </p>
                  <div style="text-align:center;margin-bottom:32px;">
                    <a href="{url}" style="display:inline-block;padding:14px 32px;background:#00c8b4;color:#080c10;font-weight:700;font-size:14px;text-decoration:none;border-radius:10px;text-transform:uppercase;letter-spacing:0.05em;">
                      Confirm Email
                    </a>
                  </div>
                  <div style="padding:12px 16px;background:rgba(255,255,255,0.03);border-radius:8px;font-size:12px;color:#475569;word-break:break-all;">
                    <strong>Or copy this link:</strong><br/>{url}
                  </div>
                </div>
                <div style="padding:20px 40px;border-top:1px solid rgba(255,255,255,0.04);font-size:12px;color:#334155;text-align:center;">
                  If you didn't create this account, ignore this email.<br/>
                  &copy; {DateTime.Now.Year} HospitalManagement
                </div>
              </div>
            </body>
            </html>
            """;

        private static string BuildResetEmail(string name, string url) => $"""
            <!DOCTYPE html>
            <html>
            <head><meta charset="utf-8"/></head>
            <body style="margin:0;padding:0;background:#080c10;font-family:'Segoe UI',sans-serif;">
              <div style="max-width:560px;margin:40px auto;background:#0f1723;border:1px solid rgba(255,255,255,0.06);border-radius:16px;overflow:hidden;">
                <div style="background:linear-gradient(135deg,rgba(248,113,113,0.12),rgba(0,120,255,0.08));padding:40px;text-align:center;border-bottom:1px solid rgba(255,255,255,0.06);">
                  <div style="font-size:36px;margin-bottom:12px;">🔐</div>
                  <h1 style="font-size:22px;font-weight:800;color:#f1f5f9;margin:0;">Password <span style="color:#f87171;">Reset</span></h1>
                </div>
                <div style="padding:40px;">
                  <p style="font-size:16px;color:#94a3b8;margin-bottom:16px;">Hello, {name}</p>
                  <p style="font-size:14px;color:#64748b;line-height:1.7;margin-bottom:32px;">
                    We received a request to reset your password. Click the button below to set a new one.
                    This link expires in <strong style="color:#e2e8f0;">1 hour</strong>.
                  </p>
                  <div style="text-align:center;margin-bottom:32px;">
                    <a href="{url}" style="display:inline-block;padding:14px 32px;background:#f87171;color:#fff;font-weight:700;font-size:14px;text-decoration:none;border-radius:10px;text-transform:uppercase;letter-spacing:0.05em;">
                      Reset Password
                    </a>
                  </div>
                  <div style="padding:12px 16px;background:rgba(255,255,255,0.03);border-radius:8px;font-size:12px;color:#475569;word-break:break-all;">
                    <strong>Or copy this link:</strong><br/>{url}
                  </div>
                </div>
                <div style="padding:20px 40px;border-top:1px solid rgba(255,255,255,0.04);font-size:12px;color:#334155;text-align:center;">
                  If you didn't request a password reset, ignore this email.<br/>
                  &copy; {DateTime.Now.Year} HospitalManagement
                </div>
              </div>
            </body>
            </html>
            """;
        }
    }