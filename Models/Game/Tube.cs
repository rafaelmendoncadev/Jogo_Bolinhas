using System.ComponentModel.DataAnnotations;

namespace Jogo_Bolinhas.Models.Game
{
    /// <summary>
    /// Representa um tubo no jogo
    /// </summary>
    public class Tube
    {
        public int Id { get; set; }
        
        [Range(1, 8)]
        public int Capacity { get; set; } = 4;
        
        public List<Ball> Balls { get; set; } = new();

        /// <summary>
        /// Indica se o tubo está vazio
        /// </summary>
        public bool IsEmpty => !Balls.Any();

        /// <summary>
        /// Indica se o tubo está cheio
        /// </summary>
        public bool IsFull => Balls.Count >= Capacity;

        /// <summary>
        /// Indica se o tubo está completo (cheio com bolinhas da mesma cor)
        /// </summary>
        public bool IsComplete => Balls.Count > 0 && 
                                 Balls.Count == Capacity &&
                                 Balls.All(b => b.Color == Balls.First().Color);

        /// <summary>
        /// Bolinha do topo do tubo
        /// </summary>
        public Ball? TopBall => Balls.LastOrDefault();

        /// <summary>
        /// Número de bolinhas no tubo
        /// </summary>
        public int Count => Balls.Count;

        /// <summary>
        /// Espaços livres no tubo
        /// </summary>
        public int FreeSpaces => Capacity - Count;

        public Tube()
        {
            Id = new Random().Next(100, 999);
        }

        public Tube(int id, int capacity = 4) : this()
        {
            Id = id;
            Capacity = capacity;
        }

        /// <summary>
        /// Verifica se pode aceitar uma bolinha
        /// </summary>
        /// <param name="ball">Bolinha a ser adicionada</param>
        /// <returns>True se pode aceitar a bolinha</returns>
        public bool CanAcceptBall(Ball ball)
        {
            if (ball == null) return false;
            if (IsFull) return false;
            if (IsEmpty) return true;
            
            return TopBall?.Color == ball.Color;
        }

        /// <summary>
        /// Adiciona uma bolinha ao tubo
        /// </summary>
        /// <param name="ball">Bolinha a ser adicionada</param>
        /// <returns>True se foi adicionada com sucesso</returns>
        public bool AddBall(Ball ball)
        {
            if (!CanAcceptBall(ball)) return false;

            ball.Position.TubeIndex = Id;
            ball.Position.Level = Balls.Count;
            Balls.Add(ball);
            
            return true;
        }

        /// <summary>
        /// Remove a bolinha do topo
        /// </summary>
        /// <returns>Bolinha removida ou null se tubo vazio</returns>
        public Ball? RemoveTopBall()
        {
            if (IsEmpty) return null;

            var ball = Balls.Last();
            Balls.RemoveAt(Balls.Count - 1);
            
            // Atualizar posições das bolinhas restantes
            for (int i = 0; i < Balls.Count; i++)
            {
                Balls[i].Position.Level = i;
            }

            return ball;
        }

        /// <summary>
        /// Limpa todas as bolinhas do tubo
        /// </summary>
        public void Clear()
        {
            Balls.Clear();
        }

        /// <summary>
        /// Cria uma cópia do tubo
        /// </summary>
        /// <returns>Nova instância do tubo com os mesmos dados</returns>
        public Tube Clone()
        {
            var clone = new Tube(Id, Capacity);
            foreach (var ball in Balls)
            {
                var ballClone = new Ball(ball.Color)
                {
                    Id = ball.Id,
                    Position = new Position(ball.Position.TubeIndex, ball.Position.Level),
                    CreatedAt = ball.CreatedAt
                };
                clone.Balls.Add(ballClone);
            }
            return clone;
        }

        public override bool Equals(object? obj)
        {
            return obj is Tube tube && Id == tube.Id;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id);
        }

        public override string ToString()
        {
            return $"Tubo {Id}: {Count}/{Capacity} bolinhas, Complete: {IsComplete}";
        }
    }
}