using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MovieCatalog.Pages.Account;
public class LoginModel(SignInManager<IdentityUser> signIn) : PageModel
{
    [BindProperty] public LoginInput Input { get; set; } = new();
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }
    public class LoginInput
    {
        [Required(ErrorMessage = "Введіть електронну пошту."), EmailAddress(ErrorMessage = "Некоректна адреса."), Display(Name = "Електронна пошта")]
        public string Email { get; set; } = "";
        [Required(ErrorMessage = "Введіть пароль."), DataType(DataType.Password), Display(Name = "Пароль")]
        public string Password { get; set; } = "";
        [Display(Name = "Запам'ятати мене")]
        public bool RememberMe { get; set; }
    }
    public IActionResult OnGet() => User.Identity?.IsAuthenticated == true ? RedirectToPage("/Movies/Index") : Page();
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var result = await signIn.PasswordSignInAsync(Input.Email.Trim(), Input.Password, Input.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
            return Url.IsLocalUrl(ReturnUrl) ? LocalRedirect(ReturnUrl!) : RedirectToPage("/Movies/Index");
        ModelState.AddModelError("", "Не вдалося увійти. Перевірте дані або спробуйте пізніше.");
        return Page();
    }
}
