using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace lab4_SignalR
{
    [ApiController]
    [Route("api/[controller]")]
    public class UploadController : ControllerBase
    {
        private readonly IHubContext<ProgressHub> _hubContext;

        public UploadController(IHubContext<ProgressHub> hubContext)
        {
            _hubContext = hubContext;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile([FromForm] IFormFile file, [FromForm] string connectionId)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Файл не выбран");

            if (string.IsNullOrEmpty(connectionId))
                return BadRequest("Не указан ConnectionId");
            var cts = new CancellationTokenSource();
            ProgressHub.CtsStorage[connectionId] = cts;

            try
            {
                using var stream = file.OpenReadStream();
                await ProcessFileAsync(connectionId, cts.Token);
                return Ok(new { message = "Обработка успешно завершена" });
            }
            catch (OperationCanceledException)
            {
                return StatusCode(499, "Обработка была отменена пользователем");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка при обработке: {ex.Message}");
            }
            finally
            {
                if (ProgressHub.CtsStorage.TryRemove(connectionId, out var oldCts))
                {
                    oldCts.Dispose();
                }
            }
        }

        private async Task ProcessFileAsync(string connectionId, CancellationToken cancellationToken)
        {
            int totalSteps = 100;

            for (int i = 0; i <= totalSteps; i += 5)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await _hubContext.Clients.Client(connectionId).SendAsync("ReceiveProgress", i, cancellationToken);
                await Task.Delay(300, cancellationToken);
            }
        }
    }
}
