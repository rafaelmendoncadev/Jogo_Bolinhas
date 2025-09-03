using Jogo_Bolinhas.Models.Game;

namespace Jogo_Bolinhas.Models.Services
{
    /// <summary>
    /// Interface para o serviço principal do jogo
    /// </summary>
    public interface IGameService
    {
        /// <summary>
        /// Inicia um novo jogo
        /// </summary>
        Task<GameState> StartNewGameAsync(int levelNumber);
        
        /// <summary>
        /// Carrega um jogo existente
        /// </summary>
        Task<GameState?> LoadGameAsync(int gameId);
        
        /// <summary>
        /// Executa um movimento
        /// </summary>
        Task<MoveResult> MakeMoveAsync(int gameId, int fromTubeId, int toTubeId);
        
        /// <summary>
        /// Desfaz o último movimento
        /// </summary>
        Task<GameState?> UndoMoveAsync(int gameId);
        
        /// <summary>
        /// Verifica se um movimento é válido
        /// </summary>
        Task<bool> IsValidMoveAsync(int gameId, int fromTubeId, int toTubeId);
        
        /// <summary>
        /// Salva o estado do jogo
        /// </summary>
        Task SaveGameAsync(GameState gameState);
        
        /// <summary>
        /// Reinicia o nível atual
        /// </summary>
        Task<GameState> RestartLevelAsync(int gameId);
        
        /// <summary>
        /// Pausa o jogo
        /// </summary>
        Task<GameState?> PauseGameAsync(int gameId);
        
        /// <summary>
        /// Resume o jogo
        /// </summary>
        Task<GameState?> ResumeGameAsync(int gameId);
        
        /// <summary>
        /// Obtém dica para o próximo movimento
        /// </summary>
        Task<(int fromTube, int toTube)?> GetHintAsync(int gameId);
    }

    /// <summary>
    /// Implementação do serviço principal do jogo
    /// </summary>
    public class GameService : IGameService
    {
        private readonly ILevelService _levelService;
        private readonly Dictionary<int, GameState> _games = new();
        private readonly ILogger<GameService> _logger;

        public GameService(ILevelService levelService, ILogger<GameService> logger)
        {
            _levelService = levelService;
            _logger = logger;
        }

        public async Task<GameState> StartNewGameAsync(int levelNumber)
        {
            try
            {
                _logger.LogInformation("Iniciando novo jogo - Nível {LevelNumber}", levelNumber);

                var level = await _levelService.GetLevelAsync(levelNumber);
                if (level == null)
                {
                    throw new ArgumentException($"Nível {levelNumber} não encontrado");
                }

                var gameState = await _levelService.GenerateGameStateFromLevelAsync(level);
                
                // Armazenar o jogo na memória
                _games[gameState.GameId] = gameState;

                _logger.LogInformation("Jogo {GameId} iniciado com sucesso", gameState.GameId);
                
                return gameState;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao iniciar novo jogo - Nível {LevelNumber}", levelNumber);
                throw;
            }
        }

        public async Task<GameState?> LoadGameAsync(int gameId)
        {
            await Task.CompletedTask; // Simular operação assíncrona
            
            if (_games.TryGetValue(gameId, out var gameState))
            {
                _logger.LogInformation("Jogo {GameId} carregado", gameId);
                return gameState;
            }

            _logger.LogWarning("Jogo {GameId} não encontrado", gameId);
            return null;
        }

