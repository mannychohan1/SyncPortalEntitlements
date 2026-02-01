using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;

namespace SyncPortalEntitlements.Utils
{
    public static class SecretLoader
    {
        public static async Task<string> GetSecretAsync(string secretId)
        {
            using var client = new AmazonSecretsManagerClient();

            var response = await client.GetSecretValueAsync(new GetSecretValueRequest
            {
                SecretId = secretId
            });

            return response.SecretString; 
        }  
    }
}