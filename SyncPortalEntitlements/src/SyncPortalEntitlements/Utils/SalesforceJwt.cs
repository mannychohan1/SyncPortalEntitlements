using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

namespace SyncPortalEntitlements.Utils
{
    public static class SalesforceJwt
    {
            
        private static RSA? _rsa;
        private static string? _loadedPem;
        private static readonly object _lock = new();
            
        public static string CreateAssertion(
            string consumerKey,
            string integrationUsername,
            string aud,
            string privateKeyPem)
        { 

            // Ensure RSA stays alive and is not disposed.
            // Re-load only if PEM changed (handy if you rotate the secret).
            lock (_lock)
            {
                if (_rsa == null || !string.Equals(_loadedPem, privateKeyPem, StringComparison.Ordinal))
                {
                    _rsa?.Dispose(); // dispose old one only when replacing
                    _rsa = RSA.Create();
                    _rsa.ImportFromPem(privateKeyPem.ToCharArray());
                    _loadedPem = privateKeyPem;
                }
            }

            var now = DateTimeOffset.UtcNow;
            var exp = now.AddMinutes(3);

            // Disable signature provider caching to avoid stale/disposed providers.
            var cryptoFactory = new CryptoProviderFactory { CacheSignatureProviders = false };

            var key = new RsaSecurityKey(_rsa!)
            {
                CryptoProviderFactory = cryptoFactory
            };

            var creds = new SigningCredentials(key, SecurityAlgorithms.RsaSha256)
            {
                CryptoProviderFactory = cryptoFactory
            };

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Iss, consumerKey),
                new Claim(JwtRegisteredClaimNames.Sub, integrationUsername),
                new Claim(JwtRegisteredClaimNames.Aud, aud.TrimEnd('/')),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
            };

            var token = new JwtSecurityToken(
                claims: claims,
                notBefore: now.UtcDateTime,
                expires: exp.UtcDateTime,
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}