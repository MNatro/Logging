using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BrainstormSessions.ClientModels;
using BrainstormSessions.Core.Interfaces;
using BrainstormSessions.Core.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BrainstormSessions.Api
{
    public class IdeasController : ControllerBase
    {
        private readonly IBrainstormSessionRepository _sessionRepository;
        private readonly ILogger<IdeasController> _logger;

        public IdeasController(IBrainstormSessionRepository sessionRepository, ILogger<IdeasController> logger)
        {
            _sessionRepository = sessionRepository;
            _logger = logger;
        }

        #region snippet_ForSessionAndCreate
        [HttpGet("forsession/{sessionId}")]
        public async Task<IActionResult> ForSession(int sessionId)
        {
            _logger.LogDebug("Retrieving ideas for session ID: {SessionId}", sessionId);
            
            try
            {
                var session = await _sessionRepository.GetByIdAsync(sessionId);
                if (session == null)
                {
                    _logger.LogWarning("Session not found with ID: {SessionId}", sessionId);
                    return NotFound(sessionId);
                }

                var result = session.Ideas.Select(idea => new IdeaDTO()
                {
                    Id = idea.Id,
                    Name = idea.Name,
                    Description = idea.Description,
                    DateCreated = idea.DateCreated
                }).ToList();

                _logger.LogInformation("Successfully retrieved {IdeaCount} ideas for session {SessionId}", 
                    result.Count, sessionId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving ideas for session {SessionId}", sessionId);
                throw;
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody]NewIdeaModel model)
        {
            _logger.LogDebug("Attempting to create new idea for session {SessionId}: {IdeaName}", 
                model?.SessionId, model?.Name);
            
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Model validation failed for idea creation. SessionId: {SessionId}, Errors: {Errors}",
                    model?.SessionId, string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                return BadRequest(ModelState);
            }

            try
            {
                var session = await _sessionRepository.GetByIdAsync(model.SessionId);
                if (session == null)
                {
                    _logger.LogWarning("Session not found for idea creation. SessionId: {SessionId}", model.SessionId);
                    return NotFound(model.SessionId);
                }

                var idea = new Idea()
                {
                    DateCreated = DateTimeOffset.Now,
                    Description = model.Description,
                    Name = model.Name
                };
                session.AddIdea(idea);

                await _sessionRepository.UpdateAsync(session);
                
                _logger.LogInformation("Successfully created idea '{IdeaName}' for session {SessionId}", 
                    model.Name, model.SessionId);

                return Ok(session);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating idea for session {SessionId}", model?.SessionId);
                throw;
            }
        }
        #endregion

        #region snippet_ForSessionActionResult
        [HttpGet("forsessionactionresult/{sessionId}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<List<IdeaDTO>>> ForSessionActionResult(int sessionId)
        {
            _logger.LogDebug("Retrieving ideas (ActionResult) for session ID: {SessionId}", sessionId);
            
            try
            {
                var session = await _sessionRepository.GetByIdAsync(sessionId);

                if (session == null)
                {
                    _logger.LogWarning("Session not found (ActionResult) with ID: {SessionId}", sessionId);
                    return NotFound(sessionId);
                }

                var result = session.Ideas.Select(idea => new IdeaDTO()
                {
                    Id = idea.Id,
                    Name = idea.Name,
                    Description = idea.Description,
                    DateCreated = idea.DateCreated
                }).ToList();

                _logger.LogInformation("Successfully retrieved {IdeaCount} ideas (ActionResult) for session {SessionId}", 
                    result.Count, sessionId);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving ideas (ActionResult) for session {SessionId}", sessionId);
                throw;
            }
        }
        #endregion

        #region snippet_CreateActionResult
        [HttpPost("createactionresult")]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<BrainstormSession>> CreateActionResult([FromBody]NewIdeaModel model)
        {
            _logger.LogDebug("Attempting to create new idea (ActionResult) for session {SessionId}: {IdeaName}", 
                model?.SessionId, model?.Name);
            
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Model validation failed for idea creation (ActionResult). SessionId: {SessionId}, Errors: {Errors}",
                    model?.SessionId, string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                return BadRequest(ModelState);
            }

            try
            {
                var session = await _sessionRepository.GetByIdAsync(model.SessionId);

                if (session == null)
                {
                    _logger.LogWarning("Session not found for idea creation (ActionResult). SessionId: {SessionId}", model.SessionId);
                    return NotFound(model.SessionId);
                }

                var idea = new Idea()
                {
                    DateCreated = DateTimeOffset.Now,
                    Description = model.Description,
                    Name = model.Name
                };
                session.AddIdea(idea);

                await _sessionRepository.UpdateAsync(session);
                
                _logger.LogInformation("Successfully created idea (ActionResult) '{IdeaName}' for session {SessionId}", 
                    model.Name, model.SessionId);

                return CreatedAtAction(nameof(CreateActionResult), new { id = session.Id }, session);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating idea (ActionResult) for session {SessionId}", model?.SessionId);
                throw;
            }
        }
        #endregion
    }
}
