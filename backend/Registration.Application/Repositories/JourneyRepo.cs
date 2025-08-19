using Registration.Application.DTOs;
using Registration.Application.Services;
using Registration.Domain.Entities;
using Registration.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Registration.Application.Repositories
{
    public class JourneyRepo : IJourneyService
    {
        private readonly ApplicationDbContext _context;

        public JourneyRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Journey>> GetAllJourneysAsync()
        {
            return await _context.Journeys.ToListAsync();
        }

        public async Task<Journey?> GetJourneyByIdAsync(int journeyId)
        {
            return await _context.Journeys.FirstOrDefaultAsync(j => j.JourneyId == journeyId);
        }

        public async Task<Journey> AddJourneyAsync(JourneyDTO journeyDto)
        {
            var journey = new Journey
            {
                JourneyId = journeyDto.JourneyId,
                JourneyName = journeyDto.JourneyName,
                JourneyDescription = journeyDto.JourneyDescription,
                Destination = journeyDto.Destination,
                DurationInDays = journeyDto.DurationInDays,
                Budget = journeyDto.Budget
            };

            _context.Journeys.Add(journey);
            await _context.SaveChangesAsync();

            return journey;
        }

        public async Task<Journey?> UpdateJourneyAsync(int journeyId, JourneyDTO journeyDto)
        {
            var existingJourney = await _context.Journeys.FirstOrDefaultAsync(j => j.JourneyId == journeyId);
            if (existingJourney == null) return null;

            existingJourney.JourneyName = journeyDto.JourneyName;
            existingJourney.JourneyDescription = journeyDto.JourneyDescription;
            existingJourney.Destination = journeyDto.Destination;
            existingJourney.DurationInDays = journeyDto.DurationInDays;
            existingJourney.Budget = journeyDto.Budget;

            _context.Journeys.Update(existingJourney);
            await _context.SaveChangesAsync();

            return existingJourney;
        }

        public async Task<bool> DeleteJourneyAsync(int journeyId)
        {
            var journey = await _context.Journeys.FirstOrDefaultAsync(j => j.JourneyId == journeyId);
            if (journey == null) return false;

            _context.Journeys.Remove(journey);
            await _context.SaveChangesAsync();

            return true;
        }
    }
} 