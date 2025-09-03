using Microsoft.AspNetCore.Mvc;
using Jogo_Bolinhas.Models.Game;
using Jogo_Bolinhas.Models.Services;
using Jogo_Bolinhas.Models.ViewModels;

namespace Jogo_Bolinhas.Controllers
{
    /// <summary>
    /// Controller principal para o jogo
    /// </summary>
    public class GameController : Controller
    {
        private readonly IGameService _gameService;
        private readonly ILevelService _levelService;
        private readonly IScoreService _scoreService;
        private readonly ILogger<GameController> _logger;

        public GameController(
            IGameService gameService,
            ILevelService levelService,
            IScoreService scoreService,
            ILogger<GameController> logger)
        {
            _gameService = gameService;
            _levelService = levelService;
            _scoreService = scoreService;
            _logger = logger;
        }

        /// <summary>
        /// Página principal do jogo
        /// </summary>
        public async Task<IActionResult> Index(int level = 1)
        {
            try
            {
                var gameState = await _gameService.StartNewGameAsync(level);
                var currentLevel = await _levelService.GetLevelAsync(level);
                var bestScore = await _scoreService.GetBestScoreAsync("anonymous", level);

                var viewModel = new GameViewModel
                {
                    GameState = gameState,
                    CurrentLevel = currentLevel,
                    BestScore = bestScore
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao inicializar jogo - Nível {Level}", level);
                TempData["Error"] = "Erro ao carregar o jogo. Tente novamente.";
                return RedirectToAction("Menu");
            }
        }

        /// <summary>
        /// Menu principal
        /// </summary>
        public async Task<IActionResult> Menu()
        {
            try
            {
                var levels = await _levelService.GetAvailableLevelsAsync();
                var playerStats = await _scoreService.GetPlayerStatsAsync("anonymous");

                var viewModel = new MenuViewModel
                {
                    AvailableLevels = levels,
                    PlayerStats = playerStats,
                    LastPlayedLevel = playerStats.BestLevel > 0 ? playerStats.BestLevel : 1
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar menu");
                return View(new MenuViewModel());
            }
        }

        /// <summary>
        /// Seleção de níveis
        /// </summary>
        public async Task<IActionResult> Levels(LevelDifficulty? difficulty = null, int page = 1)
        {
            try
            {
                var levels = await _levelService.GetAvailableLevelsAsync();
                var levelInfos = new List<LevelInfo>();

                foreach (var level in levels)
                {
                    var bestScore = await _scoreService.GetBestScoreAsync("anonymous", level.Number);
                    var isUnlocked = await _levelService.IsLevelUnlockedAsync(level.Number);
                    
                    levelInfos.Add(new LevelInfo
                    {
                        Level = level,
                        BestScore = bestScore,
                        IsUnlocked = isUnlocked
                    });
                }

                var viewModel = new LevelSelectionViewModel
                {
                    Levels = levelInfos,
                    SelectedDifficulty = difficulty,
                    CurrentPage = page
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao carregar seleção de níveis");
                return View(new LevelSelectionViewModel());
            }
        }

        /// <summary>
        /// Configurações do jogo
        /// </summary>
        public IActionResult Settings()
        {
            // Carregar configurações do localStorage via ViewBag
            ViewBag.LoadSettingsFromStorage = true;
            
            var viewModel = new SettingsViewModel();
            return View(viewModel);
        }

        /// <summary>
        /// Instruções do jogo
        /// </summary>
        public IActionResult Instructions()
        {
            return View();
        }

        #region APIs para JavaScript

        /// <summary>
        /// API: Executar movimento
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Move([FromBody] MoveRequest request)
        {
            try
            {
                var result = await _gameService.MakeMoveAsync(
                    request.GameId, 
                    request.FromTubeId, 
                    request.ToTubeId);

                if (!result.IsValid)
                {
                    return Json(new { success = false, error = result.ErrorMessage });
                }

                var response = new
                {
                    success = true,
                    gameState = new
                    {
                        gameId = result.UpdatedGameState?.GameId,
                        moveCount = result.UpdatedGameState?.MoveCount,
                        isCompleted = result.IsGameCompleted,
                        canUndo = result.UpdatedGameState?.CanUndo ?? false,
                        progress = result.UpdatedGameState?.Progress ?? 0
                    },
                    isTubeCompleted = result.IsTubeCompleted,
                    completedTubeId = result.CompletedTubeId
                };

                return Json(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao executar movimento");
                return Json(new { success = false, error = "Erro interno do servidor" });
            }
        }

        /// <summary>
        /// API: Desfazer movimento
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Undo([FromBody] GameRequest request)
        {
            try
            {
                var gameState = await _gameService.UndoMoveAsync(request.GameId);
                
                if (gameState == null)
                {
                    return Json(new { success = false, error = "Não é possível desfazer" });
                }

                return Json(new
                {
                    success = true,
                    gameState = new
                    {
                        gameId = gameState.GameId,
                        moveCount = gameState.MoveCount,
                        canUndo = gameState.CanUndo,
                        progress = gameState.Progress
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao desfazer movimento");
                return Json(new { success = false, error = "Erro interno do servidor" });
            }
        }

        /// <summary>
        /// API: Reiniciar nível
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Restart([FromBody] GameRequest request)
        {
            try
            {
                var gameState = await _gameService.RestartLevelAsync(request.GameId);
                
                return Json(new
                {
                    success = true,
                    gameState = new
                    {
                        gameId = gameState.GameId,
                        levelNumber = gameState.LevelNumber,
                        moveCount = gameState.MoveCount,
                        canUndo = gameState.CanUndo,
                        progress = gameState.Progress
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao reiniciar jogo");
                return Json(new { success = false, error = "Erro interno do servidor" });
            }
        }

        /// <summary>
        /// API: Obter dica
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Hint([FromBody] GameRequest request)
        {
            try
            {
                var hint = await _gameService.GetHintAsync(request.GameId);
                
                if (hint == null)
                {
                    return Json(new { success = false, error = "Nenhuma dica disponível" });
                }

                return Json(new
                {
                    success = true,
                    hint = new
                    {
                        fromTube = hint.Value.fromTube,
                        toTube = hint.Value.toTube
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter dica");
                return Json(new { success = false, error = "Erro interno do servidor" });
            }
        }

        /// <summary>
        /// API: Pausar jogo
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Pause([FromBody] GameRequest request)
        {
            try
            {
                var gameState = await _gameService.PauseGameAsync(request.GameId);
                
                if (gameState == null)
                {
                    return Json(new { success = false, error = "Jogo não encontrado" });
                }

                return Json(new { success = true, isPaused = gameState.Status == GameStatus.Paused });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao pausar jogo");
                return Json(new { success = false, error = "Erro interno do servidor" });
            }
        }

        /// <summary>
        /// API: Retomar jogo
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Resume([FromBody] GameRequest request)
        {
            try
            {
                var gameState = await _gameService.ResumeGameAsync(request.GameId);
                
                if (gameState == null)
                {
                    return Json(new { success = false, error = "Jogo não encontrado" });
                }

                return Json(new { success = true, isPaused = gameState.Status == GameStatus.Paused });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao retomar jogo");
                return Json(new { success = false, error = "Erro interno do servidor" });
            }
        }

        /// <summary>
        /// API: Finalizar jogo e calcular pontuação
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Complete([FromBody] GameRequest request)
        {
            try
            {
                var gameState = await _gameService.LoadGameAsync(request.GameId);
                if (gameState == null || !gameState.IsCompleted)
                {
                    return Json(new { success = false, error = "Jogo não está completo" });
                }

                var level = await _levelService.GetLevelAsync(gameState.LevelNumber);
                if (level == null)
                {
                    return Json(new { success = false, error = "Nível não encontrado" });
                }

                var score = await _scoreService.CalculateScoreAsync(gameState, level);
                await _scoreService.SaveScoreAsync(score);

                // Desbloquear próximo nível
                await _levelService.UnlockLevelAsync(gameState.LevelNumber + 1);

                var hasNextLevel = await _levelService.GetLevelAsync(gameState.LevelNumber + 1) != null;

                return Json(new
                {
                    success = true,
                    score = new
                    {
                        points = score.Points,
                        stars = score.Stars,
                        moves = score.Moves,
                        time = score.FormattedTime,
                        rating = score.Rating
                    },
                    hasNextLevel = hasNextLevel,
                    nextLevel = gameState.LevelNumber + 1
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao finalizar jogo");
                return Json(new { success = false, error = "Erro interno do servidor" });
            }
        }

        /// <summary>
        /// API: Validar movimento
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ValidateMove([FromBody] MoveRequest request)
        {
            try
            {
                var isValid = await _gameService.IsValidMoveAsync(
                    request.GameId,
                    request.FromTubeId,
                    request.ToTubeId);

                return Json(new { success = true, isValid = isValid });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao validar movimento");
                return Json(new { success = false, error = "Erro interno do servidor" });
            }
        }

        #endregion

        #region Request Models

        public class MoveRequest
        {
            public int GameId { get; set; }
            public int FromTubeId { get; set; }
            public int ToTubeId { get; set; }
        }

        public class GameRequest
        {
            public int GameId { get; set; }
        }

        #endregion
    }
}