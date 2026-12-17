using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MovieCatalog.Pages.Account;
public class RegisterModel(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) : PageModel
{
    [BindProperty] public RegisterInput Input { get; set; } = new();
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }
    public class RegisterInput
    {
        [Required(ErrorMessage = "Введіть електронну пошту."), EmailAddress(ErrorMessage = "Некоректна адреса."), StringLength(256), Display(Name = "Електронна пошта")]
        public string Email { get; set; } = "";
        [Required(ErrorMessage = "Введіть пароль."), StringLength(100, MinimumLength = 8, ErrorMessage = "Пароль має містити від 8 до 100 символів."), DataType(DataType.Password), Display(Name = "Пароль")]
        public string Password { get; set; } = "";
        [Required, Compare(nameof(Password), ErrorMessage = "Паролі не збігаються."), DataType(DataType.Password), Display(Name = "Підтвердження пароля")]
        public string ConfirmPassword { get; set; } = "";
    }
    public IActionResult OnGet() => User.Identity?.IsAuthenticated == true ? RedirectToPage("/Movies/Index") : Page();
    public async Task<IActionResult> OnPostAsync()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToPage("/Movies/Index");
        if (!ModelState.IsValid) return Page();
        var email = Input.Email.Trim();
        var user = new IdentityUser { UserName = email, Email = email };
        var result = await users.CreateAsync(user, Input.Password);
        if (!result.Succeeded)
        {
            ModelState.AddModelError("", "Не вдалося зареєструватися. Перевірте електронну пошту та вимоги до пароля.");
            return Page();
        }
        result = await users.AddToRoleAsync(user, "User");
        if (!result.Succeeded)
        {
            await users.DeleteAsync(user);
            ModelState.AddModelError("", "Не вдалося створити обліковий запис. Спробуйте пізніше.");
            return Page();
        }
        await signIn.SignInAsync(user, isPersistent: false);
        return Url.IsLocalUrl(ReturnUrl) ? LocalRedirect(ReturnUrl!) : RedirectToPage("/Movies/Index");
    }
}
