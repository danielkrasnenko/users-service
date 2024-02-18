# Users Service

## Getting started

- Create `appsettings.Development.json` file and paste it into `UsersService.Web` project. Then add the following content into it.
```
{
  "Databases": {
    "DefaultDatabaseConnection": "Server=localhost;Port=5432;Database=users_service_db;User Id=postgres;Password=postgres;Include Error Detail=True;"
  },
  "RabbitMq": {
    "Uri": "rabbitmq://localhost:5672",
    "Username": "rabbit",
    "Password": "rabbit"
  },
  "JwtAuth": {
    "AccessTokenExpirationInSeconds": 36000,
    "PublicKeyHexStr": "<GENERATED PUBLIC KEY AND CONVERTED to HEX STRING>",
    "PrivateKeyHexStr": "<GENERATED PRIVATE KEY AND CONVERTED to HEX STRING>"
  },
  "CodeConfirmation": {
    "CodeLifeTimeInSeconds": 300
  },
  "EmailConfirmationCodeSending": {
    "IntervalSendingLimit": 5,
    "LimitIntervalInHours": 24,
    "ShortIntervalInSecondsForResending": 60
  },
  "PhoneNumberConfirmationCodeSending": {
    "IntervalSendingLimit": 5,
    "LimitIntervalInHours": 24,
    "ShortIntervalInSecondsForResending": 60
  },
  "GoogleSettings": {
    "ClientId": "",
    "ClientSecret": "",
    "RedirectUri": ""
  },
  "AppleSettings": {
    "AppId": "",
    "AppSecret": "",
    "RedirectUri": "",
    "Audience": "https://appleid.apple.com",
    "Issuer": "10-character Team ID",
    "IssuedAt": 1,
    "Expires": 2
  },
  "FacebookSettings": {
    "AppId": "",
    "AppSecret": "",
    "RedirectUri": ""
  },
  "Logging": {
    "LogLevel": {
      "Microsoft.Hosting.Lifetime": "Information"
    }
  },
  "Serilog": {
    "Using": [
      "Serilog.Sinks.Console"
    ],
    "MinimumLevel": {
      "Default": "Information"
    },
    "WriteTo": [
      {
        "Name": "Console"
      }
    ]
  }
}
```

## How to launch the app
1. Generate Public and Private keys for JWT
2. Spin up infrastructure by executing **run.infra.cmd**
3. Now you can run the app itself.

## Monitoring

### RabbitMq
Navigate to `http://localhost:15672` to open RabbitMQ dashboard. Use credentials specified in `appsettings.Development.json`.