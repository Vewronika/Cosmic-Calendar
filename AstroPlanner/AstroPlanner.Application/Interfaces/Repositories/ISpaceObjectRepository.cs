using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.Interfaces.Repositories
{
    public interface ISpaceObjectRepository
    {
        Task<SpaceObject?> GetSpaceObjectByTypeAsync(ObjectTypes type, CancellationToken cancellationToken = default);
    }
}
