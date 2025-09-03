using Jogo_Bolinhas.Models.Game;

namespace Jogo_Bolinhas.Models.Services
{
    /// <summary>
    /// Interface para o serviço de pontuação
    /// </summary>
    public interface IScoreService
    {
        /// <summary>
        /// Calcula a pontuação de um jogo completo
        /// </summary>
        Task<PlayerScore> CalculateScoreAsync(GameState completedGame, Level level);
        
        /// <summary>
        /// Salva a pontuação do jogador
        /// </summary>
        Task SaveScoreAsync(PlayerScore score);
        
        /// <summary>
        /// Obtém o leaderboard de um nível
        /// </summary>
        Task<List<PlayerScore>> GetLeaderboardAsync(int levelNumber);
        
        /// <summary>
        /// Obtém estatísticas do jogador
        /// </summary>
        Task<PlayerStats> GetPlayerStatsAsync(string userId);
        
        /// <summary>
        /// Obtém a melhor pontuação do jogador em um nível
        /// </summary>
        Task<PlayerScore?> GetBestScoreAsync(string userId, int levelNumber);
    }

    /// <summary>
    /// Implementação do serviço de pontuação
    /// </summary>
    public class ScoreService : IScoreService
    {
        private readonly ILogger<ScoreService> _logger;
        private readonly List<PlayerScore> _scores = new();

        public ScoreService(ILogger<ScoreService> logger)
        {
            _logger = logger;
        }

        public async Task<PlayerScore> CalculateScoreAsync(GameState completedGame, Level level)
        {
            await Task.CompletedTask; // Simular operação assíncrona

            if (!completedGame.IsCompleted)
            {
                throw new ArgumentException("Jogo não foi completado");
            }

            var score = new PlayerScore
            {
                PlayerId = "anonymous", // Por enquanto usuário anônimo
                LevelNumber = completedGame.LevelNumber,
                Moves = completedGame.MoveCount,
                Duration = completedGame.ElapsedTime,
                CompletedAt = DateTime.Now
            };

            // Calcular pontos base
            var basePoints = 1000;
            
            // Bônus por eficiência (menos movimentos)
            var optimalMoves = CalculateOptimalMoves(level);
            var efficiencyBonus = Math.Max(0, (optimalMoves * 2 - completedGame.MoveCount) * 10);
            
            // Bônus por velocidade (menos tempo)
            var timeBonus = Math.Max(0, (300 - (int)completedGame.ElapsedTime.TotalSeconds) * 2);
            
            // Multiplicador por dificuldade
            var difficultyMultiplier = level.Difficulty switch
            {
                LevelDifficulty.Easy => 1.0,
                LevelDifficulty.Medium => 1.5,
                LevelDifficulty.Hard => 2.0,
                LevelDifficulty.Expert => 3.0,
                _ => 1.0
            };

            score.Points = (int)((basePoints + efficiencyBonus + timeBonus) * difficultyMultiplier);

            // Calcular estrelas (1-3)
            score.Stars = CalculateStars(completedGame, level);

            _logger.LogInformation(
                "Pontuação calculada - Nível: {Level}, Movimentos: {Moves}, Tempo: {Time}, Pontos: {Points}, Estrelas: {Stars}",
                score.LevelNumber, score.Moves, score.Duration, score.Points, score.Stars);

            return score;
        }

        public async Task SaveScoreAsync(PlayerScore score)
        {
            await Task.CompletedTask; // Simular operação assíncrona

            // Verificar se já existe uma pontuação melhor
            var existingScore = _scores.FirstOrDefault(s => 
                s.PlayerId == score.PlayerId && s.LevelNumber == score.LevelNumber);

            if (existingScore != null)
            {
                // Manter apenas a melhor pontuação
                if (score.Points > existingScore.Points || 
                    (score.Points == existingScore.Points && score.Stars > existingScore.Stars))
                {
                    _scores.Remove(existingScore);
                    _scores.Add(score);
                    _logger.LogInformation("Nova melhor pontuação salva para nível {Level}", score.LevelNumber);
                }
            }
            else
            {
                _scores.Add(score);
                _logger.LogInformation("Primeira pontuação salva para nível {Level}", score.LevelNumber);
            }
        }

        public async Task<List<PlayerScore>> GetLeaderboardAsync(int levelNumber)
        {
            await Task.CompletedTask; // Simular operação assíncrona

            return _scores
                .Where(s => s.LevelNumber == levelNumber)
                .OrderByDescending(s => s.Points)
                .ThenByDescending(s => s.Stars)
                .ThenBy(s => s.Moves)
                .ThenBy(s => s.Duration)
                .Take(10)
                .ToList();
        }

