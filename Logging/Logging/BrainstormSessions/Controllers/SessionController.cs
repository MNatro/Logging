using System.Threading.Tasks;
using BrainstormSessions.Core.Interfaces;
using BrainstormSessions.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BrainstormSessions.Controllers
{
    public class SessionController : Controller
    {
        private readonly IBrainstormSessionRepository _sessionRepository;
        private readonly ILogger<SessionController> _logger;

        public SessionController(IBrainstormSessionRepository sessionRepository, ILogger<SessionController> logger)
        {
            _sessionRepository = sessionRepository;
            _logger = logger;
        }

        public async Task<IActionResult> Index(int? id)
        {
            using var activity = _logger.BeginScope("Operation {Operation}", "GetSessionDetails");
            _logger.LogDebug("Attempting to retrieve session with ID: {SessionId}", id);
            
            if (!id.HasValue)
            {
                _logger.LogWarning("Session ID was not provided, redirecting to Home");
                return RedirectToAction(actionName: nameof(Index),
                    controllerName: "Home");
            }

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                var session = await _sessionRepository.GetByIdAsync(id.Value);
                if (session == null)
                {
                    _logger.LogWarning("Session not found with ID: {SessionId}", id.Value);
                    return Content("Session not found.");
                }

                _logger.LogInformation("Successfully retrieved session: {SessionName} (ID: {SessionId}) in {ElapsedMs}ms", 
                    session.Name, session.Id, stopwatch.ElapsedMilliseconds);

                var viewModel = new StormSessionViewModel()
                {
                    DateCreated = session.DateCreated,
                    Name = session.Name,
                    Id = session.Id
                };

                return View(viewModel);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving session with ID: {SessionId}", id.Value);
                throw;
            }
            finally
            {
                stopwatch.Stop();
            }
        }
    }
}
