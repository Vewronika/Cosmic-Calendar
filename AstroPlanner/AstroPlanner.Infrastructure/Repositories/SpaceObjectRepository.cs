using AstroPlanner.Application.Interfaces.Repositories;
using AstroPlanner.Domain;
using Microsoft.EntityFrameworkCore;

namespace AstroPlanner.Infrastructure.Repositories
{
    public class SpaceObjectRepository : ISpaceObjectRepository
    {
        private readonly AstroPlannerDbContext _context;

        public SpaceObjectRepository(AstroPlannerDbContext context)
        {
            _context = context;
        }


        public async Task<SpaceObject?> GetSpaceObjectByTypeAsync(ObjectTypes type, CancellationToken cancellationToken = default)
        {
             SpaceObject? spaceObject = await _context.SpaceObjects.FirstOrDefaultAsync(s => s.ObjectType == type, cancellationToken);

            return spaceObject;
        }
    }
}
