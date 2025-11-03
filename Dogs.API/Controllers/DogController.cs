using Dogs.BLL.Command;
using Dogs.BLL.Dtos;
using Dogs.BLL.Query;
using Dogs.DAL.Parameters;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Dogs_Api.Controllers;

[ApiController]
[EnableRateLimiting("DefaultPolicy")]
[Route("api/[controller]")]
public class DogController : ControllerBase
{
    private IMediator _mediator;

    public DogController(IMediator mediatR)
    {
        _mediator = mediatR;
    }

    [HttpPost]
    public async Task<IActionResult> CreateDog([FromBody] CreateDogDto dto)
    {
        var result = await _mediator.Send( new CreateDogCommand(dto));

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetSortedDogs([FromQuery] QueryParameters parameters)
    {
        var result = await _mediator.Send(new GetOrderedDogsQuery(parameters));

        return Ok(result);
    }
    
}