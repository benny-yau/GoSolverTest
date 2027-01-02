using Go;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ScenarioCollection;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;


namespace UnitTestProject
{
    /// <summary>
    /// Daily problems from https://www.101weiqi.com/qday/
    /// </summary>
    [TestClass]
    public class DailyGoProblems
    {

        /*
 12 . O O O O . . . . . . . . . . . . . . 
 13 X X X X X O O . . . . . . . . . . . . 
 14 O . X O X . . . . . . . . . . . . . . 
 15 . . X . X . O . . . . . . . . . . . . 
 16 . . O O X O . . . . . . . . . . . . . 
 17 . O . X O O . . . . . . . . . . . . . 
 18 . . X . . . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221015_4()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 15, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 13));
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(5, 18));
            gi.killMovablePoints.Add(new Point(5, 14));
            gi.killMovablePoints.Add(new Point(5, 15));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 16))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 16)), true);
        }

        /*
 13 . . X X X . X . . . . . . . . . . . . 
 14 . . X O O . . X . . . . . . . . . . . 
 15 . X . . . O . . . . . . . . . . . . . 
 16 . X O . . O X X . . . . . . . . . . . 
 17 . X . O . . O X . . . . . . . . . . . 
 18 . . X O . O . X . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221015_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 18, Content.White);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(7, 18, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 17));
            for (int x = 2; x <= 6; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(5, 13));
            gi.killMovablePoints.Add(new Point(7, 15));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(3, 15))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(3, 15)), true);
        }

        /*
  6 . X . . . . . . . . . . . . . . . . . 
  7 . . . . . . . . . . . . . . . . . . . 
  8 O X X . . . . . . . . . . . . . . . . 
  9 . O X X . . . . . . . . . . . . . . . 
 10 O . O X . . . . . . . . . . . . . . . 
 11 . O . . X . . . . . . . . . . . . . . 
 12 . . O X . . . . . . . . . . . . . . . 
 13 . X O X . . . . . . . . . . . . . . . 
 14 . . O X . . . . . . . . . . . . . . . 
 15 . O . X . . . . . . . . . . . . . . . 
 16 . . X . X . . . . . . . . . . . . . . 
 17 . . X . . . . . . . . . . . . . . . . 
 18 . X . . . . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221015_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 6, Content.Black);
            g.SetupMove(1, 8, Content.Black);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 8, Content.Black);
            g.SetupMove(2, 10, Content.White);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 9, Content.Black);
            g.SetupMove(3, 10, Content.Black);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 13));
            for (int x = 0; x <= 2; x++)
            {
                for (int y = 8; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(3, 11));
            gi.movablePoints.RemoveAll(p => p.Equals(new Point(2, 18)));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(7, 18));

            g.MakeMove(1, 13);
            g.MakeMove(1, 9);
            g.MakeMove(0, 9);
            g.MakeMove(0, 10);
            g.MakeMove(2, 9);
            g.MakeMove(0, 8);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(2, 11))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            g.Board.LastMoves.Clear();
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(2, 11)), true);
        }


        /*
 15 . . . X X X X X X X X . . . . . . . . 
 16 . . . X O O O O O . . X . . . . . . . 
 17 . X X O O . X X O O X . . . . . . . . 
 18 . . . X O . . X . O X . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221016_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(9, 15, Content.Black);
            g.SetupMove(9, 17, Content.White);
            g.SetupMove(9, 18, Content.White);
            g.SetupMove(10, 15, Content.Black);
            g.SetupMove(10, 17, Content.Black);
            g.SetupMove(10, 18, Content.Black);
            g.SetupMove(11, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 17));
            for (int x = 3; x <= 9; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(2, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 18));
            gi.killMovablePoints.Add(new Point(10, 16));

            g.MakeMove(3, 18);
            g.MakeMove(8, 17);
            g.MakeMove(7, 18);
            g.MakeMove(4, 18);

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(5, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(5, 18)) || move.Equals(new Point(5, 17)), true);
        }

        /*
 11 . . O . . . . . . . . . . . . . . . . 
 12 . . . O . . . . . . . . . . . . . . . 
 13 . X X X O O . . . . . . . . . . . . . 
 14 . O O O X . . . . . . . . . . . . . . 
 15 . . O . X . . . . . . . . . . . . . . 
 16 . O X X . . . . . . . . . . . . . . . 
 17 O X . . . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221017_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(5, 13, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 15));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 12));
            gi.movablePoints.Add(new Point(4, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(4, 17));
            gi.killMovablePoints.Add(new Point(5, 18));
            gi.movablePoints.Add(new Point(0, 11));
            gi.movablePoints.Add(new Point(1, 12));
            gi.movablePoints.Add(new Point(2, 12));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(0, 14))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 14)), true);
        }

        /*
 11 . X X X X X . . . . . . . . . . . . . 
 12 . X O O O O X . . . . . . . . . . . . 
 13 O O . . . O X . . . . . . . . . . . . 
 14 . . . O . O X . . . . . . . . . . . . 
 15 . O . . X X . . . . . . . . . . . . . 
 16 . X O O X . . . . . . . . . . . . . . 
 17 . X X X . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221017_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.White);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 11, Content.Black);
            g.SetupMove(5, 12, Content.White);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(6, 12, Content.Black);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 13));
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 13; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(0, 17));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(2, 14))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(2, 14)), true);
        }

        /*
 15 . . . . . O O O O . . . . . . . . . . 
 16 . . O O O X X X . O O . . . . . . . . 
 17 . . O X X X O . X X O . . . . . . . . 
 18 . . . . . . . . . . O . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221017_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.White);
            Game g = new Game(gi);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(8, 17, Content.Black);
            g.SetupMove(9, 16, Content.White);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(10, 16, Content.White);
            g.SetupMove(10, 17, Content.White);
            g.SetupMove(10, 18, Content.White);
            g.GameInfo.targetPoints.Add(new Point(3, 17));
            for (int x = 2; x <= 9; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(7, 18))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(7, 18)), true);
        }

        /*
 12 . X . . . . . . . . . . . . . . . . . 
 13 . . . . . . . . . . . . . . . . . . . 
 14 . X X . . . . . . . . . . . . . . . . 
 15 . O X . X X X X X . . . . . . . . . . 
 16 . O . . O O O O X . . . . . . . . . . 
 17 . . O . . . X X . X . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221017_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(9, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 16));
            for (int x = 0; x <= 6; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(3, 14));
            gi.killMovablePoints.Add(new Point(7, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 18))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 18)), true);
        }


        /*
 10 . O . . . . . . . . . . . . . . . . . 
 11 . X O O . . . . . . . . . . . . . . . 
 12 . O X O . . . . . . . . . . . . . . . 
 13 O . X O . . . . . . . . . . . . . . . 
 14 X . X X O . . . . . . . . . . . . . . 
 15 X . . X O . . . . . . . . . . . . . . 
 16 . X X O O . . . . . . . . . . . . . . 
 17 O O X X O . . . . . . . . . . . . . . 
 18 . X O O O . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221019_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.White);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.White);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 10, Content.White);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(4, 18, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 17));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 11; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 10));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 9));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(2, 15))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(2, 15)), true);
        }

        /*
 14 . X . . . . . . . . . . . . . . . . . 
 15 . . X X X X X X X . . . . . . . . . . 
 16 . X O O . O O O X . . . . . . . . . . 
 17 X X O . O X . O X . . . . . . . . . . 
 18 . O . . . X O . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221019_3()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(5, 18, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(8, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 17));

            for (int x = 1; x <= 8; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(9, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(3, 18))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(3, 18)), true);
        }


        /*
 12 . X . . . . . . . . . . . . . . . . . 
 13 . . . . . . . . . . . . . . . . . . . 
 14 . X X . . . . . . . . . . . . . . . . 
 15 . O . X X X . . . . . . . . . . . . . 
 16 . . O O O X . X . . . . . . . . . . . 
 17 . . . O X . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221019_4()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(7, 16, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 14));
            gi.movablePoints.Add(new Point(6, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(6, 17));
            gi.killMovablePoints.Add(new Point(7, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 17))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 17)), true);
        }

        /*
 10 O O O O . . . . . . . . . . . . . . . 
 11 . . . O . . . . . . . . . . . . . . . 
 12 X . X O O . . . . . . . . . . . . . . 
 13 . . . X O . . . . . . . . . . . . . . 
 14 . . . X O . . . . . . . . . . . . . . 
 15 . . X X O . . . . . . . . . . . . . . 
 16 . . . O O . . . . . . . . . . . . . . 
 17 O O O . . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221019_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 10, Content.White);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 10, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 10, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 10, Content.White);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 15));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 11; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 14))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 14)), true);
        }

        /*
 14 X X X . . . . . . . . . . . . . . . . 
 15 O O O X X X X . . . . . . . . . . . . 
 16 X X O O O O X . . . . . . . . . . . . 
 17 . . X O . . X . . . . . . . . . . . . 
 18 X X . O X . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221020_2()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(0, 18, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 6; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(7, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(5, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(5, 17)), true);
        }

        /*
 14 . . . . . O O . . . . . . . . . . . . 
 15 . . . O O X . O . . . . . . . . . . . 
 16 . O . O X . X O . O . . . . . . . . . 
 17 . O X X . . X X O . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221020_4()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 16, Content.White);

            g.GameInfo.targetPoints.Add(new Point(2, 17));

            for (int x = 0; x <= 8; x++)
            {
                for (int y = 17; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(4, 16));
            gi.movablePoints.Add(new Point(5, 16));
            gi.movablePoints.Add(new Point(6, 15));
            gi.movablePoints.Add(new Point(5, 15));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 16));
            gi.killMovablePoints.Add(new Point(9, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(4, 18))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(4, 18)), true);
        }

        /*
 12 . . X X X X . . . . . . . . . . . . . 
 13 . . X O O . X X . . . . . . . . . . . 
 14 . X O X O . O . X . . . . . . . . . . 
 15 . X O . . . . O . . . . . . . . . . . 
 16 . X . O O O O X X . . . . . . . . . . 
 17 . . X X X X X . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221020_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(8, 14, Content.Black);
            g.SetupMove(8, 16, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(3, 16));

            for (int x = 2; x <= 7; x++)
            {
                for (int y = 13; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(8, 15));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(6, 15))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(6, 15)), true);
        }

        /*
 13 . . . X X X . . . . . . . . . . . . . 
 14 . . . X O O X X . . . . . . . . . . . 
 15 . . X O . O O X . . . . . . . . . . . 
 16 . . X O . X O O X X . . . . . . . . . 
 17 . X X O . . . . O X . . . . . . . . . 
 18 . . . X O . . . O X . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221020_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(8, 18, Content.White);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(9, 18, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(3, 16));

            for (int x = 2; x <= 7; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(5, 17))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(5, 17)), true);
        }

        /*
 12 . . . X X X . . . . . . . . . . . . . 
 13 . . . . . . X . . . . . . . . . . . . 
 14 X X X X . . X . . . . . . . . . . . . 
 15 . O O . . . . . . . . . . . . . . . . 
 16 . X O . . O X . . . . . . . . . . . . 
 17 O X O . O X . X . . . . . . . . . . . 
 18 . X O O O X . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221020_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(5, 18, Content.Black);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(6, 15));
            gi.killMovablePoints.Add(new Point(4, 13));
            gi.killMovablePoints.Add(new Point(5, 13));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(3, 16))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(3, 16)), true);
        }

        /*
 14 . . . X . . . . . . . . . . . . . . . 
 15 . . X . . X X X X X . . . . . . . . . 
 16 . X O O O O O O O X . . . . . . . . . 
 17 . X X O X . . . . O X . . . . . . . . 
 18 . . X O X . . . . . X . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221020_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(9, 15, Content.Black);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(9, 17, Content.White);
            g.SetupMove(10, 17, Content.Black);
            g.SetupMove(10, 18, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 2; x <= 9; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(3, 15));
            gi.killMovablePoints.Add(new Point(4, 15));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(8, 18))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(8, 18)), true);
        }

        /*
 13 . . . X X X X . . . . . . . . . . . . 
 14 . X . X O O O X . . . . . . . . . . . 
 15 . . X O . O X X . . . . . . . . . . . 
 16 . X O O O O O X . . . . . . . . . . . 
 17 X O O . . X O X . . . . . . . . . . . 
 18 . . . . . . X . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221020_3()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(6, 18, Content.Black);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 7; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(4, 15));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 15));
            gi.killMovablePoints.Add(new Point(8, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(3, 18))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(3, 18)), true);
        }

        /*
 12 . X . X . . . . . . . . . . . . . . . 
 13 . X X . X . . . . . . . . . . . . . . 
 14 O X O . . . X . . . . . . . . . . . . 
 15 . O . . O . . . . . . . . . . . . . . 
 16 . . . X O . X . . . . . . . . . . . . 
 17 . . O O X X . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221019_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 16, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 17));

            for (int x = 0; x <= 4; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(3, 13));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(5, 14));
            gi.killMovablePoints.Add(new Point(5, 15));
            gi.killMovablePoints.Add(new Point(5, 16));
            gi.killMovablePoints.Add(new Point(5, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(2, 16))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(2, 16)), true);
        }


        /*
 12 . O . . . . . . . . . . . . . . . . . 
 13 . . . . . . . . . . . . . . . . . . . 
 14 . O O O . . . . . . . . . . . . . . . 
 15 . . X X O O . . . . . . . . . . . . . 
 16 . O X . X O . . . . . . . . . . . . . 
 17 . . X O X O . O . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221018_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(7, 17, Content.White);

            g.GameInfo.targetPoints.Add(new Point(2, 17));

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(6, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 15))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 15)), true);
        }


        /*
 13 X X X . X . . . . . . . . . . . . . . 
 14 O . . X . . . . . . . . . . . . . . . 
 15 . . . . X . . . . . . . . . . . . . . 
 16 . O . O X . . . . . . . . . . . . . . 
 17 . . . O X . . . . . . . . . . . . . . 
 18 O . . O X . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221018_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(0, 18, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(3, 17));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 15))) != null, true);
            /*g.MakeMove(1, 17);
            g.MakeMove(2, 17);
            g.MakeMove(1, 18);
            g.MakeMove(2, 15);
            g.MakeMove(1, 14);
            g.MakeMove(1, 15);
            g.MakeMove(3, 15);

            g.MakeMove(0, 17);
            g.MakeMove(0, 16);
            g.MakeMove(0, 17);
            g.MakeMove(0, 18);
            g.MakeMove(0, 15);
            g.MakeMove(2, 14);*/

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 15)), true);
            /*
                        Game game = SearchAnswer(g);
                        Point move = game.Board.LastMove.Value;
                        Assert.AreEqual(move.Equals(new Point(1, 15)), true);*/
        }


        /*
 11 . . O . . . . . . . . . . . . . . . . 
 12 . . . O . . . . . . . . . . . . . . . 
 13 . . O X X . . . . . . . . . . . . . . 
 14 . . O O X . . . . . . . . . . . . . . 
 15 . X X X O X . . . . . . . . . . . . . 
 16 . . . . O X . . . . . . . . . . . . . 
 17 . O . O . X . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221018_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);

            g.GameInfo.targetPoints.AddRange(new List<Point>() { new Point(1, 17), new Point(3, 17) });

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(6, 18));

            gi.movablePoints.Add(new Point(0, 13));
            gi.movablePoints.Add(new Point(1, 14));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(3, 16))) != null, true);
            /*g.MakeMove(2, 17);
            g.MakeMove(2, 16);
            g.MakeMove(3, 16);
            g.MakeMove(2, 18);*/
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(3, 16)), true);
        }

        /*
 11 X X X X . X . . . . . . . . . . . . . 
 12 X O O O X . . . . . . . . . . . . . . 
 13 O . . O O X . . . . . . . . . . . . . 
 14 . . . . . X . . . . . . . . . . . . . 
 15 O O X O O X . . . . . . . . . . . . . 
 16 X O O X X . . . . . . . . . . . . . . 
 17 X X X . . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221018_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 11, Content.Black);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(0, 13, Content.White);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 11, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 4; x++)
            {
                for (int y = 12; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 14))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 14)), true);
        }


        /*
 14 X X X X . . . . . . . . . . . . . . . 
 15 O O O X . X . . . . . . . . . . . . . 
 16 . . . O X . . . . . . . . . . . . . . 
 17 X . O O O X X . . . . . . . . . . . . 
 18 . . . . X O . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221018_4()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(5, 18, Content.White);
            g.SetupMove(6, 17, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 17));

            for (int x = 0; x <= 4; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(5, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(6, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 17))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 17)), true);
        }

        /*
 13 . . . . . O O O . . . . . . . . . . . 
 14 . O O O O X X O . . . . . . . . . . . 
 15 . O X X X . X O . . . . . . . . . . . 
 16 . X X O X X X O . . . . . . . . . . . 
 17 . O X O X O O . O . . . . . . . . . . 
 18 . . O . O . O . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221018_3()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(7, 13, Content.White);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(8, 17, Content.White);

            g.GameInfo.targetPoints.Add(new Point(2, 17));

            for (int x = 0; x <= 6; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(14, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 18))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 18)), true);
        }


        /*
 15 . O O O . . . . . . . . . . . . . . . 
 16 X X X O O O . . . . . . . . . . . . . 
 17 . . . X X O . . . . . . . . . . . . . 
 18 O . . X X O . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221018_2()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(0, 18, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(5, 18, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(15, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 18))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 18)), true);
        }

        /*
 13 . O O O . . . . . . . . . . . . . . . 
 14 O . . X O . . . . . . . . . . . . . . 
 15 . X . . O . . . . . . . . . . . . . . 
 16 . . . . O . . . . . . . . . . . . . . 
 17 X . X O O . . . . . . . . . . . . . . 
 18 . X . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221021_2()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.White);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(1, 18));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 12));
            gi.movablePoints.Add(new Point(4, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 16))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 16)), true);
        }

        /*
  9 X X X . . . . . . . . . . . . . . . . 
 10 O O X . . . . . . . . . . . . . . . . 
 11 O . O X X . . . . . . . . . . . . . . 
 12 O O O O X . . . . . . . . . . . . . . 
 13 . . . . X . . . . . . . . . . . . . . 
 14 . . . . X . . . . . . . . . . . . . . 
 15 . O . O X . . . . . . . . . . . . . . 
 16 X O . X . . . . . . . . . . . . . . . 
 17 X O X . X . . . . . . . . . . . . . . 
 18 . X X . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221021_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 9, Content.Black);
            g.SetupMove(0, 10, Content.White);
            g.SetupMove(0, 11, Content.White);
            g.SetupMove(0, 12, Content.White);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 9, Content.Black);
            g.SetupMove(1, 10, Content.White);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 9, Content.Black);
            g.SetupMove(2, 10, Content.Black);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 16));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 11; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 17));
            gi.movablePoints.Add(new Point(0, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 14))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 14)), true);
        }

        /*
  9 . . . . . X X X . . . . . . . . . . . 
 10 . . . . X . O . X . . . . . . . . . . 
 11 . . X X X O . O X . . . . . . . . . . 
 12 . . X O . O . O X . . . . . . . . . . 
 13 . . X O . . . O O X . . . . . . . . . 
 14 . . X . . . . . O X . . . . . . . . . 
 15 . . X . O O O X X X . . . . . . . . . 
 16 . . . X X X X . . . . . . . . . . . . 
 17 . . . . . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221021_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 10, Content.Black);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 9, Content.Black);
            g.SetupMove(5, 11, Content.White);
            g.SetupMove(5, 12, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 9, Content.Black);
            g.SetupMove(6, 10, Content.White);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(7, 9, Content.Black);
            g.SetupMove(7, 11, Content.White);
            g.SetupMove(7, 12, Content.White);
            g.SetupMove(7, 13, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(8, 10, Content.Black);
            g.SetupMove(8, 11, Content.Black);
            g.SetupMove(8, 12, Content.Black);
            g.SetupMove(8, 13, Content.White);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(9, 13, Content.Black);
            g.SetupMove(9, 14, Content.Black);
            g.SetupMove(9, 15, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(5, 12));

            for (int x = 4; x <= 8; x++)
            {
                for (int y = 10; y <= 15; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(3, 14));
            gi.movablePoints.Add(new Point(3, 15));
            gi.killMovablePoints.AddRange(gi.movablePoints);

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(6, 14))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(6, 14)), true);
        }

        /*
 10 . X . . . . . . . . . . . . . . . . . 
 11 . . . . . . . . . . . . . . . . . . . 
 12 . X X X . . . . . . . . . . . . . . . 
 13 . . O . X . . . . . . . . . . . . . . 
 14 . . O . X . . . . . . . . . . . . . . 
 15 . . . X . . . . . . . . . . . . . . . 
 16 . . O X . . . . . . . . . . . . . . . 
 17 . . O X . X . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221021_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.White);
            Game g = new Game(gi);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 2; x++)
            {
                for (int y = 12; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(3, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 11));
            gi.killMovablePoints.Add(new Point(3, 13));
            gi.killMovablePoints.Add(new Point(3, 14));
            gi.killMovablePoints.Add(new Point(4, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 18))) != null, true);
            /*g.MakeMove(1, 18);
            g.MakeMove(0, 17);
            g.MakeMove(1, 13);
            g.MakeMove(2, 15);
            g.MakeMove(1, 15);
            g.MakeMove(1, 16);*/
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 18)), true);
        }

        /*
 11 X X X . . . . . . . . . . . . . . . . 
 12 . O X . . . . . . . . . . . . . . . . 
 13 . O X . . . . . . . . . . . . . . . . 
 14 . O O X . . . . . . . . . . . . . . . 
 15 . . O X . . . . . . . . . . . . . . . 
 16 . . O X . . . . . . . . . . . . . . . 
 17 . O X X . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221022_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 11, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 2; x++)
            {
                for (int y = 12; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(3, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(0, 15))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 15)), true);
        }

        /*
 14 O O O O O . . . . . . . . . . . . . . 
 15 O X X . . O . . . . . . . . . . . . . 
 16 X . . X . . O . . . . . . . . . . . . 
 17 X . . . . X O . . . . . . . . . . . . 
 18 . . . . . . O . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221022_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.White);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(6, 18, Content.White);
            g.GameInfo.targetPoints.Add(new Point(3, 16));
            g.GameInfo.targetPoints.Add(new Point(0, 17));

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(2, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(2, 17)), true);
        }

        /*
 13 . X X . . . . . . . . . . . . . . . . 
 14 O O X . . . . . . . . . . . . . . . . 
 15 . . O X . . . . . . . . . . . . . . . 
 16 . . O X . . . . . . . . . . . . . . . 
 17 . X O X . . . . . . . . . . . . . . . 
 18 . O . . . . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221023_3()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(4, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 16))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 16)), true);
        }

        /*
 12 . O O . . . . . . . . . . . . . . . . 
 13 O X O . . . . . . . . . . . . . . . . 
 14 . X O . . . . . . . . . . . . . . . . 
 15 X . X O . . . . . . . . . . . . . . . 
 16 . . X O . . . . . . . . . . . . . . . 
 17 . . X O . O . . . . . . . . . . . . . 
 18 . . O X . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221023_4()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.White);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 2; x++)
            {
                for (int y = 12; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(3, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 11));
            gi.killMovablePoints.Add(new Point(4, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 16))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 16)) || move.Equals(new Point(1, 17)), true);
        }

        /*
 10 . X X . . . . . . . . . . . . . . . . 
 11 . O O X . . . . . . . . . . . . . . . 
 12 . O X X . X . . . . . . . . . . . . . 
 13 . O O X X O . . . . . . . . . . . . . 
 14 X O O X O X . . . . . . . . . . . . . 
 15 . X X O O X X . . . . . . . . . . . . 
 16 X . X O . O X . . . . . . . . . . . . 
 17 . O X O O . O . . . . . . . . . . . . 
 18 . . O . . . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221023_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 10, Content.Black);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 14));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 11; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 10));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.movablePoints.Add(new Point(4, 18));
            gi.killMovablePoints.Add(new Point(0, 9));
            gi.survivalPoints.Add(new Point(2, 16));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 18))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 15)) || move.Equals(new Point(1, 18)), true);
        }

        /*
 11 . O O O . . . . . . . . . . . . . . . 
 12 . X . . O . . . . . . . . . . . . . . 
 13 . X . . O . O . . . . . . . . . . . . 
 14 . . X X O X . O . . . . . . . . . . . 
 15 X X . O X X . . . . . . . . . . . . . 
 16 . O . . O X . O . . . . . . . . . . . 
 17 . . O . O X . O . . . . . . . . . . . 
 18 . X O . O X . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221023_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(5, 18, Content.Black);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 14));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 11; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 10));
            gi.survivalPoints.Add(new Point(4, 16));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(2, 16))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(2, 16)), true);
        }

        /*
 12 . O O O . . . . . . . . . . . . . . . 
 13 X X X . O . . . . . . . . . . . . . . 
 14 X O . X O . . . . . . . . . . . . . . 
 15 O . . . . O . . . . . . . . . . . . . 
 16 . O X X O . . . . . . . . . . . . . . 
 17 . X O O O . . . . . . . . . . . . . . 
 18 . . X X . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221023_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 12; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(4, 15));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(4, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 15))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 15)), true);
        }

        /*
 12 . . . . . X X X . . . . . . . . . . . 
 13 . . . . X O O X . . . . . . . . . . . 
 14 . X . X . X O X . . . . . . . . . . . 
 15 . . X O . . O X . . . . . . . . . . . 
 16 . X O . O . O . . . . . . . . . . . . 
 17 . X O . . . O X X . . . . . . . . . . 
 18 . O . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221023_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(6, 12, Content.Black);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 12, Content.Black);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 2; x <= 6; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 18));
            gi.movablePoints.Add(new Point(1, 18));
            gi.movablePoints.Add(new Point(0, 17));
            gi.movablePoints.Add(new Point(7, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 16));
            gi.killMovablePoints.Add(new Point(8, 18));
            gi.killMovablePoints.Add(new Point(7, 16));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(4, 15))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(4, 15)), true);
        }

        /*
 12 . . . . . X X X . . . . . . . . . . . 
 13 . . . . X O O X . . . . . . . . . . . 
 14 . X . X . X O X . . . . . . . . . . . 
 15 . . X O . . O X . . . . . . . . . . . 
 16 . X O . O . O . . . . . . . . . . . . 
 17 . X O . . . O X X . . . . . . . . . . 
 18 . O . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221024_3()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 10, Content.White);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(8, 17, Content.Black);
            g.SetupMove(9, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(3, 15));

            for (int x = 0; x <= 9; x++)
            {
                for (int y = 17; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(10, 18));
            gi.killMovablePoints.Add(new Point(3, 14));
            gi.killMovablePoints.Add(new Point(4, 14));
            gi.killMovablePoints.Add(new Point(5, 13));
            gi.killMovablePoints.Add(new Point(6, 14));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(6, 18))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(6, 18)), true);
        }

        /*
 11 . . O . . . . . . . . . . . . . . . . 
 12 . O . . . . . . . . . . . . . . . . . 
 13 . X O O O . . . . . . . . . . . . . . 
 14 . X X X O . X . . . . . . . . . . . . 
 15 O . X O X . . . . . . . . . . . . . . 
 16 . X X O X . X X . . . . . . . . . . . 
 17 X X O O O O O X . . . . . . . . . . . 
 18 . O . O . X O . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221024_4()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(5, 18, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 17));

            for (int x = 0; x <= 4; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 12));
            gi.movablePoints.Add(new Point(5, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.movablePoints.Add(new Point(0, 11));
            gi.killMovablePoints.Add(new Point(5, 16));
            gi.killMovablePoints.Add(new Point(7, 17));
            gi.killMovablePoints.Add(new Point(7, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(0, 13))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(moveResult.HasFlag(ConfirmAliveResult.Dead), true);
        }


        /*
 10 . X . . . . . . . . . . . . . . . . . 
 11 . . . . . . . . . . . . . . . . . . . 
 12 . X X . . . . . . . . . . . . . . . . 
 13 O O X . . . . . . . . . . . . . . . . 
 14 . O O X . . . . . . . . . . . . . . . 
 15 . X O X . . . . . . . . . . . . . . . 
 16 X X O X X X . . . . . . . . . . . . . 
 17 . X O O O X . . . . . . . . . . . . . 
 18 . X O . X X . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221024_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.White);
            Game g = new Game(gi);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(5, 18, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 2; x++)
            {
                for (int y = 12; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(3, 18));
            gi.movablePoints.Add(new Point(4, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 11));
            g.MakeMove(0, 13);
            g.MakeMove(4, 18);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(0, 15))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 15)), true);
        }


        /*
 14 . O O O . . . . . . . . . . . . . . . 
 15 . O X X X X . . . . . . . . . . . . . 
 16 . X O O . . . . . . . . . . . . . . . 
 17 . X O X O X X . . . . . . . . . . . . 
 18 . X O . . O . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221025_2()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(5, 18, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(6, 16));
            gi.killMovablePoints.Add(new Point(6, 18));
            gi.movablePoints.Add(new Point(0, 14));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(3, 18))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(3, 18)), true);
        }

        /*
 10 . X . . . . . . . . . . . . . . . . . 
 11 . X . X . . . . . . . . . . . . . . . 
 12 . O O X . . . . . . . . . . . . . . . 
 13 . . . X . . . . . . . . . . . . . . . 
 14 . . O X . . . . . . . . . . . . . . . 
 15 . O O X . . . . . . . . . . . . . . . 
 16 . X O X . . . . . . . . . . . . . . . 
 17 O O X . X . . . . . . . . . . . . . . 
 18 . X . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221025_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 2; x++)
            {
                for (int y = 12; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 11));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(3, 18));
            gi.killMovablePoints.Add(new Point(2, 11));
            gi.killMovablePoints.Add(new Point(0, 10));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 13))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 13)), true);
        }

        /*
  9 . . X . . . . . . . . . . . . . . . . 
 10 . X . . . . . . . . . . . . . . . . . 
 11 O O X X X . . . . . . . . . . . . . . 
 12 . O O O . X . . . . . . . . . . . . . 
 13 . . X . . X . . . . . . . . . . . . . 
 14 . . O O . X . . . . . . . . . . . . . 
 15 . O X X X . . . . . . . . . . . . . . 
 16 X O X . . . . . . . . . . . . . . . . 
 17 X O X . . . . . . . . . . . . . . . . 
 18 . X . . . . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221025_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 11, Content.White);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 9, Content.Black);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 14));

            for (int x = 0; x <= 4; x++)
            {
                for (int y = 11; y <= 15; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 16));
            gi.movablePoints.Add(new Point(0, 17));
            gi.movablePoints.Add(new Point(0, 18));
            gi.movablePoints.Add(new Point(1, 18));
            gi.movablePoints.Add(new Point(2, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(3, 18));
            gi.killMovablePoints.Add(new Point(0, 10));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 13))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 13)), true);
        }

        /*
 14 . . X X X X X . . . . . . . . . . . . 
 15 . . X O O O X . X . . . . . . . . . . 
 16 . X O . . . O O X . . . . . . . . . . 
 17 . X O . O . . O X . X . . . . . . . . 
 18 . X X . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221025_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(8, 17, Content.Black);
            g.SetupMove(10, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(6, 16));
            g.GameInfo.targetPoints.Add(new Point(2, 17));

            for (int x = 2; x <= 8; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(9, 18));
            gi.killMovablePoints.Add(new Point(7, 15));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(5, 18))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(5, 18)), true);
        }

        /*
 13 . . X X X . . . . . . . . . . . . . . 
 14 . O . O X . . . . . . . . . . . . . . 
 15 . X O O X . . . . . . . . . . . . . . 
 16 . X . O X . . . . . . . . . . . . . . 
 17 . O O X O X . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221026_4()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 15));

            for (int x = 0; x <= 4; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(5, 18));
            gi.movablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(6, 18));
            gi.killMovablePoints.Add(new Point(1, 12));
            gi.killMovablePoints.Add(new Point(0, 11));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(2, 16))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(2, 16)), true);
        }

        /*
 13 . . . . O O O . . . . . . . . . . . . 
 14 . . . . O X X O O . . . . . . . . . . 
 15 . . . O X O X X O . . . . . . . . . . 
 16 . O . O . . X O O . O . . . . . . . . 
 17 . . O X X . . X X O . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221026_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(8, 17, Content.Black);
            g.SetupMove(9, 17, Content.White);
            g.SetupMove(10, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(3, 17));

            for (int x = 3; x <= 8; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(5, 14));
            gi.movablePoints.Add(new Point(6, 14));
            gi.movablePoints.Add(new Point(2, 18));
            gi.movablePoints.Add(new Point(9, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 18));
            gi.killMovablePoints.Add(new Point(10, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(5, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(5, 17)), true);
        }

        /*
 10 . . . X X X X . . . . . . . . . . . . 
 11 . . . X O O X . . . . . . . . . . . . 
 12 . . X O O . O X . . . . . . . . . . . 
 13 . X X . . . O X . . . . . . . . . . . 
 14 . X . O . . O X . . . . . . . . . . . 
 15 . . O . . O X . . . . . . . . . . . . 
 16 . X X O O . X . . . . . . . . . . . . 
 17 . . . X X X X . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221026_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(3, 10, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 10, Content.Black);
            g.SetupMove(4, 11, Content.White);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 10, Content.Black);
            g.SetupMove(5, 11, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 10, Content.Black);
            g.SetupMove(6, 11, Content.Black);
            g.SetupMove(6, 12, Content.White);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 12, Content.Black);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 14, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 12));

            for (int x = 2; x <= 5; x++)
            {
                for (int y = 12; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 15));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(5, 14))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(5, 14)), true);
        }

        /*
 12 . X . . . . . . . . . . . . . . . . . 
 13 . . . . . . . . . . . . . . . . . . . 
 14 . X X X X . . . . . . . . . . . . . . 
 15 X O . O X . . X . . . . . . . . . . . 
 16 X . . O X . X . . . . . . . . . . . . 
 17 O O . O . . . X . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221026_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 17));

            for (int x = 0; x <= 4; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(5, 17));
            gi.movablePoints.Add(new Point(5, 18));
            gi.movablePoints.Add(new Point(6, 17));
            gi.movablePoints.Add(new Point(6, 18));
            gi.movablePoints.Add(new Point(7, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(7, 15));
            gi.killMovablePoints.Add(new Point(5, 16));
            gi.killMovablePoints.Add(new Point(8, 18));

            g.MakeMove(0, 16);
            g.MakeMove(1, 15);
            g.MakeMove(0, 15);
            g.MakeMove(0, 17);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 18))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game m = new Game(g);
            m.Board.LastMoves.Clear();
            Game game = SearchAnswer(m);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 18)), true);
        }

        /*
 13 . . X . . . . . . . . . . . . . . . . 
 14 . X . . . . . . . . . . . . . . . . . 
 15 . O X . . . . . . . . . . . . . . . . 
 16 O . O X X X X X . . . . . . . . . . . 
 17 . . O X O O O X . . . . . . . . . . . 
 18 . . X O O . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221027_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 17));

            for (int x = 0; x <= 7; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 15));
            gi.movablePoints.Add(new Point(1, 15));
            gi.movablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(8, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            GameTryMove tryMove = new GameTryMove(g, new Point(0, 17));
            Boolean isRedundant = RedundantMoveHelper.SuicidalRedundantMove(tryMove);
            Assert.AreEqual(isRedundant, false);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(0, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 17)), true);
        }


        /*
 11 X X X . . . . . . . . . . . . . . . . 
 12 O O X . . . . . . . . . . . . . . . . 
 13 O O X . . . . . . . . . . . . . . . . 
 14 . X O X X . . . . . . . . . . . . . . 
 15 O X O O O X . . . . . . . . . . . . . 
 16 . O O X X . X . . . . . . . . . . . . 
 17 . O X O X . . . . . . . . . . . . . . 
 18 . . X . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221027_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 11, Content.Black);
            g.SetupMove(0, 12, Content.White);
            g.SetupMove(0, 13, Content.White);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 2; x++)
            {
                for (int y = 12; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }

            for (int x = 3; x <= 5; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(6, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(6, 17));
            gi.killMovablePoints.Add(new Point(7, 18));
            g.MakeMove(2, 18);
            g.MakeMove(3, 17);
            g.MakeMove(4, 17);
            g.MakeMove(0, 15);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(0, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            g.Board.LastMoves.Clear();
            g = SearchAnswer(g);
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 17)), true);
        }

        /*
 13 . . X . . . . . . . . . . . . . . . . 
 14 . . . X X . . . . . . . . . . . . . . 
 15 X X X O O X X . . . . . . . . . . . . 
 16 . O O . . . . . . . . . . . . . . . . 
 17 . . . . O X X . . . . . . . . . . . . 
 18 . O X . . O . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221028_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(5, 18, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(6, 16));
            gi.killMovablePoints.Add(new Point(6, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(0, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 17)), true);
        }

        /*
 10 . X X . . . . . . . . . . . . . . . . 
 11 . . . X X X . . . . . . . . . . . . . 
 12 O . O . O X . . . . . . . . . . . . . 
 13 . . . . O O X . . . . . . . . . . . . 
 14 . O O X . O X . . . . . . . . . . . . 
 15 . X X O O O X . . . . . . . . . . . . 
 16 . O X O X X . . . . . . . . . . . . . 
 17 . X . X . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221028_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 12, Content.White);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 10, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 11, Content.Black);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 14));

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 11; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 10));
            gi.movablePoints.Add(new Point(2, 17));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 9));
            gi.killMovablePoints.Add(new Point(0, 17));
            gi.killMovablePoints.Add(new Point(2, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(2, 13))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(2, 13)), true);
        }

        /*
 10 . X X . . . . . . . . . . . . . . . . 
 11 . . . X X X . . . . . . . . . . . . . 
 12 O . O . O X . . . . . . . . . . . . . 
 13 . . . . O O X . . . . . . . . . . . . 
 14 . O O X . O X . . . . . . . . . . . . 
 15 . X X O O O X . . . . . . . . . . . . 
 16 . O X O X X . . . . . . . . . . . . . 
 17 . X . X . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221029_3()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(5, 18, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 18, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 16));

            for (int x = 2; x <= 4; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 18));
            gi.killMovablePoints.Add(new Point(6, 16));
            gi.killMovablePoints.Add(new Point(6, 17));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(3, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(3, 17)), true);
        }

        /*
 12 . . O O . . . . . . . . . . . . . . . 
 13 . O X O . . . . . . . . . . . . . . . 
 14 . O X . O . . . . . . . . . . . . . . 
 15 O X X X O . . . . . . . . . . . . . . 
 16 . O O X X O . . O . . . . . . . . . . 
 17 . . . . X O . O . . . . . . . . . . . 
 18 . . . O X X X . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221029_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(5, 18, Content.Black);
            g.SetupMove(6, 18, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 15));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 12; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 11));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 11));
            gi.killMovablePoints.Add(new Point(0, 10));
            gi.killMovablePoints.Add(new Point(7, 18));
            gi.killMovablePoints.Add(new Point(6, 17));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(0, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 17)), true);
        }

        /*
 14 X X X X X . . . . . . . . . . . . . . 
 15 . O . . X . . . . . . . . . . . . . . 
 16 . O O . X . . . . . . . . . . . . . . 
 17 . . . O X . . . . . . . . . . . . . . 
 18 . . O . X . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221029_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(3, 18))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(3, 18)), true);
        }

        /*
 11 . . O O O . . . . . . . . . . . . . . 
 12 . O X X . . . . . . . . . . . . . . . 
 13 . . O X . O . . . . . . . . . . . . . 
 14 . O O X . . . . . . . . . . . . . . . 
 15 . O X X . O . . . . . . . . . . . . . 
 16 O X O . X O . . . . . . . . . . . . . 
 17 . X O . X O . . . . . . . . . . . . . 
 18 . . X X O O . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221030_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 11, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(5, 18, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 15));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 11; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 10));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 9));
            gi.killMovablePoints.Add(new Point(1, 10));
            gi.killMovablePoints.Add(new Point(4, 15));
            gi.killMovablePoints.Add(new Point(4, 14));
            gi.killMovablePoints.Add(new Point(4, 13));
            gi.killMovablePoints.Add(new Point(4, 12));
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(n => n.Move.Equals(new Point(0, 15))) != null, true);
            Assert.AreEqual(RedundantMoveHelper.RedundantSurvivalLeapMove(new GameTryMove(g, new Point(0, 11))), true);
            Assert.AreEqual(RedundantMoveHelper.RedundantSurvivalLeapMove(new GameTryMove(g, new Point(0, 12))), true);
            Assert.AreEqual(RedundantMoveHelper.RedundantSurvivalLeapMove(new GameTryMove(g, new Point(0, 13))), true);
            g.MakeMove(0, 15);
            g.MakeMove(0, 14);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(n => n.Move.Equals(new Point(0, 17))) != null, true);
        }

        /*
 13 . . X X X . . . . . . . . . . . . . . 
 14 . . X O O X X . . . . . . . . . . . . 
 15 . . X O . O X . . . . . . . . . . . . 
 16 . X O O O O O X X . X . . . . . . . . 
 17 . X O . X . . . . . . . . . . . . . . 
 18 . X . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221030_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(10, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 17));

            for (int x = 2; x <= 7; x++)
            {
                for (int y = 17; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(4, 15));
            gi.movablePoints.Add(new Point(8, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(8, 17));
            gi.killMovablePoints.Add(new Point(9, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(3, 18))) != null, true);

            /*g.MakeMove(3, 18);
            g.MakeMove(2, 18);
            g.MakeMove(6, 17);
            g.MakeMove(5, 17);
            g.MakeMove(5, 18);
            g.MakeMove(7, 17);*/
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(3, 18)), true);
        }

        /*
 13 . . . . . . . . . X . . . . . . . . . 
 14 . . . . . X X X . . X . . . . . . . . 
 15 . . . . . . O . O . . . X X . . . . . 
 16 . . X X X . O . O O O O O X . . . . . 
 17 . . X O O O O X X O X X X . . . . . . 
 18 . . . . . . . . O X . X . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221031_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(8, 17, Content.Black);
            g.SetupMove(8, 18, Content.White);
            g.SetupMove(9, 13, Content.Black);
            g.SetupMove(9, 16, Content.White);
            g.SetupMove(9, 17, Content.White);
            g.SetupMove(9, 18, Content.Black);
            g.SetupMove(10, 14, Content.Black);
            g.SetupMove(10, 16, Content.White);
            g.SetupMove(10, 17, Content.Black);
            g.SetupMove(11, 16, Content.White);
            g.SetupMove(11, 17, Content.Black);
            g.SetupMove(11, 18, Content.Black);
            g.SetupMove(12, 15, Content.Black);
            g.SetupMove(12, 16, Content.White);
            g.SetupMove(12, 17, Content.Black);
            g.SetupMove(13, 15, Content.Black);
            g.SetupMove(13, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(4, 17));

            for (int x = 2; x <= 13; x++)
            {
                for (int y = 17; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(14, 18));
            gi.movablePoints.Add(new Point(7, 15));
            gi.movablePoints.Add(new Point(7, 16));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 18));
            gi.killMovablePoints.Add(new Point(14, 17));
            gi.killMovablePoints.Add(new Point(15, 18));

            gi.killMovablePoints.Add(new Point(5, 16));
            gi.killMovablePoints.Add(new Point(5, 15));
            gi.killMovablePoints.Add(new Point(8, 14));
            gi.killMovablePoints.Add(new Point(9, 15));
            gi.killMovablePoints.Add(new Point(10, 15));
            gi.killMovablePoints.Add(new Point(11, 15));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(3, 18))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(3, 18)), true);
        }

        /*
  8 . X . . . . . . . . . . . . . . . . . 
  9 . X . . . . . . . . . . . . . . . . . 
 10 . O X X . . . . . . . . . . . . . . . 
 11 . O . . X . . . . . . . . . . . . . . 
 12 . . O O X . . . . . . . . . . . . . . 
 13 . O . X X . . . . . . . . . . . . . . 
 14 . . O . . . . . . . . . . . . . . . . 
 15 O . . . X . . . . . . . . . . . . . . 
 16 X O O X . . . . . . . . . . . . . . . 
 17 X X X . X . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221031_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 8, Content.Black);
            g.SetupMove(1, 9, Content.Black);
            g.SetupMove(1, 10, Content.White);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 10, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 10, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 13));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 10; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 9));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 8));
            gi.killMovablePoints.Add(new Point(4, 14));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(0, 12))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 12)), true);
        }

        /*
 11 . O . . . . . . . . . . . . . . . . . 
 12 . . . . . . . . . . . . . . . . . . . 
 13 . O O O O O . . . . . . . . . . . . . 
 14 . . X X X O . . . . . . . . . . . . . 
 15 . . X . X O . . . . . . . . . . . . . 
 16 . X O O X O . . . . . . . . . . . . . 
 17 . X O X O O . O . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221101_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(7, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(1, 17));
            g.GameInfo.targetPoints.Add(new Point(2, 15));

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(6, 18));
            g.MakeMove(3, 17);
            g.MakeMove(2, 16);
            g.MakeMove(1, 16);
            g.MakeMove(2, 17);
            g.MakeMove(4, 16);
            g.MakeMove(4, 17);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(3, 18))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            g.Board.LastMoves.Clear();
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(3, 18)), true);
        }

        /*
 11 . X X . . . . . . . . . . . . . . . . 
 12 . . . X . . . . . . . . . . . . . . . 
 13 . O O . . . . . . . . . . . . . . . . 
 14 O X X X X X X . . . . . . . . . . . . 
 15 O O O X . O . X . . . . . . . . . . . 
 16 . . O X X O . . X . . . . . . . . . . 
 17 . . . O X O . X . . . . . . . . . . . 
 18 . . . . O . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221102_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(6, 18));
            gi.movablePoints.Add(new Point(0, 13));
            gi.movablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 11));
            gi.killMovablePoints.Add(new Point(1, 12));
            gi.killMovablePoints.Add(new Point(2, 12));
            gi.killMovablePoints.Add(new Point(3, 13));
            gi.killMovablePoints.Add(new Point(4, 15));
            gi.killMovablePoints.Add(new Point(6, 15));
            gi.killMovablePoints.Add(new Point(6, 16));
            gi.killMovablePoints.Add(new Point(6, 17));
            gi.killMovablePoints.Add(new Point(7, 18));
            /*g.MakeMove(1, 17);
            g.MakeMove(0, 17);
            g.MakeMove(2, 17);
            g.MakeMove(3, 18);
            g.MakeMove(2, 18);
            g.MakeMove(5, 18);
            g.Board.LastMoves.Clear();*/
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 17)), true);
        }


        /*
 11 . O . . . . . . . . . . . . . . . . . 
 12 X O . O . . . . . . . . . . . . . . . 
 13 . . O . . O . . . . . . . . . . . . . 
 14 . X O . X . . . . . . . . . . . . . . 
 15 . O X X . . O . . . . . . . . . . . . 
 16 . O X X O O . . . . . . . . . . . . . 
 17 . . O O X . O O . . . . . . . . . . . 
 18 . . . . . . X . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221109_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(6, 18, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 15));

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            for (int x = 0; x <= 1; x++)
            {
                for (int y = 13; y <= 15; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(6, 18));
            gi.movablePoints.Add(new Point(0, 12));
            gi.movablePoints.Add(new Point(3, 14));
            gi.movablePoints.Add(new Point(4, 15));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 11));
            gi.killMovablePoints.Add(new Point(7, 18));
            gi.killMovablePoints.Add(new Point(3, 13));
            gi.killMovablePoints.Add(new Point(4, 13));
            gi.killMovablePoints.Add(new Point(5, 14));
            gi.killMovablePoints.Add(new Point(5, 15));

            g.MakeMove(1, 17);
            g.MakeMove(1, 16);
            g.MakeMove(2, 16);
            g.MakeMove(2, 17);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 18))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            g.Board.LastMoves.Clear();
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 18)), true);

        }

        /*
 12 . . X . . . . . . . . . . . . . . . . 
 13 . X . X . X . . . . . . . . . . . . . 
 14 . . O . . . . . . . . . . . . . . . . 
 15 O O O X X X O . . . . . . . . . . . . 
 16 X X X O O X O . . . . . . . . . . . . 
 17 . . X O O O O . . . . . . . . . . . . 
 18 . . . X . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221112_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 12));

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(6, 18));

            gi.movablePoints.Add(new Point(0, 14));
            gi.movablePoints.Add(new Point(1, 14));
            gi.movablePoints.Add(new Point(2, 13));
            gi.movablePoints.Add(new Point(3, 14));
            gi.survivalPoints.Add(new Point(2, 15));
            g.MakeMove(2, 17);
            g.MakeMove(3, 17);
            g.MakeMove(3, 18);
            g.MakeMove(4, 17);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(0, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            g.Board.LastMoves.Clear();
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 17)), true);
        }

        /*
 14 X X X . . . . . . . . . . . . . . . . 
 15 . . . X X X . . . . . . . . . . . . . 
 16 . O . X O X X . X . . . . . . . . . . 
 17 O X . O . O X O . X . . . . . . . . . 
 18 . . . . O . O . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221112_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(9, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(0, 17));
            g.GameInfo.targetPoints.Add(new Point(4, 18));

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }

            gi.movablePoints.Add(new Point(6, 18));
            gi.movablePoints.Add(new Point(7, 17));
            gi.movablePoints.Add(new Point(7, 18));
            gi.movablePoints.Add(new Point(8, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(9, 18));
            gi.killMovablePoints.Add(new Point(8, 17));
            gi.killMovablePoints.Add(new Point(7, 16));

            g.MakeMove(3, 16);
            g.MakeMove(3, 17);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 18))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            g.Board.LastMoves.Clear();
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 18)), true);
        }

        /*
 14 X X . . . . . . . . . . . . . . . . . 
 15 O O X X X . . . . . . . . . . . . . . 
 16 . . O O X . . . . . . . . . . . . . . 
 17 . . . O O X . . . . . . . . . . . . . 
 18 . X . . O X . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221120_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(5, 18, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 4; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 17)), true);
        }

        /*
 14 . . . O . . . . . . . . . . . . . . . 
 15 . O O . . O O O . . . . . . . . . . . 
 16 . O X X X X X O . . . . . . . . . . . 
 17 O X . . . O X O . . . . . . . . . . . 
 18 . X . . O . O . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221124_2()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 7; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 15));
            gi.killMovablePoints.Add(new Point(3, 15));
            gi.killMovablePoints.Add(new Point(4, 15));
            gi.killMovablePoints.Add(new Point(8, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(3, 18))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(3, 18)), true);
        }

        /*
 12 X X X . . . . . . . . . . . . . . . . 
 13 O O X . . . . . . . . . . . . . . . . 
 14 . O . . . . . . . . . . . . . . . . . 
 15 . O X X X . . . . . . . . . . . . . . 
 16 X X O O X . . . . . . . . . . . . . . 
 17 . O . . X . . . . . . . . . . . . . . 
 18 . . . O . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221125_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(0, 13, Content.White);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 4; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(5, 18));
            gi.killMovablePoints.Add(new Point(2, 14));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(2, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(2, 17)), true);
        }

        /*
 11 . . . . O O O O . . . . . . . . . . . 
 12 . . O O X X X O . . . . . . . . . . . 
 13 . O O X O . X O . . . . . . . . . . . 
 14 . O X X O . X X O . . . . . . . . . . 
 15 . O X X . O . X O . . . . . . . . . . 
 16 . . O X X X X X O . . . . . . . . . . 
 17 . . O O O X O O O . . . . . . . . . . 
 18 . . . . O O . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221126_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 11, Content.White);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(5, 11, Content.White);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(5, 18, Content.White);
            g.SetupMove(6, 11, Content.White);
            g.SetupMove(6, 12, Content.Black);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 11, Content.White);
            g.SetupMove(7, 12, Content.White);
            g.SetupMove(7, 13, Content.White);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(3, 16));

            for (int x = 2; x <= 7; x++)
            {
                for (int y = 12; y <= 17; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);

            g.MakeMove(6, 14);
            g.MakeMove(5, 15);
            g.MakeMove(5, 16);
            g.MakeMove(2, 13);
            g.MakeMove(3, 14);
            g.MakeMove(4, 17);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(5, 14))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            g.Board.LastMoves.Clear();
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(5, 14)), true);
        }


        /*
 12 . . X . . . . . . . . . . . . . . . . 
 13 . . . . . . . . . . . . . . . . . . . 
 14 X X X X O O . . . . . . . . . . . . . 
 15 O O O O X O . . . . . . . . . . . . . 
 16 . O . X X O . . . . . . . . . . . . . 
 17 X O X . X O . . . . . . . . . . . . . 
 18 . O . . X O . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221128_2()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(5, 18, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 17));

            for (int x = 0; x <= 4; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);

            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(moveResult.HasFlag(ConfirmAliveResult.BothAlive), true);
        }

        /*
 12 . . O . . . . . . . . . . . . . . . . 
 13 . . . . . . . . . . . . . . . . . . . 
 14 . O O X X . . . . . . . . . . . . . . 
 15 . O X O . X . . . . . . . . . . . . . 
 16 . X X O O X . . . . . . . . . . . . . 
 17 . O X O . X . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221209_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 17));

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(6, 18));
            gi.movablePoints.Add(new Point(0, 14));
            /*
                        g.MakeMove(0, 17);
                        g.MakeMove(1, 18);
                        g.MakeMove(2, 18);
                        g.MakeMove(3, 18);
                        g.MakeMove(0, 18);*/

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(0, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 17)), true);
        }

        /*
  4 . X X . . . . . . . . . . . . . . . . 
  5 . O O X X X . . . . . . . . . . . . . 
  6 O . . O . . . . . . . . . . . . . . . 
  7 . O O O X X . . . . . . . . . . . . . 
  8 . . . . O X . . . . . . . . . . . . . 
  9 . . . O O X . . . . . . . . . . . . . 
 10 . . . X O X . . . . . . . . . . . . . 
 11 . O O O X O O . . . . . . . . . . . . 
 12 O X X X X . . . . . . . . . . . . . . 
 13 . O . X . O . . . . . . . . . . . . . 
 14 O . X . O . . . . . . . . . . . . . . 
 15 . . X . . . . . . . . . . . . . . . . 
 16 . . X O . . . . . . . . . . . . . . . 
 17 X X O . O . . . . . . . . . . . . . . 
 18 . O . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221206_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 6, Content.White);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 4, Content.Black);
            g.SetupMove(1, 5, Content.White);
            g.SetupMove(1, 7, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 4, Content.Black);
            g.SetupMove(2, 5, Content.White);
            g.SetupMove(2, 7, Content.White);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 5, Content.Black);
            g.SetupMove(3, 6, Content.White);
            g.SetupMove(3, 7, Content.White);
            g.SetupMove(3, 9, Content.White);
            g.SetupMove(3, 10, Content.Black);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 5, Content.Black);
            g.SetupMove(4, 7, Content.Black);
            g.SetupMove(4, 8, Content.White);
            g.SetupMove(4, 9, Content.White);
            g.SetupMove(4, 10, Content.White);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 5, Content.Black);
            g.SetupMove(5, 7, Content.Black);
            g.SetupMove(5, 8, Content.Black);
            g.SetupMove(5, 9, Content.Black);
            g.SetupMove(5, 10, Content.Black);
            g.SetupMove(5, 11, Content.White);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(6, 11, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 2; x++)
            {
                for (int y = 7; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            for (int x = 3; x <= 4; x++)
            {
                for (int y = 8; y <= 13; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(3, 18));
            gi.killMovablePoints.Add(new Point(5, 12));
            gi.killMovablePoints.Add(new Point(4, 13));
            gi.killMovablePoints.Add(new Point(3, 14));
            gi.killMovablePoints.Add(new Point(3, 15));

            g.MakeMove(1, 12);
            g.MakeMove(1, 11);
            g.MakeMove(2, 12);
            g.MakeMove(0, 12);
            g.MakeMove(0, 13);
            g.MakeMove(0, 14);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(0, 15))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 15)), true);
        }

        /*
 13 X X X X . . . . . . . . . . . . . . . 
 14 X O O . X . . . . . . . . . . . . . . 
 15 O . . O X . . . . . . . . . . . . . . 
 16 . . O X X . X . . . . . . . . . . . . 
 17 . . O . . X . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20221216_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 4; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(5, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(6, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(0, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 17)), true);
        }

        /*
 11 O O O O . . . . . . . . . . . . . . . 
 12 X X X O . . . . . . . . . . . . . . . 
 13 X . X O . . . . . . . . . . . . . . . 
 14 . . X O . . . . . . . . . . . . . . . 
 15 . . X O . . . . . . . . . . . . . . . 
 16 . . . O . . . . . . . . . . . . . . . 
 17 X X O O . . . . . . . . . . . . . . . 
 18 . O X . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221229_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.White);
            Game g = new Game(gi);
            g.SetupMove(0, 11, Content.White);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);

            g.GameInfo.targetPoints.Add(new Point(2, 15));
            for (int x = 0; x <= 2; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(3, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 16))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 16)), true);
        }

        /*
  9 . X X . . . . . . . . . . . . . . . . 
 10 . X O X X . . . . . . . . . . . . . . 
 11 . . O O X . . . . . . . . . . . . . . 
 12 . . . O . X . . . . . . . . . . . . . 
 13 . O . . O X . . . . . . . . . . . . . 
 14 . . O O X . . . . . . . . . . . . . . 
 15 . O X X X . . . . . . . . . . . . . . 
 16 . X . . . . . . . . . . . . . . . . . 
 17 . . . . . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221229_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 9, Content.Black);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 9, Content.Black);
            g.SetupMove(2, 10, Content.White);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(3, 10, Content.Black);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(4, 10, Content.Black);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 14));
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 10; y <= 15; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 16));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 9));
            gi.killMovablePoints.Add(new Point(0, 17));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 16))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 16)), true);
        }


        /*
 13 . . . . X X X X X . . . . . . . . . . 
 14 . . . . X O O O O X X . . . . . . . . 
 15 . . . X . . . . O O X . . . . . . . . 
 16 . . X . X O . X O O X . . . . . . . . 
 17 . . X O O . O O X X X . . . . . . . . 
 18 . . . . . . . . X . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221230_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(8, 13, Content.Black);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(8, 18, Content.Black);
            g.SetupMove(9, 14, Content.Black);
            g.SetupMove(9, 15, Content.White);
            g.SetupMove(9, 16, Content.White);
            g.SetupMove(10, 14, Content.Black);
            g.SetupMove(10, 15, Content.Black);
            g.SetupMove(10, 16, Content.Black);
            g.SetupMove(10, 17, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(3, 17));
            g.GameInfo.targetPoints.Add(new Point(5, 14));

            for (int x = 3; x <= 10; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(2, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 18));
            gi.killMovablePoints.Add(new Point(11, 18));

            g.MakeMove(7, 16);
            g.MakeMove(7, 17);
            g.MakeMove(8, 17);
            g.MakeMove(8, 16);
            g.MakeMove(9, 17);
            g.MakeMove(8, 15);
            g.Board.LastMoves.Clear();
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);

            GameTryMove tryMove = new GameTryMove(g, new Point(6, 16));
            Boolean isRedundant = RedundantMoveHelper.SuicidalRedundantMove(tryMove);
            Assert.AreEqual(isRedundant, false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(6, 16))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(6, 16)), true);
        }

        /*
 14 . O . . . . . . X . . . . . . . . . . 
 15 . . O O O X X X . . . . . . . . . . . 
 16 O O X X X O O O X X X X . . . . . . . 
 17 O X O . X X O . O O O X . . . . . . . 
 18 . . . X . . . O . . . X . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20221231_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 18, Content.White);
            g.SetupMove(8, 14, Content.Black);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(9, 17, Content.White);
            g.SetupMove(10, 16, Content.Black);
            g.SetupMove(10, 17, Content.White);
            g.SetupMove(11, 16, Content.Black);
            g.SetupMove(11, 17, Content.Black);
            g.SetupMove(11, 18, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 10; x++)
            {
                for (int y = 17; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.survivalPoints.Add(new Point(5, 16));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            GameTryMove tryMove = new GameTryMove(g, new Point(8, 18));
            Boolean isRedundant = RedundantMoveHelper.RedundantTigerMouthMove(tryMove);
            Assert.AreEqual(isRedundant, false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(8, 18))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(8, 18)), true);
        }

        /*
 13 . X . . . . . . . . . . . . . . . . . 
 14 . X . X . . . . . . . . . . . . . . . 
 15 X O . . X X X X . . . . . . . . . . . 
 16 O O O O O O O O X X X . . . . . . . . 
 17 X . X . O . . X O O X . . . . . . . . 
 18 . . X . X X O . O O X . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20230103_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(8, 18, Content.White);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(9, 17, Content.White);
            g.SetupMove(9, 18, Content.White);
            g.SetupMove(10, 16, Content.Black);
            g.SetupMove(10, 17, Content.Black);
            g.SetupMove(10, 18, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 9; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(15, 18));
            gi.movablePoints.Add(new Point(14, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(2, 15));
            gi.killMovablePoints.Add(new Point(3, 15));
            g.MakeMove(5, 18);
            g.MakeMove(0, 16);
            g.MakeMove(4, 18);
            g.MakeMove(6, 18);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(6, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            g.Board.LastMoves.Clear();
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(6, 17)), true);
        }

        /*
  9 . X . . . . . . . . . . . . . . . . . 
 10 . X . . . . . . . . . . . . . . . . . 
 11 O . . . . . . . . . . . . . . . . . . 
 12 . X X X . . . . . . . . . . . . . . . 
 13 X O O X . . . . . . . . . . . . . . . 
 14 X O O O X . . . . . . . . . . . . . . 
 15 . X O . X . . . . . . . . . . . . . . 
 16 X O . . X X . . . . . . . . . . . . . 
 17 . O . . O X . . . . . . . . . . . . . 
 18 . O O X X X . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20230121_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 11, Content.White);
            g.SetupMove(1, 9, Content.Black);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(5, 18, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 14));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 12; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(4, 17));
            gi.movablePoints.Add(new Point(0, 11));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 11));
            gi.killMovablePoints.Add(new Point(0, 10));

            g.MakeMove(0, 14);
            g.MakeMove(1, 16);
            g.MakeMove(0, 13);
            g.MakeMove(0, 15);

            g.MakeMove(1, 15);
            g.MakeMove(2, 15);
            g.MakeMove(0, 16);
            g.MakeMove(1, 14);
            g.Board.LastMoves.Clear();
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(0, 12))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(2, 16)) || move.Equals(new Point(0, 12)), true);
        }


        /*
 11 X X X X X X . . . . . . . . . . . . . 
 12 X O O O O O X X X . . . . . . . . . . 
 13 O O X X X O O O O X X . . . . . . . . 
 14 X . X O X X X X O O X . . . . . . . . 
 15 O . O O O O X O . O X . . . . . . . . 
 16 X . . O X X X X O O X . . . . . . . . 
 17 O O X X X O O O O X X . . . . . . . . 
 18 O O O O O O . X X X . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20230422_8()
        {
            Game g = Scenario_20230422_8();

            /*alive
                        g.MakeMove(1, 15);
                        g.MakeMove(1, 14);
                        g.MakeMove(2, 16);
                        g.MakeMove(1, 16);
                        g.MakeMove(2, 15);
                        g.MakeMove(0, 15);*/
            /*both alive
                        g.MakeMove(1, 15);
                        g.MakeMove(1, 14);
                        g.MakeMove(2, 16);
                        g.MakeMove(1, 16);
                        g.MakeMove(0, 15);
                        g.MakeMove(2, 15);
                        g.MakeMove(0, 15);
                        g.MakeMove(3, 15);
                        g.MakeMove(1, 15);
                        g.MakeMove(4, 15);
                        g.MakeMove(5, 15);
                        g.MakeMove(8, 15);
                        g.MakeMove(6, 18);*/
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(1, 15))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 15)), true);
        }

        public static Game Scenario_20230422_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 11, Content.Black);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(0, 13, Content.White);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(0, 18, Content.White);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(5, 11, Content.Black);
            g.SetupMove(5, 12, Content.White);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(5, 18, Content.White);
            g.SetupMove(6, 12, Content.Black);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 12, Content.Black);
            g.SetupMove(7, 13, Content.White);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(7, 18, Content.Black);
            g.SetupMove(8, 12, Content.Black);
            g.SetupMove(8, 13, Content.White);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(8, 18, Content.Black);
            g.SetupMove(9, 13, Content.Black);
            g.SetupMove(9, 14, Content.White);
            g.SetupMove(9, 15, Content.White);
            g.SetupMove(9, 16, Content.White);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(9, 18, Content.Black);
            g.SetupMove(10, 13, Content.Black);
            g.SetupMove(10, 14, Content.Black);
            g.SetupMove(10, 15, Content.Black);
            g.SetupMove(10, 16, Content.Black);
            g.SetupMove(10, 17, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(1, 17));

            for (int x = 0; x <= 8; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            return g;
        }

        /*
 11 . . . . . . X X X . . . . . . . . . . 
 12 . . . . X X O O . X . . . . . . . . . 
 13 . . X X O O O . . . X . . . . . . . . 
 14 . . X O O . . . . . . . . . . . . . . 
 15 . . . . . X . . . . X . . . . . . . . 
 16 . . X O O X O . . . X . . . . . . . . 
 17 . . X O . O . . . . X . . . . . . . . 
 18 . . X . O . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20230423_8()
        {
            Game g = Scenario_20230423_8();
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(6, 15))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(6, 15)), true);
            return;
        }

        public static Game Scenario_20230423_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 11, Content.Black);
            g.SetupMove(6, 12, Content.White);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 11, Content.Black);
            g.SetupMove(7, 12, Content.White);
            g.SetupMove(8, 11, Content.Black);
            g.SetupMove(9, 12, Content.Black);
            g.SetupMove(10, 13, Content.Black);
            g.SetupMove(10, 15, Content.Black);
            g.SetupMove(10, 16, Content.Black);
            g.SetupMove(10, 17, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(3, 17));

            for (int x = 3; x <= 10; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(8, 13));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(11, 18));
            gi.killMovablePoints.Add(new Point(10, 14));
            return g;
        }


        /*
  8 . X X . . . . . . . . . . . . . . . . 
  9 X . O X X . . . . . . . . . . . . . . 
 10 . . O O X . . . . . . . . . . . . . . 
 11 X X . O O X . . . . . . . . . . . . . 
 12 X O . . . X . . . . . . . . . . . . . 
 13 O O . . O X . . . . . . . . . . . . . 
 14 O O . O X X . . . . . . . . . . . . . 
 15 . X X O O X . . . . . . . . . . . . . 
 16 . O O . O X . . . . . . . . . . . . . 
 17 . O X O X X . . . . . . . . . . . . . 
 18 . X X X . . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20230427_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 9, Content.Black);
            g.SetupMove(0, 11, Content.Black);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(0, 13, Content.White);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(1, 8, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 8, Content.Black);
            g.SetupMove(2, 9, Content.White);
            g.SetupMove(2, 10, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 9, Content.Black);
            g.SetupMove(3, 10, Content.White);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 9, Content.Black);
            g.SetupMove(4, 10, Content.Black);
            g.SetupMove(4, 11, Content.White);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 11, Content.Black);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(1, 14));

            for (int x = 0; x <= 4; x++)
            {
                for (int y = 9; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 8));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 7));
            gi.killMovablePoints.Add(new Point(5, 18));

            g.MakeMove(2, 13);
            g.MakeMove(0, 15);
            g.MakeMove(2, 12);
            g.MakeMove(2, 11);

            g.MakeMove(2, 14);
            g.MakeMove(0, 16);
            g.MakeMove(0, 17);
            g.MakeMove(0, 18);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(3, 16))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            g.Board.LastMoves.Clear();
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(3, 16)), true);
        }

        /*
 13 . . . . . . O O O . O . . . . . . . . 
 14 . . . O O O X X O . . . . . . . . . . 
 15 . . . O X X X . X O . . . . . . . . . 
 16 . . O X X O . O X O . . . . . . . . . 
 17 . O . O X O . . X O . . . . . . . . . 
 18 . . . O X X X X O O . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20230430_8()
        {
            Game g = Scenario_20230430_8();

            g.MakeMove(7, 14);
            g.MakeMove(8, 14);
            g.MakeMove(6, 14);
            g.MakeMove(7, 16);
            g.MakeMove(8, 17);
            g.MakeMove(5, 16);
            g.MakeMove(4, 16);
            g.MakeMove(8, 18);

            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(moveResult.HasFlag(ConfirmAliveResult.BothAlive), true);
        }


        public static Game Scenario_20230430_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(5, 18, Content.Black);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 18, Content.Black);
            g.SetupMove(7, 13, Content.White);
            g.SetupMove(7, 18, Content.Black);
            g.SetupMove(8, 13, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(9, 15, Content.White);
            g.SetupMove(9, 16, Content.White);
            g.SetupMove(9, 17, Content.White);
            g.SetupMove(9, 18, Content.White);
            g.SetupMove(10, 13, Content.White);
            g.GameInfo.targetPoints.Add(new Point(5, 15));

            for (int x = 3; x <= 8; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(9, 18));
            return g;
        }

        /*
 13 . . . . . . . . X X . . . . . . . . . 
 14 . . . . X . X X O . X . . . . . . . . 
 15 . . X . . . . O X O . X . . . . . . . 
 16 . . . X X O O O . O O X . . . . . . . 
 17 . . X O O X . . O X O X . . . . . . . 
 18 . . . . . . X O . X X X . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20230501_05()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 18, Content.Black);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 18, Content.White);
            g.SetupMove(8, 13, Content.Black);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 13, Content.Black);
            g.SetupMove(9, 15, Content.White);
            g.SetupMove(9, 16, Content.White);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(9, 18, Content.Black);
            g.SetupMove(10, 14, Content.Black);
            g.SetupMove(10, 16, Content.White);
            g.SetupMove(10, 17, Content.White);
            g.SetupMove(10, 18, Content.Black);
            g.SetupMove(11, 15, Content.Black);
            g.SetupMove(11, 16, Content.Black);
            g.SetupMove(11, 17, Content.Black);
            g.SetupMove(11, 18, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(5, 16));

            for (int x = 3; x <= 10; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(2, 18));
            gi.movablePoints.Add(new Point(8, 15));
            gi.movablePoints.Add(new Point(10, 15));
            gi.movablePoints.Add(new Point(8, 14));
            gi.movablePoints.Add(new Point(9, 14));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(5, 15));
            gi.killMovablePoints.Add(new Point(6, 15));
            gi.killMovablePoints.Add(new Point(1, 18));

            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(6, 17))) != null, true);
            g.MakeMove(6, 17);
            g.MakeMove(7, 17);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(5, 18))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            g.Board.LastMoves.Clear();
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(5, 18)), true);
        }


        /*
 13 . . X . . . . . . . . . . . . . . . . 
 14 . . . X X X . . . . . . . . . . . . . 
 15 X X X . . . X X X . . . . . . . . . . 
 16 . X O O O O . O X . . . . . . . . . . 
 17 X O O . X X . O . X X . . . . . . . . 
 18 . X X . O . . . O . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20230505_8()
        {
            Game g = Scenario_20230505_8();
            g.MakeMove(5, 17);
            g.MakeMove(4, 18);
            g.MakeMove(4, 17);

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            GameTryMove tryMove = new GameTryMove(g, new Point(5, 18));
            Boolean isSuicidal = RedundantMoveHelper.SuicidalRedundantMove(tryMove);
            Assert.AreEqual(isSuicidal, false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(5, 18))) != null, true);
        }

        public static Game Scenario_20230505_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(8, 18, Content.White);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(10, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 17));

            for (int x = 0; x <= 8; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(9, 18));
            return g;
        }

        /*
 13 . X . X . . . . . . . . . . . . . . . 
 14 . X . X . . . . . . . . . . . . . . . 
 15 . O O X . X X . . . . . . . . . . . . 
 16 O X X O O . . . . . . . . . . . . . . 
 17 . X O X O X X . . . . . . . . . . . . 
 18 . O . . X . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20230513_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 17, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(3, 16));

            for (int x = 0; x <= 4; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 15));
            gi.movablePoints.Add(new Point(0, 14));
            gi.movablePoints.Add(new Point(5, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(6, 18));
            gi.killMovablePoints.Add(new Point(5, 16));
            gi.killMovablePoints.Add(new Point(4, 15));
            gi.killMovablePoints.Add(new Point(2, 14));
            gi.killMovablePoints.Add(new Point(0, 13));
            g.MakeMove(1, 17);
            g.MakeMove(1, 18);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(0, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 17)), true);
        }

        /*
  9 . . O . . . . . . . . . . . . . . . . 
 10 . . . O O O . . . . . . . . . . . . . 
 11 O O O X X O . . . . . . . . . . . . . 
 12 O X X . X O . . . . . . . . . . . . . 
 13 X X X X X O . . . . . . . . . . . . . 
 14 . O O X O O . . . . . . . . . . . . . 
 15 O . O O X X X . . . . . . . . . . . . 
 16 X . . X . . . . . . . . . . . . . . . 
 17 . X X . . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20230517_2()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 11, Content.White);
            g.SetupMove(0, 12, Content.White);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 9, Content.White);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 10, Content.White);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 10, Content.White);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(5, 10, Content.White);
            g.SetupMove(5, 11, Content.White);
            g.SetupMove(5, 12, Content.White);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 15));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 12; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(2, 16)) || move.Equals(new Point(1, 15)), true);
        }


        /*
 13 . X . . . . . . . . . . . . . . . . . 
 14 . . X X X . . . . . . . . . . . . . . 
 15 X X O O . X . . . . . . . . . . . . . 
 16 O O O . O . X . . . . . . . . . . . . 
 17 . X X O . . X . . . . . . . . . . . . 
 18 . . . O . . X . . . . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20230603_4()
        {
            Game g = Scenario_20230603_4();
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(n => n.Move.Equals(new Point(0, 17))) != null, true);

            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(0, 17)), true);
        }

        public static Game Scenario_20230603_4()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(6, 18, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 15));

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            return g;
        }


        /*
 15 . X X X X X . . . . . . . . . . . . . 
 16 . X O O O O X X X X . . . . . . . . . 
 17 . O X X . . O O O X . . . . . . . . . 
 18 . . . X O O . . O X . . . . . . . . . 
         */
        [TestMethod]
        public void DailyGoProblems_20230604_2()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 18, Content.White);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(8, 18, Content.White);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(9, 18, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 8; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 15));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);

            GameTryMove tryMove = new GameTryMove(g, new Point(6, 18));
            Boolean isSuicidal = RedundantMoveHelper.SuicidalRedundantMove(tryMove);
            Assert.AreEqual(isSuicidal, false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(6, 18))) != null, true);
        }



        /*
 13 X X X X . . . . . . . . . . . . . . . 
 14 X O O . X . . . . . . . . . . . . . . 
 15 O O . O X . . . . . . . . . . . . . . 
 16 . . O X X . . . . . . . . . . . . . . 
 17 . . . O X . . . . . . . . . . . . . . 
 18 . . . . X . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20230812()
        {
            if (!MonteCarloGame.useLeelaZero) return;
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            g.MakeMove(1, 17);
            g.MakeMove(2, 17);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            GameTryMove tryMove = new GameTryMove(g, new Point(0, 18));
            Boolean isRedundant = RedundantMoveHelper.RedundantNeuralNetMove(tryMove);
            Assert.AreEqual(isRedundant, true);
        }


        /*
 11 . O . . . . . . . . . . . . . . . . . 
 12 . . . . . . . . . . . . . . . . . . . 
 13 . O O . . . . . . . . . . . . . . . . 
 14 . X O . O . . . . . . . . . . . . . . 
 15 . . X O O X . . . . . . . . . . . . . 
 16 . X X X O . . . . . . . . . . . . . . 
 17 O . X . O . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20230813()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 15, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 2; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(3, 17));
            gi.movablePoints.Add(new Point(3, 18));
            gi.movablePoints.Add(new Point(4, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(5, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 13))) != null, true);
        }

        /*
 14 O O O O O O . . . . . . . . . . . . . 
 15 X X X X O X X . . . . . . . . . . . . 
 16 . O . X X O X . . . . . . . . . . . . 
 17 . . O . X O X . . . . . . . . . . . . 
 18 . . . O . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20250311_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.White);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 17));

            for (int x = 0; x <= 6; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(7, 18));
            g.MakeMove(3, 18);
            g.MakeMove(4, 17);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            GameTryMove tryMove = new GameTryMove(g, new Point(5, 18));
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(tryMove), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(5, 18))) != null, true);

            GameTryMove tryMove2 = new GameTryMove(g, new Point(0, 18));
            Assert.AreEqual(RedundantMoveHelper.RedundantFillerMove(tryMove2), true);
        }

        /*
 10 . . . O O . . . . . . . . . . . . . . 
 11 . O O X X O O O . . . . . . . . . . . 
 12 . O X . X X X O . . . . . . . . . . . 
 13 . O X O O O . X O O . . . . . . . . . 
 14 . O X . . X X . X O . . . . . . . . . 
 15 . O . X . . . X . . . . . . . . . . . 
 16 . O . . . . . . O . . . . . . . . . . 
 17 . . . O O O O O . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20250326_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(3, 10, Content.White);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 10, Content.White);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 11, Content.White);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 11, Content.White);
            g.SetupMove(6, 12, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 11, Content.White);
            g.SetupMove(7, 12, Content.White);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 13, Content.White);
            g.SetupMove(8, 14, Content.Black);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(9, 13, Content.White);
            g.SetupMove(9, 14, Content.White);

            g.GameInfo.targetPoints.Add(new Point(5, 14));

            for (int x = 2; x <= 7; x++)
            {
                for (int y = 11; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(8, 14));
            gi.movablePoints.Add(new Point(8, 15));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(2, 17));
            gi.killMovablePoints.Add(new Point(9, 15));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);

            GameTryMove move = new GameTryMove(g, new Point(7, 14));
            Boolean isRedundant = RedundantMoveHelper.FindPotentialEye(move);
            Assert.AreEqual(isRedundant, false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(7, 14))) != null, true);
        }

        /*
  7 . O O . . . . . . . . . . . . . . . . 
  8 . . O . . . . . . . . . . . . . . . . 
  9 . . . O . . . . . . . . . . . . . . . 
 10 . . . O O . . . . . . . . . . . . . . 
 11 . . O X . O . . . . . . . . . . . . . 
 12 . O . X . O . . . . . . . . . . . . . 
 13 . . X . O . . . . . . . . . . . . . . 
 14 . . X O . . . . . . . . . . . . . . . 
 15 . . X O . . . . . . . . . . . . . . . 
 16 . . X O . . . . . . . . . . . . . . . 
 17 . X O . O O . . . . . . . . . . . . . 
 18 . . . O . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20250403_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 7, Content.White);
            g.SetupMove(2, 7, Content.White);
            g.SetupMove(2, 8, Content.White);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 9, Content.White);
            g.SetupMove(3, 10, Content.White);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 10, Content.White);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 11, Content.White);
            g.SetupMove(5, 12, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 16));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 11; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }

            for (int x = 0; x <= 2; x++)
            {
                for (int y = 7; y <= 10; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }

            gi.movablePoints.Add(new Point(4, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(5, 18));
            gi.killMovablePoints.Add(new Point(0, 6));
            gi.killMovablePoints.Add(new Point(4, 11));
            gi.killMovablePoints.Add(new Point(4, 12));
            g.MakeMove(1, 17);
            g.MakeMove(3, 18);
            g.MakeMove(2, 15);
            g.MakeMove(1, 12);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);

            GameTryMove tryMove = new GameTryMove(g, new Point(1, 11));
            Boolean isSuicidal = RedundantMoveHelper.SuicidalRedundantMove(tryMove);
            Assert.AreEqual(isSuicidal, false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(1, 11))) != null, true);
        }

        /*
 12 X X X . . . . . . . . . . . . . . . . 
 13 X O O X X . . . . . . . . . . . . . . 
 14 O X O O X . . . . . . . . . . . . . . 
 15 . X X O X . X X . . . . . . . . . . . 
 16 O . X O O O O X . . . . . . . . . . . 
 17 . O X O . X O X . . . . . . . . . . . 
 18 . X O . . . O . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20250420_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 16));

            for (int x = 0; x <= 4; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(5, 17));
            gi.movablePoints.Add(new Point(5, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(5, 15));
            gi.killMovablePoints.Add(new Point(7, 18));
            g.MakeMove(1, 18);
            g.MakeMove(0, 16);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 18))) != null, true);
        }


        /*
 10 . X X . . . . . . . . . . . . . . . . 
 11 . O X . X . . . . . . . . . . . . . . 
 12 . O . . . . . . . . . . . . . . . . . 
 13 X O O . X . . . . . . . . . . . . . . 
 14 O . O . . . . . . . . . . . . . . . . 
 15 . O X X X . . . . . . . . . . . . . . 
 16 . X . O . X . . . . . . . . . . . . . 
 17 . . . . . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20250714_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(2, 10, Content.Black);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 14));

            for (int x = 0; x <= 1; x++)
            {
                for (int y = 10; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }

            for (int x = 2; x <= 4; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }

            gi.movablePoints.Add(new Point(5, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 9));
            gi.killMovablePoints.Add(new Point(2, 12));
            gi.killMovablePoints.Add(new Point(3, 13));
            gi.killMovablePoints.Add(new Point(3, 14));
            gi.killMovablePoints.Add(new Point(5, 17));
            gi.killMovablePoints.Add(new Point(6, 18));
            g.MakeMove(1, 16);
            g.MakeMove(0, 14);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 15))) != null, true);

            GameTryMove tryMove = new GameTryMove(g, new Point(3, 17));
            tryMove.IsLeapMove = RedundantMoveHelper.RedundantKillLeapMove(tryMove);
            Assert.AreEqual(tryMove.IsLeapMove, true);
        }

        /*
 12 . X . . . . . . . . . . . . . . . . . 
 13 . . . . . . . . . . . . . . . . . . . 
 14 . X X X . . . . . . . . . . . . . . . 
 15 . O O O X X . . . . . . . . . . . . . 
 16 . . . X O O X . . . . . . . . . . . . 
 17 . . . O . . X . X . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20250727_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(8, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 15));

            for (int x = 0; x <= 5; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 14));
            gi.movablePoints.Add(new Point(6, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(7, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 17))) != null, true);
        }

        /*
 13 . . O O . . . . . . . . . . . . . . . 
 14 O O . . O . . . . . . . . . . . . . . 
 15 . X X . O . . . . . . . . . . . . . . 
 16 . . . . O . . . . . . . . . . . . . . 
 17 . . . X O . . . . . . . . . . . . . . 
 18 . . . X O . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20250830_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(4, 18, Content.White);
            g.GameInfo.targetPoints.Add(new Point(1, 15));

            for (int x = 0; x <= 3; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(2, 17))) != null, true);
        }

        /*
 14 . . . . O O O O O O . . . . . . . . . 
 15 . . . . . X X X X O . . . . . . . . . 
 16 . . . O . X O O X . O . . . . . . . . 
 17 . . . O . X O O X . O . O . . . . . . 
 18 . . . . . . O O . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20250920_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.White);
            Game g = new Game(gi);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(7, 18, Content.White);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(8, 17, Content.Black);
            g.SetupMove(9, 14, Content.White);
            g.SetupMove(9, 15, Content.White);
            g.SetupMove(10, 16, Content.White);
            g.SetupMove(10, 17, Content.White);
            g.SetupMove(12, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(5, 17));

            for (int x = 3; x <= 10; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(4, 15));
            gi.killMovablePoints.Add(new Point(2, 18));
            gi.killMovablePoints.Add(new Point(11, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(5, 18))) != null, true);
        }

        /*
  6 . . O . . O . . . . . . . . . . . . . 
  7 . O . O . . . . . . . . . . . . . . . 
  8 . X . O . O . . . . . . . . . . . . . 
  9 . O . X X O . . . . . . . . . . . . . 
 10 . . O O X O . . . . . . . . . . . . . 
 11 . O X O X O . . . . . . . . . . . . . 
 12 X O X X X O . . . . . . . . . . . . . 
 13 O X . X X O . . . . . . . . . . . . . 
 14 . X O X X O . . . . . . . . . . . . . 
 15 X X . X O . . . . . . . . . . . . . . 
 16 O X X O O . . . . . . . . . . . . . . 
 17 O O O . . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20251210_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(0, 13, Content.White);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 7, Content.White);
            g.SetupMove(1, 8, Content.Black);
            g.SetupMove(1, 9, Content.White);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 6, Content.White);
            g.SetupMove(2, 10, Content.White);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 7, Content.White);
            g.SetupMove(3, 8, Content.White);
            g.SetupMove(3, 9, Content.Black);
            g.SetupMove(3, 10, Content.White);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 9, Content.Black);
            g.SetupMove(4, 10, Content.Black);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 6, Content.White);
            g.SetupMove(5, 8, Content.White);
            g.SetupMove(5, 9, Content.White);
            g.SetupMove(5, 10, Content.White);
            g.SetupMove(5, 11, Content.White);
            g.SetupMove(5, 12, Content.White);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.White);
            g.GameInfo.targetPoints.Add(new Point(1, 15));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 7; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 6));
            gi.killMovablePoints.Add(new Point(4, 8));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 9))) != null, true);
        }

        /*
 12 . . . . . . . . X . . . . . . . . . . 
 13 X . X . . . . . . X . . . . . . . . . 
 14 . X . X X X X X O . X . . . . . . . . 
 15 X O O O X O . O . . X . . . . . . . . 
 16 . X X O X O . . O X . . . . . . . . . 
 17 X X O O O . O X O X . . . . . . . . . 
 18 . . X . X . O O X X . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260103_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(8, 12, Content.Black);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(8, 18, Content.Black);
            g.SetupMove(9, 13, Content.Black);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(9, 18, Content.Black);
            g.SetupMove(10, 14, Content.Black);
            g.SetupMove(10, 15, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(3, 16));
            for (int x = 0; x <= 9; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(8, 13));
            g.MakeMove(7, 17);
            g.MakeMove(7, 18);
            g.MakeMove(4, 18);
            g.MakeMove(3, 17);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(5, 17))) != null, true);
            g.MakeMove(3, 18);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(1, 18))) != null, true);
        }

        /*
 13 . X X . X . . . . . . . . . . . . . . 
 14 . X O X . . . . . . . . . . . . . . . 
 15 . . O O X X X . . . . . . . . . . . . 
 16 . . . . O O X . . . . . . . . . . . . 
 17 . O . O . . X . . . . . . . . . . . . 
 18 . . . . X . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260111_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 15));
            for (int x = 0; x <= 6; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 14));
            gi.movablePoints.Add(new Point(6, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(7, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(1, 18))), false);
            Assert.AreEqual(RedundantMoveHelper.RedundantKillLeapMove(new GameTryMove(g, new Point(1, 18))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(1, 18))) != null, true);
        }

        /*
 14 . X X X X X X X . . . . . . . . . . . 
 15 . X O O O O O X . . . . . . . . . . . 
 16 X O O X X O O X . . . . . . . . . . . 
 17 X O . X O . O X . . . . . . . . . . . 
 18 . X X . O . O X . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260112_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(7, 18, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 15));
            for (int x = 0; x <= 6; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 14));
            g.MakeMove(3, 17);
            g.MakeMove(4, 17);
            g.MakeMove(4, 16);
            g.MakeMove(4, 18);
            g.MakeMove(3, 16);
            g.MakeMove(5, 16);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            GameTryMove tryMove = new GameTryMove(g, new Point(5, 17));
            Boolean isRedundant = RedundantMoveHelper.SuicidalRedundantMove(tryMove);
            Assert.AreEqual(isRedundant, false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(5, 17))) != null, true);
        }


        /*
  8 . X . . . . . . . . . . . . . . . . . 
  9 . O X X . . . . . . . . . . . . . . . 
 10 . X O X . . . . . . . . . . . . . . . 
 11 . X O X . . . . . . . . . . . . . . . 
 12 O X O X X X . . . . . . . . . . . . . 
 13 X O O O O X . . . . . . . . . . . . . 
 14 X X . X O X . . . . . . . . . . . . . 
 15 O O X . O X . . . . . . . . . . . . . 
 16 O O O O X X . . . . . . . . . . . . . 
 17 X . O X . X . . . . . . . . . . . . . 
 18 X X X . X . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260113_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(0, 18, Content.Black);
            g.SetupMove(1, 8, Content.Black);
            g.SetupMove(1, 9, Content.White);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 9, Content.Black);
            g.SetupMove(2, 10, Content.White);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 9, Content.Black);
            g.SetupMove(3, 10, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 9; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 8));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 7));
            g.MakeMove(1, 14);
            g.MakeMove(1, 15);
            g.MakeMove(2, 15);
            g.MakeMove(1, 16);
            g.MakeMove(0, 13);
            g.MakeMove(0, 12);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            GameTryMove tryMove = new GameTryMove(g, new Point(2, 14));
            Boolean isRedundant = RedundantMoveHelper.SuicidalRedundantMove(tryMove);
            Assert.AreEqual(isRedundant, false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(2, 14))) != null, true);
        }

        /*
 12 . X . . . . . . . . . . . . . . . . . 
 13 . . . . . . . . . . . . . . . . . . . 
 14 . X X . X . . . . . . . . . . . . . . 
 15 X O O X . X . . . . . . . . . . . . . 
 16 . X O O O X . X . . . . . . . . . . . 
 17 X O . . . O X . X . . . . . . . . . . 
 18 . O . . . . . O . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260114_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 18, Content.White);
            g.SetupMove(8, 17, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(3, 16));
            for (int x = 0; x <= 8; x++)
            {
                for (int y = 17; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            for (int x = 0; x <= 5; x++)
            {
                for (int y = 15; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(9, 18));
            g.MakeMove(1, 16);
            g.MakeMove(2, 16);
            g.MakeMove(0, 17);
            g.MakeMove(1, 18);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            GameTryMove tryMove = new GameTryMove(g, new Point(2, 18));
            Boolean isRedundant = RedundantMoveHelper.SuicidalRedundantMove(tryMove);
            Assert.AreEqual(isRedundant, false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(2, 18))) != null, true);
        }

        /*
  9 . . X . . . . . . . . . . . . . . . . 
 10 . X X . . . . . . . . . . . . . . . . 
 11 . O O X X . . . . . . . . . . . . . . 
 12 . O . O X . . . . . . . . . . . . . . 
 13 X X X O X . . . . . . . . . . . . . . 
 14 O O O . X . . . . . . . . . . . . . . 
 15 . . O X . . . . . . . . . . . . . . . 
 16 . O X . X . . . . . . . . . . . . . . 
 17 O X X . . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260123_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 9, Content.Black);
            g.SetupMove(2, 10, Content.Black);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 12));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 11; y <= 15; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            for (int x = 0; x <= 1; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 10));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 9));
            gi.killMovablePoints.Add(new Point(2, 18));
            g.MakeMove(2, 13);
            g.MakeMove(2, 14);
            g.MakeMove(0, 13);
            g.MakeMove(0, 14);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            GameTryMove tryMove = new GameTryMove(g, new Point(0, 15));
            Boolean isRedundant = RedundantMoveHelper.SuicidalRedundantMove(tryMove);
            Assert.AreEqual(isRedundant, false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 15))) != null, true);
        }

        /*
 12 . . X . X X X X . . . . . . . . . . . 
 13 . . . X . O O . X . . . . . . . . . . 
 14 . . X O . . X O X . . . . . . . . . . 
 15 . . X O . . O O X . . . . . . . . . . 
 16 . . X O . . O X X . . . . . . . . . . 
 17 . . X O . . O X . . . . . . . . . . . 
 18 . . X . . X . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260127_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 18, Content.Black);
            g.SetupMove(6, 12, Content.Black);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 12, Content.Black);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 13, Content.Black);
            g.SetupMove(8, 14, Content.Black);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(3, 17));
            for (int x = 3; x <= 7; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(8, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(5, 14))) != null, true);
        }

        /*
 12 O X . . . . . . . . . . . . . . . . . 
 13 X . X X . . . . . . . . . . . . . . . 
 14 . X O O X . . . . . . . . . . . . . . 
 15 . . X O . . X X . . . . . . . . . . . 
 16 . . O O O O O X . . . . . . . . . . . 
 17 O O X O X X O X . . . . . . . . . . . 
 18 . X X X X . X . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260206_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 12, Content.White);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(6, 18, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            for (int x = 4; x <= 7; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.movablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(0, 11));
            gi.killMovablePoints.Add(new Point(4, 15));
            gi.killMovablePoints.Add(new Point(5, 15));
            gi.killMovablePoints.Add(new Point(8, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            GameTryMove tryMove = new GameTryMove(g, new Point(0, 16));
            Boolean isRedundant = RedundantMoveHelper.SuicidalRedundantMove(tryMove);
            Assert.AreEqual(isRedundant, false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 16))) != null, true);
        }

        /*
 13 . . . . O . O . O . O . . . . . . . . 
 14 . . . . O . . . . . . . . . . . . . . 
 15 . . . . O X X X X X O O . O . . . . . 
 16 . X . . O X O O . . X X O . . . . . . 
 17 . . X . O O X X . . . . O . . . . . . 
 18 . . . X . . O . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260223_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.White);
            Game g = new Game(gi);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 13, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(9, 15, Content.Black);
            g.SetupMove(10, 13, Content.White);
            g.SetupMove(10, 15, Content.White);
            g.SetupMove(10, 16, Content.Black);
            g.SetupMove(11, 15, Content.White);
            g.SetupMove(11, 16, Content.Black);
            g.SetupMove(12, 16, Content.White);
            g.SetupMove(12, 17, Content.White);
            g.SetupMove(13, 15, Content.White);
            g.GameInfo.targetPoints.Add(new Point(5, 16));
            for (int x = 5; x <= 12; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(5, 14));
            gi.killMovablePoints.Add(new Point(6, 14));
            gi.killMovablePoints.Add(new Point(7, 14));
            gi.killMovablePoints.Add(new Point(8, 14));
            gi.killMovablePoints.Add(new Point(9, 14));
            gi.killMovablePoints.Add(new Point(4, 18));
            gi.killMovablePoints.Add(new Point(13, 18));
            g.MakeMove(6, 18);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantFillerMove(new GameTryMove(g, new Point(9, 18))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(9, 18))) != null, true);
        }

        /*
 14 . X X X . . . . . . . . . . . . . . . 
 15 X O . O X X X . . . . . . . . . . . . 
 16 . O . O O O X . . . . . . . . . . . . 
 17 O X X . O X X . . . . . . . . . . . . 
 18 . X O O O X . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260226_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 16));
            for (int x = 0; x <= 6; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(7, 18));
            g.MakeMove(1, 18);
            g.MakeMove(3, 18);
            g.MakeMove(0, 15);
            g.MakeMove(2, 18);
            g.MakeMove(5, 18);
            g.MakeMove(4, 18);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 18))) != null, true);
        }

        /*
 14 . . . O O O O O . . . . . . . . . . . 
 15 . . O X X O X X O O . . . . . . . . . 
 16 . . O X . X O X X O . . . . . . . . . 
 17 . . O X X O O X X O . O . . . . . . . 
 18 . . . . . . . X O . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260318_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(8, 17, Content.Black);
            g.SetupMove(9, 15, Content.White);
            g.SetupMove(9, 16, Content.White);
            g.SetupMove(9, 17, Content.White);
            g.SetupMove(11, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(3, 17));
            for (int x = 2; x <= 9; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 18));
            gi.killMovablePoints.Add(new Point(10, 18));
            g.MakeMove(7, 17);
            g.MakeMove(8, 18);
            g.MakeMove(7, 18);
            g.MakeMove(6, 16);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(9, 18))) != null, true);
        }

        /*
 11 . O . . O . . . . . . . . . . . . . . 
 12 . . O O X X . . . . . . . . . . . . . 
 13 . O X X . . . X . . . . . . . . . . . 
 14 . . . . . . . . . . . . . . . . . . . 
 15 . X X X X . . X . . . . . . . . . . . 
 16 X O X O . X . X O . . . . . . . . . . 
 17 O O O . O X . O . O . . . . . . . . . 
 18 . X . . O X . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260319_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);

            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 11, Content.White);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(9, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(1, 17));
            for (int x = 0; x <= 5; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            for (int x = 0; x <= 1; x++)
            {
                for (int y = 12; y <= 15; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(2, 14));
            gi.killMovablePoints.Add(new Point(6, 18));
            g.MakeMove(0, 16);
            g.MakeMove(0, 17);
            g.MakeMove(5, 18);
            g.MakeMove(4, 18);
            g.MakeMove(1, 18);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 15))) != null, true);
        }

        /*
 13 X X X X . . . . . . . . . . . . . . . 
 14 X O O O X . . . . . . . . . . . . . . 
 15 . X . O X . . . . . . . . . . . . . . 
 16 O O . O X . . . . . . . . . . . . . . 
 17 X . O O X . . . . . . . . . . . . . . 
 18 . . O X X . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260321_3()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 17));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(1, 17))) != null, true);
        }

        /*
 12 . . X X . . . . . . . . . . . . . . . 
 13 . X O . X . . . . . . . . . . . . . . 
 14 . X O . . . . . . . . . . . . . . . . 
 15 O O O X X . X . . . . . . . . . . . . 
 16 . . O X . X . . . . . . . . . . . . . 
 17 O X X O O O X X . . . . . . . . . . . 
 18 . X O . . . O . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260322_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(7, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 0; x <= 5; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(6, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.Add(new Point(3, 13));
            gi.killMovablePoints.Add(new Point(3, 14));
            gi.killMovablePoints.Add(new Point(7, 18));
            g.MakeMove(3, 16);
            g.MakeMove(3, 17);
            g.MakeMove(2, 17);
            g.MakeMove(0, 17);
            g.MakeMove(1, 18);
            g.MakeMove(2, 18);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(4, 18))) != null, true);
        }

        /*
 12 . X . . . . . . . . . . . . . . . . . 
 13 X . . . . X . . . . . . . . . . . . . 
 14 . X X X . . . . . . . . . . . . . . . 
 15 X O O X . X . . . . . . . . . . . . . 
 16 O . O O O X . . . . . . . . . . . . . 
 17 . O X X O X . . . . . . . . . . . . . 
 18 O . O X X . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260329_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 0; x <= 5; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 14));
            gi.movablePoints.Add(new Point(0, 15));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(4, 15));
            gi.killMovablePoints.Add(new Point(6, 18));
            g.MakeMove(1, 18);
            g.MakeMove(2, 18);
            g.MakeMove(2, 17);
            g.MakeMove(0, 18);
            g.MakeMove(0, 15);
            g.MakeMove(2, 18);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(5, 18)), true);
        }

        /*
 13 . X X . . . . . . . . . . . . . . . . 
 14 . O O X X X X . . . . . . . . . . . . 
 15 O O . O O O X . . . . . . . . . . . . 
 16 X X O O X X . X . . . . . . . . . . . 
 17 . X X O O X X . . . . . . . . . . . . 
 18 O . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260330_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 15));
            for (int x = 0; x <= 5; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 13));
            gi.movablePoints.Add(new Point(0, 15));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(6, 16));
            gi.killMovablePoints.Add(new Point(6, 18));

            g.MakeMove(4, 16);
            g.MakeMove(0, 15);
            g.MakeMove(5, 16);
            g.MakeMove(3, 16);
            g.MakeMove(0, 16);
            g.MakeMove(0, 18);

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            GameTryMove tryMove = new GameTryMove(g, new Point(0, 13));
            Boolean isNeutralPoint = RedundantMoveHelper.NeutralPointKillMove(tryMove);
            Assert.AreEqual(isNeutralPoint, false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 13))) != null, true);
        }

        /*
 11 . . . . . O O . . . . . . . . . . . . 
 12 . . . . O . . O . . . . . . . . . . . 
 13 . . O O . X X . O O . . . . . . . . . 
 14 . . O X X X . X . . O . . . . . . . . 
 15 . O . X O X X X X X . . . . . . . . . 
 16 . O . X O X O O O X O O O O . . . . . 
 17 . O . X O O . . . O X . . . . . . . . 
 18 . . . X X . O . . O . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260401_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 11, Content.White);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 11, Content.White);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(7, 12, Content.White);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(8, 13, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(9, 13, Content.White);
            g.SetupMove(9, 15, Content.Black);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(9, 17, Content.White);
            g.SetupMove(9, 18, Content.White);
            g.SetupMove(10, 14, Content.White);
            g.SetupMove(10, 17, Content.Black);
            g.SetupMove(11, 16, Content.White);
            g.SetupMove(12, 16, Content.White);
            g.SetupMove(13, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(3, 17));
            for (int x = 3; x <= 10; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(2, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(2, 15));
            gi.killMovablePoints.Add(new Point(2, 16));
            gi.killMovablePoints.Add(new Point(2, 17));
            gi.killMovablePoints.Add(new Point(1, 18));
            gi.killMovablePoints.Add(new Point(5, 12));
            gi.killMovablePoints.Add(new Point(6, 12));
            gi.killMovablePoints.Add(new Point(10, 15));
            gi.killMovablePoints.Add(new Point(10, 16));
            gi.killMovablePoints.Add(new Point(11, 15));
            gi.killMovablePoints.Add(new Point(11, 17));
            gi.killMovablePoints.Add(new Point(11, 18));
            g.MakeMove(4, 18);
            g.MakeMove(6, 18);
            g.MakeMove(3, 18);
            g.MakeMove(10, 16);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(8, 18))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(8, 18))) != null, true);
        }

        /*
 12 . . X . . . . . . . . . . . . . . . . 
 13 . X . X X . . . . . . . . . . . . . . 
 14 . X X O O X X . . . . . . . . . . . . 
 15 . . O . . O X . . . . . . . . . . . . 
 16 . . . O O O X . . . . . . . . . . . . 
 17 . . X X O . O X X . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260403_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 16));
            for (int x = 0; x <= 6; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(7, 18));

            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantFillerMove(new GameTryMove(g, new Point(1, 17))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(1, 17))) != null, true);
        }

        /*
 10 . . . . . . . . . . . . . . . . . . . 
 11 . X . . . . . . . . . . . . . . . . . 
 12 . . . O . . . . . . . . . . . . . . . 
 13 X O O . . . . . . . . . . . . . . . . 
 14 . X X O O . . . . . . . . . . . . . . 
 15 O . X . . . . . . . . . . . . . . . . 
 16 . X X O O . O . . . . . . . . . . . . 
 17 X X . O . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260406_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(1, 17));
            for (int x = 0; x <= 2; x++)
            {
                for (int y = 11; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(3, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(4, 18));
            gi.survivalLinkPoints.Add(new Point(1, 11));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Assert.AreEqual(moveResult.HasFlag(ConfirmAliveResult.Alive), true);
        }

        /*
  8 . . . . . . . . . . . . . . . . . . . 
  9 . X X X . . . . . . . . . . . . . . . 
 10 O O O O X X . . . . . . . . . . . . . 
 11 . . . . O X . . . . . . . . . . . . . 
 12 . . . . O X . . . . . . . . . . . . . 
 13 . . O O X . . . . . . . . . . . . . . 
 14 . . . O X . . . . . . . . . . . . . . 
 15 . . X . X . . . . . . . . . . . . . . 
 16 . X . X . . . . . . . . . . . . . . . 
 17 . . . . . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260418_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 10, Content.White);
            g.SetupMove(1, 9, Content.Black);
            g.SetupMove(1, 10, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 9, Content.Black);
            g.SetupMove(2, 10, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(3, 9, Content.Black);
            g.SetupMove(3, 10, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 10, Content.Black);
            g.SetupMove(4, 11, Content.White);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(5, 10, Content.Black);
            g.SetupMove(5, 11, Content.Black);
            g.SetupMove(5, 12, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 13));
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 10; y <= 15; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 16));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 9));
            gi.killMovablePoints.Add(new Point(0, 17));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 12))) != null, true);
        }

        /*
 13 . . . O O . . . . . . . . . . . . . . 
 14 . . O . . O . . . . . . . . . . . . . 
 15 . . O X X X O O O . . . . . . . . . . 
 16 . O X . X O . X O . . . . . . . . . . 
 17 . O X . X X . X O . . . . . . . . . . 
 18 . O O . . . X O O . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260512_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 18, Content.Black);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(7, 18, Content.White);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(8, 18, Content.White);
            g.GameInfo.targetPoints.Add(new Point(3, 15));
            for (int x = 2; x <= 7; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(3, 14));
            gi.killMovablePoints.Add(new Point(4, 14));
            g.MakeMove(4, 17);
            g.MakeMove(5, 16);
            g.MakeMove(4, 16);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantTigerMouthMove(new GameTryMove(g, new Point(5, 18))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(5, 18))) != null, true);
        }

        /*
 11 . X . . . . . . . . . . . . . . . . . 
 12 . O X X X . . . . . . . . . . . . . . 
 13 X X O O X . . . . . . . . . . . . . . 
 14 . . O . O X . . . . . . . . . . . . . 
 15 . . . O O X . . . . . . . . . . . . . 
 16 . . O X X X . . . . . . . . . . . . . 
 17 . . O X . . . . . . . . . . . . . . . 
 18 . . . X . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260515_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 12; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.movablePoints.Add(new Point(0, 11));
            gi.killMovablePoints.Add(new Point(0, 10));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(1, 16))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(1, 16))) != null, true);
        }

        /*
 12 . . . . O . O O . . . . . . . . . . . 
 13 . . . . . X X X O . . . . . . . . . . 
 14 . . . O O O . X . . . . . . . . . . . 
 15 . X X O X X X X O O . X . . X . X . . 
 16 . O O X O X X O . . . . . . . O X . . 
 17 . X X X O O X O . . O . . . . . . . . 
 18 . . . . . O O . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260516_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(5, 18, Content.White);
            g.SetupMove(6, 12, Content.White);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(7, 12, Content.White);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 13, Content.White);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(9, 15, Content.White);
            g.SetupMove(11, 15, Content.Black);
            g.SetupMove(14, 15, Content.Black);
            g.SetupMove(15, 16, Content.White);
            g.SetupMove(16, 15, Content.Black);
            g.SetupMove(16, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(6, 15));
            for (int x = 0; x <= 13; x++)
            {
                for (int y = 8; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            g.Board[10, 17] = Content.White;
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(8, 16))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(8, 16))) != null, true);
        }

        /*
 12 . O . . . . . . . . . . . . . . . . . 
 13 . . . . . . . . . . . . . . . . . . . 
 14 . . . O O O . . . . . . . . . . . . . 
 15 . O O X X . O . . . . . . . . . . . . 
 16 . X X . X . O . O . . . . . . . . . . 
 17 . . . . . . . O . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260521_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.White);
            Game g = new Game(gi);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(4, 16));
            for (int x = 0; x <= 6; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(7, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.Add(new Point(8, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(4, 17))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(4, 17))) != null, true);
        }

        /*
  9 . . O . . . . . . . . . . . . . . . . 
 10 . . O O . . . . . . . . . . . . . . . 
 11 . . X O . X . . . . . . . . . . . . . 
 12 . O O X X X . X . . . . . . . . . . . 
 13 O X O O O X O . . . . . . . . . . . . 
 14 . X O . X O O X X . . . . . . . . . . 
 15 X X X X X O . . . . . . . . . . . . . 
 16 O X O O O X X X . . . . . . . . . . . 
 17 O O . . . O O . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260522_4()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 9, Content.White);
            g.SetupMove(2, 10, Content.White);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 10, Content.White);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 11, Content.Black);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 12, Content.Black);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(8, 14, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 15));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 11; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 10));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 9));
            gi.killMovablePoints.Add(new Point(1, 10));
            gi.movablePoints.Add(new Point(6, 12));
            gi.movablePoints.Add(new Point(7, 13));
            gi.movablePoints.Add(new Point(6, 15));
            g.GameInfo.survivalPoints.Add(new Point(5, 15));
            g.MakeMove(1, 15);
            g.MakeMove(0, 13);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(1, 11))) != null, true);
            g.MakeMove(1, 11);
            g.MakeMove(0, 12);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(0, 11))) != null, true);
        }

        /*
  8 . X X X . . . . . . . . . . . . . . . 
  9 . X O O X . . . . . . . . . . . . . . 
 10 O . X O . . . . . . . . . . . . . . . 
 11 . X X O . X . . . . . . . . . . . . . 
 12 . . . O . X . . . . . . . . . . . . . 
 13 . . . . O . . . . . . . . . . . . . . 
 14 . . X . O X . . . . . . . . . . . . . 
 15 . . X . O X . . . . . . . . . . . . . 
 16 . X O O O X . . . . . . . . . . . . . 
 17 . O O . X . X . . . . . . . . . . . . 
 18 . . X X . . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260528_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.White);
            Game g = new Game(gi);
            g.SetupMove(0, 10, Content.White);
            g.SetupMove(1, 8, Content.Black);
            g.SetupMove(1, 9, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 8, Content.Black);
            g.SetupMove(2, 9, Content.White);
            g.SetupMove(2, 10, Content.Black);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 8, Content.Black);
            g.SetupMove(3, 9, Content.White);
            g.SetupMove(3, 10, Content.White);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 9, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 11, Content.Black);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 17));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 9; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(4, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 8));
            gi.killMovablePoints.Add(new Point(4, 10));
            gi.killMovablePoints.Add(new Point(4, 11));
            gi.killMovablePoints.Add(new Point(4, 12));
            gi.killMovablePoints.Add(new Point(5, 13));
            gi.killMovablePoints.Add(new Point(5, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantSurvivalLeapMove(new GameTryMove(g, new Point(1, 14))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(1, 14))) != null, true);
        }

        /*
 12 . . X . . . . . . . . . . . . . . . . 
 13 . X . . . . . . . . . . . . . . . . . 
 14 . O X . . . . . . . . . . . . . . . . 
 15 . O X X . X X . . . . . . . . . . . . 
 16 . O O O O O X . . . . . . . . . . . . 
 17 O X X X O O X . . . . . . . . . . . . 
 18 . X . X X O O . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260601_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(8, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 0; x <= 1; x++)
            {
                for (int y = 13; y <= 15; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            for (int x = 0; x <= 6; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(4, 15));
            gi.killMovablePoints.Add(new Point(7, 18));
            g.MakeMove(2, 17);
            g.MakeMove(3, 16);
            g.MakeMove(3, 17);
            g.MakeMove(4, 16);
            g.MakeMove(1, 17);
            g.MakeMove(1, 16);
            g.MakeMove(4, 18);
            g.MakeMove(4, 17);
            g.MakeMove(3, 18);
            g.MakeMove(5, 18);
            g.MakeMove(1, 18);
            g.MakeMove(0, 17);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 16))) != null, true);
        }

        /*
 10 . . . . . . O . . . . . . . . . . . . 
 11 . . . . X X O . . . . . . . . . . . . 
 12 . . . X . O X . . . . . . . . . . . . 
 13 . . X X . O . X . . . . . . . . . . . 
 14 . . O X O O . . . . . . . . . . . . . 
 15 . . O O X O X X X . . . . . . . . . . 
 16 . O . . X X O O X O O . . . . . . . . 
 17 . . O . X O O . O X O . . . . . . . . 
 18 . . . X . X . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260609_5()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 11, Content.Black);
            g.SetupMove(5, 12, Content.White);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(5, 18, Content.Black);
            g.SetupMove(6, 12, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 16, Content.White);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(10, 16, Content.White);
            g.SetupMove(10, 17, Content.White);
            g.Board[6, 10] = Content.White;
            g.Board[6, 11] = Content.White;
            g.GameInfo.targetPoints.Add(new Point(5, 15));
            for (int x = 4; x <= 10; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(3, 17));
            gi.movablePoints.Add(new Point(3, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(4, 12));
            gi.killMovablePoints.Add(new Point(4, 13));
            gi.killMovablePoints.Add(new Point(6, 13));
            gi.killMovablePoints.Add(new Point(6, 14));
            gi.movablePoints.Add(new Point(3, 16));
            gi.movablePoints.Add(new Point(2, 18));
            gi.movablePoints.Add(new Point(11, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.FillKoEyeMove(new GameTryMove(g, new Point(4, 18))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(4, 18))) != null, true);
            g.MakeMove(4, 18);
            g.MakeMove(7, 17);
            g.MakeMove(4, 13);
            g.MakeMove(7, 18);
            g.MakeMove(9, 18);
            g.MakeMove(10, 18);
            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(moveResult.HasFlag(ConfirmAliveResult.Dead), true);
        }

        /*
 13 . X . X . . . . . . . . . . . . . . . 
 14 . . . X O O . . . . . . . . . . . . . 
 15 O O O O X O . . . . . . . . . . . . . 
 16 . X O X X . . O . . . . . . . . . . . 
 17 . X O X O O . . . . . . . . . . . . . 
 18 . X X . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260614_4()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(7, 16, Content.White);

            g.GameInfo.targetPoints.Add(new Point(2, 17));
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(1, 14));
            gi.killMovablePoints.Add(new Point(2, 14));
            gi.movablePoints.Add(new Point(5, 16));
            gi.movablePoints.Add(new Point(5, 18));
            g.MakeMove(1, 18);
            g.MakeMove(0, 15);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(moveResult.HasFlag(ConfirmAliveResult.Dead), true);
        }

        /*
 10 X X X X . . . . . . . . . . . . . . . 
 11 O X O X . . . . . . . . . . . . . . . 
 12 . O . O X . . . . . . . . . . . . . . 
 13 O O O O X X . . . . . . . . . . . . . 
 14 X O . O O X . . . . . . . . . . . . . 
 15 X X X X O X . . . . . . . . . . . . . 
 16 . O O O X . . . . . . . . . . . . . . 
 17 O O X X . X . . . . . . . . . . . . . 
 18 . X . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260624_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 10, Content.Black);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 10, Content.Black);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 10, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 17, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(1, 13));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 11; y <= 17; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 18));
            gi.movablePoints.Add(new Point(1, 18));
            gi.movablePoints.Add(new Point(2, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(3, 18));
            g.MakeMove(3, 15);
            g.MakeMove(3, 14);
            g.MakeMove(0, 15);
            g.MakeMove(1, 14);
            g.MakeMove(0, 14);
            g.MakeMove(0, 13);
            g.MakeMove(1, 15);
            g.MakeMove(0, 11);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            GameTryMove tryMove = new GameTryMove(g, new Point(2, 12));
            Boolean isRedundantKo = RedundantMoveHelper.RedundantKoMove(tryMove);
            Assert.AreEqual(isRedundantKo, false);
        }

        /*
 10 . . X . . . . . . . . . . . . . . . . 
 11 . . . X X X . . . . . . . . . . . . . 
 12 . X X O O O O . . . . . . . . . . . . 
 13 O O O X . . . . . . . . . . . . . . . 
 14 O X X X O . . . . . . . . . . . . . . 
 15 . O X X . . O . . . . . . . . . . . . 
 16 . O O X X . . . . . . . . . . . . . . 
 17 . O X O X . O . . . . . . . . . . . . 
 18 . . . O . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260625_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.White);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 10, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 11, Content.Black);
            g.SetupMove(5, 12, Content.White);
            g.SetupMove(6, 12, Content.White);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(3, 16));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(4, 18));
            gi.movablePoints.Add(new Point(5, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(4, 13));
            gi.killMovablePoints.Add(new Point(4, 15));
            gi.killMovablePoints.Add(new Point(5, 16));
            gi.killMovablePoints.Add(new Point(5, 17));
            gi.killMovablePoints.Add(new Point(6, 18));
            gi.movablePoints.Add(new Point(0, 12));
            gi.survivalPoints.Add(new Point(0, 13));
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(1, 18))) != null, true);
            g.MakeMove(1, 18);
            g.MakeMove(2, 18);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(0, 17))) != null, true);
            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(moveResult.HasFlag(ConfirmAliveResult.Alive), true);
        }

        /*
 15 O O O O O O O . . . . . . . . . . . . 
 16 X X X X X X O . . . . . . . . . . . . 
 17 X . . . X X O . . . . . . . . . . . . 
 18 . O O O X O O . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260705_3()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(5, 18, Content.White);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(6, 18, Content.White);
            g.GameInfo.targetPoints.Add(new Point(3, 16));
            for (int x = 0; x <= 5; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            g.MakeMove(4, 17);
            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(moveResult.HasFlag(ConfirmAliveResult.BothAlive), true);
        }

        /*
 12 X X . . . . . . . . . . . . . . . . . 
 13 . . X X . . . . . . . . . . . . . . . 
 14 O . O X . . . . . . . . . . . . . . . 
 15 . O O X . . . . . . . . . . . . . . . 
 16 . . . X . . . . . . . . . . . . . . . 
 17 . O X X . . . . . . . . . . . . . . . 
 18 . O . . . . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260708_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 15));
            for (int x = 0; x <= 2; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(3, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(1, 14))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(1, 14))) != null, true);
        }

        /*
 12 . . . X . . . . . . . . . . . . . . . 
 13 . X X . . . . . . . . . . . . . . . . 
 14 . X O X . . . . . . . . . . . . . . . 
 15 O O O X . . . . . . . . . . . . . . . 
 16 X . O X X X X X X . . . . . . . . . . 
 17 X O . O X . . . . . . . . . . . . . . 
 18 O . O . O X . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260711_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(0, 18, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 18, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(8, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(4, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 14));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(1, 18)) || move.Equals(new Point(3, 18)), true);
        }

        /*
 10 . . O . O O . . . . . . . . . . . . . 
 11 . . . . . . . O O O . . . . . . . . . 
 12 . . X X X X X . X O . . . . . . . . . 
 13 . X O X O . X . X O . . . . . . . . . 
 14 . O O O O . X O O X . . . . . . . . . 
 15 . . X O . . . . . X . . . . . . . . . 
 16 . . O . . X O O . X . . . . . . . . . 
 17 . . . O . O . . O X . . . . . . . . . 
 18 . . . . . . . . X X . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260723_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(2, 10, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 10, Content.White);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(5, 10, Content.White);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 12, Content.Black);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(7, 11, Content.White);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(8, 11, Content.White);
            g.SetupMove(8, 12, Content.Black);
            g.SetupMove(8, 13, Content.Black);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(8, 18, Content.Black);
            g.SetupMove(9, 11, Content.White);
            g.SetupMove(9, 12, Content.White);
            g.SetupMove(9, 13, Content.White);
            g.SetupMove(9, 14, Content.Black);
            g.SetupMove(9, 15, Content.Black);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(9, 18, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(7, 14));
            for (int x = 3; x <= 8; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.movablePoints.Add(new Point(2, 18));
            gi.killMovablePoints.Add(new Point(5, 13));
            gi.killMovablePoints.Add(new Point(7, 13));
            gi.survivalLinkPoints.Add(new Point(2, 16));

            g.MakeMove(7, 15);
            g.MakeMove(8, 15);
            g.MakeMove(6, 17);
            g.MakeMove(8, 16);
            g.MakeMove(4, 16);
            g.MakeMove(6, 18);
            g.MakeMove(4, 17);
            g.MakeMove(4, 18);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(moveResult.HasFlag(ConfirmAliveResult.Dead), true);
        }

        /*
 10 . X X X . . . . . . . . . . . . . . . 
 11 . . O X . . . . . . . . . . . . . . . 
 12 . . O X . . . . . . . . . . . . . . . 
 13 . . . O X X . . . . . . . . . . . . . 
 14 . . . . O X . . . . . . . . . . . . . 
 15 . O O O O X . . . . . . . . . . . . . 
 16 O O X X X . . . . . . . . . . . . . . 
 17 X X . . . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260724_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 10, Content.Black);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(3, 10, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 15));
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 10; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 9));
            g.MakeMove(1, 13);
            g.MakeMove(2, 13);
            g.MakeMove(1, 14);
            g.MakeMove(1, 12);
            g.MakeMove(0, 12);
            g.MakeMove(0, 11);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(moveResult.HasFlag(ConfirmAliveResult.Dead), true);
        }

        /*
 13 . . . X X . . . . O O . . . . . . . . 
 14 . . . X O O O O O . . . . . . . . . . 
 15 . . X . . X . O X X X . . . . . . . . 
 16 . X . . X . . X O . . . . . . . . . . 
 17 . . . . . . . X O . X . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260725_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.White);
            Game g = new Game(gi);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 13, Content.White);
            g.SetupMove(9, 15, Content.Black);
            g.SetupMove(10, 13, Content.White);
            g.SetupMove(10, 15, Content.Black);
            g.SetupMove(10, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(7, 16));
            for (int x = 3; x <= 8; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(2, 18));
            gi.movablePoints.Add(new Point(9, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.movablePoints.Add(new Point(2, 16));
            gi.movablePoints.Add(new Point(2, 17));
            gi.movablePoints.Add(new Point(1, 18));
            gi.movablePoints.Add(new Point(9, 16));
            gi.movablePoints.Add(new Point(9, 17));
            gi.movablePoints.Add(new Point(10, 18));
            gi.survivalPoints.Add(new Point(4, 16));
            gi.survivalLinkPoints.Add(new Point(2, 15));
            g.MakeMove(6, 16);
            g.MakeMove(6, 17);
            g.MakeMove(5, 17);
            g.MakeMove(5, 16);
            g.MakeMove(4, 17);
            g.MakeMove(6, 15);
            g.MakeMove(3, 16);
            g.MakeMove(9, 17);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(moveResult.HasFlag(ConfirmAliveResult.Dead), true);
        }

        /*
 13 . . . . . . X X X X . . . . . . . . . 
 14 . . . X X . . O O . X . . . . . . . . 
 15 . . . . O O O . O . X . . . . . . . . 
 16 . . X X O . . O O . . . . . . . . . . 
 17 . . X O O X . . O X X . . . . . . . . 
 18 . . . X X . . . . O . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_2026725_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(8, 13, Content.Black);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 13, Content.Black);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(9, 18, Content.White);
            g.SetupMove(10, 14, Content.Black);
            g.SetupMove(10, 15, Content.Black);
            g.SetupMove(10, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(4, 16));
            for (int x = 3; x <= 9; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(2, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 18));
            gi.killMovablePoints.Add(new Point(5, 13));
            gi.killMovablePoints.Add(new Point(10, 16));
            gi.killMovablePoints.Add(new Point(10, 18));
            g.MakeMove(5, 17);
            g.MakeMove(4, 17);
            g.MakeMove(3, 18);
            g.MakeMove(7, 14);
            g.MakeMove(4, 18);
            g.MakeMove(7, 16);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.NeutralPointKillMove(new GameTryMove(g, new Point(6, 17))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(6, 17))) != null, true);
        }

        /*
 11 . O . . . . . . . . . . . . . . . . . 
 12 . . . . . . . . . . . . . . . . . . . 
 13 . . X X X X . . . . . . . . . . . . . 
 14 . X X O O X . . . . . . . . . . . . . 
 15 . . . O . O X . . . . . . . . . . . . 
 16 . . . O O O X . . . . . . . . . . . . 
 17 . O O X X X X . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260726_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 16));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 12));
            gi.movablePoints.Add(new Point(1, 12));
            gi.movablePoints.Add(new Point(0, 11));
            gi.movablePoints.Add(new Point(4, 15));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(4, 18));
            gi.survivalLinkPoints.Add(new Point(1, 11));
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(0, 17))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(0, 17))) != null, true);
            g.MakeMove(2, 18);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(1, 15))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(1, 15))) != null, true);
        }

        /*
 12 O O O . O O O . . . . . . . . . . . . 
 13 . X O . O X . O . . . . . . . . . . . 
 14 . O X X X . . O . . . . . . . . . . . 
 15 . O O . X . . O . . . . . . . . . . . 
 16 . X X O X . X X O . . . . . . . . . . 
 17 . O O X . . X O O . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260727_8()
        {
            Game g = Scenario_20260727_8();
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(0, 13))), true);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(0, 14))), true);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(0, 17))), true);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(6, 13))), true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            g.MakeMove(5, 17);
            g.MakeMove(3, 18);
            g.MakeMove(3, 15);
            g.MakeMove(0, 16);
            MonteCarloTreeSearch.searchDepthToVerify = 7;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(4, 18)), true);
        }

        public static Game Scenario_20260727_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black, 13);
            Game g = new Game(gi);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 12, Content.White);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(6, 12, Content.White);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 13, Content.White);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(3, 17));
            for (int x = 0; x <= 7; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 13));
            gi.movablePoints.Add(new Point(1, 13));
            gi.movablePoints.Add(new Point(5, 13));
            gi.movablePoints.Add(new Point(6, 13));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(3, 13));
            gi.killMovablePoints.Add(new Point(8, 18));
            gi.survivalPoints.Add(new Point(1, 14));
            gi.survivalPoints.Add(new Point(1, 17));
            g.Board[0, 12] = Content.White;

            return g;
        }

        /*
 12 . . X . . . . . . . . . . . . . . . . 
 13 X X . . . . . . . . . . . . . . . . . 
 14 O O X X X . . . . . . . . . . . . . . 
 15 . O . O X . X . . . . . . . . . . . . 
 16 . . . . . X . . . . . . . . . . . . . 
 17 . . . . O O X X . . . . . . . . . . . 
 18 . . O . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260802_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 15));
            g.GameInfo.targetPoints.Add(new Point(4, 17));
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(5, 18));
            gi.movablePoints.Add(new Point(6, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(7, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            g.MakeMove(1, 16);
            g.MakeMove(2, 16);
            g.MakeMove(1, 17);
            g.MakeMove(2, 15);
            g.MakeMove(2, 17);
            g.MakeMove(3, 17);
            g.MakeMove(3, 16);
            g.MakeMove(4, 16);
            g.MakeMove(1, 18);
            g.MakeMove(0, 16);
            g.MakeMove(3, 18);
            g.MakeMove(4, 18);
            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(moveResult.HasFlag(ConfirmAliveResult.Dead), true);
        }

        /*
  9 . X . . . . . . . . . . . . . . . . . 
 10 . . . . X X X . . . . . . . . . . . . 
 11 . X X X O O X . . . . . . . . . . . . 
 12 . O O O O X . . . . . . . . . . . . . 
 13 . . . . . X . . . . . . . . . . . . . 
 14 . . . O X X . . . . . . . . . . . . . 
 15 . . O O O X . . . . . . . . . . . . . 
 16 . O O X X X . . . . . . . . . . . . . 
 17 O X X O X . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260803_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 9, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 10, Content.Black);
            g.SetupMove(4, 11, Content.White);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 10, Content.Black);
            g.SetupMove(5, 11, Content.White);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 10, Content.Black);
            g.SetupMove(6, 11, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 15));
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 11; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(5, 18));
            gi.killMovablePoints.Add(new Point(0, 11));
            g.MakeMove(1, 13);
            g.MakeMove(0, 12);
            g.MakeMove(1, 14);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantTigerMouthMove(new GameTryMove(g, new Point(0, 16))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 16))) != null, true);
        }

        /*
  9 . X X X . . . . . . . . . . . . . . . 
 10 O O O X . . . . . . . . . . . . . . . 
 11 X . O . . . . . . . . . . . . . . . . 
 12 . X O . X . . . . . . . . . . . . . . 
 13 X . O . . . . . . . . . . . . . . . . 
 14 . O . X X X X X X X O . . . . . . . . 
 15 O O X . X O O O O O X . . . . . . . . 
 16 . X O . O O O X X X . . X . . . . . . 
 17 . X O . . O X X . . . . . . . . . . . 
 18 . X . . . . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260804_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.White, 15);
            gi.SurvivalWinForBothAlive = false;
            Game g = new Game(gi);
            g.SetupMove(0, 10, Content.White);
            g.SetupMove(0, 11, Content.Black);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(1, 9, Content.Black);
            g.SetupMove(1, 10, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 9, Content.Black);
            g.SetupMove(2, 10, Content.White);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 9, Content.Black);
            g.SetupMove(3, 10, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 14, Content.Black);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(9, 14, Content.Black);
            g.SetupMove(9, 15, Content.White);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(10, 14, Content.White);
            g.SetupMove(10, 15, Content.Black);
            g.SetupMove(12, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(4, 16));
            for (int x = 0; x <= 10; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(2, 14));
            gi.movablePoints.Add(new Point(11, 15));
            gi.movablePoints.Add(new Point(11, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(11, 16));
            gi.killMovablePoints.Add(new Point(11, 17));
            gi.killMovablePoints.Add(new Point(12, 18));

            gi.survivalPoints.Add(new Point(2, 15));
            gi.survivalPoints.Add(new Point(1, 16));
            gi.survivalPoints.Add(new Point(2, 16));
            gi.survivalPoints.Add(new Point(10, 15));
            gi.survivalPoints.Add(new Point(6, 17));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(4, 17))), true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            g.MakeMove(3, 16);
            g.MakeMove(2, 18);
            g.MakeMove(5, 18);
            g.MakeMove(4, 18);
            g.MakeMove(10, 16);
            g.MakeMove(11, 15);
            g.MakeMove(10, 17);
            g.MakeMove(9, 17);
            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(moveResult.HasFlag(ConfirmAliveResult.Alive), true);
        }

        /*
 11 . O O O . . . . . . . . . . . . . . . 
 12 . X X O . . . . . . . . . . . . . . . 
 13 . . . O . . . . . . . . . . . . . . . 
 14 . . X O . . . . . . . . . . . . . . . 
 15 . X X . . . . . . . . . . . . . . . . 
 16 . O X . O . . . . . . . . . . . . . . 
 17 O . O X O . . . . . . . . . . . . . . 
 18 O . O . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_2026807_7()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(0, 18, Content.White);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(1, 15));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 11; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(4, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 10));
            gi.killMovablePoints.Add(new Point(5, 18));
            g.MakeMove(1, 17);
            g.MakeMove(1, 18);
            g.MakeMove(0, 16);
            g.MakeMove(0, 15);
            g.MakeMove(0, 14);
            g.MakeMove(3, 18);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 16))) != null, true);
        }

        /*
 11 . O . . . . . . . . . . . . . . . . . 
 12 . X O O . . . . . . . . . . . . . . . 
 13 . O . . . . . . . . . . . . . . . . . 
 14 . . . X O . . . . . . . . . . . . . . 
 15 . . X O O . . . . . . . . . . . . . . 
 16 . . O X O . . . . . . . . . . . . . . 
 17 . X . X O . O . . . . . . . . . . . . 
 18 . . . . X . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_2026809_6()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black, 15);
            Game g = new Game(gi);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 15));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 12; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 11));
            gi.movablePoints.Add(new Point(4, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 10));
            gi.killMovablePoints.Add(new Point(4, 13));
            gi.killMovablePoints.Add(new Point(5, 18));
            g.MakeMove(1, 14);
            g.MakeMove(1, 15);
            g.MakeMove(2, 14);
            g.MakeMove(0, 14);
            g.MakeMove(1, 16);
            g.MakeMove(0, 15);
            g.MakeMove(0, 16);
            g.MakeMove(0, 13);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 18))) != null, true);
        }

        /*
 14 . . . . . . . O O O O . . . . . . . . 
 15 . . O O O O O X X O X O . . . . . . . 
 16 . . . . . . . X . X . O . . . . . . . 
 17 . . O O X . X . O X . O . . . . . . . 
 18 . . . . X . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260809_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.White, 15);
            Game g = new Game(gi);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 14, Content.White);
            g.SetupMove(9, 15, Content.White);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(10, 14, Content.White);
            g.SetupMove(10, 15, Content.Black);
            g.SetupMove(11, 15, Content.White);
            g.SetupMove(11, 16, Content.White);
            g.SetupMove(11, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(9, 17));
            for (int x = 4; x <= 11; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(5, 18));
            gi.movablePoints.Add(new Point(6, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(3, 16));
            gi.killMovablePoints.Add(new Point(3, 18));
            gi.killMovablePoints.Add(new Point(12, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(5, 17))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(5, 17))) != null, true);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            MonteCarloTreeSearch.searchDepthToVerify = 7;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(5, 17)), true);
        }

        /*
 12 . X . X X . . . . . . . . . . . . . . 
 13 . X X O . . . . . . . . . . . . . . . 
 14 O X O O . X X . . . . . . . . . . . . 
 15 . O . . O O X . . . . . . . . . . . . 
 16 . . . O O X . . . . . . . . . . . . . 
 17 . . O X X . X . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260810_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 16));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(4, 14));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(4, 13));
            gi.killMovablePoints.Add(new Point(4, 18));
            g.MakeMove(1, 17);
            g.MakeMove(2, 18);
            g.MakeMove(1, 16);
            g.MakeMove(2, 16);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 13))) != null, true);
        }

        /*
 11 . . X . . . . . . . . . . . . . . . . 
 12 . X . . . . . . . . . . . . . . . . . 
 13 X O X X . . . . . . . . . . . . . . . 
 14 . O O X . . . . . . . . . . . . . . . 
 15 . O . O X . . . . . . . . . . . . . . 
 16 . . . O X X X X . . . . . . . . . . . 
 17 . . . . . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260812_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black, 19);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 16));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 12));
            gi.movablePoints.Add(new Point(4, 17));
            gi.movablePoints.Add(new Point(4, 18));
            gi.movablePoints.Add(new Point(5, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 11));
            gi.killMovablePoints.Add(new Point(5, 17));
            gi.killMovablePoints.Add(new Point(6, 18));
            g.MakeMove(1, 17);
            g.MakeMove(3, 17);
            g.MakeMove(1, 16);
            g.MakeMove(0, 14);
            g.MakeMove(1, 18);
            g.MakeMove(0, 12);
            g.MakeMove(0, 11);
            g.MakeMove(0, 16);
            g.MakeMove(0, 17);
            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(moveResult.HasFlag(ConfirmAliveResult.KoAlive), true);
        }

        /*
 12 . O . . . . . . . . . . . . . . . . . 
 13 . . . O . . . . . . . . . . . . . . . 
 14 . O O . O . . . . . . . . . . . . . . 
 15 X X X X O . . . . . . . . . . . . . . 
 16 O O . X O . . . . . . . . . . . . . . 
 17 . O . X O . O . . . . . . . . . . . . 
 18 O X X X . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260813_8()
        {
            Game g = Scenario_20260813_8();
            g.MakeMove(0, 15);
            g.MakeMove(1, 17);
            g.MakeMove(1, 18);
            g.MakeMove(0, 16);
            g.MakeMove(2, 18);
            g.MakeMove(0, 18);
            g.MakeMove(3, 18);
            Boolean tenThousandYearKo = UniquePatternsHelper.CheckForTenThousandYearKo(g.Board);
            Assert.AreEqual(tenThousandYearKo, true);
        }

        /*
 12 . O . . . . . . . . . . . . . . . . . 
 13 . . . O . . . . . . . . . . . . . . . 
 14 . O O . O . . . . . . . . . . . . . . 
 15 . X X X O . . . . . . . . . . . . . . 
 16 . O . X O . . . . . . . . . . . . . . 
 17 . . . X O . O . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
        */
        public static Game Scenario_20260813_8()
        {
            Scenario s = new Scenario();
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            gi.IncludeTenThousandYearKo = true;
            Game g = new Game(gi);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(3, 16));
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(5, 18));
            return g;
        }

        /*
 12 . . . . . X . X . . . . . . . . . . . 
 13 . . X X X O O X . . . . . . . . . . . 
 14 . . X O O . O X . . . . . . . . . . . 
 15 . X O O . O X . X . . . . . . . . . . 
 16 . X O X . O X . . . . . . . . . . . . 
 17 . . . . . O X . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260814_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black, 19);
            Game g = new Game(gi);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 12, Content.Black);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(8, 15, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 0; x <= 6; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(1, 13));
            gi.killMovablePoints.Add(new Point(6, 12));
            gi.killMovablePoints.Add(new Point(7, 18));
            gi.survivalPoints.Add(new Point(1, 16));
            g.MakeMove(4, 16);
            g.MakeMove(1, 17);
            g.MakeMove(3, 17);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(1, 14))), true);
        }

        /*
 11 . X . . . . . . . . . . . . . . . . . 
 12 . . X . X . . . . . . . . . . . . . . 
 13 . . . O X . . . . . . . . . . . . . . 
 14 . . O . O X . . . . . . . . . . . . . 
 15 . . . O X X . . . . . . . . . . . . . 
 16 X X X X O . . . . . . . . . . . . . . 
 17 O O O O O . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260815_6()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 15));
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 11));
            gi.movablePoints.Add(new Point(0, 12));
            gi.movablePoints.Add(new Point(1, 12));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 10));
            gi.killMovablePoints.Add(new Point(3, 12));
            gi.survivalPoints.Add(new Point(0, 16));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 15))) != null, true);
        }

        /*
 11 X X X . . . . . . . . . . . . . . . . 
 12 . O O X X . . . . . . . . . . . . . . 
 13 . . . O . X . . . . . . . . . . . . . 
 14 . O . . O X . . . . . . . . . . . . . 
 15 X O . . O X . . . . . . . . . . . . . 
 16 . O . . O X . . . . . . . . . . . . . 
 17 . X X X X . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260815_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 11, Content.Black);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 15));
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 12; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 18));
            gi.movablePoints.Add(new Point(1, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(2, 18));
            g.MakeMove(0, 12);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.NeutralPointSurvivalMove(new GameTryMove(g, new Point(0, 17))), true);
        }

        /*
 14 . . . . . X X . . X . . . . . . . . . 
 15 . . . X . X O X . . . . O . . . . . . 
 16 . X . X O O O X . X X . . . . . . . . 
 17 . . X O O . . O O O X . O . . . . . . 
 18 . . . . . . . . . X . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260816_7()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 14, Content.Black);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(9, 17, Content.White);
            g.SetupMove(9, 18, Content.Black);
            g.SetupMove(10, 16, Content.Black);
            g.SetupMove(10, 17, Content.Black);
            g.SetupMove(12, 15, Content.White);
            g.SetupMove(12, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(3, 17));
            for (int x = 2; x <= 12; x++)
            {
                for (int y = 17; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 18));
            gi.killMovablePoints.Add(new Point(8, 16));
            gi.survivalLinkPoints.Add(new Point(12, 17));
            gi.movablePoints.Add(new Point(13, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.NeutralPointKillMove(new GameTryMove(g, new Point(10, 18))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(10, 18))) != null, true);
        }

        /*
 14 . . . X X X X X . X X . . . . . . . . 
 15 . . X . O O O X O . . X . . . . . . . 
 16 . . X . O . O . . O . . . . . . . . . 
 17 . X . X O . . . . O X X . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260816_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black, 23);
            Game g = new Game(gi);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(9, 14, Content.Black);
            g.SetupMove(9, 16, Content.White);
            g.SetupMove(9, 17, Content.White);
            g.SetupMove(10, 14, Content.Black);
            g.SetupMove(10, 17, Content.Black);
            g.SetupMove(11, 15, Content.Black);
            g.SetupMove(11, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(6, 16));
            g.GameInfo.targetPoints.Add(new Point(9, 16));
            for (int x = 4; x <= 9; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(3, 18));
            gi.movablePoints.Add(new Point(9, 15));
            gi.movablePoints.Add(new Point(10, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(2, 18));
            gi.killMovablePoints.Add(new Point(3, 15));
            gi.killMovablePoints.Add(new Point(3, 16));
            gi.killMovablePoints.Add(new Point(8, 14));
            gi.killMovablePoints.Add(new Point(10, 15));
            gi.killMovablePoints.Add(new Point(10, 16));
            gi.killMovablePoints.Add(new Point(11, 18));
            g.MakeMove(5, 17);
            g.MakeMove(4, 18);
            g.MakeMove(7, 17);
            g.MakeMove(7, 16);
            g.MakeMove(9, 18);
            g.MakeMove(8, 18);
            g.MakeMove(6, 17);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(6, 18))), true);
        }

        /*
 12 X X X . X . . . . . . . . . . . . . . 
 13 . O . X . . . . . . . . . . . . . . . 
 14 . O X . . . . . . . . . . . . . . . . 
 15 . . O X . . . . . . . . . . . . . . . 
 16 O . O X . . . . . . . . . . . . . . . 
 17 . . O X . . . . . . . . . . . . . . . 
 18 . . . X . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260817_7()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 0; x <= 2; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(1, 15))) != null, true);
        }

        /*
 11 . . X X X X . . . . . . . . . . . . . 
 12 . . X O O O X X X . . . . . . . . . . 
 13 . . X O . O O O X . . . . . . . . . . 
 14 . X O X . X . O X . . . . . . . . . . 
 15 . X O X X X . O X . . . . . . . . . . 
 16 . X O O O O . . X . . . . . . . . . . 
 17 . X . . . X X . X . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260818_7()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 11, Content.Black);
            g.SetupMove(5, 12, Content.White);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 12, Content.Black);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 12, Content.Black);
            g.SetupMove(7, 13, Content.White);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(8, 12, Content.Black);
            g.SetupMove(8, 13, Content.Black);
            g.SetupMove(8, 14, Content.Black);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(8, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 2; x <= 7; x++)
            {
                for (int y = 12; y <= 17; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(2, 17));
            gi.killMovablePoints.Add(new Point(3, 17));
            gi.killMovablePoints.Add(new Point(4, 17));
            gi.killMovablePoints.Add(new Point(7, 17));
            g.MakeMove(6, 16);
            g.MakeMove(6, 15);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(4, 14))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(4, 14))) != null, true);
        }

        /*
 12 . . X . . . . . . . . . . . . . . . . 
 13 . X . . . . . . . . . . . . . . . . . 
 14 O O X X . . . . . . . . . . . . . . . 
 15 . . O . . . . . . . . . . . . . . . . 
 16 . . O X X . X . . . . . . . . . . . . 
 17 X X O . O X . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 

        */
        [TestMethod]
        public void DailyGoProblems_20260820_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 0; x <= 5; x++)
            {
                for (int y = 17; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            for (int x = 0; x <= 1; x++)
            {
                for (int y = 13; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(6, 18));
            g.MakeMove(1, 17);
            g.MakeMove(2, 17);
            g.MakeMove(0, 17);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(0, 16))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 16))) != null, true);
        }

        /*
 10 . . . X X X . . . . . . . . . . . . . 
 11 . . X . . O X X . . . . . . . . . . . 
 12 . . X . O . O X . . . . . . . . . . . 
 13 . X O . . . O X . . . . . . . . . . . 
 14 . X O . . . O X . . . . . . . . . . . 
 15 . X O O O . O X . . . . . . . . . . . 
 16 . . X X . . . X . . . . . . . . . . . 
 17 . . . . X X X . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260821_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(3, 10, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 10, Content.Black);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 10, Content.Black);
            g.SetupMove(5, 11, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 11, Content.Black);
            g.SetupMove(6, 12, Content.White);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 11, Content.Black);
            g.SetupMove(7, 12, Content.Black);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 13));
            for (int x = 2; x <= 6; x++)
            {
                for (int y = 11; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMultiPointMove(new GameTryMove(g, new Point(6, 16))), true);
        }

        /*
 14 . . X . X X X . . . . . . . . . . . . 
 15 . . . X O O X . . X . . . . . . . . . 
 16 . X X O O X O X X . . . . . . . . . . 
 17 X O O . . X . O O X X . . . . . . . . 
 18 . O . O . X . O . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260822_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 18, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(7, 18, Content.White);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 15, Content.Black);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(10, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 16));
            for (int x = 0; x <= 8; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(9, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 15));
            gi.killMovablePoints.Add(new Point(10, 18));
            g.MakeMove(5, 17);
            g.MakeMove(3, 18);
            g.MakeMove(5, 16);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(6, 17))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(6, 17))) != null, true);
        }

        /*
 14 . . O O O O . . . . . . . . . . . . . 
 15 . . O X X . O . O . . . . . . . . . . 
 16 . X O O X X X X O . . . . . . . . . . 
 17 . O X X . . X O O . . . . . . . . . . 
 18 . O . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260826_7()
        {
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black, 17);
            Game g = new Game(gi);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 17));
            for (int x = 0; x <= 7; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            for (int x = 0; x <= 2; x++)
            {
                for (int y = 13; y <= 15; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 11));
            gi.killMovablePoints.Add(new Point(1, 12));
            gi.killMovablePoints.Add(new Point(2, 13));
            gi.killMovablePoints.Add(new Point(5, 15));
            gi.killMovablePoints.Add(new Point(7, 15));
            gi.killMovablePoints.Add(new Point(8, 18));
            g.MakeMove(0, 17);
            g.MakeMove(4, 18);
            g.MakeMove(2, 18);
            g.MakeMove(1, 15);
            g.MakeMove(5, 18);
            g.MakeMove(4, 17);
            g.MakeMove(0, 18);
            g.MakeMove(1, 17);
            g.MakeMove(1, 18);
            g.MakeMove(0, 15);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            ConfirmAliveResult moveResult = g.InitializeComputerMove();
            Point move = g.Board.LastMove.Value;
            Assert.AreEqual(moveResult.HasFlag(ConfirmAliveResult.Alive), true);
        }

        /*
 11 . . X . . . . . . . . . . . . . . . . 
 12 . X . . . . . . . . . . . . . . . . . 
 13 O . . . . . . . . . . . . . . . . . . 
 14 O X X X . . . . . . . . . . . . . . . 
 15 . O O O X X . . . . . . . . . . . . . 
 16 . . O O O X . . . . . . . . . . . . . 
 17 . O X . O X . . . . . . . . . . . . . 
 18 . X . O X X . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260826_8()
        {
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.White);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(5, 18, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 16));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(1, 13));
            g.MakeMove(1, 18);
            g.MakeMove(2, 16);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantTigerMouthMove(new GameTryMove(g, new Point(1, 16))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(1, 16))) != null, true);
        }

        /*
 12 . . . X . . . . . . . . . . . . . . . 
 13 . . . . . . . . . X . . . . . . . . . 
 14 . . X . . O . O O O X X . . . . . . . 
 15 . . . . O . . O X X O X O O O . O . . 
 16 . X . O . . . . X X O O X X . O . . . 
 17 . . . . . . . . X O O . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260827_7()
        {
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black, 17);
            Game g = new Game(gi);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(9, 13, Content.Black);
            g.SetupMove(9, 14, Content.White);
            g.SetupMove(9, 15, Content.Black);
            g.SetupMove(10, 14, Content.Black);
            g.SetupMove(10, 15, Content.White);
            g.SetupMove(10, 16, Content.White);
            g.SetupMove(11, 14, Content.Black);
            g.SetupMove(11, 15, Content.Black);
            g.SetupMove(11, 16, Content.White);
            g.SetupMove(12, 15, Content.White);
            g.SetupMove(12, 16, Content.Black);
            g.SetupMove(13, 15, Content.White);
            g.SetupMove(13, 16, Content.Black);
            g.SetupMove(14, 15, Content.White);
            g.SetupMove(15, 16, Content.White);
            g.SetupMove(16, 15, Content.White);
            g.GameInfo.targetPoints.Add(new Point(12, 16));
            for (int x = 7; x <= 14; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(6, 17));
            gi.movablePoints.Add(new Point(5, 18));
            gi.movablePoints.Add(new Point(6, 18));
            gi.movablePoints.Add(new Point(15, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(7, 15));
            gi.killMovablePoints.Add(new Point(6, 16));
            gi.killMovablePoints.Add(new Point(5, 17));
            gi.killMovablePoints.Add(new Point(15, 17));
            gi.killMovablePoints.Add(new Point(16, 18));
            gi.survivalPoints.Add(new Point(9, 15));
            gi.survivalPoints.Add(new Point(10, 15));
            g.MakeMove(9, 16);
            g.MakeMove(9, 17);
            g.MakeMove(8, 17);
            g.MakeMove(7, 15);
            g.MakeMove(8, 16);
            g.MakeMove(10, 17);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(10, 18))), true);
        }

        /*
 10 . X X X . X . . . . . . . . . . . . . 
 11 . X O X O X . . . . . . . . . . . . . 
 12 . O O O X O X X . . . . . . . . . . . 
 13 . . . O X O . . . . . . . . . . . . . 
 14 . O . . . O . X . . . . . . . . . . . 
 15 X O O O O X X . . . . . . . . . . . . 
 16 . X X X X . . . . . . . . . . . . . . 
 17 . . . . . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260827_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 10, Content.Black);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(3, 10, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 11, Content.White);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 10, Content.Black);
            g.SetupMove(5, 11, Content.Black);
            g.SetupMove(5, 12, Content.White);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(6, 12, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(7, 12, Content.Black);
            g.SetupMove(7, 14, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 15));
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 11; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 10));
            gi.killMovablePoints.Add(new Point(4, 10));
            gi.killMovablePoints.Add(new Point(6, 13));
            gi.killMovablePoints.Add(new Point(6, 14));
            gi.killMovablePoints.Add(new Point(0, 17));
            g.MakeMove(4, 13);
            g.MakeMove(3, 13);
            g.MakeMove(0, 15);
            g.MakeMove(1, 14);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(2, 14))), true);
        }

        /*
 13 X X X . . . . . . . . . . . . . . . . 
 14 X O O X X . . . . . . . . . . . . . . 
 15 X . . . . X . . . . . . . . . . . . . 
 16 O X . . O X . . . . . . . . . . . . . 
 17 . O O . O . X X . . . . . . . . . . . 
 18 . . . . . . O . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260901_8()
        {
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.White);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(7, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 17));
            for (int x = 0; x <= 5; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(6, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(7, 18));
            g.MakeMove(0, 16);
            g.MakeMove(0, 15);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 18))) != null, true);
        }

        /*
 12 . . . . . O O O O . . . . . . . . . . 
 13 . . . . O . X X . O . . . . . . . . . 
 14 . . O . O X . . . . O . . . . . . . . 
 15 . . . O X X X X X X O . . . . . . . . 
 16 . . O X X . . O . . O . . . . . . . . 
 17 . . O X O . . . O . . . . . . . . . . 
 18 . . . O . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260902_8()
        {
            Game g = Scenario_20260902_8();
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(5, 13))), true);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(8, 13))), true);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(9, 14))), true);
            g.MakeMove(5, 17);
            g.MakeMove(4, 18);
            g.MakeMove(7, 17);
            g.MakeMove(6, 17);
            g.MakeMove(5, 18);
            g.MakeMove(2, 18);
            g.MakeMove(8, 16);
            g.MakeMove(7, 18);
            g.MakeMove(5, 16);
            g.MakeMove(9, 16);
            g.MakeMove(7, 14);
            g.MakeMove(6, 18);
            g.MakeMove(6, 16);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.NeutralPointKillMove(new GameTryMove(g, new Point(9, 17))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(9, 17))) != null, true);
        }

        public static Game Scenario_20260902_8()
        {
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 12, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(6, 12, Content.White);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(7, 12, Content.White);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(8, 12, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 13, Content.White);
            g.SetupMove(9, 15, Content.Black);
            g.SetupMove(10, 14, Content.White);
            g.SetupMove(10, 15, Content.White);
            g.SetupMove(10, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(4, 16));
            for (int x = 4; x <= 9; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(10, 18));
            gi.movablePoints.Add(new Point(2, 18));
            gi.movablePoints.Add(new Point(3, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 18));
            gi.killMovablePoints.Add(new Point(10, 17));
            gi.killMovablePoints.Add(new Point(11, 18));
            gi.survivalPoints.Add(new Point(4, 17));
            gi.survivalPoints.Add(new Point(8, 17));
            return g;
        }

        /*
 12 . X . . . . . . . . . . . . . . . . . 
 13 . . . . . . . . . . . . . . . . . . . 
 14 . X X . . . . . . . . . . . . . . . . 
 15 . . . X X X X . . . . . . . . . . . . 
 16 . O . . . O X . . . . . . . . . . . . 
 17 . . . O . O X . X . . . . . . . . . . 
 18 . . . . . . O . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260903_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(8, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 17));
            for (int x = 0; x <= 6; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(7, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.NeutralPointKillMove(new GameTryMove(g, new Point(3, 16))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(3, 16))) != null, true);
            Assert.AreEqual(RedundantMoveHelper.RedundantTigerMouthMove(new GameTryMove(g, new Point(5, 18))), true);
        }

        /*
 12 . X . . . . . . . . . . . . . . . . . 
 13 . . X X X X . . . . . . . . . . . . . 
 14 . X . . . . X . . . . . . . . . . . . 
 15 . X O . O . . X . . . . . . . . . . . 
 16 X O . O . O O X . . . . . . . . . . . 
 17 . X O . O X X . X . . . . . . . . . . 
 18 . . . . . O . X . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260904_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(5, 18, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 18, Content.Black);
            g.SetupMove(8, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(4, 17));
            for (int x = 0; x <= 5; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(2, 14));
            gi.movablePoints.Add(new Point(3, 14));
            gi.movablePoints.Add(new Point(4, 14));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.Add(new Point(5, 14));
            gi.killMovablePoints.Add(new Point(6, 15));
            gi.killMovablePoints.Add(new Point(6, 18));
            g.MakeMove(1, 17);
            g.MakeMove(2, 17);
            g.MakeMove(0, 16);
            g.MakeMove(3, 16);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(3, 14))) != null, true);
        }

        /*
 11 . X . . . . . . . . . . . . . . . . . 
 12 O X . . . . . . . . . . . . . . . . . 
 13 . O X X X . . . . . . . . . . . . . . 
 14 O O O O X . . . . . . . . . . . . . . 
 15 X X . O X . . . . . . . . . . . . . . 
 16 O X X O X . . . . . . . . . . . . . . 
 17 O . X O X . . . . . . . . . . . . . . 
 18 . O X O . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260905_8()
        {
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 17));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 11));
            gi.killMovablePoints.Add(new Point(4, 18));
            g.MakeMove(2, 18);
            g.MakeMove(0, 16);
            g.MakeMove(1, 16);
            g.MakeMove(0, 17);
            g.MakeMove(0, 15);
            g.MakeMove(0, 12);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(4, 18))) != null, true);
        }

        /*
  9 . O O O O O O O O . . . . . . . . . . 
 10 . X O . X X O X O . . . . . . . . . . 
 11 . X O O X . X X X O . . . . . . . . . 
 12 . . X O X . X O O X . . . . . . . . . 
 13 . X X O X . . . . X . . . . . . . . . 
 14 . X O X X O O O O O . . . . . . . . . 
 15 . O O O O X O . . . . . . . . . . . . 
 16 . O . O X X O X . O . . . . . . . . . 
 17 . X . X X . X X . . . . . . . . . . . 
 18 . . . . . X . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260908_8()
        {
            Game g = Scenario_20260908_8();
            g.MakeMove(1, 16);
            g.MakeMove(1, 17);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 15))) != null, true);
        }

        public static Game Scenario_20260908_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.White, 15);
            Game g = new Game(gi);
            g.SetupMove(1, 9, Content.White);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(2, 9, Content.White);
            g.SetupMove(2, 10, Content.White);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(3, 9, Content.White);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 9, Content.White);
            g.SetupMove(4, 10, Content.Black);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 9, Content.White);
            g.SetupMove(5, 10, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 18, Content.Black);
            g.SetupMove(6, 9, Content.White);
            g.SetupMove(6, 10, Content.White);
            g.SetupMove(6, 11, Content.Black);
            g.SetupMove(6, 12, Content.Black);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 9, Content.White);
            g.SetupMove(7, 10, Content.Black);
            g.SetupMove(7, 11, Content.Black);
            g.SetupMove(7, 12, Content.White);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 9, Content.White);
            g.SetupMove(8, 10, Content.White);
            g.SetupMove(8, 11, Content.Black);
            g.SetupMove(8, 12, Content.White);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(9, 11, Content.White);
            g.SetupMove(9, 12, Content.Black);
            g.SetupMove(9, 13, Content.Black);
            g.SetupMove(9, 14, Content.White);
            g.SetupMove(9, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(3, 14));
            for (int x = 0; x <= 2; x++)
            {
                for (int y = 9; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            for (int x = 3; x <= 8; x++)
            {
                for (int y = 10; y <= 14; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(3, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.movablePoints.Add(new Point(4, 18));
            gi.survivalPoints.Add(new Point(1, 14));
            gi.survivalPoints.Add(new Point(1, 15));
            gi.survivalPoints.Add(new Point(7, 12));
            return g;
        }

        /*
  7 . X X X . . . . . . . . . . . . . . . 
  8 O O O X . X . . . . . . . . . . . . . 
  9 . . O . . . . . . . . . . . . . . . . 
 10 . . O X X . . . . . . . . . . . . . . 
 11 . . O O O X . . . . . . . . . . . . . 
 12 . X . X O X . . . . . . . . . . . . . 
 13 . X . X O X . . . . . . . . . . . . . 
 14 X X O O O O X . . . . . . . . . . . . 
 15 . X X O . X X . . . . . . . . . . . . 
 16 X O O O . . . . . . . . . . . . . . . 
 17 . X X O . X . . . . . . . . . . . . . 
 18 . . X O . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260912_8()
        {
            Game g = Scenario_20260912_8();
            g.MakeMove(1, 13);
            g.MakeMove(2, 14);
            g.MakeMove(1, 14);
            g.MakeMove(0, 15);
            g.MakeMove(0, 14);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(0, 12))) != null, true);
            g.MakeMove(1, 11);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(0, 11))) != null, true);
        }

        /*
  7 . X X X . . . . . . . . . . . . . . . 
  8 O O O X . X . . . . . . . . . . . . . 
  9 . . O . . . . . . . . . . . . . . . . 
 10 . . O X X . . . . . . . . . . . . . . 
 11 . . O O O X . . . . . . . . . . . . . 
 12 . X . X O X . . . . . . . . . . . . . 
 13 . . . X O X . . . . . . . . . . . . . 
 14 . . . O O O X . . . . . . . . . . . . 
 15 . X X O . X X . . . . . . . . . . . . 
 16 X O O O . . . . . . . . . . . . . . . 
 17 . X X O . X . . . . . . . . . . . . . 
 18 . . X O . . . . . . . . . . . . . . . 
        */
        public static Game Scenario_20260912_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 8, Content.White);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(1, 7, Content.Black);
            g.SetupMove(1, 8, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 7, Content.Black);
            g.SetupMove(2, 8, Content.White);
            g.SetupMove(2, 9, Content.White);
            g.SetupMove(2, 10, Content.White);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 7, Content.Black);
            g.SetupMove(3, 8, Content.Black);
            g.SetupMove(3, 10, Content.Black);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 10, Content.Black);
            g.SetupMove(4, 11, Content.White);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(5, 8, Content.Black);
            g.SetupMove(5, 11, Content.Black);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 16));
            for (int x = 0; x <= 2; x++)
            {
                for (int y = 9; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 7));
            gi.killMovablePoints.Add(new Point(3, 9));
            gi.killMovablePoints.Add(new Point(4, 15));
            gi.killMovablePoints.Add(new Point(4, 16));
            gi.killMovablePoints.Add(new Point(4, 17));
            gi.killMovablePoints.Add(new Point(4, 18));
            gi.survivalPoints.Add(new Point(1, 17));
            gi.survivalPoints.Add(new Point(1, 15));
            gi.survivalPoints.Add(new Point(1, 12));
            gi.survivalPoints.Add(new Point(3, 12));
            return g;
        }

        /*
 13 . . O O O . . . . . . . . . . . . . . 
 14 . O . . . O . . . . . . . . . . . . . 
 15 O X X X X O . O O . . . . . . . . . . 
 16 . O . X O X X O . O . . . . . . . . . 
 17 . O O X O . X X O . . . . . . . . . . 
 18 . X . O O X . X . . . . . . . . . . .
         */
        [TestMethod]
        public void DailyGoProblems_20260914_8()
        {
            Game g = Scenario_20260914_8();
            g.MakeMove(3, 17);
            g.MakeMove(2, 17);
            g.MakeMove(1, 18);
            g.MakeMove(1, 17);
            g.MakeMove(7, 18);
            g.MakeMove(3, 18);
            g.MakeMove(5, 18);
            g.MakeMove(4, 18);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantTigerMouthMove(new GameTryMove(g, new Point(0, 16))), true);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(2, 18))) != null, true);

            MonteCarloTreeSearch.searchDepthToVerify = 7;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(2, 18)), true);
        }

        /*
 13 . . O O O . . . . . . . . . . . . . . 
 14 . O . . . O . . . . . . . . . . . . . 
 15 O X X X X O . O O . . . . . . . . . . 
 16 . O . X O X X O . O . . . . . . . . . 
 17 . . . . O . X X O . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        public static Game Scenario_20260914_8()
        {
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black, 15);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(3, 16));
            for (int x = 0; x <= 7; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 14));
            gi.movablePoints.Add(new Point(0, 15));
            gi.movablePoints.Add(new Point(8, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(2, 14));
            gi.killMovablePoints.Add(new Point(3, 14));
            gi.killMovablePoints.Add(new Point(4, 14));
            gi.killMovablePoints.Add(new Point(6, 15));
            gi.killMovablePoints.Add(new Point(9, 18));
            return g;
        }

        /*
 13 . . . . X X X X . . . . . . . . . . . 
 14 . . X X O O O O X . . . . . . . . . . 
 15 . . . O X . . . . X . . . . . . . . . 
 16 . X . O X . . O . X . . . . . . . . . 
 17 . . X X O . . . O X . X . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260917_8()
        {
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.White);
            Game g = new Game(gi);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(8, 14, Content.Black);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 15, Content.Black);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(11, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(7, 16));
            for (int x = 3; x <= 9; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(2, 15));
            gi.killMovablePoints.Add(new Point(2, 16));
            gi.killMovablePoints.Add(new Point(2, 18));
            gi.killMovablePoints.Add(new Point(10, 18));
            gi.survivalPoints.Add(new Point(4, 17));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(3, 18))), true);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(7, 17))), true);
            g.MakeMove(5, 17);
            Assert.AreEqual(RedundantMoveHelper.AtariRedundantMove(new GameTryMove(g, new Point(2, 16))), true);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(7, 17))), true);
        }

        /*
 14 . . . X X X X X . . . . . . . . . . . 
 15 . . X . . . . O X X . . . . . . . . . 
 16 . . X O X O . . O X . . . . . . . . . 
 17 . . X O . O . . O X . . . . . . . . . 
 18 . . X O . . . . O X . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260918_8()
        {
            Game g = Scenario_20260918_8();
            g.MakeMove(4, 16);
            g.MakeMove(5, 16);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.NeutralPointKillMove(new GameTryMove(g, new Point(5, 15))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(5, 15))) != null, true);
        }

        /*
 14 . . . X X X X X . . . . . . . . . . . 
 15 . . X . . . . O X X . . . . . . . . . 
 16 . . X O . . . . O X . . . . . . . . . 
 17 . . X O . O . . O X . . . . . . . . . 
 18 . . X O . . . . O X . . . . . . . . .
        */
        public static Game Scenario_20260918_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(8, 18, Content.White);
            g.SetupMove(9, 15, Content.Black);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(9, 18, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(5, 17));
            for (int x = 3; x <= 8; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            return g;
        }

        /*
 10 . . O . . . . . . . . . . . . . . . . 
 11 . . . . . . . . . . . . . . . . . . . 
 12 . . . . . . . . . . . . . . . . . . . 
 13 . O O . . . . . . . . . . . . . . . . 
 14 . X . O O . X . . . . . . . . . . . . 
 15 . X X X O . . . . . . . . . . . . . . 
 16 . X O O X . X . . . . . . . . . . . . 
 17 . O O O X . X . . . . . . . . . . . . 
 18 . . X O . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260921_6()
        {
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 10, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 16));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.movablePoints.Add(new Point(4, 18));
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.survivalPoints.Add(new Point(1, 17));
            g.MakeMove(1, 18);
            g.MakeMove(0, 17);
            g.MakeMove(0, 16);
            g.MakeMove(0, 18);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(4, 18))) != null, true);
        }

        /*
13 . . . . . . O O O . . . . . . . . . . 
14 . . . O O O X X . O . . . . . . . . . 
15 . . . O X X . . . O . . . . . . . . . 
16 . . O X . X X X . O O O . . . . . . . 
17 . . O X . . . O O . . . . . . . . . . 
18 . . . . . . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20260921_7()
        {
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(7, 13, Content.White);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 13, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 14, Content.White);
            g.SetupMove(9, 15, Content.White);
            g.SetupMove(9, 16, Content.White);
            g.SetupMove(10, 16, Content.White);
            g.SetupMove(11, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(5, 16));
            for (int x = 3; x <= 9; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(2, 18));
            gi.movablePoints.Add(new Point(10, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 18));
            gi.killMovablePoints.Add(new Point(10, 17));
            gi.killMovablePoints.Add(new Point(11, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(8, 16))), false);
        }
        /*
8 . . X . X . . . . . . . . . . . . . . 
9 . X X . X . . . . . . . . . . . . . . 
10 . X O O X X . . . . . . . . . . . . . 
11 . O . . O O X . . . . . . . . . . . . 
12 . . O O X X . X . . . . . . . . . . . 
13 . . . . O X . . . . . . . . . . . . . 
14 . O . . O X . . . . . . . . . . . . . 
15 . O X X O . . . . . . . . . . . . . . 
16 X X . . X X X . . . . . . . . . . . . 
17 . O . . . . . . . . . . . . . . . . . 
18 . . . . . . . . . . . . . . . . . . . 
*/
        [TestMethod]
        public void DailyGoProblems_20260923_8()
        {
            Game g = Scenario_20260923_8();
            Assert.AreEqual(RedundantMoveHelper.RedundantTigerMouthMove(new GameTryMove(g, new Point(2, 11))), true);
            Assert.AreEqual(RedundantMoveHelper.RedundantKillLeapMove(new GameTryMove(g, new Point(0, 17))), true);
        }

        public static Game Scenario_20260923_8()
        {
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black, 15);
            Game g = new Game(gi);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(1, 9, Content.Black);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 8, Content.Black);
            g.SetupMove(2, 9, Content.Black);
            g.SetupMove(2, 10, Content.White);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(3, 10, Content.White);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 8, Content.Black);
            g.SetupMove(4, 9, Content.Black);
            g.SetupMove(4, 10, Content.Black);
            g.SetupMove(4, 11, Content.White);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 10, Content.Black);
            g.SetupMove(5, 11, Content.White);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 11, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(7, 12, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 15));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 10; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(4, 11));
            gi.movablePoints.Add(new Point(5, 11));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 9));
            gi.killMovablePoints.Add(new Point(3, 9));
            gi.killMovablePoints.Add(new Point(4, 18));
            gi.survivalPoints.Add(new Point(1, 16));
            gi.survivalPoints.Add(new Point(2, 15));
            return g;
        }

        /*
 13 X X X X X X . . . . . . . . . . . . . 
 14 . . . . . . X . . . . . . . . . . . . 
 15 . . . . . . X . . . . . . . . . . . . 
 16 . O . . O . X . . . . . . . . . . . . 
 17 . X O . O . X . . . . . . . . . . . . 
 18 . . . . . . X . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260929_8()
        {
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black, 17);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(6, 18, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 16));
            for (int x = 0; x <= 5; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(4, 18))), true);
            g.MakeMove(2, 16);
            Assert.AreEqual(RedundantMoveHelper.NeutralPointSurvivalMove(new GameTryMove(g, new Point(5, 15))), true);
            Assert.AreEqual(RedundantMoveHelper.NeutralPointSurvivalMove(new GameTryMove(g, new Point(5, 16))), true);
            Assert.AreEqual(RedundantMoveHelper.NeutralPointSurvivalMove(new GameTryMove(g, new Point(5, 17))), true);
        }

        /*
 14 . O O O O O O . . . . . . . . . . . . 
 15 . O X X . X . O . . . . . . . . . . . 
 16 O X . . X O X O . . . . . . . . . . . 
 17 O X . X . O . O . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20260930_8()
        {
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(1, 17));
            g.GameInfo.targetPoints.Add(new Point(4, 16));
            for (int x = 0; x <= 7; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.Add(new Point(8, 18));
            g.MakeMove(3, 17);
            g.MakeMove(0, 17);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(6, 17))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(6, 17))) != null, true);
        }

        /*
 13 . O . . . . . . . . . . . . . . . . . 
 14 . . . . . X X X X X . . . . . . . . . 
 15 . O O O O X . . . X X . . . . . . . . 
 16 . . X X X O O . . . X . . . . . . . . 
 17 . X . X X X O O O O X . . . . . . . . 
 18 . . O . X O O . . . X . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20261003_7()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(5, 18, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 14, Content.Black);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 14, Content.Black);
            g.SetupMove(9, 15, Content.Black);
            g.SetupMove(9, 17, Content.White);
            g.SetupMove(10, 15, Content.Black);
            g.SetupMove(10, 16, Content.Black);
            g.SetupMove(10, 17, Content.Black);
            g.SetupMove(10, 18, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(5, 16));
            for (int x = 0; x <= 9; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.movablePoints.Add(new Point(0, 14));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantFillerMove(new GameTryMove(g, new Point(0, 17))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 17))) != null, true);
        }

        /*
  9 . . . . . . . . O . . . . . . . . . . 
 10 . . O O O O O O . O O O O . . . . . . 
 11 . . O . . O X X O . . X O . . . . . . 
 12 . O . . . X . . X . . X O . . . . . . 
 13 . O . . . X . O X O . X O . . . . . . 
 14 . O . . . X . . X . . X O . . . . . . 
 15 . . O . . O X X O . . X O . . . . . . 
 16 . . O O O O O O . . . O O . . . . . . 
 17 . . . . . . . . O O O . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20261003_8()
        {
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.White, 13);
            Game g = new Game(gi);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(2, 10, Content.White);
            g.SetupMove(2, 11, Content.White);
            /*g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);*/
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(3, 10, Content.White);
            //g.SetupMove(3, 11, Content.Black);
            //g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 10, Content.White);
            //g.SetupMove(4, 11, Content.Black);
            //g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 10, Content.White);
            g.SetupMove(5, 11, Content.White);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 10, Content.White);
            g.SetupMove(6, 11, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(7, 10, Content.White);
            g.SetupMove(7, 11, Content.Black);
            g.SetupMove(7, 13, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(8, 9, Content.White);
            g.SetupMove(8, 11, Content.White);
            g.SetupMove(8, 12, Content.Black);
            g.SetupMove(8, 13, Content.Black);
            g.SetupMove(8, 14, Content.Black);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 10, Content.White);
            g.SetupMove(9, 13, Content.White);
            g.SetupMove(9, 17, Content.White);
            g.SetupMove(10, 10, Content.White);
            g.SetupMove(10, 17, Content.White);
            g.SetupMove(11, 10, Content.White);
            g.SetupMove(11, 11, Content.Black);
            g.SetupMove(11, 12, Content.Black);
            g.SetupMove(11, 13, Content.Black);
            g.SetupMove(11, 14, Content.Black);
            g.SetupMove(11, 15, Content.Black);
            g.SetupMove(11, 16, Content.White);
            g.SetupMove(12, 10, Content.White);
            g.SetupMove(12, 11, Content.White);
            g.SetupMove(12, 12, Content.White);
            g.SetupMove(12, 13, Content.White);
            g.SetupMove(12, 14, Content.White);
            g.SetupMove(12, 15, Content.White);
            g.SetupMove(12, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(8, 14));
            for (int x = 5; x <= 11; x++)
            {
                for (int y = 10; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(4, 12));
            gi.killMovablePoints.Add(new Point(4, 13));
            gi.killMovablePoints.Add(new Point(4, 14));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            g.MakeMove(3, 13);
            if (!PerformanceBenchmarkTest.includeLongRunningTests) return;
            Game game = SearchAnswer(g);
            Point move = game.Board.LastMove.Value;
            Assert.AreEqual(move.Equals(new Point(-1, -1)), true);
        }

        /*
 14 . . . O O O O O O O . . . . . . . . . 
 15 . . O . X X . X X X O . . . . . . . . 
 16 . . O X . . X X . X O . . . . . . . . 
 17 . . O X . X O O X X O . . . . . . . . 
 18 . . O . . . X O O O O . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20261007_8()
        {
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.White, 15);
            Game g = new Game(gi);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 18, Content.Black);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(9, 14, Content.White);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(10, 15, Content.White);
            g.SetupMove(10, 16, Content.White);
            g.SetupMove(10, 17, Content.White);
            g.SetupMove(10, 18, Content.White);
            g.GameInfo.targetPoints.Add(new Point(5, 15));
            for (int x = 3; x <= 9; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            g.MakeMove(6, 17);
            g.MakeMove(6, 16);
            g.MakeMove(7, 17);
            g.MakeMove(5, 17);
            g.MakeMove(9, 18);
            g.MakeMove(8, 17);
            g.MakeMove(8, 18);
            g.MakeMove(7, 16);
            g.MakeMove(7, 18);
            g.MakeMove(9, 15);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(4, 17))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(4, 17))) != null, true);
        }

        /*
 11 . . . . O O O O . . . . . . . . . . . 
 12 . . . . O X X O . . . . . . . . . . . 
 13 . . O O X . X O . . . . . . . . . . . 
 14 . . . . X . X . . . . . . . . . . . . 
 15 . . O O . . . O O . . . . . . . . . . 
 16 . . O X . X X X . O . . . . . . . . . 
 17 . . O X . . . . O . . . . . . . . . . 
 18 . . O . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261008_8()
        {
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 11, Content.White);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(5, 11, Content.White);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 11, Content.White);
            g.SetupMove(6, 12, Content.Black);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(7, 11, Content.White);
            g.SetupMove(7, 12, Content.White);
            g.SetupMove(7, 13, Content.White);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(5, 16));
            for (int x = 3; x <= 8; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(5, 13));
            gi.movablePoints.Add(new Point(5, 14));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(3, 14));
            gi.killMovablePoints.Add(new Point(7, 14));
            gi.killMovablePoints.Add(new Point(9, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(5, 17))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(5, 17))) != null, true);
        }

        /*
 12 . X X X X . . . . . . . . . . . . . . 
 13 . X O O . . . . . . . . . . . . . . . 
 14 . O X O O . . . . . . . . . . . . . . 
 15 . O X X O O . . . . . . . . . . . . . 
 16 . O X . X . O . . . . . . . . . . . . 
 17 . O X X O O . . . . . . . . . . . . . 
 18 . X O . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261009_4()
        {
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 17));
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.movablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(5, 16));
            gi.killMovablePoints.Add(new Point(5, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 17))) != null, true);
        }

        /*
 13 . . . O . O . . . . . . . . . . . . . 
 14 . O O O X O O O O . . . . . . . . . . 
 15 . O X X . X X X O . . . . . . . . . . 
 16 X O O X . X . X O . . . . . . . . . . 
 17 . X X O O O X X . O . . . . . . . . . 
 18 . O X X . . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20261009_8()
        {
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black, 46);
            Game g = new Game(gi);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(9, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(5, 16));
            for (int x = 0; x <= 8; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(4, 14));
            gi.movablePoints.Add(new Point(4, 15));
            gi.movablePoints.Add(new Point(9, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 15));
            gi.killMovablePoints.Add(new Point(4, 13));
            gi.killMovablePoints.Add(new Point(10, 18));
            g.MakeMove(3, 18);
            g.MakeMove(1, 18);
            g.MakeMove(2, 18);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.NeutralPointKillMove(new GameTryMove(g, new Point(0, 15))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(0, 15))) != null, true);
        }

        /*
 13 . . . . . . . O . . . . . . . . . . . 
 14 . X X X . . O . . . . . . . . . . . . 
 15 . . O . X X O X . . . . . . . . . . . 
 16 . . . . O X . . . . . . . . . . . . . 
 17 . . O . O . . X . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261012_8()
        {
            Game g = Scenario_20261012_8();
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(0, 15))), true);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(5, 18))), true);
        }

        public static Game Scenario_20261012_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black, 17);
            Game g = new Game(gi);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(7, 13, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 17));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            for (int x = 4; x <= 6; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(6, 16));
            gi.movablePoints.Add(new Point(7, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(8, 18));
            gi.survivalLinkPoints.Add(new Point(6, 15));
            return g;
        }

        /*
 12 . . . . O . . . . . . . . . . . . . . 
 13 . O O . O X X . . . . . . . . . . . . 
 14 . X O X X O X . . . . . . . . . . . . 
 15 . . X X O O X . . . . . . . . . . . . 
 16 . . . X X O X . . . . . . . . . . . . 
 17 . O X O O O O X X . . . . . . . . . . 
 18 . . . . . O . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20261019_8()
        {
            var gi = new GameInfo(SurviveOrKill.Survive, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(5, 18, Content.White);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 16));
            for (int x = 0; x <= 6; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 13));
            gi.movablePoints.Add(new Point(7, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.movablePoints.Add(new Point(8, 18));
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(3, 13));
            gi.survivalPoints.Add(new Point(5, 16));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantTigerMouthMove(new GameTryMove(g, new Point(2, 16))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(2, 16))) != null, true);
        }

        /*
 13 . . O O . . . . . . . . . . . . . . . 
 14 . O X X O O O . . . . . . . . . . . . 
 15 . O X O O . . O . . . . . . . . . . . 
 16 . O X X X X . O . . . . . . . . . . . 
 17 . O X . O . X O . . . . . . . . . . . 
 18 . X . . X . . O . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261020_7()
        {
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(7, 18, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 1; x <= 6; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 17));
            gi.movablePoints.Add(new Point(0, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 16));
            g.MakeMove(4, 18);
            g.MakeMove(4, 15);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(2, 18))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(2, 18))) != null, true);
        }

        /*
  8 . . X X X X X . . . . . . . . . . . . 
  9 . X O O O . . . . . . . . . . . . . . 
 10 . X X O . . X . . . . . . . . . . . . 
 11 . X O . . O X . . . . . . . . . . . . 
 12 . X O . . O X . . . . . . . . . . . . 
 13 . . O . . . . X . . . . . . . . . . . 
 14 . X O X . . X . . . . . . . . . . . . 
 15 . X X O O O . X . . . . . . . . . . . 
 16 . . . X . . X . . . . . . . . . . . . 
 17 . . . . X . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261021_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 9, Content.Black);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(2, 8, Content.Black);
            g.SetupMove(2, 9, Content.White);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(3, 8, Content.Black);
            g.SetupMove(3, 9, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 8, Content.Black);
            g.SetupMove(4, 9, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 8, Content.Black);
            g.SetupMove(5, 11, Content.White);
            g.SetupMove(5, 12, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(6, 8, Content.Black);
            g.SetupMove(6, 10, Content.Black);
            g.SetupMove(6, 11, Content.Black);
            g.SetupMove(6, 12, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 11));
            for (int x = 2; x <= 5; x++)
            {
                for (int y = 9; y <= 15; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(6, 13));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(6, 9));
            gi.killMovablePoints.Add(new Point(1, 13));
            gi.killMovablePoints.Add(new Point(4, 16));
            gi.killMovablePoints.Add(new Point(5, 16));
            gi.killMovablePoints.Add(new Point(6, 15));
            g.MakeMove(2, 10);
            g.MakeMove(3, 10);
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(3, 11))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(3, 11))) != null, true);
        }

        /*
 13 . . O . . . . . . . . . . . . . . . . 
 14 . O . . . . . . . . . . . . . . . . . 
 15 O X O O . . . . . . . . . . . . . . . 
 16 . X X X O O . O . . . . . . . . . . . 
 17 X . X . X . O . . . . . . . . . . . . 
 18 . O O . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261023_6()
        {
            Game g = Scenario_20261023_6();
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(5, 18))) != null, true);
            g.MakeMove(3, 18);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(5, 18))) != null, true);
        }

        public static Game Scenario_20261023_6()
        {
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 0; x <= 6; x++)
            {
                for (int y = 17; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 14));
            gi.movablePoints.Add(new Point(0, 15));
            gi.movablePoints.Add(new Point(0, 16));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(7, 18));
            return g;
        }

        /*
 12 . X . X . . . . . . . . . . . . . . . 
 13 . X . X . . . . . . . . . . . . . . . 
 14 . O O O X . . . . . . . . . . . . . . 
 15 . . . . X . . . . . . . . . . . . . . 
 16 . . . . X . . . . . . . . . . . . . . 
 17 . O O . X . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261027_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 17));
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(2, 13));
            gi.killMovablePoints.Add(new Point(5, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(2, 16))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(2, 16))) != null, true);
        }

        /*
 11 X X . . . . . . . . . . . . . . . . . 
 12 O X . X . . . . . . . . . . . . . . . 
 13 O O X . . . . . . . . . . . . . . . . 
 14 O O . X . . . . . . . . . . . . . . . 
 15 . . O . X . . . . . . . . . . . . . . 
 16 . . O . . . . . . . . . . . . . . . . 
 17 X O O X X . . . . . . . . . . . . . . 
 18 . O X . X . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20261028_7()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 11, Content.Black);
            g.SetupMove(0, 12, Content.White);
            g.SetupMove(0, 13, Content.White);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 17));
            for (int x = 0; x <= 2; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 12));
            gi.movablePoints.Add(new Point(3, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(3, 15));
            gi.killMovablePoints.Add(new Point(3, 16));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(1, 16))), false);
            Assert.AreEqual(tryMoves.FirstOrDefault(t => t.Move.Equals(new Point(1, 16))) != null, true);
        }

        /*
 10 . X . . . . . . . . . . . . . . . . . 
 11 . X . X . . . . . . . . . . . . . . . 
 12 X O X . . . . . . . . . . . . . . . . 
 13 . O O X X X . . . . . . . . . . . . . 
 14 . X O O O X . . . . . . . . . . . . . 
 15 . . . . O X . . . . . . . . . . . . . 
 16 O O O O X X . . . . . . . . . . . . . 
 17 X X X X . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261029_5()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 14));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 13; y <= 15; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 11));
            gi.movablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 10));
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(2, 15))) != null, true);
        }

        /*
 11 O O O O . . . . . . . . . . . . . . . 
 12 X X X X O O . . . . . . . . . . . . . 
 13 . O O X X O . . . . . . . . . . . . . 
 14 . . O . X O . . . . . . . . . . . . . 
 15 . . X X X O . . . . . . . . . . . . . 
 16 X X . O O . . . . . . . . . . . . . . 
 17 O O O . . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261029_7()
        {
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.White);
            Game g = new Game(gi);
            g.SetupMove(0, 11, Content.White);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 12, Content.White);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 15));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 13; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(1, 15))) != null, true);
        }

        /*
 10 X X X X X . . . . . . . . . . . . . . 
 11 O O O O X . . . . . . . . . . . . . . 
 12 . . . O O X . . . . . . . . . . . . . 
 13 . . . . O X . . . . . . . . . . . . . 
 14 . . O . O X . . . . . . . . . . . . . 
 15 . X . . . X . . . . . . . . . . . . . 
 16 . X O O O X . . . . . . . . . . . . . 
 17 . . X X X . X . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20261030_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 10, Content.Black);
            g.SetupMove(0, 11, Content.White);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 10, Content.Black);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 10, Content.Black);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 10, Content.Black);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(3, 12));
            for (int x = 0; x <= 5; x++)
            {
                for (int y = 12; y <= 17; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 18));
            gi.movablePoints.Add(new Point(1, 18));
            gi.movablePoints.Add(new Point(2, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(3, 18));
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(3, 14))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(3, 14))) != null, true);
        }

        /*
 13 . . O O O O O . . . . . . . . . . . . 
 14 . . O X X X O . . . . . . . . . . . . 
 15 . O O X O X X O O O . . . . . . . . . 
 16 O X X X O . X X X O . . . . . . . . . 
 17 O . X X . O X O O . . . . . . . . . . 
 18 . . X O O . O . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20261031_8()
        {
            Game g = Scenario_20261031_8();
            g.MakeMove(3, 18);
            g.MakeMove(2, 18);
            g.MakeMove(6, 18);
            g.MakeMove(3, 17);
            g.MakeMove(4, 18);
            g.MakeMove(5, 18);
            g.MakeMove(5, 17);
            g.MakeMove(6, 17);
            Assert.AreEqual(RedundantMoveHelper.RedundantTigerMouthMove(new GameTryMove(g, new Point(7, 18))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(7, 18))) != null, true);
        }

        /*
 13 . . O O O O O . . . . . . . . . . . . 
 14 . . O X X X O . . . . . . . . . . . . 
 15 . O O X O X X O O O . . . . . . . . . 
 16 O X X X O . X X X O . . . . . . . . . 
 17 O . X . . . . O O . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
         */
        public static Game Scenario_20261031_8()
        {
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.White);
            Game g = new Game(gi);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(8, 16, Content.Black);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 15, Content.White);
            g.SetupMove(9, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 0; x <= 9; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(10, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.Add(new Point(10, 17));
            gi.killMovablePoints.Add(new Point(11, 18));
            return g;
        }

        /*
 12 . . . . . X . . . . . . . . . . . . . 
 13 . . . . . . X . X X X . . . . . . . . 
 14 . . . X X X O O O O X . . . . . . . . 
 15 . . X . O O X X . . X . . . . . . . . 
 16 . X O O O X O O O O X . . . . . . . . 
 17 . X X O . X . . . . X . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261102_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(8, 13, Content.Black);
            g.SetupMove(8, 14, Content.White);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(9, 13, Content.Black);
            g.SetupMove(9, 14, Content.White);
            g.SetupMove(9, 16, Content.White);
            g.SetupMove(10, 13, Content.Black);
            g.SetupMove(10, 14, Content.Black);
            g.SetupMove(10, 15, Content.Black);
            g.SetupMove(10, 16, Content.Black);
            g.SetupMove(10, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(4, 16));
            for (int x = 2; x <= 10; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 18));
            gi.killMovablePoints.Add(new Point(7, 13));
            gi.killMovablePoints.Add(new Point(11, 18));
            g.MakeMove(5, 17);
            g.MakeMove(5, 15);
            g.MakeMove(5, 16);
            g.MakeMove(4, 15);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(5, 18))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(5, 18))) != null, true);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(7, 17))), true);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(8, 17))), true);
            g.MakeMove(5, 18);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(7, 17))), true);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(8, 17))), true);
        }

        /*
 10 . . . . X . X . . . . . . . . . . . . 
 11 . . . X . X . . . . . . . . . . . . . 
 12 . . . X X X X . . . . . . . . . . . . 
 13 . X X O X O O X . . . . . . . . . . . 
 14 X . X O O . O X . . . . . . . . . . . 
 15 X X O O O O O X . . . . . . . . . . . 
 16 O . O X X O X . . . . . . . . . . . . 
 17 . O O X . X . X . . . . . . . . . . . 
 18 . . . X . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261111_6()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 10, Content.Black);
            g.SetupMove(4, 11, Content.White);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 11, Content.Black);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 10, Content.Black);
            g.SetupMove(6, 12, Content.Black);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 0; x <= 2; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            for (int x = 3; x <= 6; x++)
            {
                for (int y = 12; y <= 15; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(4, 11));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            Assert.AreEqual(RedundantMoveHelper.RedundantTigerMouthMove(new GameTryMove(g, new Point(0, 17))), true);
            g.MakeMove(4, 13);
            g.MakeMove(6, 14);
            g.MakeMove(5, 12);
            g.MakeMove(4, 14);
            g.MakeMove(4, 12);
            g.MakeMove(6, 13);
            Assert.AreEqual(RedundantMoveHelper.RedundantTigerMouthMove(new GameTryMove(g, new Point(0, 17))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(0, 17))) != null, true);
        }

        /*
 13 . . . X . . X . . . . . . . . . . . . 
 14 . . . . X . . . . . . . . . . . . . . 
 15 . . X X O O X X X X . . . . . . . . . 
 16 . . X O O O O O O X . . . . . . . . . 
 17 . X X O X X X . O X . . . . . . . . . 
 18 . . O . . . . O X X . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261113_8()
        {
            Game g = Scenario_20261113_8();
            g.MakeMove(4, 17);
            g.MakeMove(4, 16);
            g.MakeMove(8, 18);
            g.MakeMove(7, 18);
            g.MakeMove(6, 17);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(5, 18))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(5, 18))) != null, true);
        }

        /*
 13 . . . X . . X . . . . . . . . . . . . 
 14 . . . . X . . . . . . . . . . . . . . 
 15 . . X X O O X X X X . . . . . . . . . 
 16 . . X O . O O O O X . . . . . . . . . 
 17 . X X O . X . . O X . . . . . . . . . 
 18 . . O . . . . . . X . . . . . . . . .
         */
        public static Game Scenario_20261113_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 15, Content.Black);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(9, 18, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(5, 16));
            for (int x = 2; x <= 8; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 18));
            gi.killMovablePoints.Add(new Point(5, 14));
            return g;
        }

        /*
 12 . . X X . . . . . . . . . . . . . . . 
 13 . X O X . . . . . . . . . . . . . . . 
 14 . X O X . . . . . . . . . . . . . . . 
 15 X O O O X X X X . . . . . . . . . . . 
 16 . X O O O O O X . . . . . . . . . . . 
 17 X X O X X . O X . . . . . . . . . . . 
 18 . O . O . . O . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261120_8()
        {
            Game g = Scenario_20261120_8();
            g.MakeMove(3, 17);
            g.MakeMove(3, 16);
            g.MakeMove(2, 18);
            g.MakeMove(3, 18);
            g.MakeMove(4, 17);
            g.MakeMove(2, 16);
            Assert.AreEqual(RedundantMoveHelper.FillKoEyeMove(new GameTryMove(g, new Point(0, 16))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(0, 16))) != null, true);
        }

        /*
 12 . . X X . . . . . . . . . . . . . . . 
 13 . X O X . . . . . . . . . . . . . . . 
 14 . X O X . . . . . . . . . . . . . . . 
 15 X O O O X X X X . . . . . . . . . . . 
 16 . X . . O O O X . . . . . . . . . . . 
 17 X X O . . . O X . . . . . . . . . . . 
 18 . O . . . . O . . . . . . . . . . . .
         */
        public static Game Scenario_20261120_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 18, Content.White);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(4, 16));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 12; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            for (int x = 4; x <= 5; x++)
            {
                for (int y = 17; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 11));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(7, 18));
            gi.killMovablePoints.Add(new Point(1, 11));
            gi.killMovablePoints.Add(new Point(0, 10));
            return g;
        }

        /*
 12 . . . X . . . . . . . . . . . . . . . 
 13 . . . . X . X . . . . . . . . . . . . 
 14 . . X X O O X . . . . . . . . . . . . 
 15 . X O O O X . X . . . . . . . . . . . 
 16 . X O . X O . X . . . . . . . . . . . 
 17 . X O . O . O X . . . . . . . . . . . 
 18 . X O . X . O X . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261122_8()
        {
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(6, 18, Content.White);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(7, 18, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 2; x <= 6; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(5, 13));
            g.MakeMove(4, 16);
            g.MakeMove(4, 17);
            g.MakeMove(4, 18);
            g.MakeMove(4, 15);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(5, 17))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(5, 17))) != null, true);
        }

        /*
 11 . . O O . . . . . . . . . . . . . . . 
 12 . . . . O . . . . . . . . . . . . . . 
 13 . O O X . O . . . . . . . . . . . . . 
 14 X O . . . . . . . . . . . . . . . . . 
 15 O X . . . O O . . . . . . . . . . . . 
 16 O . X X X X O . . . . . . . . . . . . 
 17 X X O O . . O . . . . . . . . . . . . 
 18 . . X . . . O . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261123_8()
        {
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 11, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.Black);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(6, 18, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 0; x <= 5; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(3, 12));
            gi.killMovablePoints.Add(new Point(6, 14));
            g.MakeMove(1, 15);
            g.MakeMove(0, 15);
            g.MakeMove(0, 14);
            g.MakeMove(1, 14);
            g.MakeMove(0, 17);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(3, 18))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(3, 18))) != null, true);
        }

        /*
 10 . X . . . . . . . . . . . . . . . . . 
 11 . . X X X . . . . . . . . . . . . . . 
 12 O O O O X . . . . . . . . . . . . . . 
 13 O X X X O O O . . . . . . . . . . . . 
 14 O O O X X . . . . . . . . . . . . . . 
 15 O . O X . . O . . . . . . . . . . . . 
 16 . O X X X X . O . . . . . . . . . . . 
 17 . X O O O X O . . . . . . . . . . . . 
 18 . . . O . O . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20261124_7()
        {
            Game g = Scenario_20261124_7();
            g.MakeMove(1, 15);
            g.MakeMove(1, 14);
            g.MakeMove(2, 16);
            g.MakeMove(1, 16);
            g.MakeMove(1, 17);
            g.MakeMove(0, 15);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(0, 18))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(0, 18))) != null, true);
        }

        /*
 10 . X . . . . . . . . . . . . . . . . . 
 11 . . X X X . . . . . . . . . . . . . . 
 12 O O O O X . . . . . . . . . . . . . . 
 13 O X X X O O O . . . . . . . . . . . . 
 14 O . O X X . . . . . . . . . . . . . . 
 15 . . O X . . O . . . . . . . . . . . . 
 16 . . . X X X . O . . . . . . . . . . . 
 17 . . O O O X O . . . . . . . . . . . . 
 18 . . . O . O . . . . . . . . . . . . .
         */
        public static Game Scenario_20261124_7()
        {
            var gi = new GameInfo(SurviveOrKill.SurviveWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 12, Content.White);
            g.SetupMove(0, 13, Content.White);
            g.SetupMove(0, 14, Content.White);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 13, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(5, 18, Content.White);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(3, 16));
            for (int x = 0; x <= 5; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(6, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(6, 14));
            gi.killMovablePoints.Add(new Point(6, 16));
            gi.killMovablePoints.Add(new Point(7, 18));
            gi.movablePoints.Add(new Point(0, 11));
            gi.movablePoints.Add(new Point(1, 11));
            gi.survivalPoints.Add(new Point(3, 12));
            return g;
        }

        /*
 13 . . . . . X . . . . . . . . . . . . . 
 14 . . . . X . X X . . . . . . . . . . . 
 15 . . . X X . O O X X X X . . . . . . . 
 16 . . . X O O . . O O O X . . . . . . . 
 17 . X X O . O X X O . . X . X . . . . . 
 18 . X . . . . . . O X . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261130_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(1, 18, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(8, 18, Content.White);
            g.SetupMove(9, 15, Content.Black);
            g.SetupMove(9, 16, Content.White);
            g.SetupMove(9, 18, Content.Black);
            g.SetupMove(10, 15, Content.Black);
            g.SetupMove(10, 16, Content.White);
            g.SetupMove(11, 15, Content.Black);
            g.SetupMove(11, 16, Content.Black);
            g.SetupMove(11, 17, Content.Black);
            g.SetupMove(13, 17, Content.Black);

            g.GameInfo.targetPoints.Add(new Point(4, 16));
            for (int x = 3; x <= 11; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(2, 18));
            gi.movablePoints.Add(new Point(5, 14));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(12, 18));
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(2, 18))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(2, 18))) != null, true);
        }

        /*
 13 . X X X X . . . . . . . . . . . . . . 
 14 . X O O X . . . . . . . . . . . . . . 
 15 . O X O O X X . . . . . . . . . . . . 
 16 . O X . O O X . . . . . . . . . . . . 
 17 . O X . . . O O . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261202_6()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 15, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.White);
            g.SetupMove(7, 17, Content.White);
            g.GameInfo.targetPoints.Add(new Point(1, 17));
            for (int x = 0; x <= 6; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.movablePoints.Add(new Point(7, 18));
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(5, 17))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(5, 17))) != null, true);
        }

        /*
  9 X X X . . . . . . . . . . . . . . . . 
 10 . O X . . . . . . . . . . . . . . . . 
 11 . O . X . . . . . . . . . . . . . . . 
 12 . . O X . X . . . . . . . . . . . . . 
 13 O . . . . . . . . . . . . . . . . . . 
 14 X O X O . X . . . . . . . . . . . . . 
 15 X O X O . . . . . . . . . . . . . . . 
 16 X O O O X X . . . . . . . . . . . . . 
 17 X X X X . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261204_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 9, Content.Black);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 9, Content.Black);
            g.SetupMove(1, 10, Content.White);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 9, Content.Black);
            g.SetupMove(2, 10, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 11, Content.Black);
            g.SetupMove(3, 12, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 14));
            for (int x = 0; x <= 2; x++)
            {
                for (int y = 10; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(3, 13));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(4, 13));
            gi.killMovablePoints.Add(new Point(4, 14));
            gi.killMovablePoints.Add(new Point(4, 15));
            g.MakeMove(0, 14);
            g.MakeMove(0, 13);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(0, 11))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(0, 11))) != null, true);
        }

        /*
 11 . X . . . . . . . . . . . . . . . . . 
 12 . . . . . . . . . . . . . . . . . . . 
 13 O X X X . . . . . . . . . . . . . . . 
 14 . O O X . . . . . . . . . . . . . . . 
 15 O . . O X . . . . . . . . . . . . . . 
 16 . O O O X . X . . . . . . . . . . . . 
 17 X X X O . X . . . . . . . . . . . . . 
 18 O . . O X . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20261206_8()
        {
            Game g = DailyGoProblems.Scenario_20261206_8();
            g.MakeMove(2, 17);
            g.MakeMove(3, 16);
            g.MakeMove(1, 17);
            g.MakeMove(3, 18);
            g.MakeMove(2, 15);
            g.MakeMove(2, 16);
            g.MakeMove(1, 15);
            g.MakeMove(0, 15);
            g.MakeMove(0, 17);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(0, 16))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(0, 16))) != null, true);
        }

        /*
 11 . X . . . . . . . . . . . . . . . . . 
 12 . . . . . . . . . . . . . . . . . . . 
 13 O X X X . . . . . . . . . . . . . . . 
 14 . O O X . . . . . . . . . . . . . . . 
 15 . . . O X . . . . . . . . . . . . . . 
 16 . O . . X . X . . . . . . . . . . . . 
 17 . . . O . X . . . . . . . . . . . . . 
 18 O . . . X . . . . . . . . . . . . . .
         */
        public static Game Scenario_20261206_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 13, Content.White);
            g.SetupMove(0, 18, Content.White);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 18, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 16));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(4, 17));
            gi.movablePoints.Add(new Point(4, 18));
            gi.movablePoints.Add(new Point(5, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(6, 18));
            return g;
        }

        /*
  9 . X X . . . . . . . . . . . . . . . . 
 10 . . . X X . . . . . . . . . . . . . . 
 11 . X X O . X . . . . . . . . . . . . . 
 12 X O O . O X . . . . . . . . . . . . . 
 13 X O . . O X . . . . . . . . . . . . . 
 14 X O . O X . . . . . . . . . . . . . . 
 15 . . . O X . . . . . . . . . . . . . . 
 16 O O O X X . . . . . . . . . . . . . . 
 17 X X X . . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261207_7()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(0, 14, Content.Black);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(0, 17, Content.Black);
            g.SetupMove(1, 9, Content.Black);
            g.SetupMove(1, 11, Content.Black);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 9, Content.Black);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 10, Content.Black);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 10, Content.Black);
            g.SetupMove(4, 12, Content.White);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(5, 11, Content.Black);
            g.SetupMove(5, 12, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 14));
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 11; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 10));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.NeutralPointKillMove(new GameTryMove(g, new Point(0, 11))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(0, 11))) != null, true);
        }

        /*
 13 . X X X . X X . X . . . . . . . . . . 
 14 . X O O O O X . . X . . . . . . . . . 
 15 . . . . X O O O O . . . . . . . . . . 
 16 . X O X X O . X O X . . . . . . . . . 
 17 . X X X O . . O X X X . . . . . . . . 
 18 . . X O . O . . O . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20261209_8()
        {
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 13, Content.Black);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 13, Content.Black);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(8, 17, Content.Black);
            g.SetupMove(8, 18, Content.White);
            g.SetupMove(9, 14, Content.Black);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(9, 17, Content.Black);
            g.SetupMove(10, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(5, 16));
            for (int x = 3; x <= 8; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(1, 15));
            gi.movablePoints.Add(new Point(2, 15));
            gi.movablePoints.Add(new Point(2, 16));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 15));
            gi.killMovablePoints.Add(new Point(2, 18));
            gi.killMovablePoints.Add(new Point(4, 13));
            gi.killMovablePoints.Add(new Point(7, 14));
            gi.killMovablePoints.Add(new Point(8, 14));
            gi.killMovablePoints.Add(new Point(9, 15));
            gi.killMovablePoints.Add(new Point(9, 18));
            g.MakeMove(3, 16);
            g.MakeMove(6, 15);
            g.MakeMove(4, 18);
            g.MakeMove(5, 18);
            g.MakeMove(4, 16);
            g.MakeMove(3, 18);
            g.MakeMove(2, 18);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(7, 18))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(7, 18))) != null, true);
        }

        /*
 12 . . X . . . . . . . . . . . . . . . . 
 13 . X . . . . . . . . . . . . . . . . . 
 14 . O X . . . . . . . . . . . . . . . . 
 15 O O X . . . . . . . . . . . . . . . . 
 16 X O O X X . . . . . . . . . . . . . . 
 17 . X O O X . X . . . . . . . . . . . . 
 18 X . . . O . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20261210_7()
        {
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(0, 18, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 12, Content.Black);
            g.SetupMove(2, 14, Content.Black);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(4, 18, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 17));
            for (int x = 0; x <= 1; x++)
            {
                for (int y = 13; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(2, 18));
            gi.movablePoints.Add(new Point(3, 18));
            gi.movablePoints.Add(new Point(4, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(5, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.NeutralPointKillMove(new GameTryMove(g, new Point(5, 18))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(5, 18))) != null, true);
        }

        /*
  7 . . O . . . . . . . . . . . . . . . . 
  8 . O . O . . . . . . . . . . . . . . . 
  9 . X . O . . . . . . . . . . . . . . . 
 10 . . X . O . . . . . . . . . . . . . . 
 11 . O X . O . . . . . . . . . . . . . . 
 12 X X O O . . . . . . . . . . . . . . . 
 13 X O O . . . . . . . . . . . . . . . . 
 14 . X O O . . . . . . . . . . . . . . . 
 15 . . X . O . . . . . . . . . . . . . . 
 16 . X X . O . . . . . . . . . . . . . . 
 17 . . O O . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20261216_7()
        {
            var gi = new GameInfo(SurviveOrKill.KillWithKo, Content.White);
            Game g = new Game(gi);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(0, 13, Content.Black);
            g.SetupMove(1, 8, Content.White);
            g.SetupMove(1, 9, Content.Black);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(2, 7, Content.White);
            g.SetupMove(2, 10, Content.Black);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 8, Content.White);
            g.SetupMove(3, 9, Content.White);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 17, Content.White);
            g.SetupMove(4, 10, Content.White);
            g.SetupMove(4, 11, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 16));
            for (int x = 0; x <= 2; x++)
            {
                for (int y = 9; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 8));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 7));
            gi.killMovablePoints.Add(new Point(2, 8));
            gi.killMovablePoints.Add(new Point(3, 10));
            gi.killMovablePoints.Add(new Point(3, 11));
            gi.killMovablePoints.Add(new Point(3, 15));
            gi.killMovablePoints.Add(new Point(3, 16));
            gi.killMovablePoints.Add(new Point(3, 18));
            List<GameTryMove> tryMoves = GameHelper.GetTryMovesForGame(g);
            Assert.AreEqual(RedundantMoveHelper.RedundantNonSuicidalMove(new GameTryMove(g, new Point(0, 16))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(0, 16))) != null, true);
        }

        /*
 13 . X . . . . . . . . . . . . . . . . . 
 14 . X . X X . . . . . . . . . . . . . . 
 15 X . O O X . X X X X . . . . . . . . . 
 16 X O . X O O O O O X . . . . . . . . . 
 17 . X O X O O X X O X . . . . . . . . . 
 18 . . O . . . X . X . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261228_7()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.Black);
            g.SetupMove(0, 16, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(5, 17, Content.White);
            g.SetupMove(6, 15, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(6, 18, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.White);
            g.SetupMove(7, 17, Content.Black);
            g.SetupMove(8, 15, Content.Black);
            g.SetupMove(8, 16, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(8, 18, Content.Black);
            g.SetupMove(9, 15, Content.Black);
            g.SetupMove(9, 16, Content.Black);
            g.SetupMove(9, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(4, 17));
            for (int x = 0; x <= 9; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 15));
            gi.movablePoints.Add(new Point(1, 15));
            gi.movablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.Add(new Point(5, 15));
            gi.killMovablePoints.Add(new Point(10, 18));
            Assert.AreEqual(ImmovableHelper.PreAtariMove(new GameTryMove(g, new Point(5, 15))), true);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(5, 15))) != null, true);
        }

        /*
  9 . . . . X X . . . . . . . . . . . . . 
 10 . . X X O O X X . . . . . . . . . . . 
 11 . . X O O . O X . . . . . . . . . . . 
 12 . X O . X X O . . . . . . . . . . . . 
 13 . X O O O . O X . . . . . . . . . . . 
 14 . X . X O . O X . . . . . . . . . . . 
 15 . . . . . O O X . . . . . . . . . . . 
 16 . . X O O X . X . . . . . . . . . . . 
 17 . . . X X X . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261229_7()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 12, Content.Black);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(2, 10, Content.Black);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(3, 10, Content.Black);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 9, Content.Black);
            g.SetupMove(4, 10, Content.White);
            g.SetupMove(4, 11, Content.White);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 9, Content.Black);
            g.SetupMove(5, 10, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 17, Content.Black);
            g.SetupMove(6, 10, Content.Black);
            g.SetupMove(6, 11, Content.White);
            g.SetupMove(6, 13, Content.White);
            g.SetupMove(6, 14, Content.White);
            g.SetupMove(6, 15, Content.White);
            g.SetupMove(7, 10, Content.Black);
            g.SetupMove(7, 11, Content.Black);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 14, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(4, 13));
            for (int x = 2; x <= 7; x++)
            {
                for (int y = 10; y <= 16; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(1, 15));
            gi.killMovablePoints.Add(new Point(8, 12));
            gi.killMovablePoints.Add(new Point(6, 16));
            g.MakeMove(5, 12);
            g.MakeMove(6, 12);
            g.MakeMove(4, 12);
            g.MakeMove(3, 13);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(5, 11))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(5, 11))) != null, true);
        }

        /*
  9 X X . . . . . . . . . . . . . . . . . 
 10 O X . X . . . . . . . . . . . . . . . 
 11 . O X . X . . . . . . . . . . . . . . 
 12 . . O O X . . . . . . . . . . . . . . 
 13 . O . O O X . . . . . . . . . . . . . 
 14 . . X X O X . . . . . . . . . . . . . 
 15 . O O O X X . . . . . . . . . . . . . 
 16 . O X X . . . . . . . . . . . . . . . 
 17 O X X . . . . . . . . . . . . . . . . 
 18 . . . . . . . . . . . . . . . . . . . 
        */
        [TestMethod]
        public void DailyGoProblems_20261230_7()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 9, Content.Black);
            g.SetupMove(0, 10, Content.White);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 9, Content.Black);
            g.SetupMove(1, 10, Content.Black);
            g.SetupMove(1, 11, Content.White);
            g.SetupMove(1, 13, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.Black);
            g.SetupMove(2, 11, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 10, Content.Black);
            g.SetupMove(3, 12, Content.White);
            g.SetupMove(3, 16, Content.Black);
            g.SetupMove(4, 11, Content.Black);
            g.SetupMove(4, 12, Content.Black);
            g.SetupMove(4, 13, Content.White);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 15, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 15));
            for (int x = 0; x <= 1; x++)
            {
                for (int y = 10; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            for (int x = 2; x <= 4; x++)
            {
                for (int y = 12; y <= 15; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(3, 11));
            gi.killMovablePoints.Add(new Point(2, 18));
            g.MakeMove(2, 14);
            g.MakeMove(3, 15);
            g.MakeMove(3, 14);
            g.MakeMove(3, 13);
            Assert.AreEqual(RedundantMoveHelper.RedundantTigerMouthMove(new GameTryMove(g, new Point(0, 16))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(0, 16))) != null, true);
        }

        /*
 13 . X . X X . . . . . . . . . . . . . . 
 14 . . . X O X X . . . . . . . . . . . . 
 15 O X X O . . . X . . . . . . . . . . . 
 16 . O X O O O O X . . . . . . . . . . . 
 17 O O O X O X X . . . . . . . . . . . . 
 18 . X O X X . X . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20261231_6()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 15, Content.White);
            g.SetupMove(0, 17, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 15, Content.Black);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.Black);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(2, 18, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 14, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(3, 18, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(5, 14, Content.Black);
            g.SetupMove(5, 16, Content.White);
            g.SetupMove(6, 14, Content.Black);
            g.SetupMove(6, 16, Content.White);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(6, 18, Content.Black);
            g.SetupMove(7, 15, Content.Black);
            g.SetupMove(7, 16, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(2, 17));
            for (int x = 0; x <= 7; x++)
            {
                for (int y = 15; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(4, 14));
            gi.movablePoints.Add(new Point(8, 18));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 14));
            gi.killMovablePoints.Add(new Point(8, 17));
            gi.killMovablePoints.Add(new Point(9, 18));
            g.MakeMove(1, 18);
            g.MakeMove(1, 17);
            g.MakeMove(4, 18);
            g.MakeMove(5, 18);
            g.MakeMove(5, 17);
            g.MakeMove(4, 17);
            Assert.AreEqual(RedundantMoveHelper.NeutralPointKillMove(new GameTryMove(g, new Point(7, 17))), false);
            Assert.AreEqual(RedundantMoveHelper.SuicidalRedundantMove(new GameTryMove(g, new Point(7, 17))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(7, 17))) != null, true);
        }

        /*
 11 . . . O . X . . . . . . . . . . . . . 
 12 . . . . . . . . . . . . . . . . . . . 
 13 . . O O X X . X X . X X . . . . . . . 
 14 . . . . X O . O . X O . X . . . . . . 
 15 . O X X X O . O O O O X . . . . . . . 
 16 O O O O O X X X . O . O X . . . . . . 
 17 . O X X X . X O O . X O X . X . . . . 
 18 . . . . . X . . . X O . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20270101_6()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(0, 16, Content.White);
            g.SetupMove(1, 15, Content.White);
            g.SetupMove(1, 16, Content.White);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 16, Content.White);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 11, Content.White);
            g.SetupMove(3, 13, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(4, 13, Content.Black);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.Black);
            g.SetupMove(5, 11, Content.Black);
            g.SetupMove(5, 13, Content.Black);
            g.SetupMove(5, 14, Content.White);
            g.SetupMove(5, 15, Content.White);
            g.SetupMove(5, 16, Content.Black);
            g.SetupMove(5, 18, Content.Black);
            g.SetupMove(6, 16, Content.Black);
            g.SetupMove(6, 17, Content.Black);
            g.SetupMove(7, 13, Content.Black);
            g.SetupMove(7, 14, Content.White);
            g.SetupMove(7, 15, Content.White);
            g.SetupMove(7, 16, Content.Black);
            g.SetupMove(7, 17, Content.White);
            g.SetupMove(8, 13, Content.Black);
            g.SetupMove(8, 15, Content.White);
            g.SetupMove(8, 17, Content.White);
            g.SetupMove(9, 14, Content.Black);
            g.SetupMove(9, 15, Content.White);
            g.SetupMove(9, 16, Content.White);
            g.SetupMove(10, 13, Content.Black);
            g.SetupMove(10, 14, Content.White);
            g.SetupMove(10, 15, Content.White);
            g.SetupMove(10, 17, Content.Black);
            g.SetupMove(10, 18, Content.White);
            g.SetupMove(11, 13, Content.Black);
            g.SetupMove(11, 15, Content.Black);
            g.SetupMove(11, 16, Content.White);
            g.SetupMove(11, 17, Content.White);
            g.SetupMove(12, 14, Content.Black);
            g.SetupMove(12, 16, Content.Black);
            g.SetupMove(12, 17, Content.Black);
            g.SetupMove(14, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(7, 17));
            for (int x = 5; x <= 12; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            for (int x = 0; x <= 4; x++)
            {
                for (int y = 16; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(6, 13));
            gi.movablePoints.Add(new Point(9, 13));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(6, 12));
            gi.killMovablePoints.Add(new Point(9, 12));
            gi.killMovablePoints.Add(new Point(13, 15));
            gi.killMovablePoints.Add(new Point(13, 18));
            g.MakeMove(9, 18);
            Assert.AreEqual(RedundantMoveHelper.RedundantTigerMouthMove(new GameTryMove(g, new Point(6, 18))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(6, 18))) != null, true);
        }

        /*
 13 . X X X . . . . . . . . . . . . . . . 
 14 . O O . X . . . . . . . . . . . . . . 
 15 . . O O X . . . . . . . . . . . . . . 
 16 . X . O X . . . . . . . . . . . . . . 
 17 . O O X X . . . . . . . . . . . . . . 
 18 . . . O . . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20270102_7()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.Black);
            Game g = new Game(gi);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.White);
            g.SetupMove(1, 16, Content.Black);
            g.SetupMove(1, 17, Content.White);
            g.SetupMove(2, 13, Content.Black);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.White);
            g.SetupMove(2, 17, Content.White);
            g.SetupMove(3, 13, Content.Black);
            g.SetupMove(3, 15, Content.White);
            g.SetupMove(3, 16, Content.White);
            g.SetupMove(3, 17, Content.Black);
            g.SetupMove(3, 18, Content.White);
            g.SetupMove(4, 14, Content.Black);
            g.SetupMove(4, 15, Content.Black);
            g.SetupMove(4, 16, Content.Black);
            g.SetupMove(4, 17, Content.Black);
            g.GameInfo.targetPoints.Add(new Point(1, 17));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 12));
            gi.killMovablePoints.Add(new Point(5, 18));
            g.MakeMove(0, 15);
            g.MakeMove(0, 14);
            Assert.AreEqual(RedundantMoveHelper.RedundantTigerMouthMove(new GameTryMove(g, new Point(2, 18))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(2, 18))) != null, true);
        }

        /*
 10 . O . . . . . . . . . . . . . . . . . 
 11 . . . . . . . . . . . . . . . . . . . 
 12 X O O . . . . . . . . . . . . . . . . 
 13 . X O . . . . . . . . . . . . . . . . 
 14 . X O O O . . . . . . . . . . . . . . 
 15 . X X X O . . . . . . . . . . . . . . 
 16 . O X O O . . . . . . . . . . . . . . 
 17 . O X X O . . . . . . . . . . . . . . 
 18 . . X O O . . . . . . . . . . . . . .
        */
        [TestMethod]
        public void DailyGoProblems_20270102_8()
        {
            var gi = new GameInfo(SurviveOrKill.Kill, Content.White);
            Game g = new Game(gi);
            g.SetupMove(0, 12, Content.Black);
            g.SetupMove(1, 10, Content.White);
            g.SetupMove(1, 12, Content.White);
            g.SetupMove(1, 13, Content.Black);
            g.SetupMove(1, 14, Content.Black);
            g.SetupMove(2, 12, Content.White);
            g.SetupMove(2, 13, Content.White);
            g.SetupMove(2, 14, Content.White);
            g.SetupMove(2, 15, Content.Black);
            g.SetupMove(2, 17, Content.Black);
            g.SetupMove(3, 14, Content.White);
            g.SetupMove(3, 15, Content.Black);
            g.SetupMove(4, 14, Content.White);
            g.SetupMove(4, 15, Content.White);
            g.SetupMove(4, 16, Content.White);
            g.SetupMove(4, 17, Content.White);
            g.SetupMove(4, 18, Content.White);
            g.GameInfo.targetPoints.Add(new Point(2, 15));
            for (int x = 0; x <= 3; x++)
            {
                for (int y = 14; y <= 18; y++)
                    gi.movablePoints.Add(new Point(x, y));
            }
            gi.movablePoints.Add(new Point(0, 12));
            gi.movablePoints.Add(new Point(0, 13));
            gi.killMovablePoints.AddRange(gi.movablePoints);
            gi.killMovablePoints.Add(new Point(0, 11));
            g.MakeMove(1, 16);
            g.MakeMove(1, 15);
            g.MakeMove(1, 17);
            g.MakeMove(3, 17);
            g.MakeMove(3, 16);
            g.MakeMove(2, 16);
            g.MakeMove(3, 18);
            g.MakeMove(2, 18);
            Assert.AreEqual(RedundantMoveHelper.RedundantTigerMouthMove(new GameTryMove(g, new Point(0, 13))), false);
            Assert.AreEqual(GameHelper.GetTryMovesForGame(g).FirstOrDefault(t => t.Move.Equals(new Point(0, 13))) != null, true);
        }

        public static Game SearchAnswer(Game g)
        {
            Game.SearchAnswer = true;
            ConfirmAliveResult moveResult = g.InitializeComputerMove(true, false);
            Game.SearchAnswer = false;
            Point move = g.Board.LastMove.Value;
            return g;
        }

    }
}
