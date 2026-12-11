using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Snake_Game
{
    partial class Snake_Game
    {
        private void UpdateGameStarted()
        {
            // HANDLES SNAKE BODY

            for (int i = 0; i < GameStatistics.SnakeParts.Count; i++)
            {
                GameStatistics.SnakeParts[i].OldPositions.Add(GameStatistics.SnakeParts[i]._Position);

                if (i < 1)
                { continue; }

                if (GameStatistics.SnakeParts[i - 1].OldPositions.Count < FrameDelay)
                { continue; }

                if (FindDistance(GameStatistics.SnakeHeadObject._Position, GameStatistics.SnakeParts[i]._Position) < (int)PixelDistances.DistanceForHeadToCollideWithBody)
                { _ = GameStatistics.GameOver(); }

                GameStatistics.SnakeParts[i]._Position = GameStatistics.SnakeParts[i - 1].OldPositions[0];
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
                    GameStatistics.SnakeHeadObject._Position._Y -= GameStatistics.Speed;
                    break;
                case Direction.Left:
                    GameStatistics.SnakeHeadObject._Position._X -= GameStatistics.Speed;
                    break;
                case Direction.Right:
                    GameStatistics.SnakeHeadObject._Position._X += GameStatistics.Speed;
                    break;
                case Direction.Down:
                    GameStatistics.SnakeHeadObject._Position._Y += GameStatistics.Speed;
                    break;
            }

            // HANDLES SNAKE GOING OFF MAP

            if (GameStatistics.SnakeHeadObject._Position._X <= 0 || GameStatistics.SnakeHeadObject._Position._X + GameStatistics.SnakeHeadObject._SizeX >= WindowWidth
                || GameStatistics.SnakeHeadObject._Position._Y <= 0 || GameStatistics.SnakeHeadObject._Position._Y + GameStatistics.SnakeHeadObject._SizeY >= WindowHeight)
            { _ = GameStatistics.GameOver(); }

            // HANDLES COLLECTING APPLE

            if (FindDistance(GameStatistics.SnakeHeadObject._Position, GameStatistics.AppleObject._Position) < (int)PixelDistances.FromSnakeToAppleForCollection)
            {
                GameStatistics.IncreaseScore();
                GameStatistics.SnakeParts.Add(new SnakeBody(GameStatistics.SnakeParts[GameStatistics.SnakeParts.Count - 1]._Position));

                SetRandomPosition(GameStatistics.AppleObject, GameStatistics.SnakeHeadObject._Position);
            }
        }

        private void DrawGameStarted()
        {
            foreach (var snakePart in GameStatistics.SnakeParts)
            {
                _spriteBatch.Draw(_pixel,
                    new Rectangle(snakePart._Position._X, snakePart._Position._Y, snakePart._SizeX, snakePart._SizeY),
                    Color.Green
                );
            }

            _spriteBatch.Draw(_appleSprite,
                new Rectangle(GameStatistics.AppleObject._Position._X, GameStatistics.AppleObject._Position._Y, GameStatistics.AppleObject._SizeX, GameStatistics.AppleObject._SizeY),
                Color.Red
            );

            _spriteBatch.DrawString(
                _font,
                $"Score: {GameStatistics._Score}",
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
        {
            string deathText = "You died!";
            _spriteBatch.DrawString(
                _font,
                $"You died!\nScore: {GameStatistics._Score}",
                new Vector2(CentrePoint._X, CentrePoint._Y),
                Color.Red,
                0,
                _font.MeasureString(deathText) / 2,
                2,
                SpriteEffects.None,
                0
            );
        }
    }
}