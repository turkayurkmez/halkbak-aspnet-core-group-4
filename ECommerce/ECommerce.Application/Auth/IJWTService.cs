using System;
using System.Text;
using ECommerce.Application.Auth;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Application.Auth;


//Kullanıcı login olduğunda ve kayıt olduğunda aynı sonuç dönecek:
public record AuthResponse(string Token, DateTime expires);
public interface IJWTService
{
    AuthResponse CreateToken(AppUser user);
}

public class JwtService : IJWTService
{
    //token'ı kim verdi?
    public const string Issuer = "api.ecommerce"; 
    //kime verdi?
    public const string Audience = "clien.ecommerce";
    //encrypt edilecek ifade:
    public const string SigninKey = "BU-ANAHTAR-ILE-TOKEN-URETECEGIZ-ELBETTE-GERCEK-PROJEDE-BURADA-OLMAZ";

    //son kullanma tarihi üretildikten kaç dakika sonra olacak?
    public const int ExpireDateMinutes = 15;

    private readonly JsonWebTokenHandler Handler = new();

    public AuthResponse CreateToken(AppUser user)
    {
       var now = DateTime.Now;
       var expires = now.AddMinutes(ExpireDateMinutes);

       var descriptor = new SecurityTokenDescriptor
       {
            Issuer = Issuer,
            Audience = Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expires,
            Claims = new Dictionary<string, object>
            {
                ["sub"] = user.Id,
                [JwtRegisteredClaimNames.Email] = user.Email,
                [JwtRegisteredClaimNames.Name] = user.FullName,
                [JwtRegisteredClaimNames.Birthdate] = user.BirthDate.ToString("yyyy-MM-dd"),
                ["role"] = user.Roles
                //["takim"] = user.Team - Örnektir. token body'si içinde kullanıcıya ait rıza alınmış ve sistem tarafından 
                //erişilebilecek bilgiler.

            },
            SigningCredentials = new SigningCredentials( key: new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtService.SigninKey)),
                                                         algorithm:SecurityAlgorithms.HmacSha256)
       };

       var tokenHandler = new JsonWebTokenHandler();

      


       return new AuthResponse(Token: tokenHandler.CreateToken(descriptor),expires: expires );
    }
}