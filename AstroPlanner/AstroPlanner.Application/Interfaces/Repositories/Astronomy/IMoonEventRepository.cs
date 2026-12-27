using AstroPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Application.Interfaces.Repositories.Astronomy
{
    public interface IMoonEventRepository
    {
        Task<Event?> GetMoonEventById(ulong id);
    }
}
