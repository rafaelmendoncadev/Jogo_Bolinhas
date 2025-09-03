using Jogo_Bolinhas.Models.Game;

namespace Jogo_Bolinhas.Models.Services
{
    /// <summary>
    /// Interface para o serviço de níveis
    /// </summary>
    public interface ILevelService
    {
        /// <summary>
        /// Obtém um nível específico
        /// </summary>
        Task<Level?> GetLevelAsync(int levelNumber);
        
        /// <summary>
        /// Obtém todos os níveis disponíveis
        /// </summary>
        Task<List<Level>> GetAvailableLevelsAsync();
        
        /// <summary>
        /// Gera estado do jogo a partir de um nível
        /// </summary>
        Task<GameState> GenerateGameStateFromLevelAsync(Level level);
        
        /// <summary>
        /// Verifica se um nível está desbloqueado
        /// </summary>
        Task<bool> IsLevelUnlockedAsync(int levelNumber, string? userId = null);
        
        /// <summary>
        /// Desbloqueia um nível
        /// </summary>
        Task<bool> UnlockLevelAsync(int levelNumber, string? userId = null);
        
        /// <summary>
        /// Gera configuração aleatória para um nível
        /// </summary>
        Task<Level> GenerateRandomLevelAsync(int levelNumber, LevelDifficulty difficulty);
    }

    /// <summary>
    /// Implementação do serviço de níveis
    /// </summary>
    public class LevelService : ILevelService
    {
        private readonly ILogger<LevelService> _logger;
        private readonly Dictionary<int, Level> _levels = new();
        private readonly HashSet<int> _unlockedLevels = new();

        public LevelService(ILogger<LevelService> logger)
        {
            _logger = logger;
            InitializeDefaultLevels();
        }

        public async Task<Level?> GetLevelAsync(int levelNumber)
        {
            await Task.CompletedTask; // Simular operação assíncrona

            if (_levels.TryGetValue(levelNumber, out var level))
            {
                _logger.LogInformation("Nível {LevelNumber} carregado", levelNumber);
                return level;
            }

            // Se não existe, gerar dinamicamente
            if (levelNumber > 0 && levelNumber <= 100)
            {
                level = await GenerateRandomLevelAsync(levelNumber, GetDifficultyForLevel(levelNumber));
                _levels[levelNumber] = level;
                return level;
            }

            _logger.LogWarning("Nível {LevelNumber} não encontrado", levelNumber);
            return null;
        }

        public async Task<List<Level>> GetAvailableLevelsAsync()
        {
            await Task.CompletedTask; // Simular operação assíncrona

            var levels = new List<Level>();
            
            // Retornar primeiros 50 níveis
            for (int i = 1; i <= 50; i++)
            {
                var level = await GetLevelAsync(i);
                if (level != null)
                {
                    level.IsUnlocked = await IsLevelUnlockedAsync(i);
                    levels.Add(level);
                }
            }

            return levels.OrderBy(l => l.Number).ToList();
        }

        public async Task<GameState> GenerateGameStateFromLevelAsync(Level level)
        {
            await Task.CompletedTask; // Simular operação assíncrona

            var gameState = new GameState(level.Number);
            
            // Criar tubos
            for (int i = 0; i < level.TubeCount; i++)
            {
                var tube = new Tube(i, level.TubeCapacity);
                gameState.Tubes.Add(tube);
            }

            // Se há configuração inicial, usar ela; senão gerar
            var configurations = level.InitialConfiguration.Any() 
                ? level.InitialConfiguration 
                : level.GenerateInitialConfiguration();

            // Aplicar configuração
            foreach (var config in configurations)
            {
                var tube = gameState.Tubes.FirstOrDefault(t => t.Id == config.TubeIndex);
                if (tube != null)
                {
                    foreach (var ballColor in config.Balls)
                    {
                        var ball = new Ball(ballColor);
                        tube.AddBall(ball);
                    }
                }
            }

            _logger.LogInformation("Estado do jogo gerado para nível {LevelNumber}", level.Number);
            
            return gameState;
        }

        public async Task<bool> IsLevelUnlockedAsync(int levelNumber, string? userId = null)
        {
            await Task.CompletedTask; // Simular operação assíncrona

            // Nível 1 sempre desbloqueado
            if (levelNumber == 1) return true;

            // Por enquanto, usar lista simples (futuramente usar banco de dados com userId)
            return _unlockedLevels.Contains(levelNumber);
        }

