using System.ComponentModel.DataAnnotations;

namespace Jogo_Bolinhas.Models.Game
{
    /// <summary>
    /// Representa uma bolinha no jogo
    /// </summary>
    public class Ball
    {
        public int Id { get; set; }
        
        [Required]
        public BallColor Color { get; set; }
        
        public Position Position { get; set; } = new();
        
        public bool IsSelected { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Ball()
        {
            Id = new Random().Next(1000, 9999);
        }

        public Ball(BallColor color) : this()
        {
            Color = color;
        }

        public override bool Equals(object? obj)
        {
            return obj is Ball ball && Id == ball.Id;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id);
        }
    }

    /// <summary>
    /// Cores disponíveis para as bolinhas
    /// </summary>
    public enum BallColor
    {
        Red = 1,
        Blue = 2,
        Green = 3,
        Yellow = 4,
        Purple = 5,
        Orange = 6,
        Pink = 7,
        Cyan = 8
    }

    /// <summary>
    /// Posição de uma bolinha no jogo
    /// </summary>
    public class Position
    {
        /// <summary>
        /// Índice do tubo (0-based)
        /// </summary>
        public int TubeIndex { get; set; }
        
        /// <summary>
        /// Nível dentro do tubo (0 = fundo, increasing upwards)
        /// </summary>
        public int Level { get; set; }

        public Position() { }

        public Position(int tubeIndex, int level)
        {
            TubeIndex = tubeIndex;
            Level = level;
        }
    }
}