        public async Task<MoveResult> MakeMoveAsync(int gameId, int fromTubeId, int toTubeId)
        {
            try
            {
                var gameState = await LoadGameAsync(gameId);
                if (gameState == null)
                {
                    return MoveResult.Invalid("Jogo não encontrado");
                }

                if (gameState.Status != GameStatus.InProgress)
                {
                    return MoveResult.Invalid("Jogo não está em progresso");
                }

                // Validar movimento
                var validation = ValidateMove(gameState, fromTubeId, toTubeId);
                if (!validation.isValid)
                {
                    _logger.LogWarning("Movimento inválido: {Error}", validation.error);
                    return MoveResult.Invalid(validation.error);
                }

                // Executar movimento
                var fromTube = gameState.Tubes.FirstOrDefault(t => t.Id == fromTubeId);
                var toTube = gameState.Tubes.FirstOrDefault(t => t.Id == toTubeId);

                if (fromTube == null || toTube == null)
                {
                    return MoveResult.Invalid("Tubo não encontrado");
                }

                var ball = fromTube.RemoveTopBall();
                if (ball == null)
                {
                    return MoveResult.Invalid("Não há bolinha para mover");
                }

                toTube.AddBall(ball);

                // Registrar movimento
                var move = new Move(fromTubeId, toTubeId, ball);
                gameState.AddMoveToHistory(move);
                gameState.MoveCount++;

                // Verificar se tubo foi completado
                var isTubeCompleted = toTube.IsComplete;
                var completedTubeId = isTubeCompleted ? toTubeId : -1;

                // Verificar vitória
                var isGameCompleted = gameState.CheckVictory();

                _logger.LogInformation("Movimento executado: {Move}", move);

                if (isGameCompleted)
                {
                    _logger.LogInformation("Jogo {GameId} completado!", gameId);
                }

                return MoveResult.Valid(gameState, isGameCompleted, completedTubeId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao executar movimento no jogo {GameId}", gameId);
                return MoveResult.Invalid("Erro interno ao executar movimento");
            }
        }

        public async Task<GameState?> UndoMoveAsync(int gameId)
        {
            try
            {
                var gameState = await LoadGameAsync(gameId);
                if (gameState == null || !gameState.CanUndo)
                {
                    return null;
                }

                var lastMove = gameState.MoveHistory.Pop();
                
                // Reverter o movimento
                var fromTube = gameState.Tubes.FirstOrDefault(t => t.Id == lastMove.ToTubeId);
                var toTube = gameState.Tubes.FirstOrDefault(t => t.Id == lastMove.FromTubeId);

                if (fromTube != null && toTube != null)
                {
                    var ball = fromTube.RemoveTopBall();
                    if (ball != null)
                    {
                        toTube.AddBall(ball);
                        gameState.MoveCount--;
                        
                        // Se o jogo estava completo, voltar para progresso
                        if (gameState.Status == GameStatus.Completed)
                        {
                            gameState.Status = GameStatus.InProgress;
                            gameState.EndTime = null;
                        }

                        _logger.LogInformation("Movimento desfeito no jogo {GameId}", gameId);
                    }
                }

                return gameState;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao desfazer movimento no jogo {GameId}", gameId);
                return null;
            }
        }

        public async Task<bool> IsValidMoveAsync(int gameId, int fromTubeId, int toTubeId)
        {
            var gameState = await LoadGameAsync(gameId);
            if (gameState == null) return false;

            return ValidateMove(gameState, fromTubeId, toTubeId).isValid;
        }

        public async Task SaveGameAsync(GameState gameState)
        {
            await Task.CompletedTask; // Simular operação assíncrona
            
            _games[gameState.GameId] = gameState;
            _logger.LogInformation("Jogo {GameId} salvo", gameState.GameId);
        }

        public async Task<GameState> RestartLevelAsync(int gameId)
        {
            var gameState = await LoadGameAsync(gameId);
            if (gameState == null)
            {
                throw new ArgumentException("Jogo não encontrado");
            }

            // Reiniciar com o mesmo nível
            return await StartNewGameAsync(gameState.LevelNumber);
        }

        public async Task<GameState?> PauseGameAsync(int gameId)
        {
            var gameState = await LoadGameAsync(gameId);
            if (gameState != null)
            {
                gameState.Pause();
                _logger.LogInformation("Jogo {GameId} pausado", gameId);
            }
            return gameState;
        }

        public async Task<GameState?> ResumeGameAsync(int gameId)
        {
            var gameState = await LoadGameAsync(gameId);
            if (gameState != null)
            {
                gameState.Resume();
                _logger.LogInformation("Jogo {GameId} resumido", gameId);
            }
            return gameState;
        }

        public async Task<(int fromTube, int toTube)?> GetHintAsync(int gameId)
        {
            var gameState = await LoadGameAsync(gameId);
            if (gameState == null) return null;

            // Algoritmo simples de dica: procurar movimento que complete um tubo
            for (int fromId = 0; fromId < gameState.Tubes.Count; fromId++)
            {
                var fromTube = gameState.Tubes[fromId];
                if (fromTube.IsEmpty) continue;

                var topBall = fromTube.TopBall;
                if (topBall == null) continue;

                for (int toId = 0; toId < gameState.Tubes.Count; toId++)
                {
                    if (fromId == toId) continue;

                    var toTube = gameState.Tubes[toId];
                    if (!toTube.CanAcceptBall(topBall)) continue;

                    // Priorizar movimentos que completam tubos
                    if (toTube.IsEmpty || (toTube.TopBall?.Color == topBall.Color && 
                        toTube.Balls.Count(b => b.Color == topBall.Color) == toTube.Capacity - 1))
                    {
                        return (fromTube.Id, toTube.Id);
                    }
                }
            }

            // Se não encontrou movimento que completa, retornar qualquer movimento válido
            for (int fromId = 0; fromId < gameState.Tubes.Count; fromId++)
            {
                var fromTube = gameState.Tubes[fromId];
                if (fromTube.IsEmpty) continue;

                var topBall = fromTube.TopBall;
                if (topBall == null) continue;

                for (int toId = 0; toId < gameState.Tubes.Count; toId++)
                {
                    if (fromId == toId) continue;

                    var toTube = gameState.Tubes[toId];
                    if (toTube.CanAcceptBall(topBall))
                    {
                        return (fromTube.Id, toTube.Id);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Valida se um movimento é válido
        /// </summary>
        private (bool isValid, string error) ValidateMove(GameState gameState, int fromTubeId, int toTubeId)
        {
            if (fromTubeId == toTubeId)
            {
                return (false, "Não é possível mover para o mesmo tubo");
            }

            var fromTube = gameState.Tubes.FirstOrDefault(t => t.Id == fromTubeId);
            var toTube = gameState.Tubes.FirstOrDefault(t => t.Id == toTubeId);

            if (fromTube == null)
            {
                return (false, "Tubo de origem não encontrado");
            }

            if (toTube == null)
            {
                return (false, "Tubo de destino não encontrado");
            }

            if (fromTube.IsEmpty)
            {
                return (false, "Tubo de origem está vazio");
            }

            if (toTube.IsFull)
            {
                return (false, "Tubo de destino está cheio");
            }

            var topBall = fromTube.TopBall;
            if (topBall == null)
            {
                return (false, "Não há bolinha para mover");
            }

            if (!toTube.CanAcceptBall(topBall))
            {
                return (false, "Cores incompatíveis");
            }

            return (true, string.Empty);
        }
    }
}