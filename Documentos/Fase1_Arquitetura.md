# Arquitetura do Código - Jogo das Bolinhas

## 1. Visão Geral da Arquitetura

### 1.1 Padrão Arquitetural: MVC com Razor Pages
- **Model**: Classes que representam o estado do jogo
- **View**: Razor Pages para interface do usuário
- **Controller**: Lógica de controle e manipulação do jogo
- **JavaScript**: Interatividade client-side e animações

### 1.2 Estrutura de Pastas
```
Jogo_Bolinhas/
??? Controllers/
?   ??? HomeController.cs
?   ??? GameController.cs
??? Models/
?   ??? Game/
?   ?   ??? GameState.cs
?   ?   ??? Tube.cs
?   ?   ??? Ball.cs
?   ?   ??? Level.cs
?   ?   ??? Move.cs
?   ??? ViewModels/
?   ?   ??? GameViewModel.cs
?   ?   ??? MenuViewModel.cs
?   ??? Services/
?       ??? GameService.cs
?       ??? LevelService.cs
?       ??? ScoreService.cs
??? Pages/
?   ??? Game/
?   ?   ??? Index.cshtml
?   ?   ??? Instructions.cshtml
?   ?   ??? Settings.cshtml
?   ??? Shared/
?       ??? _Layout.cshtml
?       ??? _GameLayout.cshtml
??? wwwroot/
?   ??? css/
?   ?   ??? game.css
?   ?   ??? animations.css
?   ?   ??? responsive.css
?   ??? js/
?   ?   ??? game.js
?   ?   ??? animations.js
?   ?   ??? audio.js
?   ?   ??? storage.js
?   ??? audio/
?   ?   ??? move.mp3
?   ?   ??? error.mp3
?   ?   ??? victory.mp3
?   ?   ??? click.mp3
?   ??? images/
?       ??? icons/
?       ??? backgrounds/
??? Data/
?   ??? Levels/
?   ?   ??? level_001.json
?   ?   ??? level_002.json
?   ?   ??? ...
?   ??? GameContext.cs
??? Configuration/
    ??? GameSettings.cs
    ??? AudioSettings.cs
```

## 2. Modelos de Dados

### 2.1 Classes Principais

#### Ball.cs
```csharp
public class Ball
{
    public int Id { get; set; }
    public BallColor Color { get; set; }
    public Position Position { get; set; }
    public bool IsSelected { get; set; }
    public DateTime CreatedAt { get; set; }
}

public enum BallColor
{
    Red, Blue, Green, Yellow, Purple, Orange, Pink, Cyan
}

public class Position
{
    public int TubeIndex { get; set; }
    public int Level { get; set; } // 0 = bottom, increasing upwards
}
```

#### Tube.cs
```csharp
public class Tube
{
    public int Id { get; set; }
    public int Capacity { get; set; } = 4;
    public List<Ball> Balls { get; set; } = new();
    public bool IsEmpty => !Balls.Any();
    public bool IsFull => Balls.Count >= Capacity;
    public bool IsComplete => Balls.Count > 0 && 
                             Balls.All(b => b.Color == Balls.First().Color) && 
                             IsFull;
    public Ball? TopBall => Balls.LastOrDefault();
    
    public bool CanAcceptBall(Ball ball)
    {
        return !IsFull && (IsEmpty || TopBall?.Color == ball.Color);
    }
}
```

#### GameState.cs
```csharp
public class GameState
{
    public int GameId { get; set; }
    public int LevelNumber { get; set; }
    public List<Tube> Tubes { get; set; } = new();
    public int MoveCount { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public GameStatus Status { get; set; } = GameStatus.InProgress;
    public Stack<Move> MoveHistory { get; set; } = new();
    public bool IsCompleted => Tubes.Where(t => !t.IsEmpty).All(t => t.IsComplete);
}

public enum GameStatus
{
    NotStarted, InProgress, Completed, Paused
}
```

#### Move.cs
```csharp
public class Move
{
    public int Id { get; set; }
    public int FromTubeId { get; set; }
    public int ToTubeId { get; set; }
    public Ball Ball { get; set; }
    public DateTime Timestamp { get; set; }
    public bool IsUndo { get; set; }
}
```

#### Level.cs
```csharp
public class Level
{
    public int Number { get; set; }
    public string Name { get; set; }
    public int TubeCount { get; set; }
    public int ColorCount { get; set; }
    public int BallsPerColor { get; set; }
    public int EmptyTubes { get; set; }
    public List<TubeConfiguration> InitialConfiguration { get; set; } = new();
    public int MaxMoves { get; set; }
    public TimeSpan? TimeLimit { get; set; }
    public LevelDifficulty Difficulty { get; set; }
}

public enum LevelDifficulty
{
    Easy, Medium, Hard, Expert
}

public class TubeConfiguration
{
    public int TubeIndex { get; set; }
    public List<BallColor> Balls { get; set; } = new(); // Bottom to top
}
```

## 3. Serviços

