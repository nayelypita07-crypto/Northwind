using Microsoft.AspNetCore.Identity;

namespace NorthwindWeb.Security;

public static class IdentitySeed
{
    public static async Task RunAsync(
        IServiceProvider provider, IConfiguration settings)
    {
        using var scope = provider.CreateScope();
        var roles = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        foreach (var name in new[] { "Administrador", "Vendedor", "Cliente", "Consulta" })
        {
            if (!await roles.RoleExistsAsync(name))
            {
                var r = await roles.CreateAsync(new IdentityRole(name));
                if (!r.Succeeded)
                    throw new Exception(string.Join("; ",
                        r.Errors.Select(e => e.Description)));
            }
        }

        await CrearUsuario(users, roles,
            settings["BootstrapAdmin:Email"],
            settings["BootstrapAdmin:Password"],
            "Administrador");

        await CrearUsuario(users, roles,
            settings["DemoSeller:Email"],
            settings["DemoSeller:Password"],
            "Vendedor");

        await CrearUsuario(users, roles,
            settings["DemoCliente:Email"],
            settings["DemoCliente:Password"],
            "Cliente");

        await CrearUsuario(users, roles,
            settings["DemoConsulta:Email"],
            settings["DemoConsulta:Password"],
            "Consulta");
    }

    private static async Task CrearUsuario(
        UserManager<IdentityUser> users,
        RoleManager<IdentityRole> roles,
        string? email, string? password, string rol)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;

        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };
            var result = await users.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new Exception(string.Join("; ",
                    result.Errors.Select(e => e.Description)));
        }

        if (!await users.IsInRoleAsync(user, rol))
            await users.AddToRoleAsync(user, rol);
    }
}
