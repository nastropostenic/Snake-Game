using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Snake_Game
{
    public partial class Snake_Game : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private SpriteFont _font;
        private Texture2D _pixel;
        private Texture2D _appleSprite;
        private Texture2D _testingBox;

        private const int BaseSpeed = 5;
        private const int MaxSpeed = 20;
        private const int WindowWidth = 1280;
        private const int WindowHeight = 720;
        private const int LoopThroughAvailablePositions = 1000;
        private const int GameOverScreenDuration = 5;

        private double FrameDelay => 120 / GameStatistics.Speed;

        private MouseState _currentMouseState;
        private MouseState _previousMouseState;

        private enum GameStates
        {
            Menu,
            Started,
            Ended
        }

        private enum PixelDistances
        {
            MinimumForAppleToSpawn = 500,
            FromSnakeToAppleForCollection = 100,
            DistanceForHeadToCollideWithBody = 50
        }

        private enum Sizes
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

        private struct Coordinate
        {
            public int _X;
            public int _Y;

            public Coordinate(int X, int Y)
            {
                _X = X;
                _Y = Y;
            }
        }

        private static Coordinate CentrePoint = new Coordinate(WindowWidth / 2, WindowHeight / 2);

        // player stats
        private static class GameStatistics
        {
            public static SnakeHead SnakeHeadObject { get; private set; }
            public static Apple AppleObject { get; private set; }
            public static List<GameObject> SnakeParts = new List<GameObject>();

            public static GameStates GameState { get; private set; }
            public static int HighScore { get; private set; } = 0;
            public static int _Score { get; private set; }
            public static int Speed = BaseSpeed;

            public static void ResetScore()
            { _Score = 0; }
            public static void IncreaseScore()
            { _Score++; }

            public static void StartGame()
            {
                ResetScore();

                SnakeHeadObject = new SnakeHead();
                AppleObject = new Apple((int)Sizes.AppleSizeX, (int)Sizes.AppleSizeY);
                SnakeParts.Add(GameStatistics.SnakeHeadObject);
                SetRandomPosition(GameStatistics.AppleObject, CentrePoint);

                GameState = GameStates.Started;
            }
            public static async Task GameOver()
            {
                GameState = GameStates.Ended;

                HighScore = (HighScore < _Score) ? _Score : HighScore;

                await Task.Delay(5);

                SnakeHeadObject = null;
                AppleObject = null;
                SnakeParts.Clear();

                await Task.Delay(1000 * GameOverScreenDuration);
                OpenMenu();
            }
            public static void OpenMenu()
            { GameState = GameStates.Menu; }
        }

        // objects

        private class GameObject
        {
            public Coordinate _Position = ChangeAnchorPointToCentre(CentrePoint, (int)Sizes.SnakePartSizeX, (int)Sizes.SnakePartSizeY);
            public int _SizeX = (int)Sizes.SnakePartSizeX;
            public int _SizeY = (int)Sizes.SnakePartSizeY;

            public List<Coordinate> OldPositions = new List<Coordinate>();
        }

        private class SnakeHead : GameObject
        {
            public Direction MoveDirection = Direction.Up;
        }

        private class SnakeBody : GameObject
        {
            public SnakeBody(Coordinate Position)
            {
                _Position = Position;
            }
        }

        private class Apple : GameObject
        {
            public Apple(int sizeX, int sizeY)
            {
                _SizeX = sizeX;
                _SizeY = sizeY;
            }
        }

        public Snake_Game()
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
                case GameStates.Menu:
                    UpdateGameMenu();
                    break; 
                case GameStates.Started:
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
                case GameStates.Menu:
                    DrawGameMenu();
                    break;
                case GameStates.Started:
                    DrawGameStarted();
                    break;
                case GameStates.Ended:
                    DrawGameOver();
                    break;
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}