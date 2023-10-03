using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace UsersService.Web.Controllers;

/// <summary>
/// The base controller for Web API
/// </summary>
[ApiController]
public abstract class ApiController : ControllerBase
{
    protected ApiController(ISender sender)
    {
        Sender = sender;
    }

    protected ISender Sender { get; }
}