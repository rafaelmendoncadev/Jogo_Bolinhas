using Jogo_Bolinhas.Models.Game;
using Jogo_Bolinhas.Models.Services;

namespace Jogo_Bolinhas.Models.ViewModels
{
    /// <summary>
    /// ViewModel para a tela principal do jogo
    /// </summary>
    public class GameViewModel
    {
        public GameState GameState { get; set; } = new();
        
        public Level? CurrentLevel { get; set; }
        
        public PlayerScore? BestScore { get; set; }

        /// <summary>
        /// Indica se pode desfazer movimento
        /// </summary>
        public bool CanUndo => GameState.CanUndo;

        /// <summary>
        /// Tempo formatado para exibição
        /// </summary>
        public string FormattedTime
        {
            get
            {
                var elapsed = GameState.ElapsedTime;
                return elapsed.ToString(@"mm\:ss");
            }
        }

        /// <summary>
        /// Progresso do jogo em porcentagem
        /// </summary>
        public int Progress => (int)GameState.Progress;

        /// <summary>
        /// Número de tubos completados
        /// </summary>
        public int CompletedTubes => GameState.CompletedTubes;

        /// <summary>
        /// Número total de cores no jogo
        /// </summary>
        public int TotalColors => GameState.TotalColors;

        /// <summary>
        /// Indica se o jogo está pausado
        /// </summary>
        public bool IsPaused => GameState.Status == GameStatus.Paused;

        /// <summary>
        /// Indica se o jogo foi completado
        /// </summary>
        public bool IsCompleted => GameState.IsCompleted;

        /// <summary>
        /// Mensagem de status do jogo
        /// </summary>
        public string StatusMessage => GameState.Status switch
        {
            GameStatus.NotStarted => "Pressione Iniciar para começar",
            GameStatus.InProgress => $"Nível {GameState.LevelNumber} em progresso",
            GameStatus.Paused => "Jogo pausado",
            GameStatus.Completed => "Parabéns! Nível completado!",
            GameStatus.Failed => "Tente novamente",
            _ => ""
        };

        /// <summary>
        /// CSS class para o status
        /// </summary>
        public string StatusClass => GameState.Status switch
        {
            GameStatus.Completed => "status-success",
            GameStatus.Failed => "status-error",
            GameStatus.Paused => "status-warning",
            _ => "status-info"
        };

        /// <summary>
        /// Dados dos tubos em formato JSON para JavaScript
        /// </summary>
        public string TubesJson => System.Text.Json.JsonSerializer.Serialize(
            GameState.Tubes.Select(t => new
            {
                id = t.Id,
                balls = t.Balls.Select(b => new
                {
                    id = b.Id,
                    color = b.Color.ToString().ToLower(),
                    isSelected = b.IsSelected
                }),
                isEmpty = t.IsEmpty,
                isFull = t.IsFull,
                isComplete = t.IsComplete,
                capacity = t.Capacity
            })
        );

        /// <summary>
        /// Configurações do jogo em formato JSON
        /// </summary>
        public string GameConfigJson => System.Text.Json.JsonSerializer.Serialize(new
        {
            gameId = GameState.GameId,
            levelNumber = GameState.LevelNumber,
            canUndo = CanUndo,
            isCompleted = IsCompleted,
            isPaused = IsPaused,
            moveCount = GameState.MoveCount
        });
    }

    /// <summary>
    /// ViewModel para o menu principal
    /// </summary>
    public class MenuViewModel
    {
        public List<Level> AvailableLevels { get; set; } = new();
        
        public PlayerStats? PlayerStats { get; set; }
        
        public int LastPlayedLevel { get; set; } = 1;
        
        public bool HasSavedGame { get; set; }

        /// <summary>
        /// Níveis por dificuldade
        /// </summary>
        public Dictionary<LevelDifficulty, List<Level>> LevelsByDifficulty
        {
            get
            {
                return AvailableLevels
                    .GroupBy(l => l.Difficulty)
                    .ToDictionary(g => g.Key, g => g.ToList());
            }
        }

        /// <summary>
        /// Próximo nível disponível
        /// </summary>
        public int NextAvailableLevel
        {
            get
            {
                var unlockedLevels = AvailableLevels.Where(l => l.IsUnlocked).ToList();
                if (!unlockedLevels.Any()) return 1;
                
                var maxUnlocked = unlockedLevels.Max(l => l.Number);
                return Math.Min(maxUnlocked + 1, AvailableLevels.Max(l => l.Number));
            }
        }
    }

    /// <summary>
    /// ViewModel para seleção de níveis
    /// </summary>
    public class LevelSelectionViewModel
    {
        public List<LevelInfo> Levels { get; set; } = new();
        