### 3.1 GameService.cs
```csharp
public interface IGameService
{
    Task<GameState> StartNewGameAsync(int levelNumber);
    Task<GameState> LoadGameAsync(int gameId);
    Task<MoveResult> MakeMoveAsync(int gameId, int fromTubeId, int toTubeId);
    Task<GameState> UndoMoveAsync(int gameId);
    Task<bool> IsValidMoveAsync(int gameId, int fromTubeId, int toTubeId);
    Task SaveGameAsync(GameState gameState);
    Task<GameState> RestartLevelAsync(int gameId);
}

public class MoveResult
{
    public bool IsValid { get; set; }
    public string? ErrorMessage { get; set; }
    public GameState? UpdatedGameState { get; set; }
    public bool IsGameCompleted { get; set; }
}
```

### 3.2 LevelService.cs
```csharp
public interface ILevelService
{
    Task<Level> GetLevelAsync(int levelNumber);
    Task<List<Level>> GetAvailableLevelsAsync();
    Task<GameState> GenerateGameStateFromLevelAsync(Level level);
    Task<bool> IsLevelUnlockedAsync(int levelNumber, string? userId);
}
```

### 3.3 ScoreService.cs
```csharp
public interface IScoreService
{
    Task<PlayerScore> CalculateScoreAsync(GameState completedGame, Level level);
    Task SaveScoreAsync(PlayerScore score);
    Task<List<PlayerScore>> GetLeaderboardAsync(int levelNumber);
    Task<PlayerStats> GetPlayerStatsAsync(string userId);
}

public class PlayerScore
{
    public string PlayerId { get; set; }
    public int LevelNumber { get; set; }
    public int Moves { get; set; }
    public TimeSpan Duration { get; set; }
    public int Points { get; set; }
    public int Stars { get; set; } // 1-3 stars
    public DateTime CompletedAt { get; set; }
}
```

## 4. ViewModels

### 4.1 GameViewModel.cs
```csharp
public class GameViewModel
{
    public GameState GameState { get; set; }
    public Level CurrentLevel { get; set; }
    public bool CanUndo => GameState.MoveHistory.Any();
    public string FormattedTime => 
        (DateTime.Now - GameState.StartTime).ToString(@"mm\:ss");
    public int Progress => 
        (int)((double)CompletedTubes / TotalColorTubes * 100);
    
    private int CompletedTubes => 
        GameState.Tubes.Count(t => t.IsComplete);
    private int TotalColorTubes => 
        GameState.Tubes.Count(t => !t.IsEmpty);
}
```

## 5. Padrões de Design Utilizados

### 5.1 Repository Pattern
- `IGameRepository` para persistência do estado do jogo
- `ILevelRepository` para gerenciamento de níveis

### 5.2 Strategy Pattern
- `IScoreCalculationStrategy` para diferentes métodos de pontuação
- `ILevelGenerationStrategy` para diferentes tipos de níveis

### 5.3 Observer Pattern
- Eventos para notificação de mudanças de estado
- Sistema de achievements/conquistas

### 5.4 Command Pattern
- Implementação de undo/redo através de commands
- Histórico de movimentos

## 6. Configurações e Settings

### 6.1 GameSettings.cs
```csharp
public class GameSettings
{
    public AudioSettings Audio { get; set; } = new();
    public DisplaySettings Display { get; set; } = new();
    public GameplaySettings Gameplay { get; set; } = new();
}

public class AudioSettings
{
    public bool SoundEnabled { get; set; } = true;
    public float Volume { get; set; } = 0.8f;
    public bool MusicEnabled { get; set; } = true;
}

public class GameplaySettings
{
    public bool ShowHints { get; set; } = true;
    public bool TimerEnabled { get; set; } = true;
    public AnimationSpeed AnimationSpeed { get; set; } = AnimationSpeed.Normal;
}
```

## 7. APIs e Endpoints

### 7.1 Game API Endpoints
```
GET  /api/game/{levelNumber}/start     - Iniciar novo jogo
GET  /api/game/{gameId}                - Obter estado do jogo
POST /api/game/{gameId}/move           - Fazer movimento
POST /api/game/{gameId}/undo           - Desfazer movimento
POST /api/game/{gameId}/restart        - Reiniciar nível
POST /api/game/{gameId}/save           - Salvar progresso
```

### 7.2 Level API Endpoints
```
GET /api/levels                        - Listar níveis disponíveis
GET /api/levels/{levelNumber}          - Obter configuração do nível
GET /api/levels/unlocked               - Níveis desbloqueados
```

## 8. Persistência de Dados

### 8.1 Local Storage (Client-side)
- Configurações do usuário
- Progresso do jogo atual
- Histórico de pontuações

### 8.2 Session Storage
- Estado temporário do jogo
- Cache de níveis carregados

### 8.3 Banco de Dados (Futuro)
- Perfis de usuário
- Estatísticas globais
- Leaderboards

## 9. Testes

### 9.1 Estrutura de Testes
```
Tests/
??? Unit/
?   ??? Models/
?   ??? Services/
?   ??? Controllers/
??? Integration/
?   ??? API/
?   ??? Database/
??? E2E/
    ??? GameFlow/
    ??? UI/
```

### 9.2 Casos de Teste Principais
- Validação de movimentos
- Detecção de vitória
- Undo/Redo functionality
- Geração de níveis
- Cálculo de pontuação