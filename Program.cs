using ClinicManagementSystem.Repositories;
using ClinicManagementSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// Add MVC support
builder.Services.AddControllersWithViews();

// Register repositories (ADO.NET implementation)
builder.Services.AddScoped<IPatientRepository, PatientRepositoryImpl>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepositoryImpl>();
builder.Services.AddScoped<IMembershipRepository, MembershipRepositoryImpl>();

// Register services (ADO.NET implementation)
builder.Services.AddScoped<IPatientService, PatientServiceImpl>();
builder.Services.AddScoped<IAppointmentService, AppointmentServiceImpl>();
builder.Services.AddScoped<IMembershipService, MembershipServiceImpl>();
builder.Services.AddScoped<IReceptionistService, ReceptionistServiceImpl>(); // << add this

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=RecepModal}/{action=Index}/{id?}");

app.Run();
