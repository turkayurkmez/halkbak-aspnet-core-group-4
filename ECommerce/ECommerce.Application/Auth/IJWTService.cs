using System;
using ECommerce.Application.Auth;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ECommerce.Application.Auth;


public record AuthResponse(string Token, DateTime expires);
public interface IJWTService
{
    AuthResponse CreateToken(AppUser user);
}

public class JwtService : IJWTService
{
    public const string Issuer = "api.ecommerce";
    public const string Audience = "clien.ecommerce";

    public const string SigninKey = "BU-ANAHTAR-ILE-TOKEN-URETECEGIZ-ELBETTE-GERCEK-PROJEDE-BURADA-OLMAZ";

    public const int ExpireDateMinutes = 15;

    private readonly JsonWebTokenHandler Handler = new();

    public AuthResponse CreateToken(AppUser user)
    {
        throw new NotImplementedException();
    }
}