        public async Task<PlayerStats> GetPlayerStatsAsync(string userId)
        {
            await Task.CompletedTask; // Simular operação assíncrona

            var playerScores = _scores.Where(s => s.PlayerId == userId).ToList();

            var stats = new PlayerStats
            {
                PlayerId = userId,
                TotalGamesPlayed = playerScores.Count,
                LevelsCompleted = playerScores.Select(s => s.LevelNumber).Distinct().Count(),
                TotalPoints = playerScores.Sum(s => s.Points),
                TotalStars = playerScores.Sum(s => s.Stars),
                AverageMovesPerLevel = playerScores.Any() ? playerScores.Average(s => s.Moves) : 0,
                TotalPlayTime = TimeSpan.FromTicks(playerScores.Sum(s => s.Duration.Ticks)),
                BestLevel = playerScores.Any() ? playerScores.Max(s => s.LevelNumber) : 0,
                LastPlayedAt = playerScores.Any() ? playerScores.Max(s => s.CompletedAt) : null
            };

            return stats;
        }

        public async Task<PlayerScore?> GetBestScoreAsync(string userId, int levelNumber)
        {
            await Task.CompletedTask; // Simular operação assíncrona

            return _scores
                .Where(s => s.PlayerId == userId && s.LevelNumber == levelNumber)
                .OrderByDescending(s => s.Points)
                .ThenByDescending(s => s.Stars)
                .FirstOrDefault();
        }

        /// <summary>
        /// Calcula o número ótimo de movimentos para um nível
        /// </summary>
        private int CalculateOptimalMoves(Level level)
        {
            // Fórmula simples: número de cores * 2 (aproximação)
            return level.ColorCount * level.BallsPerColor / 2;
        }

        /// <summary>
        /// Calcula o número de estrelas baseado na performance
        /// </summary>
        private int CalculateStars(GameState completedGame, Level level)
        {
            var optimalMoves = CalculateOptimalMoves(level);
            var moveRatio = (double)completedGame.MoveCount / optimalMoves;
            var timeInSeconds = completedGame.ElapsedTime.TotalSeconds;

            // 3 estrelas: muito eficiente
            if (moveRatio <= 1.2 && timeInSeconds <= 180)
                return 3;

            // 2 estrelas: boa performance
            if (moveRatio <= 1.8 && timeInSeconds <= 300)
                return 2;

            // 1 estrela: completou o nível
            return 1;
        }
    }

    /// <summary>
    /// Pontuação de um jogador
    /// </summary>
    public class PlayerScore
    {
        public string PlayerId { get; set; } = string.Empty;
        
        public int LevelNumber { get; set; }
        
        public int Moves { get; set; }
        
        public TimeSpan Duration { get; set; }
        
        public int Points { get; set; }
        
        public int Stars { get; set; } // 1-3 estrelas
        
        public DateTime CompletedAt { get; set; }

        /// <summary>
        /// Tempo formatado para exibição
        /// </summary>
        public string FormattedTime => Duration.ToString(@"mm\:ss");

        /// <summary>
        /// Classificação baseada nas estrelas
        /// </summary>
        public string Rating => Stars switch
        {
            3 => "Excelente",
            2 => "Bom",
            1 => "Completo",
            _ => "Incompleto"
        };
    }

    /// <summary>
    /// Estatísticas do jogador
    /// </summary>
    public class PlayerStats
    {
        public string PlayerId { get; set; } = string.Empty;
        
        public int TotalGamesPlayed { get; set; }
        
        public int LevelsCompleted { get; set; }
        
        public int TotalPoints { get; set; }
        
        public int TotalStars { get; set; }
        
        public double AverageMovesPerLevel { get; set; }
        
        public TimeSpan TotalPlayTime { get; set; }
        
        public int BestLevel { get; set; }
        
        public DateTime? LastPlayedAt { get; set; }

        /// <summary>
        /// Média de estrelas por nível
        /// </summary>
        public double AverageStars => LevelsCompleted > 0 ? (double)TotalStars / LevelsCompleted : 0;

        /// <summary>
        /// Tempo médio por nível
        /// </summary>
        public TimeSpan AverageTimePerLevel => LevelsCompleted > 0 
            ? TimeSpan.FromTicks(TotalPlayTime.Ticks / LevelsCompleted) 
            : TimeSpan.Zero;
    }
}