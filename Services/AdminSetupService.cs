using Microsoft.AspNetCore.Identity;
using ShaunsToDo.Data;

namespace ShaunsToDo.Services;

public class AdminSetupService
{
    private volatile bool _isSetupComplete;

    public async Task<bool> IsAdminSetupRequiredAsync(UserManager<IdentityUser> userManager)
    {
        if (_isSetupComplete)
        {
            return false;
        }

        var adminUser = await userManager.FindByEmailAsync(DbInitializer.AdminEmail);
        if (adminUser is not null && !await userManager.HasPasswordAsync(adminUser))
        {
            return true;
        }

        _isSetupComplete = true;
        return false;
    }

    public void MarkComplete()
    {
        _isSetupComplete = true;
    }
}
