using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace CarService.Data;

/// <summary>Every newly registered account automatically gets the "User" role.</summary>
public class AppUserManager : UserManager<IdentityUser>
{
    public AppUserManager(IUserStore<IdentityUser> store, IOptions<IdentityOptions> optionsAccessor,
        IPasswordHasher<IdentityUser> passwordHasher, IEnumerable<IUserValidator<IdentityUser>> userValidators,
        IEnumerable<IPasswordValidator<IdentityUser>> passwordValidators, ILookupNormalizer keyNormalizer,
        IdentityErrorDescriber errors, IServiceProvider services, ILogger<UserManager<IdentityUser>> logger)
        : base(store, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger)
    {
    }

    public override async Task<IdentityResult> CreateAsync(IdentityUser user)
    {
        var result = await base.CreateAsync(user);
        if (result.Succeeded)
            await AddToRoleAsync(user, SeedData.UserRole);
        return result;
    }
}
