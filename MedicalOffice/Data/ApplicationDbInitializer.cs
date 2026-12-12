using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace MedicalOffice.Data
{

    public static class ApplicationDbInitializer
    {
        public static async void Initialize(IServiceProvider serviceProvider,
            bool UseMigrations = true, bool SeedSampleData = true)
        {
            #region Prepare the Database

            if (UseMigrations)
            {
                using (var context = new ApplicationDbContext(
                    serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
                {
                    try
                    {
                        //Create the database if it does not exist and apply the Migration
                        context.Database.Migrate();
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.GetBaseException().Message);
                    }
                }
            }

            #endregion

            #region Seed Sample Data

            if (SeedSampleData)
            {
                //Create Roles, use the role manager, create , retrieve, and manage roles
                using (var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>())
                {
                    try
                    {
                        string[] roleNames = { "Admin", "Supervisor" };

                        IdentityResult roleResult;

                        foreach (var roleName in roleNames)
                        {
                            var roleExist = await roleManager.RoleExistsAsync(roleName); //Check if it exists

                            if (!roleExist)
                            {
                                roleResult = await roleManager.CreateAsync(new IdentityRole(roleName)); //Creates a new role
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.GetBaseException().Message);
                    }
                }

                //Create Users
                using (var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>())
                {
                    try
                    {
                        string defaultPassword = "Pa55w@rd"; //define default password for the users

                        if (userManager.FindByEmailAsync("admin@outlook.com").Result == null)
                        {
                            IdentityUser user = new IdentityUser
                            {
                                UserName = "admin@outlook.com",
                                Email = "admin@outlook.com",
                                EmailConfirmed = true
                            };

                            IdentityResult result = userManager.CreateAsync(user, defaultPassword).Result; //Passig the user and password to create the user

                            if (result.Succeeded) //Did it work
                            {
                                userManager.AddToRoleAsync(user, "Admin").Wait(); //assing the user to the admin role
                            }
                        }

                        if (userManager.FindByEmailAsync("super@outlook.com").Result == null)
                        {
                            IdentityUser user = new IdentityUser
                            {
                                UserName = "super@outlook.com",
                                Email = "super@outlook.com",
                                EmailConfirmed = true
                            };

                            IdentityResult result = userManager.CreateAsync(user, defaultPassword).Result;

                            if (result.Succeeded)
                            {
                                userManager.AddToRoleAsync(user, "Supervisor").Wait();
                            }
                        }

                        if (userManager.FindByEmailAsync("user@outlook.com").Result == null)
                        {
                            IdentityUser user = new IdentityUser
                            {
                                UserName = "user@outlook.com",
                                Email = "user@outlook.com",
                                EmailConfirmed = true
                            };

                            IdentityResult result = userManager.CreateAsync(user, defaultPassword).Result;

                            //Not in any role
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.GetBaseException().Message);
                    }
                }
            }

            #endregion
        }
    }
}

// GetRequiredService retrieves the instructions for connecting
// our remote controller (DbContext) to the television (database).
//
// We then pass those instructions into ApplicationDbContext
// to create a remote controller that can interact with our database.