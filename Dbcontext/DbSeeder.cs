using MedicalPark.Dbcontext;
using MedicalPark.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MedicalPark.Data
{
    public class DbSeeder
    {
        public async Task SeedRolesAndUsers(
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            var roleName = "Hospital Manager";

            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null)
            {
                role = new ApplicationRole(roleName);
                await roleManager.CreateAsync(role);
            }

            var user = await userManager.FindByEmailAsync("ahmad.w.bitar@gmail.com");

            if (user == null)
            {
                var admin = new Admin
                {
                    UserName = "ahmadbitar",
                    Email = "ahmad.w.bitar@gmail.com",
                    Gender = "Male",
                    Name = "Ahmad Bitar",
                    PhoneNumber = "123456789",
                    UserType = "Admin",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, "Ahmad@ab12");

                if (!result.Succeeded)
                {
                    throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
                }

                await userManager.AddToRoleAsync(admin, roleName);
            }
        }

        // ===================== DOCTOR =====================
        public async Task DoctorRole(
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            var roleName = "Doctor";

            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null)
            {
                role = new ApplicationRole(roleName);
                await roleManager.CreateAsync(role);
            }

            var user = await userManager.FindByEmailAsync("Doctor@gmail.com");

            if (user == null)
            {
                var doctor = new Doctor
                {
                    UserName = "Doctor",
                    Email = "Doctor@gmail.com",
                    Gender = "Male",
                    Name = "Doctor",
                    PhoneNumber = "123456789",
                    UserType = "Doctor",
                    ConditionJoind = "Active",
                    JoindedTime = DateTimeOffset.UtcNow,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(doctor, "Ahmad@ab12");

                if (!result.Succeeded)
                {
                    throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
                }

                await userManager.AddToRoleAsync(doctor, roleName);
            }
        }

        // ===================== NURSE =====================
        public async Task NurseRole(
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            var roleName = "Nurse";

            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null)
            {
                role = new ApplicationRole(roleName);
                await roleManager.CreateAsync(role);
            }

            var user = await userManager.FindByEmailAsync("Nurse@gmail.com");

            if (user == null)
            {
                var nurse = new Nurse
                {
                    UserName = "Nurse",
                    Email = "Nurse@gmail.com",
                    Gender = "Male",
                    Name = "Nurse",
                    PhoneNumber = "123456789",
                    UserType = "Nurse",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(nurse, "Ahmad@ab12");

                if (!result.Succeeded)
                {
                    throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
                }

                await userManager.AddToRoleAsync(nurse, roleName);
            }
        }

        public async Task AdminRole(
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            var roleName = "Admin";

            var role = await roleManager.FindByNameAsync(roleName);
            if (role == null)
            {
                role = new ApplicationRole(roleName);
                await roleManager.CreateAsync(role);
            }
        }

        public async Task SeedRooms(HospitalDbContext context)
        {
            if (await context.Rooms.IgnoreQueryFilters().AnyAsync())
                return;

            var rooms = new List<Room>
            {
                new Room
                {
                    RoomName = "Operating Room 1",
                    RoomType = HospitalRoomType.OperatingRoom,
                    OperatingRoomSection = OperatingRoom.Section1,
                    IsAvailable = true,
                    IsSterile = true,
                    IsDeleted = false
                },
                new Room
                {
                    RoomName = "Operating Room 2",
                    RoomType = HospitalRoomType.OperatingRoom,
                    OperatingRoomSection = OperatingRoom.Section2,
                    IsAvailable = true,
                    IsSterile = true,
                    IsDeleted = false
                },
                new Room
                {
                    RoomName = "Delivery Room 1",
                    RoomType = HospitalRoomType.DeliveryRoom,
                    DeliveryRoomSection = DeliveryRoom.Section1,
                    IsAvailable = true,
                    IsSterile = true,
                    IsDeleted = false
                },
                new Room
                {
                    RoomName = "Recovery Room 1",
                    RoomType = HospitalRoomType.RecoveryRoom,
                    RecoveryRoomSection = RecoveryRoom.Section1,
                    IsAvailable = true,
                    IsSterile = true,
                    IsDeleted = false
                }
            };

            context.Rooms.AddRange(rooms);
            await context.SaveChangesAsync();
        }
    }
}
