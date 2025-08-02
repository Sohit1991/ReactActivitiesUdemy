using System;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers;

public class ActivitiesController(AppDbContext appDbContext) : BaseApiController
{
    // This controller will handle activities-related API requests.
    // Methods for getting, creating, updating, and deleting activities will be added here.
    [HttpGet]
    public async Task<ActionResult<List<Activity>>> GetActivities()
    {
        var activities = await appDbContext.Activities.ToListAsync();
        return Ok(activities);
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<Activity>> GetActivity(string id)
    {
        var activity =await appDbContext.Activities.FindAsync(id);
        if (activity == null)
        {
            return NotFound();
        }
        return Ok(activity);
    }
}
