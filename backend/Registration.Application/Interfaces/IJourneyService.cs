using Registration.Application.DTOs;
using Registration.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Registration.Application.Services
{
    public interface IJourneyService
    {
        Task<IEnumerable<Journey>> GetAllJourneysAsync();
        Task<Journey?> GetJourneyByIdAsync(int journeyId);
        Task<Journey> AddJourneyAsync(JourneyDTO journeyDto);
        Task<Journey?> UpdateJourneyAsync(int journeyId, JourneyDTO journeyDto);
        Task<bool> DeleteJourneyAsync(int journeyId);
    }
} 