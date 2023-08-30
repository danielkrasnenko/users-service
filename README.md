# Users Service




## Getting started

- Create `appsettings.Development.json` file and paste it into `UsersService.Web` project. Then add the following content into it.
```
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=5432;Database=users_service_db;User Id=welbrium;"
  },
  "RabbitMq": {
    "Uri": "rabbitmq://localhost:5672"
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
      "Serilog.Sinks.Console",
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

- Initialize user secrets for storing sensitive data outside of app config.
  - Run `dotnet user-secrets init'`
- Add JWT, DB and RabbitMQ secrets.
  - Run `dotnet user-secrets set 'JwtAuth:Secret' ')ga%>_@L?^=1KB*)8i;$/+gMOA'Er7dO9jUla5J-cN:i_1:R>Ey/'d3F,Ou^}'` to set JWT secret.
  - Run `dotent user-secrets set 'DatabasePassword' 'YOUR_LOCAL_DB_PASSWORD'` to set DB password.
  - Run `dotent user-secrets set 'RabbitMq:Username' 'welbrium'` to set RabbitMQ username.
  - Run `dotent user-secrets set 'RabbitMq:Password' 'YOUR_LOCAL_RABBITMQ_PASSWORD'` to set RabbitMQ password.
- Spin up PostgreSQL in Docker by running `docker run -d --rm --name postgresql -p 5432:5432 -e "POSTGRES_USER=welbrium" -e "POSTGRES_PASSWORD=<YOUR_LOCAL_DB_PASSWORD>" postgres:15`.
No need to do than if your apps share the same database server and you already got it up and running.
- Spin up RabbitMQ in Docker by running `docker run -d --rm --name rabbit --hostname rabbitmq -p 5672:5672 -p 15672:15672 -e "RABBITMQ_DEFAULT_USER=welbrium" -e "RABBITMQ_DEFAULT_PASS=<YOUR_LOCAL_RABBITMQ_PASSWORD>" rabbitmq:3-management`
- And now you can run the app itself


## Monitoring

### RabbitMq
Navigate to `http://localhost:15672` to open RabbitMQ dashboard. Use credentials added to user secrets.