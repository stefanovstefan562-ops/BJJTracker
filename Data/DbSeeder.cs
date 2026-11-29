using BjjTracker.Models;
using BjjTracker.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace BjjTracker.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            await SeedTrainingDataAsync(context);

            if (await context.Techniques.AnyAsync())
            {
                return;
            }

            context.Techniques.AddRange(
                new Technique { TechniqueName = "Armbar", TechniquePosition = TechniquePosition.ClosedGuard, TechniqueDescription = "Isolate the arm and hyperextend the elbow." },
                new Technique { TechniqueName = "Triangle choke", TechniquePosition = TechniquePosition.ClosedGuard, TechniqueDescription = "Trap the head and one arm with your legs and squeeze." },
                new Technique { TechniqueName = "Scissor sweep", TechniquePosition = TechniquePosition.ClosedGuard, TechniqueDescription = "Sweep the opponent by scissoring your legs and pulling the arm." },
                new Technique { TechniqueName = "Tripod sweep", TechniquePosition = TechniquePosition.OpenGuard, TechniqueDescription = "Off-balance the opponent with a foot on the hip and a grip on the ankle." },
                new Technique { TechniqueName = "Knee slice pass", TechniquePosition = TechniquePosition.HalfGuard, TechniqueDescription = "Slice your knee across the thigh to pass the guard." },
                new Technique { TechniqueName = "Cross collar choke", TechniquePosition = TechniquePosition.Mount, TechniqueDescription = "Cross your hands into the collar and choke from the top." },
                new Technique { TechniqueName = "Kimura", TechniquePosition = TechniquePosition.SideControl, TechniqueDescription = "Isolate the arm and rotate it behind the back for a shoulder lock." },
                new Technique { TechniqueName = "Hip escape (shrimp)", TechniquePosition = TechniquePosition.SideControl, TechniqueDescription = "Move your hips away to create space and recover guard." },
                new Technique { TechniqueName = "Rear naked choke", TechniquePosition = TechniquePosition.BackControl, TechniqueDescription = "Wrap the neck from behind and squeeze to finish." },
                new Technique { TechniqueName = "Double leg takedown", TechniquePosition = TechniquePosition.Standing, TechniqueDescription = "Drive through the hips and take the opponent to the ground." }
            );

            await context.SaveChangesAsync();
        }
        private static async Task SeedTrainingDataAsync(ApplicationDbContext context)
        {
            if (await context.Academies.AnyAsync(a => a.AcademyName == "Levski Fight Club"))
            {
                return;
            }

            var today = DateOnly.FromDateTime(DateTime.Today);

            var levski = new Academy { AcademyName = "Levski Fight Club", AcademyAddress = "Vasil Levski National stadium", AcademyDescription = "A friendly academy for beginners, competitors and professionals." };
            var gft = new Academy { AcademyName = "GFT", AcademyAddress = "Sport Hall Elektra", AcademyDescription = "Gi and no-gi trainings." };
            var pitbull = new Academy { AcademyName = "Pitbull MatSide", AcademyAddress = "NPZ Voenna rampa", AcademyDescription = "Technical classes." };

            var stefan = new Practitioner { FirstName = "Stefan", LastName = "Stefanov", CurrentBelt = BeltRank.Blue, Academy = levski };
            var georgi = new Practitioner { FirstName = "Georgi", LastName = "Dimitrov", CurrentBelt = BeltRank.White, Academy = gft };
            var nikola = new Practitioner { FirstName = "Nikola", LastName = "Mitev", CurrentBelt = BeltRank.Purple, Academy = pitbull };
            var boris = new Practitioner { FirstName = "Boris", LastName = "Tonev", CurrentBelt = BeltRank.Brown, Academy = levski };

            var levskiPast = new TrainingSession { DateOfTheTraining = today.AddDays(-7), StartTime = new TimeOnly(18, 30), DurationOfTheTraining = TimeSpan.FromMinutes(90), TrainingType = TypeOfTheTraining.GI, Academy = levski };
            var levskiNext = new TrainingSession { DateOfTheTraining = today.AddDays(2), StartTime = new TimeOnly(18, 30), DurationOfTheTraining = TimeSpan.FromMinutes(90), TrainingType = TypeOfTheTraining.GI, Academy = levski };
            var levskiLater = new TrainingSession { DateOfTheTraining = today.AddDays(9), StartTime = new TimeOnly(19, 0), DurationOfTheTraining = TimeSpan.FromMinutes(60), TrainingType = TypeOfTheTraining.OpenMat, Academy = levski };
            var gftPast = new TrainingSession { DateOfTheTraining = today.AddDays(-3), StartTime = new TimeOnly(19, 0), DurationOfTheTraining = TimeSpan.FromMinutes(75), TrainingType = TypeOfTheTraining.NOGI, Academy = gft };
            var gftNext = new TrainingSession { DateOfTheTraining = today.AddDays(4), StartTime = new TimeOnly(19, 0), DurationOfTheTraining = TimeSpan.FromMinutes(75), TrainingType = TypeOfTheTraining.NOGI, Academy = gft };
            var pitbullNext = new TrainingSession { DateOfTheTraining = today.AddDays(6), StartTime = new TimeOnly(17, 30), DurationOfTheTraining = TimeSpan.FromMinutes(90), TrainingType = TypeOfTheTraining.CompetativeTraining, Academy = pitbull };

            context.Practitioners.AddRange(stefan, georgi, nikola, boris);
            context.TrainingSessions.AddRange(levskiPast, levskiNext, levskiLater, gftPast, gftNext, pitbullNext);

            context.Attendances.AddRange(
                new Attendance { TrainingSession = levskiPast, Practitioner = stefan },
                new Attendance { TrainingSession = levskiPast, Practitioner = boris },
                new Attendance { TrainingSession = gftPast, Practitioner = georgi },
                new Attendance { TrainingSession = pitbullNext, Practitioner = nikola }
            );
            context.SparringSessions.AddRange(
                new SparringSession { SparringPrtnerName = "Boris Tonev", SparringParatnerBelt = BeltRank.Brown, SparringPartnerAcademy = "Levski Fight Club", SparringResult = SparringResult.Lose, TrainingSession = levskiPast, Practitioner = stefan },
                new SparringSession { SparringPrtnerName = "Nikola Mitev", SparringParatnerBelt = BeltRank.Purple, SparringPartnerAcademy = "Pitbull MatSide", SparringResult = SparringResult.Lose, TrainingSession = gftPast, Practitioner = georgi }
            );
            await context.SaveChangesAsync();
        }
    }
}