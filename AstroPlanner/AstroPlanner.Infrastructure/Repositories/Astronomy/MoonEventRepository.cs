using AstroPlanner.Application.Interfaces.Repositories.Astronomy;
using AstroPlanner.Application.Services;
using AstroPlanner.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Infrastructure.Repositories.Astronomy
{
    public class MoonEventRepository : IMoonEventRepository
    {
        private readonly AstroPlannerDbContext _context;
        public MoonEventRepository(AstroPlannerDbContext context)
        {
            _context = context;
        }
        public async Task AddMoonEventAsync(Event e)
        {
            await _context.Events.AddAsync(e);
        }

        public async Task<Event?> GetMoonEventById(ulong id) //add check for event type moon
        {
            return await _context.Events.SingleOrDefaultAsync(e => e.EventId == id);
        }
    }
}
