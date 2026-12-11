using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SnakeGame
{
    public partial class SnakeGame : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private SpriteFont _font;
        private Texture2D _pixel;
        private Texture2D _appleSprite;
        private Texture2D _testingBox;

        private const int WindowWidth = 1280;
        private const int WindowHeight = 720;
        private const string DeathText = "You died!";
        private const int BaseSpeed = 5;
        private const int MaxSpeed = 20;
        private const int LoopThroughAvailablePositions = 1000;
        private const int GameOverScreenDuration = 5;

        private double FrameDelay => 120 / GameStatistics.Speed;

        private static MouseState s_currentMouseState;
        private static MouseState s_previousMouseState;

        private enum GameState
        {
            Menu,
            Started,
            Ended
        }

        private enum PixelDistance
        {
            MinimumAppleSpawn = 500,
            SnakeToAppleCollection = 100,
            BodyHeadCollision = 50
        }

        private enum Size
        {
            SnakePartSizeX = 100,
            SnakePartSizeY = 100,
            AppleSizeX = 50,
            AppleSizeY = 50
        }

        private enum Direction
        {
            Up,
            Left,
            Right,
            Down
        }

        private enum MouseAction
        {
            Click,
            Hold,
            Release,
        }

        private struct Coordinate
        {
            public int X;
            public int Y;

            public Coordinate(int x, int y)
            {
                X = x;
                Y = y;
            }
        }

        private static Coordinate CentrePoint = new Coordinate(WindowWidth / 2, WindowHeight / 2);

        // player stats
        private static class GameStatistics
        {
            public static SnakeHead SnakeHeadObject { get; private set; }
            public static Apple AppleObject { get; private set; }
            public static List<GameObject> SnakeParts = new List<GameObject>();

            public static GameState GameState { get; private set; }
            public static int HighScore { get; private set; } = 0;
            public static int Score { get; private set; }
            public static int Speed = BaseSpeed;

            public static void ResetScore()
                { Score = 0; }
            public static void IncreaseScore()
                { Score++; }

            public static void StartGame()
            {
                ResetScore();

                SnakeHeadObject = new SnakeHead();
                AppleObject = new Apple((int)Size.AppleSizeX, (int)Size.AppleSizeY);
                SnakeParts.Add(GameStatistics.SnakeHeadObject);
                SetRandomPosition(GameStatistics.AppleObject, CentrePoint);

                GameState = GameState.Started;
            }
            public static async Task GameOver()
            {
                GameState = GameState.Ended;

                HighScore = (HighScore < Score) ? Score : HighScore;

                await Task.Delay(5);

                SnakeHeadObject = null;
                AppleObject = null;
                SnakeParts.Clear();

                await Task.Delay(1000 * GameOverScreenDuration);
                OpenMenu();
            }
            public static void OpenMenu()
                { GameState = GameState.Menu; }
        }

        // objects

        private class GameObject
        {
            public Coordinate Position = ChangeAnchorPointToCentre(CentrePoint, (int)Size.SnakePartSizeX, (int)Size.SnakePartSizeY);
            public int SizeX = (int)Size.SnakePartSizeX;
            public int SizeY = (int)Size.SnakePartSizeY;

            public List<Coordinate> OldPositions = new List<Coordinate>();
        }

        private class SnakeHead : GameObject
        {
            public Direction MoveDirection = Direction.Up;
        }

        private class SnakeBody : GameObject
        {
            public SnakeBody(Coordinate position)
                { Position = position; }
        }

        private class Apple : GameObject
        {
            public Apple(int sizeX, int sizeY)
            {
                SizeX = sizeX;
                SizeY = sizeY;
            }
        }

        public SnakeGame()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            _graphics.PreferredBackBufferWidth = WindowWidth;
            _graphics.PreferredBackBufferHeight = WindowHeight;
            _graphics.ApplyChanges();

            GameStatistics.OpenMenu();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            _font = Content.Load<SpriteFont>("DefaultFont");
            _appleSprite = Content.Load<Texture2D>("apple sprite");
            _testingBox = Content.Load<Texture2D>("square");
            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });
        }
        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            switch (GameStatistics.GameState)
            {
                case GameState.Menu:
                    UpdateGameMenu();
                    break; 
                case GameState.Started:
                    UpdateGameStarted();
                    break;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();

            switch (GameStatistics.GameState)
            {
                case GameState.Menu:
                    DrawGameMenu();
                    break;
                case GameState.Started:
                    DrawGameStarted();
                    break;
                case GameState.Ended:
                    DrawGameOver();
                    break;
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}