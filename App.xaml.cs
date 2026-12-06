using System.Configuration;
using System.Data;
using System.Windows;
using Formula1App.Data;
using Formula1App.Models;

namespace Formula1App
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e) 
        {
            base.OnStartup(e);

            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();

                if (!db.Roles.Any()) 
                {
                    var userRole = new Role { Name = "User" };
                    var adminRole = new Role { Name = "Admin" };

                    db.Roles.Add(userRole);
                    db.Roles.Add(adminRole);
                    db.SaveChanges(); 

                    db.Users.Add(new User
                    {
                        Login = "admin",
                        Password = "admin",
                        RoleId = adminRole.Id
                    });

                    db.Users.Add(new User
                    {
                        Login = "admin2",
                        Password = "12345",
                        RoleId = adminRole.Id 
                    });

                    db.SaveChanges();

                    if (!db.Teams.Any())
                    {
                        db.Teams.AddRange(
                            new Team { Name = "McLaren" },
                            new Team { Name = "Ferrari" },
                            new Team { Name = "Red Bull Racing" },
                            new Team { Name = "Mercedes" }
                            //new Team { Name = "Aston Martin" },
                            //new Team { Name = "Alpine" },
                            //new Team { Name = "Haas" },
                            //new Team { Name = "Racing Bulls" },
                            //new Team { Name = "Williams" },
                            //new Team { Name = "Audi" },
                            //new Team { Name = "Cadillac" }

                        );
                        db.SaveChanges();
                    }

                    if (!db.Drivers.Any())
                    {
                        var teams = db.Teams.ToList();

                        db.Drivers.AddRange(
                            new Driver { FirstName = "Lando", LastName = "Norris", Number = 4, TeamId = teams.First(t => t.Name == "McLaren").Id },
                            new Driver { FirstName = "Oscar", LastName = "Piastri", Number = 81, TeamId = teams.First(t => t.Name == "McLaren").Id },
                            new Driver { FirstName = "Charles", LastName = "Leclerc", Number = 16, TeamId = teams.First(t => t.Name == "Ferrari").Id },
                            new Driver { FirstName = "Lewis", LastName = "Hamilton", Number = 44, TeamId = teams.First(t => t.Name == "Ferrari").Id },
                            new Driver { FirstName = "Max", LastName = "Verstappen", Number = 1, TeamId = teams.First(t => t.Name == "Red Bull Racing").Id },
                            new Driver { FirstName = "George", LastName = "Russell", Number = 63, TeamId = teams.First(t => t.Name == "Mercedes").Id },
                            new Driver { FirstName = "Kimi", LastName = "Antonelli", Number = 63, TeamId = teams.First(t => t.Name == "Mercedes").Id }

                        );
                        db.SaveChanges();
                    }

                    // только 3 прошедших этапа, прописываю их для этапа разработки, чтобы было что отображать просто
                    if (!db.Races.Any())
                    {
                        db.Races.AddRange(
                            new Race
                            {
                                Name = "Гран-при Австралии",
                                Country = "Австралия",
                                City = "Мельбурн",
                                RaceDate = new DateTime(2025, 3, 8),
                                IsCompleted = true
                            },
                            new Race
                            {
                                Name = "Гран-при Китая",
                                Country = "Китай",
                                City = "Шанхай",
                                RaceDate = new DateTime(2025, 3, 15),
                                IsCompleted = true
                            },
                            new Race
                            {
                                Name = "Гран-при Японии",
                                Country = "Япония",
                                City = "Сузука",
                                RaceDate = new DateTime(2025, 3, 29),
                                IsCompleted = true
                            }
                        );
                        db.SaveChanges();
                    }

                    if (!db.RaceResults.Any())
                    {
                        var drivers = db.Drivers.ToList();
                        var races = db.Races.ToList();

                        var australia = races.First(r => r.Name == "Гран-при Австралии");
                        var china = races.First(r => r.Name == "Гран-при Китая");
                        var japan = races.First(r => r.Name == "Гран-при Японии");

                        db.RaceResults.AddRange(
                            new RaceResult { RaceId = australia.Id, DriverId = drivers.First(d => d.LastName == "Russell").Id, Position = 1, Points = 25 },
                            new RaceResult { RaceId = australia.Id, DriverId = drivers.First(d => d.LastName == "Antonelli").Id, Position = 2, Points = 18 },
                            new RaceResult { RaceId = australia.Id, DriverId = drivers.First(d => d.LastName == "Leclerc").Id, Position = 3, Points = 15 },
                            new RaceResult { RaceId = australia.Id, DriverId = drivers.First(d => d.LastName == "Hamilton").Id, Position = 4, Points = 12 },
                            new RaceResult { RaceId = australia.Id, DriverId = drivers.First(d => d.LastName == "Norris").Id, Position = 5, Points = 10 },
                            new RaceResult { RaceId = australia.Id, DriverId = drivers.First(d => d.LastName == "Verstappen").Id, Position = 6, Points = 8 }
                        );

                        db.RaceResults.AddRange(
                            new RaceResult { RaceId = china.Id, DriverId = drivers.First(d => d.LastName == "Antonelli").Id, Position = 1, Points = 25 },
                            new RaceResult { RaceId = china.Id, DriverId = drivers.First(d => d.LastName == "Russell").Id, Position = 2, Points = 18 },
                            new RaceResult { RaceId = china.Id, DriverId = drivers.First(d => d.LastName == "Norris").Id, Position = 3, Points = 15 },
                            new RaceResult { RaceId = china.Id, DriverId = drivers.First(d => d.LastName == "Leclerc").Id, Position = 4, Points = 12 },
                            new RaceResult { RaceId = china.Id, DriverId = drivers.First(d => d.LastName == "Hamilton").Id, Position = 5, Points = 10 },
                            new RaceResult { RaceId = china.Id, DriverId = drivers.First(d => d.LastName == "Verstappen").Id, Position = 6, Points = 8 }
                        );

                        db.RaceResults.AddRange(
                            new RaceResult { RaceId = japan.Id, DriverId = drivers.First(d => d.LastName == "Antonelli").Id, Position = 1, Points = 25 },
                            new RaceResult { RaceId = japan.Id, DriverId = drivers.First(d => d.LastName == "Russell").Id, Position = 2, Points = 18 },
                            new RaceResult { RaceId = japan.Id, DriverId = drivers.First(d => d.LastName == "Verstappen").Id, Position = 3, Points = 15 },
                            new RaceResult { RaceId = japan.Id, DriverId = drivers.First(d => d.LastName == "Leclerc").Id, Position = 4, Points = 12 },
                            new RaceResult { RaceId = japan.Id, DriverId = drivers.First(d => d.LastName == "Norris").Id, Position = 5, Points = 10 },
                            new RaceResult { RaceId = japan.Id, DriverId = drivers.First(d => d.LastName == "Hamilton").Id, Position = 6, Points = 8 }
                        );

                        db.SaveChanges();
                    }
                }
            }
        }
    }
}