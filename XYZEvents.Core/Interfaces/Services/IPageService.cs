using XYZEvents.Core.DTOs;
using XYZEvents.Core.DTOs.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XYZEvents.Core.Interfaces.Services
{
    public interface IPageService : IGenericService<PageReadDto>
    {
        Task<PageReadDto?> GetBySlugAsync(string slug);
    }
}