        public async Task<bool> UnlockLevelAsync(int levelNumber, string? userId = null)
        {
            await Task.CompletedTask; // Simular operação assíncrona

            if (levelNumber > 0 && levelNumber <= 100)
            {
                _unlockedLevels.Add(levelNumber);
                _logger.LogInformation("Nível {LevelNumber} desbloqueado", levelNumber);
                return true;
            }

            return false;
        }

        public async Task<Level> GenerateRandomLevelAsync(int levelNumber, LevelDifficulty difficulty)
        {
            await Task.CompletedTask; // Simular operação assíncrona

            var level = new Level(levelNumber)
            {
                Difficulty = difficulty,
                Description = $"Nível {levelNumber} - {difficulty}"
            };

            // Definir parâmetros baseado na dificuldade
            switch (difficulty)
            {
                case LevelDifficulty.Easy:
                    level.TubeCount = new Random().Next(4, 6);
                    level.ColorCount = new Random().Next(2, 4);
                    level.BallsPerColor = 4;
                    level.EmptyTubes = 2;
                    level.MaxMoves = 25;
                    break;

                case LevelDifficulty.Medium:
                    level.TubeCount = new Random().Next(5, 7);
                    level.ColorCount = new Random().Next(3, 5);
                    level.BallsPerColor = 4;
                    level.EmptyTubes = 2;
                    level.MaxMoves = 35;
                    break;

                case LevelDifficulty.Hard:
                    level.TubeCount = new Random().Next(6, 8);
                    level.ColorCount = new Random().Next(4, 6);
                    level.BallsPerColor = 4;
                    level.EmptyTubes = 2;
                    level.MaxMoves = 45;
                    break;

                case LevelDifficulty.Expert:
                    level.TubeCount = new Random().Next(7, 9);
                    level.ColorCount = new Random().Next(5, 7);
                    level.BallsPerColor = 4;
                    level.EmptyTubes = 2;
                    level.MaxMoves = 60;
                    break;
            }

            // Gerar configuração inicial
            level.GenerateInitialConfiguration();

            _logger.LogInformation("Nível aleatório {LevelNumber} gerado - {Difficulty}", levelNumber, difficulty);

            return level;
        }

        /// <summary>
        /// Inicializa níveis padrão
        /// </summary>
        private void InitializeDefaultLevels()
        {
            // Nível 1 - Tutorial
            var level1 = new Level(1)
            {
                Name = "Primeiro Passo",
                Description = "Aprenda o básico do jogo",
                TubeCount = 4,
                ColorCount = 2,
                BallsPerColor = 4,
                EmptyTubes = 2,
                MaxMoves = 15,
                Difficulty = LevelDifficulty.Easy,
                Colors = new List<BallColor> { BallColor.Red, BallColor.Blue }
            };

            // Configuração manual para o tutorial
            level1.InitialConfiguration = new List<TubeConfiguration>
            {
                new(0, BallColor.Red, BallColor.Blue, BallColor.Red, BallColor.Blue),
                new(1, BallColor.Blue, BallColor.Red, BallColor.Blue, BallColor.Red),
                new(2), // Vazio
                new(3)  // Vazio
            };

            _levels[1] = level1;
            _unlockedLevels.Add(1);

            // Nível 2
            var level2 = new Level(2)
            {
                Name = "Três Cores",
                Description = "Agora com mais desafio",
                TubeCount = 5,
                ColorCount = 3,
                BallsPerColor = 4,
                EmptyTubes = 2,
                MaxMoves = 20,
                Difficulty = LevelDifficulty.Easy,
                Colors = new List<BallColor> { BallColor.Red, BallColor.Blue, BallColor.Green }
            };

            level2.GenerateInitialConfiguration();
            _levels[2] = level2;

            // Nível 3
            var level3 = new Level(3)
            {
                Name = "Aquecimento",
                Description = "Preparando para o próximo nível",
                TubeCount = 6,
                ColorCount = 3,
                BallsPerColor = 4,
                EmptyTubes = 3,
                MaxMoves = 25,
                Difficulty = LevelDifficulty.Easy,
                Colors = new List<BallColor> { BallColor.Red, BallColor.Blue, BallColor.Yellow }
            };

            level3.GenerateInitialConfiguration();
            _levels[3] = level3;

            _logger.LogInformation("Níveis padrão inicializados");
        }

        /// <summary>
        /// Determina a dificuldade baseada no número do nível
        /// </summary>
        private LevelDifficulty GetDifficultyForLevel(int levelNumber)
        {
            return levelNumber switch
            {
                <= 10 => LevelDifficulty.Easy,
                <= 25 => LevelDifficulty.Medium,
                <= 50 => LevelDifficulty.Hard,
                _ => LevelDifficulty.Expert
            };
        }
    }
}