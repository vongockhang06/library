using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using library.Services.Interfaces;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore.Metadata;
using library.ViewModels.Member;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
namespace library.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public async  Task<IActionResult> Overview()
        {
            var memberId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var roleId = int.Parse(User.FindFirstValue(ClaimTypes.Role)!);
            var vm = await _memberService.GetOverviewAsync(memberId,roleId);
            return View(vm);
        }

        public async Task<IActionResult> MyLoans()
        {
			var memberId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
			var roleId = int.Parse(User.FindFirstValue(ClaimTypes.Role)!);
			var vm = await _memberService.GetMyLoansAsync(memberId, roleId);
            return View(vm);
		}

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Reserve(int bookid)
        {
            var memberId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var result = await _memberService.ReserveAsync(memberId, bookid);
            TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
            return RedirectToAction("BookDetails", "Catalog", new { id = bookid });

        }
        
        public async Task<IActionResult> MyReservations()
        {
            var memberId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var vm = await _memberService.GetMyReservationsAsync(memberId);
            return View("MyReservations",vm);
        }
    
        public async Task<IActionResult> History()
        {
            int memberId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var vm = await _memberService.GetBorrowingHistoriesAsync(memberId);
            return View(vm);
        }

        private int MemberId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        [HttpGet]
        public async Task<IActionResult> UpdateDetails()
        {
            var profile = await _memberService.GetProfileAsync(MemberId) ?? new();
            return View(new AccountViewModel { Profile = profile });
        }

        // One endpoint for both cards. Both models are ALWAYS non-null, so the hidden field "form" says which one was posted.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateDetails(string form, [Bind(Prefix = "Profile")] UpdateProfileViewModel profile,
    [Bind(Prefix = "Password")] ChangePasswordViewModel password)
            => form switch
            {
                AccountForms.Profile => await SaveProfileAsync(profile),
                AccountForms.Password => await SavePasswordAsync(password),
                _ => BadRequest()
            };
        private void IgnoreCard(string prefix)
        {
            var keys = ModelState.Keys
                .Where(k => k.Equals(prefix, StringComparison.OrdinalIgnoreCase)
                         || k.StartsWith(prefix + ".", StringComparison.OrdinalIgnoreCase))
                .ToList();
            foreach (var key in keys) ModelState.Remove(key);
        }
        private async Task<IActionResult> SaveProfileAsync(UpdateProfileViewModel profile)
        {
            IgnoreCard("Profile");

            foreach (var e in ModelState)
                Console.WriteLine($"{e.Key} | {e.Value.ValidationState} | {string.Join("; ", e.Value.Errors.Select(x => x.ErrorMessage))}");
            Console.WriteLine($"IsValid BEFORE = {ModelState.IsValid}");
            ModelState.ClearValidationState("password");
            Console.WriteLine($"IsValid AFTER  = {ModelState.IsValid}");
            if (ModelState.IsValid)
            {
                var result = await _memberService.UpdateProfileAsync(MemberId, profile);
                if (result.Succeeded)
                {
                    await RefreshSignInAsync(profile);          
                    TempData["Success"] = result.Message;
                    return RedirectToAction(nameof(UpdateDetails));      
                }
                ModelState.AddModelError(string.Empty, result.Message);
            }

            return View(nameof(UpdateDetails), new AccountViewModel { Profile = profile });
        }

        private async Task<IActionResult> SavePasswordAsync(ChangePasswordViewModel password)
        {
            IgnoreCard("Password");           // ignore the card that was not submitted

            if (ModelState.IsValid)
            {
                var result = await _memberService.ChangePasswordAsync(MemberId, password.CurrentPassword, password.NewPassword);
                if (result.Succeeded)
                {
                    TempData["Success"] = result.Message;
                    return RedirectToAction(nameof(UpdateDetails));
                }
                ModelState.AddModelError("password.CurrentPassword", result.Message);   // shown under that field
            }

            var profile = await _memberService.GetProfileAsync(MemberId) ?? new();      // the profile card was not posted
            return View(nameof(UpdateDetails), new AccountViewModel { Profile = profile });
        }

        // Rebuild the SAME claims you create at sign-in (id, username, full name, role)
        private async Task RefreshSignInAsync(UpdateProfileViewModel profile)
        {
            var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, MemberId.ToString()),
            new(ClaimTypes.Name, profile.Username.Trim()),
            new("FullName", profile.FullName.Trim())
        };
            var role = User.FindFirstValue(ClaimTypes.Role);
            if (role != null) claims.Add(new Claim(ClaimTypes.Role, role));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        }

    }
}
