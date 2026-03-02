using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CustomerTicketAPI.DatabaseConnection;
using CustomerTicketAPI.Models;
using CustomerTicketAPI.Queries;
using Microsoft.AspNetCore.Http;

namespace CustomerTicketAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController(AppDbContext context) : ControllerBase
{
    // GET: api/tickets
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IResult> GetTickets()
    {
        // var tickets = await context.CustSupportTickets
        //     .AsNoTracking() // Performance boost for read-only ops
        //     .ToListAsync();

        var tickets = await context.CustSupportTickets
                    .FromSqlRaw(SqlQueries.AllTicketsViewQuery)
                    .ToListAsync();

        return TypedResults.Ok(tickets);
    }

    // GET: api/tickets/active
    [HttpGet("active")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IResult> GetActiveTickets()
    {
        var tickets = await context.CustSupportTickets
                    .FromSqlRaw(SqlQueries.ActiveTicketsViewQuery)
                    .ToListAsync();

        return TypedResults.Ok(tickets);
    }

    // GET: api/tickets/closed
    [HttpGet("closed")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IResult> GetClosedTickets()
    {
        var tickets = await context.CustSupportTickets
                    .FromSqlRaw(SqlQueries.ClosedTicketsViewQuery)
                    .ToListAsync();

        return TypedResults.Ok(tickets);
    }

    // GET: api/tickets/resolved
    [HttpGet("resolved")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IResult> GetResolvedTickets()
    {
        var tickets = await context.CustSupportTickets
                    .FromSqlRaw(SqlQueries.ResolvedTicketsViewQuery)
                    .ToListAsync();

        return TypedResults.Ok(tickets);
    }

    // GET: api/tickets/5
    // [HttpGet("{id}")]
    // public async Task<IResult> GetTicket(int id)
    // {
    //     var ticket = await context.CustSupportTickets.FindAsync(id);

    //     return ticket is not null
    //         ? TypedResults.Ok(ticket)
    //         : TypedResults.NotFound();
    // }

    // POST: api/tickets
    // [HttpPost]
    // public async Task<IResult> CreateTicket(CustSupportTicket ticket)
    // {
    //     context.CustSupportTickets.Add(ticket);
    //     await context.SaveChangesAsync();

    //     return TypedResults.CreatedAtRoute(ticket, nameof(GetTicket), new { id = ticket.TicketId });
    // }

    // PUT: api/tickets/5 (Optimized for .NET 10)
    // [HttpPut("{id}")]
    // public async Task<IResult> UpdateTicket(int id, CustSupportTicket ticket)
    // {
    //     var rowsAffected = await context.CustSupportTickets
    //         .Where(t => t.TicketId == id)
    //         .ExecuteUpdateAsync(setters => setters
    //             .SetProperty(t => t.Status, ticket.Status) // Example: update specific fields
    //             .SetProperty(t => t.Description, ticket.Description));

    //     return rowsAffected == 0 ? TypedResults.NotFound() : TypedResults.NoContent();
    // }

    // DELETE: api/tickets/5 (Optimized for .NET 10)
    // [HttpDelete("{id}")]
    // public async Task<IResult> DeleteTicket(int id)
    // {
    //     var rowsAffected = await context.CustSupportTickets
    //         .Where(t => t.TicketId == id)
    //         .ExecuteDeleteAsync();

    //     return rowsAffected == 0 ? TypedResults.NotFound() : TypedResults.NoContent();
    // }
}