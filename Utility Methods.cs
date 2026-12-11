using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake_Game
{
    partial class Snake_Game
    {
        private static int FindDistance(Coordinate point1, Coordinate point2)
        {
            return Convert.ToInt32(
                Math.Sqrt(
                Math.Pow(point2._X - point1._X, 2)
                + Math.Pow(point2._Y - point1._Y, 2)
            ));
        }

        private static Coordinate RandomPosition(int sizeX, int sizeY)
        {
            int point1 = System.Random.Shared.Next(0, WindowWidth - sizeX);
            int point2 = System.Random.Shared.Next(0, WindowHeight - sizeY);

            return new Coordinate(point1, point2);
        }

        private static void SetRandomPosition(GameObject Object, Coordinate anchorPoint)
        {
            for (int i = 0; i < LoopThroughAvailablePositions; i++)
            {
                Coordinate newPosition = RandomPosition(Object._SizeX, Object._SizeY);
                if (FindDistance(newPosition, anchorPoint) < (int)PixelDistances.MinimumForAppleToSpawn && i < LoopThroughAvailablePositions - 1)
                { continue; }

                Object._Position = newPosition;
                return;
            }
        }

        private static Coordinate ChangeAnchorPointToCentre(Coordinate position, int sizeX, int sizeY)
        {
            position._X -= sizeX / 2;
            position._Y -= sizeY / 2;
            return position;
        }
    }
}
