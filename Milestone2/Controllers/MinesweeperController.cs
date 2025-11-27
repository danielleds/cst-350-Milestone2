using Microsoft.AspNetCore.Mvc;
using Milestone2.Filters;
using Milestone2.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.Drawing;

namespace Milestone2.Controllers
{
    public class MinesweeperController : Controller
    {
        // saves a game in the session variables
        private void SaveGame(GameBoardModel gameBoard)
        {
            string gameJson = ServiceStack.Text.JsonSerializer.SerializeToString(gameBoard);
            HttpContext.Session.SetString("Game", gameJson);
        }

        // retrieves the gameboard from session variables
        private GameBoardModel RetrieveGame()
        {
            // This is called only within Action Results filtered with GameCheckFilter,
            // so the game will always exist when this is called.

            // Deserialize the data.
            try
            {
                string gameString = HttpContext.Session.GetString("Game");
                GameBoardModel gameBoard = ServiceStack.Text.JsonSerializer.DeserializeFromString<GameBoardModel>(gameString);

                // Get the grid separately since ServiceStack can't deserialize multidimensional arrays
                string gridString = JObject.Parse(gameString)["Grid"].ToString();
                gameBoard.Grid = JsonConvert.DeserializeObject<GameCellModel[,]>(gridString);

                return gameBoard;
            }
            catch
            {
                return null;
            }
        }

        // user must be logged in to access; will be redirected to login page otherwise
        [SessionCheckFilter]
        public IActionResult Index()
        {
            return View();
        }

        [SessionCheckFilter]
        public IActionResult StartGame()
        {
            return View("Index");
        }

        [SessionCheckFilter]
        public IActionResult NewGame(GameSettingsModel gameSettings)
        {
            if (gameSettings == null)
            {
                // Settings weren't set up, return to the settings page
                return RedirectToAction("Index");
            }

            // Assume easy, then change if another difficulty was selected
            decimal difficultySelection = 0.10M;

            if (gameSettings.DifficultySelection == "Medium")
            {
                difficultySelection = 0.16M;
            }
            else if (gameSettings.DifficultySelection == "Hard")
            {
                difficultySelection = 0.22M;
            }

            GameBoardModel gameBoard = new GameBoardModel(gameSettings.Size, difficultySelection);

            // save data in session variables
            SaveGame(gameBoard);

            return RedirectToAction("MineSweeperBoard");
        }

        [SessionCheckFilter]
        [GameCheckFilter]
        public IActionResult NewGameSameSettings()
        {
            GameBoardModel oldGameBoard = RetrieveGame();
            if (oldGameBoard == null)
            {
                // There was an error in getting the gameboard; return to the new game screen.
                return RedirectToAction("StartGame");
            }

            GameBoardModel gameBoard = new GameBoardModel(oldGameBoard.Size, oldGameBoard.Difficulty);

            // save data in session variables
            SaveGame(gameBoard);

            return RedirectToAction("MineSweeperBoard");
        }

        [SessionCheckFilter]
        [GameCheckFilter]
        public IActionResult MineSweeperBoard()
        {
            GameBoardModel gameBoard = RetrieveGame();
            if (gameBoard == null)
            {
                // There was an error in getting the gameboard; return to the new game screen.
                return RedirectToAction("StartGame");
            }

            // assume an unfinished state; this message will change if ending conditions are met.
            ViewData["Message"] = "";

            if (gameBoard.GameFinished)
            {
                if (gameBoard.GameWon)
                {
                    ViewData["Message"] = "You win!";
                }
                else
                {
                    ViewData["Message"] = "Game over";
                }
            }

            return View(gameBoard);
        }

        [SessionCheckFilter]
        [GameCheckFilter]
        public IActionResult CellClick(string id, int internalStopwatchTime)
        {
            GameBoardModel gameBoard = RetrieveGame();
            if (gameBoard == null)
            {
                // There was an error in getting the gameboard; return to the new game screen.
                return RedirectToAction("StartGame");
            }

            // split id string into coordinates
            int[] parsedId = id.Split(',').Select(coord => Int32.Parse(coord)).ToArray();
            Point coords = new Point(parsedId[0], parsedId[1]);
            GameCellModel currentCell = gameBoard.Grid[coords.X, coords.Y];

            gameBoard.Time = internalStopwatchTime;

            if (gameBoard.FirstMove)
            {
                // Ensure that the first move is safe
                gameBoard.FirstMove = false;
                gameBoard.EnsureSafe(coords.X, coords.Y);
            }

            gameBoard.FloodFill(currentCell);

            // Game is finished if a live cell was clicked OR all safe cells were revealed
            if (currentCell.Live)
            {
                gameBoard.EndGame(false);
            }
            else if (gameBoard.SafeCellsRevealed())
            {
                gameBoard.EndGame(true);
            }

            SaveGame(gameBoard);

            return RedirectToAction("MineSweeperBoard");
        }
    }
}
