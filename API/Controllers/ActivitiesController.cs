using Domain;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Activities.Queries;

namespace API.Controllers
{
    public class ActivitiesController(IMediator mediator) : ApiController
    {
        [HttpGet]
        public async Task<ActionResult<List<Activity>>> GetActivities()
        {
            return await mediator.Send(new GetActivitiesList.Query());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Activity>> GetActivity(string id)
        {
            return await mediator.Send(new GetActivityDetails.Query { Id = id });
        }
    }
}