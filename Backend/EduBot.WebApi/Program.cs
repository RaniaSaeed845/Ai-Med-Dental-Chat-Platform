using EduBot.Application.Data;
using EduBot.Application.Interfaces;
using EduBot.Domain.Entities;
using EduBot.Domain.Interfaces;
using EduBot.Infrastructure.Data;
using EduBot.Infrastructure.Mappings;
using EduBot.Infrastructure.Services;
using EduBot.Infrastructure.Utils;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using EduBot.Application.Interfaces.XRayAnalyzer.Interfaces;
using EduBot.Domain.Services.XRayAnalyzer.Services;

namespace EduBot.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // =====================================
            // =========== CORS ====================
            // =====================================
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins(
                        "https://ai-med-ten.vercel.app", // ✅ Production (Vercel)
                        "http://localhost:4200",         // ✅ Development (Angular local)
                        "https://localhost:4200"
                    )
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
                });
            });

            // =====================================
            // ======== BASIC SERVICES =============
            // =====================================
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.Configure<IISServerOptions>(options =>
            {
                options.MaxRequestBodySize = int.MaxValue;
            });

            builder.Services.Configure<FormOptions>(x =>
            {
                x.MultipartBodyLengthLimit = long.MaxValue;
            });

            // =====================================
            // =========== DATABASE ================
            // =====================================
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

            // =====================================
            // =========== IDENTITY + JWT ==========
            // =====================================
            builder.Services.AddIdentity<ApplicationUser, IdentityRole<int>>()
                            .AddEntityFrameworkStores<ApplicationDbContext>()
                            .AddDefaultTokenProviders();

            var jwtSettingsSection = builder.Configuration.GetSection("JwtSettings");
            builder.Services.Configure<JwtSettings>(jwtSettingsSection);
            var jwtSettings = jwtSettingsSection.Get<JwtSettings>();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings!.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
                };
            });

            builder.Services.AddAuthorization();

            // =====================================
            // ======== EDU-BOT SERVICES ===========
            // =====================================
            builder.Services.AddScoped<IPdfParser, PdfParserService>();
            builder.Services.AddScoped<ITextChunker, SimpleChunker>();
            builder.Services.AddHttpClient<IEmbeddingGenerator, GeminiEmbeddingGenerator>();
            builder.Services.AddScoped<IChunkStorageService, ChunkStorageService>();
            builder.Services.AddScoped<ISemanticSearchService, SemanticSearchService>();
            builder.Services.AddHttpClient<IGptClient, GeminiGptClient>();
            builder.Services.AddScoped<RagEngine>();
            builder.Services.AddScoped<IChatMemoryService, ChatMemoryService>();
            builder.Services.AddScoped<IStudentService, StudentService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IQuizGeneratorService, QuizGeneratorService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IAcademicYearService, AcademicYearService>();
            builder.Services.AddScoped<ISemesterService, SemesterService>();
            builder.Services.AddScoped<ICourseService, CourseService>();
            builder.Services.AddScoped<IStudentManagementService, StudentManagementService>();

            builder.Services.AddAutoMapper(
                typeof(AcademicYearMappingProfile),
                typeof(SemesterMappingProfile),
                typeof(CourseMappingProfile),
                typeof(DoctorMappingProfile)
            );

            // =====================================
            // ======== DENTAL XRAY SERVICES =======
            // =====================================
            builder.Services.AddScoped<IProblemDetectionService, ProblemDetectionService>();
            builder.Services.AddScoped<IToothLocalizationService, ToothLocalizationService>();
            builder.Services.AddScoped<ToothAssociationService>();
            builder.Services.AddScoped<ITreatmentPlanner, GeminiTreatmentPlanner>();
            builder.Services.AddScoped<IDiagnosisClusteringService, ToothBasedClusteringService>();
            builder.Services.AddHttpClient(); // للـ Xray API Calls
            builder.Services.AddLogging(configure => configure.AddConsole());

            // =====================================
            // ========== BUILD APP ================
            // =====================================
            var app = builder.Build();

            // ====== SEED ADMIN ACCOUNT ===========
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
                var context = services.GetRequiredService<ApplicationDbContext>();

                ApplicationDbSeeder.SeedAdminAsync(userManager, roleManager, context).GetAwaiter().GetResult();
            }

            // =====================================
            // ========== MIDDLEWARES ==============
            // =====================================
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            // ✅ CORS policy
            app.UseCors("AllowFrontend");

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
