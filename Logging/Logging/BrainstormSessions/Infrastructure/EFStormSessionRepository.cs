using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BrainstormSessions.Core.Interfaces;
using BrainstormSessions.Core.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrainstormSessions.Infrastructure
{
    public class EFStormSessionRepository : IBrainstormSessionRepository
    {
        private readonly AppDbContext _dbContext;
        private readonly ILogger<EFStormSessionRepository> _logger;

        public EFStormSessionRepository(AppDbContext dbContext, ILogger<EFStormSessionRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<BrainstormSession> GetByIdAsync(int id)
        {
            _logger.LogDebug("Retrieving brainstorm session with ID: {SessionId}", id);
            
            try
            {
                var session = await _dbContext.BrainstormSessions
                    .Include(s => s.Ideas)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (session != null)
                {
                    _logger.LogInformation("Successfully retrieved session: {SessionName} (ID: {SessionId}) with {IdeaCount} ideas", 
                        session.Name, session.Id, session.Ideas?.Count ?? 0);
                }
                else
                {
                    _logger.LogWarning("Session not found with ID: {SessionId}", id);
                }

                return session;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving session with ID: {SessionId}", id);
                throw;
            }
        }

        public async Task<List<BrainstormSession>> ListAsync()
        {
            _logger.LogDebug("Retrieving all brainstorm sessions");
            
            try
            {
                var sessions = await _dbContext.BrainstormSessions
                    .Include(s => s.Ideas)
                    .OrderByDescending(s => s.DateCreated)
                    .ToListAsync();

                _logger.LogInformation("Successfully retrieved {SessionCount} brainstorm sessions", sessions.Count);
                return sessions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving session list");
                throw;
            }
        }

        public async Task AddAsync(BrainstormSession session)
        {
            _logger.LogDebug("Adding new brainstorm session: {SessionName}", session?.Name);
            
            try
            {
                _dbContext.BrainstormSessions.Add(session);
                await _dbContext.SaveChangesAsync();
                
                _logger.LogInformation("Successfully added new brainstorm session: {SessionName} with ID: {SessionId}", 
                    session.Name, session.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding session: {SessionName}", session?.Name);
                throw;
            }
        }

        public async Task UpdateAsync(BrainstormSession session)
        {
            _logger.LogDebug("Updating brainstorm session: {SessionName} (ID: {SessionId})", session?.Name, session?.Id);
            
            try
            {
                _dbContext.Entry(session).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
                
                _logger.LogInformation("Successfully updated brainstorm session: {SessionName} (ID: {SessionId})", 
                    session.Name, session.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating session: {SessionName} (ID: {SessionId})", 
                    session?.Name, session?.Id);
                throw;
            }
        }
    }
}
