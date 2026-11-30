using Microsoft.AspNetCore.Identity;

namespace FlavorHub.Data
{
    // Runs once each time the app starts (Program.cs calls it).
    // 1. Makes sure the Member, Moderator and Admin roles exist.
    // 2. Makes the accounts whose emails are in appsettings.json Moderator and Admin.
    // No password is written here: those accounts register on the normal Register page first.
    public static class IdentitySeeder
    {
        public static async Task Run(IServiceProvider services, IConfiguration config)
        {
            RoleManager<IdentityRole> role_manager = services.GetRequiredService<RoleManager<IdentityRole>>();
            UserManager<IdentityUser> user_manager = services.GetRequiredService<UserManager<IdentityUser>>();

            // A row in AspNetRoles for each role, unless it is already there
            string[] role_names = { "Member", "Moderator", "Admin" };
            foreach (string role_name in role_names)
            {
                bool role_exists = await role_manager.RoleExistsAsync(role_name);
                if (!role_exists)
                {
                    await role_manager.CreateAsync(new IdentityRole(role_name));
                }
            }

            // ModeratorEmail becomes Moderator
            string? moderator_email = config["ModeratorEmail"];
            if (!string.IsNullOrWhiteSpace(moderator_email))
            {
                IdentityUser? moderator_user = await user_manager.FindByEmailAsync(moderator_email);
                if (moderator_user != null)
                {
                    bool is_moderator = await user_manager.IsInRoleAsync(moderator_user, "Moderator");
                    if (!is_moderator)
                    {
                        await user_manager.AddToRoleAsync(moderator_user, "Moderator");
                    }
                }
            }

            // AdminEmail becomes Admin
            string? admin_email = config["AdminEmail"];
            if (string.IsNullOrWhiteSpace(admin_email))
            {
                return;
            }

            // Not registered yet: register on the site, stop the app, run it again
            IdentityUser? admin_user = await user_manager.FindByEmailAsync(admin_email);
            if (admin_user == null)
            {
                return;
            }

            // A row in AspNetUserRoles links the user to the role
            bool is_admin = await user_manager.IsInRoleAsync(admin_user, "Admin");
            if (!is_admin)
            {
                await user_manager.AddToRoleAsync(admin_user, "Admin");
            }
        }
    }
}
