using EnvelopeTracker.Web.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EnvelopeTracker.Web.Data;

public static class DemoSeeder
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope=services.CreateScope(); var db=scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(); await db.Database.MigrateAsync();
        var roles=scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(); foreach(var role in new[]{"Operator","Manager","Administrator"}) if(!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new(role));
        var users=scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        await User(users,"operator@demo.local","Demo!Operator27","Operator"); await User(users,"manager@demo.local","Demo!Manager27","Manager","Operator"); await User(users,"admin@demo.local","Demo!Admin27","Administrator","Manager","Operator");
        if(await db.Drivers.AnyAsync()) return;
        var now=DateTime.UtcNow; var names=new[]{"Amara Okafor","Noah Tremblay","Priya Shah","Mateo Rossi","Lina Chen","Owen McCarthy","Fatima Zahra","Ethan Park","Sofia Martins","Caleb Brown","Maya Singh","Lucas Nguyen","Nadia Hassan","Jack Wilson","Elena Popov","Marcus Green","Ava Johnson","Samir Patel","Chloe Martin","Daniel Kim"};
        var drivers=names.Select((n,i)=>new Driver{BadgeNumber=$"{482100+i:000000}",DisplayName=n,IsActive=i<18,CreatedAtUtc=now.AddDays(-60),UpdatedAtUtc=now}).ToList(); db.Drivers.AddRange(drivers); await db.SaveChangesAsync();
        var zone=TimeZoneInfo.FindSystemTimeZoneById(OperatingSystem.IsWindows()?"Eastern Standard Time":"America/Toronto"); var today=DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(now,zone));
        var samples=new[]{(0,EnvelopeStatus.Printed,today),(1,EnvelopeStatus.Generated,today),(2,EnvelopeStatus.Received,today),(3,EnvelopeStatus.Cancelled,today),(4,EnvelopeStatus.Printed,today.AddDays(-1))};
        foreach(var (i,status,date) in samples){var stamp=now.AddHours(-(i+1));var e=new CashEnvelope{PublicReference=$"CE-{date:yyyyMMdd}-{new[]{"7K4M9Q","8N5R2W","3D7V9X","6T4K8P","9W2H5M"}[i]}",DriverId=drivers[i].Id,BusinessDate=date,Status=status,GeneratedAtUtc=stamp,PrintCount=status==EnvelopeStatus.Generated?0:1,PrintedAtUtc=status==EnvelopeStatus.Generated?null:stamp.AddMinutes(2),ReceivedAtUtc=status==EnvelopeStatus.Received?stamp.AddMinutes(20):null,CancelledAtUtc=status==EnvelopeStatus.Cancelled?stamp.AddMinutes(10):null,CancellationReason=status==EnvelopeStatus.Cancelled?"Demonstration cancellation":null};db.CashEnvelopes.Add(e);}
        await db.SaveChangesAsync();
    }
    static async Task User(UserManager<ApplicationUser> manager,string email,string password,params string[] roles){var user=await manager.FindByEmailAsync(email);if(user is null){user=new(){UserName=email,Email=email,EmailConfirmed=true};var result=await manager.CreateAsync(user,password);if(!result.Succeeded)throw new InvalidOperationException(string.Join("; ",result.Errors.Select(x=>x.Description)));}foreach(var role in roles)if(!await manager.IsInRoleAsync(user,role))await manager.AddToRoleAsync(user,role);}
}
