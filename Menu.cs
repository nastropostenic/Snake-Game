using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Windows.Forms.VisualStyles;

namespace SnakeGame
{
    public partial class SnakeGame
    {
        private MenuObject StartObject = new MenuObject(new Coordinate(CentrePoint.X, 2 * WindowHeight / 10), 250, 100);
        private MenuObject SettingsObject = new MenuObject(new Coordinate(CentrePoint.X, 4 * WindowHeight / 10), 250, 100);
        private MenuObject InfoObject = new MenuObject(new Coordinate(CentrePoint.X, 6 * WindowHeight / 10), 250, 100);

        private MenuObject ExitSettings = new MenuObject(new Coordinate(CentrePoint.X, 2 * WindowHeight / 10), 250, 100);
        private MenuObject ScrollWheel = new MenuObject(new Coordinate(CentrePoint.X, CentrePoint.Y), 350, 50);
        private MenuObject ScrollObject = new MenuObject(new Coordinate(CentrePoint.X, CentrePoint.Y), 60, 60);

        private bool inSettings = false;
        private bool sliderHeld = false;
        private int offset = 0;

        private class MenuObject : GameObject
        {
            public Rectangle _ObjectDimensions => new Rectangle(ChangeAnchorPointToCentre(Position, SizeX, SizeY).X, ChangeAnchorPointToCentre(Position, SizeX, SizeY).Y, SizeX, SizeY);
            public MenuObject(Coordinate position, int sizeX, int sizeY)
            {
                Position = position;
                SizeX = sizeX;
                SizeY = sizeY;
            }
        }

        private void UpdateMenuSettings()
        {
            if (ExitSettings._ObjectDimensions.Contains(s_currentMouseState.Position) && CheckMouseClick(MouseAction.Click))
                { inSettings = false; return; }

            bool scrollObjectSelected = ScrollObject._ObjectDimensions.Contains(s_currentMouseState.Position);
            if (scrollObjectSelected && CheckMouseClick(MouseAction.Click))
            { 
                offset = ScrollObject.Position.X - s_currentMouseState.Position.X;
                sliderHeld = true;
            }

            int currentPosition = (int)Math.Clamp(s_currentMouseState.X + offset, ScrollWheel.Position.X - (0.5 * ScrollWheel.SizeX), ScrollWheel.Position.X + 0.5 * ScrollWheel.SizeX);
            double progress = ((ScrollObject.Position.X - ScrollWheel.Position.X) / Convert.ToDouble(ScrollWheel.SizeX)) + 0.5;
            GameStatistics.Speed = Convert.ToInt32(progress * MaxSpeed);

            if (CheckMouseClick(MouseAction.Release))
                { sliderHeld = false; }

            if (sliderHeld && CheckMouseClick(MouseAction.Hold))
                { ScrollObject.Position = new Coordinate(currentPosition, ScrollObject.Position.Y); }
        }

        private void DrawMenuSettings()
        {
            _spriteBatch.Draw(
                _testingBox,
                ScrollWheel._ObjectDimensions,
                Color.Black
            );
            _spriteBatch.Draw(
                _testingBox,
                ScrollObject._ObjectDimensions,
                Color.White
            );
            _spriteBatch.Draw(
                _testingBox,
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
            s_previousMouseState = s_currentMouseState;
            s_currentMouseState = Mouse.GetState();

            if (inSettings)
                { UpdateMenuSettings(); return; }

            if (StartObject._ObjectDimensions.Contains(s_currentMouseState.Position) && CheckMouseClick(MouseAction.Click))
                { GameStatistics.StartGame(); }

            if (SettingsObject._ObjectDimensions.Contains(s_currentMouseState.Position) && CheckMouseClick(MouseAction.Click))
                { inSettings = true; }
        }

        private void DrawGameMenu()
        {
            if (inSettings)
                { DrawMenuSettings(); return; }

            _spriteBatch.Draw(
                _testingBox,
                StartObject._ObjectDimensions,
                Color.Red
            );
            _spriteBatch.Draw(
                _testingBox,
                SettingsObject._ObjectDimensions,
                Color.Blue
            );
            _spriteBatch.Draw(
                _testingBox,
                InfoObject._ObjectDimensions,
                Color.Black
            );
        }
    }
}