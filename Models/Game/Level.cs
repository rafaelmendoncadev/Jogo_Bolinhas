using System.ComponentModel.DataAnnotations;

namespace Jogo_Bolinhas.Models.Game
{
    /// <summary>
    /// Representa um nível do jogo
    /// </summary>
    public class Level
    {
        [Range(1, 1000)]
        public int Number { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Range(3, 12)]
        public int TubeCount { get; set; }
        
        [Range(2, 8)]
        public int ColorCount { get; set; }
        
        [Range(2, 6)]
        public int BallsPerColor { get; set; }
        
        [Range(1, 6)]
        public int EmptyTubes { get; set; }
        
        public List<TubeConfiguration> InitialConfiguration { get; set; } = new();
        
        public int MaxMoves { get; set; }
        
        public TimeSpan? TimeLimit { get; set; }
        
        public LevelDifficulty Difficulty { get; set; }

        /// <summary>
        /// Descrição do nível
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Indica se o nível está desbloqueado
        /// </summary>
        public bool IsUnlocked { get; set; } = true;

        /// <summary>
        /// Cores utilizadas neste nível
        /// </summary>
        public List<BallColor> Colors { get; set; } = new();

        /// <summary>
        /// Capacidade padrão dos tubos
        /// </summary>
        public int TubeCapacity { get; set; } = 4;

        public Level()
        {
            Name = $"Nível {Number}";
        }

        public Level(int number) : this()
        {
            Number = number;
            Name = $"Nível {number}";
            SetDifficultyByLevel(number);
        }

        /// <summary>
        /// Define a dificuldade baseada no número do nível
        /// </summary>
        /// <param name="levelNumber">Número do nível</param>
        private void SetDifficultyByLevel(int levelNumber)
        {
            switch (levelNumber)
            {
                case <= 5:
                    Difficulty = LevelDifficulty.Easy;
                    TubeCount = 5;
                    ColorCount = 3;
                    BallsPerColor = 4;
                    EmptyTubes = 2;
                    MaxMoves = 20;
                    break;
                    
                case <= 15:
                    Difficulty = LevelDifficulty.Medium;
                    TubeCount = 6;
                    ColorCount = 4;
                    BallsPerColor = 4;
                    EmptyTubes = 2;
                    MaxMoves = 30;
                    break;
                    
                case <= 30:
                    Difficulty = LevelDifficulty.Hard;
                    TubeCount = 7;
                    ColorCount = 5;
                    BallsPerColor = 4;
                    EmptyTubes = 2;
                    MaxMoves = 40;
                    break;
                    
                default:
                    Difficulty = LevelDifficulty.Expert;
                    TubeCount = 8;
                    ColorCount = 6;
                    BallsPerColor = 4;
                    EmptyTubes = 2;
                    MaxMoves = 50;
                    break;
            }

            // Definir cores baseado na quantidade
            Colors = GetColorsForLevel(ColorCount);
        }

        /// <summary>
        /// Retorna as cores a serem usadas no nível
        /// </summary>
        /// <param name="colorCount">Número de cores</param>
        /// <returns>Lista de cores</returns>
        private List<BallColor> GetColorsForLevel(int colorCount)
        {
            var availableColors = new List<BallColor>
            {
                BallColor.Red,
                BallColor.Blue,
                BallColor.Green,
                BallColor.Yellow,
                BallColor.Purple,
                BallColor.Orange,
                BallColor.Pink,
                BallColor.Cyan
            };

            return availableColors.Take(colorCount).ToList();
        }

        /// <summary>
        /// Valida se a configuração do nível é válida
        /// </summary>
        /// <returns>True se válida</returns>
        public bool IsValid()
        {
            // Verificações básicas
            if (TubeCount < 3 || TubeCount > 12) return false;
            if (ColorCount < 2 || ColorCount > 8) return false;
            if (BallsPerColor < 2 || BallsPerColor > 6) return false;
            if (EmptyTubes < 1 || EmptyTubes > 6) return false;
            
            // Deve haver tubos suficientes para todas as bolinhas
            var totalBalls = ColorCount * BallsPerColor;
            var tubesForBalls = TubeCount - EmptyTubes;
            var maxBallsInTubes = tubesForBalls * TubeCapacity;
            
            if (totalBalls > maxBallsInTubes) return false;

            // Deve ser possível resolver o nível
            if (tubesForBalls < ColorCount) return false;

            return true;
        }

        /// <summary>
        /// Gera a configuração inicial do nível
        /// </summary>
        /// <returns>Lista de configurações de tubos</returns>
        public List<TubeConfiguration> GenerateInitialConfiguration()
        {
            var configurations = new List<TubeConfiguration>();
            var allBalls = new List<BallColor>();

            // Criar todas as bolinhas
            foreach (var color in Colors)
            {
                for (int i = 0; i < BallsPerColor; i++)
                {
                    allBalls.Add(color);
                }
            }

            // Embaralhar
            var random = new Random();
            for (int i = 0; i < allBalls.Count; i++)
            {
                var j = random.Next(i, allBalls.Count);
                (allBalls[i], allBalls[j]) = (allBalls[j], allBalls[i]);
            }

            // Distribuir nos tubos (exceto os vazios)
            var tubesWithBalls = TubeCount - EmptyTubes;
            var ballsPerTube = allBalls.Count / tubesWithBalls;
            var extraBalls = allBalls.Count % tubesWithBalls;

            var ballIndex = 0;
            for (int tubeIndex = 0; tubeIndex < tubesWithBalls; tubeIndex++)
            {
                var config = new TubeConfiguration { TubeIndex = tubeIndex };
                var ballsInThisTube = ballsPerTube + (tubeIndex < extraBalls ? 1 : 0);

                for (int i = 0; i < ballsInThisTube; i++)
                {
                    config.Balls.Add(allBalls[ballIndex++]);
                }

                configurations.Add(config);
            }

            // Adicionar tubos vazios
            for (int i = tubesWithBalls; i < TubeCount; i++)
            {
                configurations.Add(new TubeConfiguration { TubeIndex = i });
            }

            InitialConfiguration = configurations;
            return configurations;
        }

        public override string ToString()
        {
            return $"{Name} - {Difficulty} - {ColorCount} cores, {TubeCount} tubos";
        }
    }

    /// <summary>
    /// Dificuldade do nível
    /// </summary>
    public enum LevelDifficulty
    {
        Easy = 1,
        Medium = 2,
        Hard = 3,
        Expert = 4
    }

    /// <summary>
    /// Configuração inicial de um tubo
    /// </summary>
    public class TubeConfiguration
    {
        public int TubeIndex { get; set; }
        
        /// <summary>
        /// Bolinhas do fundo para o topo
        /// </summary>
        public List<BallColor> Balls { get; set; } = new();

        public TubeConfiguration() { }

        public TubeConfiguration(int tubeIndex)
        {
            TubeIndex = tubeIndex;
        }

        public TubeConfiguration(int tubeIndex, params BallColor[] balls) : this(tubeIndex)
        {
            Balls.AddRange(balls);
        }
    }
}