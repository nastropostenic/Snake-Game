using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace SnakeGame
{
    partial class SnakeGame
    {
        private void UpdateGameStarted()
        {
            // HANDLES SNAKE BODY

            for (int i = 0; i < GameStatistics.SnakeParts.Count; i++)
            {
                GameStatistics.SnakeParts[i].OldPositions.Add(GameStatistics.SnakeParts[i].Position);

                if (i < 1)
                    { continue; }

                if (GameStatistics.SnakeParts[i - 1].OldPositions.Count < FrameDelay)
                    { continue; }

                if (FindDistance(GameStatistics.SnakeHeadObject.Position, GameStatistics.SnakeParts[i].Position) < (int)PixelDistance.BodyHeadCollision)
                { _ = GameStatistics.GameOver(); }

                GameStatistics.SnakeParts[i].Position = GameStatistics.SnakeParts[i - 1].OldPositions[0];
                GameStatistics.SnakeParts[i - 1].OldPositions.RemoveAt(0);
            }

            GameStatistics.SnakeParts[GameStatistics.SnakeParts.Count - 1].OldPositions.RemoveAt(0);

            // HANDLES MOVEMENT

            if (GameStatistics.SnakeHeadObject.MoveDirection != Direction.Down && (Keyboard.GetState().IsKeyDown(Keys.W) || Keyboard.GetState().IsKeyDown(Keys.Up)))
                { GameStatistics.SnakeHeadObject.MoveDirection = Direction.Up; }
            else if (GameStatistics.SnakeHeadObject.MoveDirection != Direction.Right && (Keyboard.GetState().IsKeyDown(Keys.A) || Keyboard.GetState().IsKeyDown(Keys.Left)))
                { GameStatistics.SnakeHeadObject.MoveDirection = Direction.Left; }
            else if (GameStatistics.SnakeHeadObject.MoveDirection != Direction.Left && (Keyboard.GetState().IsKeyDown(Keys.D) || Keyboard.GetState().IsKeyDown(Keys.Right)))
                { GameStatistics.SnakeHeadObject.MoveDirection = Direction.Right; }
            else if (GameStatistics.SnakeHeadObject.MoveDirection != Direction.Up && (Keyboard.GetState().IsKeyDown(Keys.S) || Keyboard.GetState().IsKeyDown(Keys.Down)))
                { GameStatistics.SnakeHeadObject.MoveDirection = Direction.Down; }

            switch (GameStatistics.SnakeHeadObject.MoveDirection)
            {
                case Direction.Up:
                    GameStatistics.SnakeHeadObject.Position.Y -= GameStatistics.Speed;
                    break;
                case Direction.Left:
                    GameStatistics.SnakeHeadObject.Position.X -= GameStatistics.Speed;
                    break;
                case Direction.Right:
                    GameStatistics.SnakeHeadObject.Position.X += GameStatistics.Speed;
                    break;
                case Direction.Down:
                    GameStatistics.SnakeHeadObject.Position.Y += GameStatistics.Speed;
                    break;
            }

            // HANDLES SNAKE GOING OFF MAP

            if (GameStatistics.SnakeHeadObject.Position.X <= 0 || GameStatistics.SnakeHeadObject.Position.X + GameStatistics.SnakeHeadObject.SizeX >= WindowWidth
                || GameStatistics.SnakeHeadObject.Position.Y <= 0 || GameStatistics.SnakeHeadObject.Position.Y + GameStatistics.SnakeHeadObject.SizeY >= WindowHeight)
                    { _ = GameStatistics.GameOver(); }

            // HANDLES COLLECTING APPLE

            if (FindDistance(GameStatistics.SnakeHeadObject.Position, GameStatistics.AppleObject.Position) < (int)PixelDistance.SnakeToAppleCollection)
            {
                GameStatistics.IncreaseScore();
                GameStatistics.SnakeParts.Add(new SnakeBody(GameStatistics.SnakeParts[GameStatistics.SnakeParts.Count - 1].Position));

                SetRandomPosition(GameStatistics.AppleObject, GameStatistics.SnakeHeadObject.Position);
            }
        }

        private void DrawGameStarted()
        {
            foreach (var snakePart in GameStatistics.SnakeParts)
            {
                _spriteBatch.Draw(
                    _pixel,
                    new Rectangle(
                        snakePart.Position.X, snakePart.Position.Y, snakePart.SizeX, snakePart.SizeY
                    ),
                    Color.Green
                );
            }

            _spriteBatch.Draw(
                _appleSprite,
                new Rectangle(
                    GameStatistics.AppleObject.Position.X, GameStatistics.AppleObject.Position.Y, GameStatistics.AppleObject.SizeX, GameStatistics.AppleObject.SizeY
                ),
                Color.Red
            );

            _spriteBatch.DrawString(
                _font,
                $"Score: {GameStatistics.Score}",
                new Vector2(0, 0),
                Color.Red
            );

            _spriteBatch.DrawString(
                _font,
                $"High Score: {GameStatistics.HighScore}",
                new Vector2(0, _font.LineSpacing),
                Color.Red
            );
        }

        private void DrawGameOver()
        {;
            string deathText = $"{DeathText}\nScore: {GameStatistics.Score}";
            _spriteBatch.DrawString(
                _font,
                deathText,
                new Vector2(CentrePoint.X, CentrePoint.Y),
                Color.Red,
                0,
                _font.MeasureString(DeathText) / 2,
                2,
                SpriteEffects.None,
                0
            );
        }
    }
}