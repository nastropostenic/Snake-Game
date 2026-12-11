using System;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeGame
{
    partial class SnakeGame
    {
        private static bool CheckMouseClick(MouseAction mouseAction)
        {
            switch (mouseAction)
            {
                case MouseAction.Click:
                    return (s_currentMouseState.LeftButton == ButtonState.Pressed && s_previousMouseState.LeftButton == ButtonState.Released);
                case MouseAction.Hold:
                    return (s_currentMouseState.LeftButton == ButtonState.Pressed && s_previousMouseState.LeftButton != ButtonState.Released);
                case MouseAction.Release:
                    return (s_currentMouseState.LeftButton == ButtonState.Released);
                default:
                    return false;
            }
        }
        private static int FindDistance(Coordinate point1, Coordinate point2)
        {
            return Convert.ToInt32(
                Math.Sqrt(
                Math.Pow(point2.X - point1.X, 2)
                + Math.Pow(point2.Y - point1.Y, 2)
            ));
        }

        private static Coordinate GenerateRandomPosition(int sizeX, int sizeY)
        {
            int point1 = System.Random.Shared.Next(0, WindowWidth - sizeX);
            int point2 = System.Random.Shared.Next(0, WindowHeight - sizeY);

            return new Coordinate(point1, point2);
        }

        private static void SetRandomPosition(GameObject gameObject, Coordinate anchorPoint)
        {
            for (int i = 0; i < LoopThroughAvailablePositions; i++)
            {
                Coordinate newPosition = GenerateRandomPosition(gameObject.SizeX, gameObject.SizeY);
                if (FindDistance(newPosition, anchorPoint) < (int)PixelDistance.MinimumAppleSpawn && i < LoopThroughAvailablePositions - 1)
                    { continue; }

                gameObject.Position = newPosition;
                return;
            }
        }

        private static Coordinate ChangeAnchorPointToCentre(Coordinate position, int sizeX, int sizeY)
        {
            position.X -= sizeX / 2;
            position.Y -= sizeY / 2;
            return position;
        }
    }
}
