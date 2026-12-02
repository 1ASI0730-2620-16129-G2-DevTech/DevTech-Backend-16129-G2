using DevTech.CustomerManagement.Application.CommandServices;
using DevTech.CustomerManagement.Application.QueryServices;
using DevTech.CustomerManagement.Domain.Model.Commands;
using DevTech.CustomerManagement.Domain.Model.Errors;
using DevTech.CustomerManagement.Domain.Model.Queries;
using DevTech.CustomerManagement.Interfaces.REST.Resources;
using DevTech.CustomerManagement.Interfaces.REST.Transform;
using DevTech.Shared.Domain.Model.Errors;
using Microsoft.AspNetCore.Mvc;

namespace DevTech.CustomerManagement.Interfaces.REST.Controllers;

[ApiController]
[Route("api/v1/customers")]
[Tags("Customers")]
public class CustomersController(
    ICustomerCommandService commands,
    ICustomerQueryService queries) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var customers = await queries.Handle(new GetAllCustomersQuery());
        return Ok(customers.Select(customer => customer.ToResource()));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var customer = await queries.Handle(new GetCustomerByIdQuery(id));

        if (customer is null)
            return Failure(CustomerManagementErrors.CustomerNotFoundWithId(id));

        return Ok(customer.ToResource());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerResource resource)
    {
        CreateCustomerCommand command;

        try
        {
            command = resource.ToCommand();
        }
        catch (ArgumentException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid customer data",
                detail: exception.Message);
        }

        var result = await commands.Handle(command);

        return result.Match<IActionResult>(
            customer => CreatedAtAction(
                nameof(GetById),
                new { id = customer.Id.Value },
                customer.ToResource()),
            Failure);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateProfile(
        Guid id,
        [FromBody] UpdateCustomerProfileResource resource)
    {
        var result = await commands.Handle(resource.ToCommand(id));

        return result.Match<IActionResult>(
            customer => Ok(customer.ToResource()),
            Failure);
    }

    private IActionResult Failure(Error error)
    {
        var statusCode = error.Type switch
        {
            EErrorType.Validation => StatusCodes.Status400BadRequest,
            EErrorType.NotFound => StatusCodes.Status404NotFound,
            EErrorType.Conflict => StatusCodes.Status409Conflict,
            EErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            EErrorType.Forbidden => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError
        };

        return Problem(
            statusCode: statusCode,
            title: error.Code,
            detail: error.Message);
    }
}