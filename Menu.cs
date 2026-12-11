using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

namespace Snake_Game
{
    public partial class Snake_Game
    {
        private MenuObject StartObject = new MenuObject(new Coordinate(CentrePoint._X, 2 * WindowHeight / 10), 250, 100);
        private MenuObject SettingsObject = new MenuObject(new Coordinate(CentrePoint._X, 4 * WindowHeight / 10), 250, 100);
        private MenuObject InfoObject = new MenuObject(new Coordinate(CentrePoint._X, 6 * WindowHeight / 10), 250, 100);

        private MenuObject ExitSettings = new MenuObject(new Coordinate(CentrePoint._X, 2 * WindowHeight / 10), 250, 100);
        private MenuObject ScrollWheel = new MenuObject(new Coordinate(CentrePoint._X, CentrePoint._Y), 350, 50);
        private MenuObject ScrollObject = new MenuObject(new Coordinate(CentrePoint._X, CentrePoint._Y), 60, 60);

        private bool settings = false;
        private bool holdingSlider = false;
        private int offset = 0;

        private class MenuObject : GameObject
        {
            public Rectangle _ObjectDimensions => new Rectangle(ChangeAnchorPointToCentre(_Position, _SizeX, _SizeY)._X, ChangeAnchorPointToCentre(_Position, _SizeX, _SizeY)._Y, _SizeX, _SizeY);
            public MenuObject(Coordinate position, int sizeX, int sizeY)
            {
                _Position = position;
                _SizeX = sizeX;
                _SizeY = sizeY;
            }
        }
        private void UpdateMenuSettings()
       {
           int currentPosition = _currentMouseState.X + offset;

           double progress = ((ScrollObject._Position._X - ScrollWheel._Position._X) / Convert.ToDouble(ScrollWheel._SizeX)) + 0.5;
           GameStatistics.Speed = Convert.ToInt32(progress * MaxSpeed);

           if (_currentMouseState.LeftButton != ButtonState.Pressed)
               { holdingSlider = false; }

           if (_currentMouseState.LeftButton == ButtonState.Pressed && ScrollObject._ObjectDimensions.Contains(_currentMouseState.Position))
           {
               if (_previousMouseState.LeftButton != ButtonState.Pressed)
               {
                   holdingSlider = true;
                   offset = FindDistance(new Coordinate(ScrollObject._Position._X, 0), new Coordinate(_currentMouseState.X, 0));
               }
           }

           if (holdingSlider && ScrollWheel._ObjectDimensions.Contains(new Point(currentPosition, ScrollObject._Position._Y)))
               { ScrollObject._Position = new Coordinate(currentPosition, ScrollObject._Position._Y); }

           if (ExitSettings._ObjectDimensions.Contains(_currentMouseState.Position))
           {
               if (_currentMouseState.LeftButton == ButtonState.Pressed && _previousMouseState.LeftButton == ButtonState.Released)
               {
                   holdingSlider = false;
                   settings = false;
               }
           }
       }

       private void DrawMenuSettings()
       {
           _spriteBatch.Draw(_testingBox,
               ScrollWheel._ObjectDimensions,
               Color.Black
           );
           _spriteBatch.Draw(_testingBox,
               ScrollObject._ObjectDimensions,
               Color.White
           );
           _spriteBatch.Draw(_testingBox,
               ExitSettings._ObjectDimensions,
               Color.Red
           );
           _spriteBatch.DrawString(
               _font,
               $"Speed: {GameStatistics.Speed}",
               new Vector2(0, _font.LineSpacing),
               Color.Red
           );
       }
       private void UpdateGameMenu()
       {
           _previousMouseState = _currentMouseState;
           _currentMouseState = Mouse.GetState();

           if (settings)
           {
               UpdateMenuSettings();
               return;
           }

           if (StartObject._ObjectDimensions.Contains(_currentMouseState.Position))
           {
               if (_currentMouseState.LeftButton == ButtonState.Pressed && _previousMouseState.LeftButton == ButtonState.Released)
                   { GameStatistics.StartGame(); }
           }
           if (SettingsObject._ObjectDimensions.Contains(_currentMouseState.Position))
           {
               if (_currentMouseState.LeftButton == ButtonState.Pressed && _previousMouseState.LeftButton == ButtonState.Released)
                   { settings = true; }
           }
       }

       private void DrawGameMenu()
       {
           if (settings)
           {
               DrawMenuSettings();
               return;
           }

           _spriteBatch.Draw(_testingBox,
               StartObject._ObjectDimensions,
               Color.Red
           );
           _spriteBatch.Draw(_testingBox,
               SettingsObject._ObjectDimensions,
               Color.Blue
           );
           _spriteBatch.Draw(_testingBox,
               InfoObject._ObjectDimensions,
               Color.Black
           );
       }
    }
}
