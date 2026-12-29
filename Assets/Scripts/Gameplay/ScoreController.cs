using IA;
using UnityEngine;

namespace Gameplay
{
	[RequireComponent(typeof(EnemyController))]
	public static class ScoreController
	{
		static int _Score;
		internal static int TotalScore => _Score;
		static float _Multiplier = 1;

		public static void ResetGame()
		{
			_Score = 0;
			_Multiplier = 1;
			GameObject.FindWithTag("GameController")?.GetComponent<CanvasController>()?.UpdateScore(_Score, _Multiplier);
		}

		public static void Score(int score)
		{
			GameObject game = GameObject.FindWithTag("GameController");
			if (!game || game.GetComponent<GameController>().state == GameState.GameOver) return;
			_Multiplier += .25f;
			_Score += Mathf.RoundToInt(score * _Multiplier);
			game.GetComponent<CanvasController>()?.UpdateScore(_Score, _Multiplier);
		}

		public static void Reset() 
		{
			_Multiplier = 1;
			GameObject.FindWithTag("GameController").GetComponent<CanvasController>()?.UpdateMultiplier(_Multiplier);
		}
	}
}
