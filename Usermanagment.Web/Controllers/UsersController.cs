using Microsoft.AspNetCore.Mvc;
using Usermanagment.Web.Models;
using Usermanagment.Web.Services;

namespace Usermanagment.Web.Controllers;

public sealed class UsersController(UserApiClient apiClient) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var token = GetTokenOrRedirect(out var redirect);
        if (redirect is not null)
        {
            return redirect;
        }

        try
        {
            return View(await apiClient.GetUsersAsync(token!, cancellationToken));
        }
        catch (HttpRequestException exception)
        {
            return HandleApiError(exception);
        }
    }

    [HttpGet]
    public IActionResult Create() => HasToken() ? View(new CreateUserViewModel()) : RedirectToLogin();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var token = GetTokenOrRedirect(out var redirect);
        if (redirect is not null)
        {
            return redirect;
        }

        try
        {
            await apiClient.CreateUserAsync(model, token!, cancellationToken);
            TempData["Message"] = "User created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var token = GetTokenOrRedirect(out var redirect);
        if (redirect is not null)
        {
            return redirect;
        }

        var user = await apiClient.GetUserAsync(id, token!, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        return View(new EditUserViewModel
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role,
            IsActive = user.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditUserViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var token = GetTokenOrRedirect(out var redirect);
        if (redirect is not null)
        {
            return redirect;
        }

        try
        {
            await apiClient.UpdateUserAsync(model, token!, cancellationToken);
            TempData["Message"] = "User updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var token = GetTokenOrRedirect(out var redirect);
        if (redirect is not null)
        {
            return redirect;
        }

        try
        {
            await apiClient.DeleteUserAsync(id, token!, cancellationToken);
            TempData["Message"] = "User deleted successfully.";
        }
        catch (HttpRequestException exception)
        {
            TempData["Error"] = exception.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private bool HasToken() => !string.IsNullOrWhiteSpace(HttpContext.Session.GetString(SessionKeys.AccessToken));

    private string? GetTokenOrRedirect(out IActionResult? redirect)
    {
        var token = HttpContext.Session.GetString(SessionKeys.AccessToken);
        redirect = string.IsNullOrWhiteSpace(token) ? RedirectToLogin() : null;
        return token;
    }

    private IActionResult RedirectToLogin() => RedirectToAction("Login", "Account", new { returnUrl = Request.Path });

    private IActionResult HandleApiError(HttpRequestException exception)
    {
        TempData["Error"] = exception.Message;
        return RedirectToAction(nameof(Index))!;
    }
}
