using GymManagementDAL.Entities;
using Microsoft.AspNetCore.Identity;

namespace GymManagementDAL.Data.Contexts;

public static class IdentityDbContextSeeding
{
    public static bool SeedDate(RoleManager<IdentityRole> roleManger, UserManager<ApplicationUser> userManager)
    {
        try
        {
            var HasUsers = userManager.Users.Any();
            var HasRoles = roleManger.Roles.Any();
            if (HasUsers && HasRoles)
                return false;

            if (!HasRoles)
            {
                var Roles = new List<IdentityRole>()
                {
                    new(){Name = "SuperAdmin"},
                    new(){Name = "Admin"}
                };

                foreach (var Role in Roles)
                {
                    if (!roleManger.RoleExistsAsync(Role.Name!).Result)
                        roleManger.CreateAsync(Role).Wait();
                }
            }

            if (!HasUsers)
            {
                var MainAdmin = new ApplicationUser()
                {
                    FirstName = "AbdelAziz",
                    LastName = "Saad",
                    UserName = "AbdelAzizSaad",
                    Email = "AbdelAzizSaad@gmail.com",
                    PhoneNumber = "01014523698"
                };

                userManager.CreateAsync(MainAdmin, "P@ssw0rd").Wait();
                userManager.AddToRoleAsync(MainAdmin, "SuperAdmin").Wait();

                var Admin = new ApplicationUser()
                {
                    FirstName = "Mohamed",
                    LastName = "Omar",
                    UserName = "MohamedOmar",
                    Email = "MohamedOmar@gmail.com",
                    PhoneNumber = "01011421478"
                };
                userManager.CreateAsync(Admin, "P@ssw0rd").Wait();
                userManager.AddToRoleAsync(Admin, "Admin").Wait();
            }

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Seed Failed {ex}");
            return false;
        }

    }

}
