using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using BrainstormSessions.Core.Interfaces;
using BrainstormSessions.Core.Model;
using BrainstormSessions.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BrainstormSessions.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBrainstormSessionRepository _sessionRepository;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IBrainstormSessionRepository sessionRepository, ILogger<HomeController> logger)
        {
            _sessionRepository = sessionRepository;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            _logger.LogDebug("Starting to retrieve session list");
            
            try
            {
                var sessionList = await _sessionRepository.ListAsync();
                _logger.LogInformation("Successfully retrieved {SessionCount} sessions", sessionList.Count());

                var model = sessionList.Select(session => new StormSessionViewModel()
                {
                    Id = session.Id,
                    DateCreated = session.DateCreated,
                    Name = session.Name,
                    IdeaCount = session.Ideas.Count
                });

                _logger.LogDebug("Successfully mapped sessions to view models");
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving session list");
                throw;
            }
        }

        public class NewSessionModel
        {
            [Required]
            public string SessionName { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> Index(NewSessionModel model)
        {
            _logger.LogDebug("Attempting to create new session with name: {SessionName}", model?.SessionName);
            
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Model validation failed for new session creation. Errors: {Errors}", 
                    string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    var newSession = new BrainstormSession()
                    {
                        DateCreated = DateTimeOffset.Now,
                        Name = model.SessionName
                    };
                    
                    await _sessionRepository.AddAsync(newSession);
                    _logger.LogInformation("Successfully created new brainstorm session: {SessionName} with ID: {SessionId}", 
                        model.SessionName, newSession.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to create new brainstorm session: {SessionName}", model.SessionName);
                    throw;
                }
            }

            return RedirectToAction(actionName: nameof(Index));
        }
    }
}
