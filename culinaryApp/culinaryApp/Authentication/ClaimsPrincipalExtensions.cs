using System.Security.Claims;

namespace culinaryApp.Authentication
{
    public static class ClaimsPrincipalExtensions
    {
        /// <summary>Id of the signed-in user, read from the login token.</summary>
        public static int GetId(this ClaimsPrincipal user)
        {
            return int.Parse(user.Claims.First(x => x.Type == "id").Value);
        }
    }
}