        public LevelDifficulty? SelectedDifficulty { get; set; }
        
        public int CurrentPage { get; set; } = 1;
        
        public int LevelsPerPage { get; set; } = 12;

        /// <summary>
        /// Níveis filtrados para a página atual
        /// </summary>
        public List<LevelInfo> FilteredLevels
        {
            get
            {
                var filtered = Levels.AsEnumerable();
                
                if (SelectedDifficulty.HasValue)
                {
                    filtered = filtered.Where(l => l.Level.Difficulty == SelectedDifficulty.Value);
                }
                
                return filtered
                    .Skip((CurrentPage - 1) * LevelsPerPage)
                    .Take(LevelsPerPage)
                    .ToList();
            }
        }

        /// <summary>
        /// Total de páginas
        /// </summary>
        public int TotalPages
        {
            get
            {
                var total = SelectedDifficulty.HasValue
                    ? Levels.Count(l => l.Level.Difficulty == SelectedDifficulty.Value)
                    : Levels.Count;
                    
                return (int)Math.Ceiling((double)total / LevelsPerPage);
            }
        }
    }

    /// <summary>
    /// Informações de um nível para exibição
    /// </summary>
    public class LevelInfo
    {
        public Level Level { get; set; } = new();
        
        public PlayerScore? BestScore { get; set; }
        
        public bool IsUnlocked { get; set; }
        
        public bool IsCompleted => BestScore != null;
        
        public int Stars => BestScore?.Stars ?? 0;
        
        public string DifficultyColor => Level.Difficulty switch
        {
            LevelDifficulty.Easy => "success",
            LevelDifficulty.Medium => "warning",
            LevelDifficulty.Hard => "danger",
            LevelDifficulty.Expert => "dark",
            _ => "secondary"
        };

        public string StatusIcon => IsCompleted switch
        {
            true when Stars == 3 => "???",
            true when Stars == 2 => "??",
            true when Stars == 1 => "?",
            true => "?",
            false when IsUnlocked => "??",
            _ => "??"
        };
    }

    /// <summary>
    /// ViewModel para configurações
    /// </summary>
    public class SettingsViewModel
    {
        public AudioSettings Audio { get; set; } = new();
        
        public DisplaySettings Display { get; set; } = new();
        
        public GameplaySettings Gameplay { get; set; } = new();

        public bool HasChanges { get; set; }
    }

    public class AudioSettings
    {
        public bool SoundEnabled { get; set; } = true;
        
        public int Volume { get; set; } = 80;
        
        public bool MusicEnabled { get; set; } = true;
        
        public int MusicVolume { get; set; } = 30;
    }

    public class DisplaySettings
    {
        public bool AnimationsEnabled { get; set; } = true;
        
        public string Theme { get; set; } = "default";
        
        public bool ReducedMotion { get; set; } = false;
    }

    public class GameplaySettings
    {
        public bool ShowHints { get; set; } = true;
        
        public bool TimerEnabled { get; set; } = true;
        
        public bool AutoSave { get; set; } = true;
        
        public int MaxUndoMoves { get; set; } = 10;
    }

    /// <summary>
    /// ViewModel para tela de vitória
    /// </summary>
    public class VictoryViewModel
    {
        public GameState CompletedGame { get; set; } = new();
        
        public Level CompletedLevel { get; set; } = new();
        
        public PlayerScore Score { get; set; } = new();
        
        public bool IsNewRecord { get; set; }
        
        public bool HasNextLevel { get; set; }
        
        public int NextLevelNumber => CompletedGame.LevelNumber + 1;

        /// <summary>
        /// Mensagem de parabenização baseada nas estrelas
        /// </summary>
        public string CongratulationMessage => Score.Stars switch
        {
            3 => "Perfeito! Execução impecável!",
            2 => "Muito bem! Ótima performance!",
            1 => "Parabéns! Nível completado!",
            _ => "Completado!"
        };

        /// <summary>
        /// Análise da performance
        /// </summary>
        public string PerformanceAnalysis
        {
            get
            {
                var messages = new List<string>();
                
                if (Score.Stars == 3)
                {
                    messages.Add("Movimentos muito eficientes");
                    messages.Add("Tempo excelente");
                }
                else if (Score.Stars == 2)
                {
                    messages.Add("Boa estratégia");
                    messages.Add("Pode melhorar o tempo");
                }
                else
                {
                    messages.Add("Tente usar menos movimentos");
                    messages.Add("Pense na estratégia antes de mover");
                }

                return string.Join(". ", messages) + ".";
            }
        }
    }
}