using XYZEvents.Core.DTOs;
using XYZEvents.Core.DTOs.Testimonials;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XYZEvents.Core.Interfaces.Services
{
    public interface ITestimonialService : IGenericService<TestimonialReadDto>
    {
        Task<IEnumerable<TestimonialReadDto>> GetByStatusAsync(string status);
    }
}
