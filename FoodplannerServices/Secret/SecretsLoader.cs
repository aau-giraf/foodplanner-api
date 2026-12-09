using Infisical.Sdk;
using Infisical.Sdk.Model;
using Microsoft.Extensions.Configuration;
using FoodplannerServices.ExternalApi;
using FoodplannerModels.Account;

namespace FoodplannerServices.Secret;

public class SecretsLoader : ISecretLoader
{
    private readonly IConfiguration _localConfiguration;
    private readonly string _clientId;
    private readonly string _clientSecret;
    private bool _authenticated;

    private record Configuration(string environmentSlug, string workspaceId, InfisicalClient Client);
    private readonly Configuration _configuration;
    private readonly bool _isTesting;

    /// Method <c>Configure</c> initialises the SecretsLoader. It reads from appsettings.{environment}.json,
    /// but will fall back to environment variables. <br />
    /// Run this before reading secrets.
    public SecretsLoader(IConfiguration config, string environment)
    {
        _localConfiguration = config;
        _isTesting = environment == "Testing";

        var clientId = config.GetValue<string>("Infisical:ClientId") ?? Environment.GetEnvironmentVariable("CLIENT_ID");
        var clientSecret = config.GetValue<string>("Infisical:ClientSecret") ?? Environment.GetEnvironmentVariable("CLIENT_SECRET");
        var workspaceId = config.GetValue<string>("Infisical:Workspace") ?? Environment.GetEnvironmentVariable("WORKSPACE");

        if (string.IsNullOrWhiteSpace(clientId) || 
            string.IsNullOrWhiteSpace(clientSecret) || 
            string.IsNullOrWhiteSpace(workspaceId))
        {
            throw new ApplicationException("Missing environment variables");
        }

        _clientId = clientId;
        _clientSecret = clientSecret;

        var settings = new InfisicalSdkSettingsBuilder().Build();
        var client = new InfisicalClient(settings);

        _configuration = new Configuration(MapEnvironmentToSlug(environment), workspaceId, client);
    }

    // Gets a secret from Infisical. If an overwrite value is found in the local configuration, it will be returned instead.
    public string GetSecret(string secretName, string path = "/")
    {
        if (_configuration == null)
        {
            throw new ApplicationException($"Unable to load secret: {secretName}. SecretsLoader must be configured before usage");
        }

        var overwriteValue = _localConfiguration.GetValue<string>($"Infisical:{secretName}");

        if (overwriteValue != null)
        {
            return overwriteValue;
        }

        // Prevent tests from retrieving secrets from Infisical
        if (_isTesting)
        {
            throw new InvalidOperationException(
                $"Missing test configuration for secret: {secretName}");
        }

        if (!_authenticated)
        {
            _configuration.Client
                .Auth()
                .UniversalAuth()
                .LoginAsync(_clientId, _clientSecret)
                .GetAwaiter()
                .GetResult();

            _authenticated = true;
        }

        var getSecretOptions = new GetSecretOptions
        {
            SecretPath = path,
            SecretName = secretName,
            ProjectId = _configuration.workspaceId,
            EnvironmentSlug = _configuration.environmentSlug,
        };

        return _configuration.Client.Secrets()
            .GetAsync(getSecretOptions)
            .GetAwaiter()
            .GetResult()
            .SecretValue;
    }

    // Maps the environment name to a slug used in Infisical.
    private string MapEnvironmentToSlug(string environment) => environment switch
    {
        "Development" => "dev",
        "Staging" => "staging",
        "Production" => "prod",
        _ => environment
    };
}