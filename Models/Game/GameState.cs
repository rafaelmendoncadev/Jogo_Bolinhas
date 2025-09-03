using System.ComponentModel.DataAnnotations;

namespace Jogo_Bolinhas.Models.Game
{
    /// <summary>
    /// Estado atual do jogo
    /// </summary>
    public class GameState
    {
        public int GameId { get; set; }
        
        [Range(1, 1000)]
        public int LevelNumber { get; set; }
        
        public List<Tube> Tubes { get; set; } = new();
        
        public int MoveCount { get; set; }
        
        public DateTime StartTime { get; set; } = DateTime.Now;
        
        public DateTime? EndTime { get; set; }
        
        public GameStatus Status { get; set; } = GameStatus.InProgress;
        
        public Stack<Move> MoveHistory { get; set; } = new();

        /// <summary>
        /// Máximo de movimentos permitidos para desfazer
        /// </summary>
        public int MaxUndoMoves { get; set; } = 10;

        /// <summary>
        /// Tempo decorrido desde o início
        /// </summary>
        public TimeSpan ElapsedTime => EndTime?.Subtract(StartTime) ?? DateTime.Now.Subtract(StartTime);

        /// <summary>
        /// Indica se o jogo foi completado
        /// </summary>
        public bool IsCompleted => Status == GameStatus.Completed && 
                                  Tubes.Where(t => !t.IsEmpty).All(t => t.IsComplete);

        /// <summary>
        /// Indica se pode desfazer movimento
        /// </summary>
        public bool CanUndo => MoveHistory.Count > 0 && Status == GameStatus.InProgress;

        /// <summary>
        /// Número de tubos completados
        /// </summary>
        public int CompletedTubes => Tubes.Count(t => t.IsComplete);

        /// <summary>
        /// Número total de cores diferentes no jogo
        /// </summary>
        public int TotalColors => Tubes.SelectMany(t => t.Balls).Select(b => b.Color).Distinct().Count();

        /// <summary>
        /// Progresso do jogo em porcentagem
        /// </summary>
        public double Progress
        {
            get
            {
                var totalColorTubes = TotalColors;
                if (totalColorTubes == 0) return 100.0;
                return (double)CompletedTubes / totalColorTubes * 100.0;
            }
        }

        public GameState()
        {
            GameId = new Random().Next(100000, 999999);
        }

        public GameState(int levelNumber) : this()
        {
            LevelNumber = levelNumber;
        }

        /// <summary>
        /// Adiciona um movimento ao histórico
        /// </summary>
        /// <param name="move">Movimento a ser adicionado</param>
        public void AddMoveToHistory(Move move)
        {
            MoveHistory.Push(move);
            
            // Limitar histórico ao máximo permitido
            while (MoveHistory.Count > MaxUndoMoves)
            {
                var moves = MoveHistory.ToArray();
                MoveHistory.Clear();
                for (int i = moves.Length - MaxUndoMoves; i < moves.Length; i++)
                {
                    MoveHistory.Push(moves[i]);
                }
            }
        }

        /// <summary>
        /// Verifica se o jogo foi vencido
        /// </summary>
        /// <returns>True se todas as condições de vitória foram atendidas</returns>
        public bool CheckVictory()
        {
            // Deve haver pelo menos um tubo com bolinhas
            var tubesWithBalls = Tubes.Where(t => !t.IsEmpty).ToList();
            if (!tubesWithBalls.Any()) return false;

            // Todos os tubos com bolinhas devem estar completos
            var isVictory = tubesWithBalls.All(t => t.IsComplete);
            
            if (isVictory && Status == GameStatus.InProgress)
            {
                Status = GameStatus.Completed;
                EndTime = DateTime.Now;
            }

            return isVictory;
        }

        /// <summary>
        /// Reinicia o jogo mantendo a configuração do nível
        /// </summary>
        public void Restart()
        {
            MoveCount = 0;
            StartTime = DateTime.Now;
            EndTime = null;
            Status = GameStatus.InProgress;
            MoveHistory.Clear();
            
            // Limpar seleções
            foreach (var tube in Tubes)
            {
                foreach (var ball in tube.Balls)
                {
                    ball.IsSelected = false;
                }
            }
        }

        /// <summary>
        /// Pausa o jogo
        /// </summary>
        public void Pause()
        {
            if (Status == GameStatus.InProgress)
            {
                Status = GameStatus.Paused;
            }
        }

        /// <summary>
        /// Resume o jogo
        /// </summary>
        public void Resume()
        {
            if (Status == GameStatus.Paused)
            {
                Status = GameStatus.InProgress;
            }
        }

        /// <summary>
        /// Cria uma cópia do estado do jogo
        /// </summary>
        /// <returns>Nova instância com os mesmos dados</returns>
        public GameState Clone()
        {
            var clone = new GameState(LevelNumber)
            {
                GameId = GameId,
                MoveCount = MoveCount,
                StartTime = StartTime,
                EndTime = EndTime,
                Status = Status,
                MaxUndoMoves = MaxUndoMoves
            };

            // Clonar tubos
            foreach (var tube in Tubes)
            {
                clone.Tubes.Add(tube.Clone());
            }

            // Clonar histórico de movimentos
            foreach (var move in MoveHistory.Reverse())
            {
                clone.MoveHistory.Push(move);
            }

            return clone;
        }

        public override string ToString()
        {
            return $"Jogo {GameId} - Nível {LevelNumber} - Status: {Status} - Movimentos: {MoveCount}";
        }
    }

    /// <summary>
    /// Status do jogo
    /// </summary>
    public enum GameStatus
    {
        NotStarted = 0,
        InProgress = 1,
        Completed = 2,
        Paused = 3,
        Failed = 4
    }
}