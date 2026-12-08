using System;
using System.Globalization;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ECommerce.API.Authorization;

public class MinimumAgeHandler(TimeProvider time) : AuthorizationHandler<MinimumAgeRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MinimumAgeRequirement requirement)
    {
        var claim = context.User.FindFirst(JwtRegisteredClaimNames.Birthdate)?.Value;
        if (DateOnly.TryParseExact(claim, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var birthDate))
        {
            var today = DateOnly.FromDateTime(time.GetLocalNow().DateTime);
            if (calculateAge(birthDate, today) >= requirement.MinimumAge)
            {
                context.Succeed(requirement);
            }
        }
        return Task.CompletedTask;
    }

    private int calculateAge(DateOnly birthDate, DateOnly today)
    {
        var age = today.Year - birthDate.Year;
        if (birthDate.AddYears(age) > today)
        {
            age--;
        }
        return age;
    }
}
