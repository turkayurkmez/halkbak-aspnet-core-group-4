using System;
using Microsoft.AspNetCore.Authorization;

namespace ECommerce.API.Authorization;

public record MinimumAgeRequirement(int MinimumAge) : IAuthorizationRequirement; 

