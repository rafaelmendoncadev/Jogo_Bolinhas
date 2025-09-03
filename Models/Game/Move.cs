using System.ComponentModel.DataAnnotations;

namespace Jogo_Bolinhas.Models.Game
{
    /// <summary>
    /// Representa um movimento no jogo
    /// </summary>
    public class Move
    {
        public int Id { get; set; }
        
        [Required]
        public int FromTubeId { get; set; }
        
        [Required]
        public int ToTubeId { get; set; }
        
        [Required]
        public Ball Ball { get; set; } = new();
        
        public DateTime Timestamp { get; set; } = DateTime.Now;
        
        public bool IsUndo { get; set; }

        /// <summary>
        /// Duração do movimento em milissegundos
        /// </summary>
        public int Duration { get; set; }

        public Move()
        {
            Id = new Random().Next(10000, 99999);
        }

        public Move(int fromTubeId, int toTubeId, Ball ball) : this()
        {
            FromTubeId = fromTubeId;
            ToTubeId = toTubeId;
            Ball = ball;
        }

        /// <summary>
        /// Cria um movimento de desfazer
        /// </summary>
        /// <returns>Movimento inverso</returns>
        public Move CreateUndoMove()
        {
            return new Move(ToTubeId, FromTubeId, Ball)
            {
                IsUndo = true,
                Timestamp = DateTime.Now
            };
        }

        public override string ToString()
        {
            var action = IsUndo ? "Desfez" : "Moveu";
            return $"{action} bolinha {Ball.Color} do tubo {FromTubeId} para {ToTubeId}";
        }
    }

    /// <summary>
    /// Resultado de um movimento
    /// </summary>
    public class MoveResult
    {
        public bool IsValid { get; set; }
        
        public string? ErrorMessage { get; set; }
        
        public GameState? UpdatedGameState { get; set; }
        
        public bool IsGameCompleted { get; set; }
        
        public bool IsTubeCompleted { get; set; }
        
        public int CompletedTubeId { get; set; }

        /// <summary>
        /// Resultado de movimento válido
        /// </summary>
        public static MoveResult Valid(GameState gameState, bool isCompleted = false, int completedTubeId = -1)
        {
            return new MoveResult
            {
                IsValid = true,
                UpdatedGameState = gameState,
                IsGameCompleted = isCompleted,
                IsTubeCompleted = completedTubeId >= 0,
                CompletedTubeId = completedTubeId
            };
        }

        /// <summary>
        /// Resultado de movimento inválido
        /// </summary>
        public static MoveResult Invalid(string errorMessage)
        {
            return new MoveResult
            {
                IsValid = false,
                ErrorMessage = errorMessage
            };
        }
    }
}