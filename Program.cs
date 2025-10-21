using ClinicManagementSystem.Repositories;
using ClinicManagementSystem.Repositories.Implementations;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Implementations;
using ClinicManagementSystem.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add Configuration for DB Connection
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

// Register Repositories
builder.Services.AddScoped<IPatientRepository, PatientRepositoryImpl>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepositoryImpl>();
builder.Services.AddScoped<IMembershipRepository, MembershipRepositoryImpl>();
builder.Services.AddScoped<IReceptionistRepository, ReceptionistRepositoryImpl>();

// Register Services
builder.Services.AddScoped<IPatientService, PatientServiceImpl>();
builder.Services.AddScoped<IAppointmentService, AppointmentServiceImpl>();
builder.Services.AddScoped<IMembershipService, MembershipServiceImpl>();
builder.Services.AddScoped<IReceptionistService, ReceptionistServiceImpl>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=RecepModal}/{action=Index}/{id?}");

app.Run();
