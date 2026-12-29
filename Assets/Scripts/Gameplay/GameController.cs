using System.Collections;
using System.Collections.Generic;
using IA;
using Player;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Structure;
using UnityEngine;
using static Gameplay.GameState;

namespace Gameplay
{
	[RequireComponent(typeof(RoundController), typeof(GeneratorController), typeof(CanvasController))]
	public class GameController: MonoBehaviour
	{
		[SerializeField, Min(0)] float defeatDelay = .5f;

		GameState _state = Start;
		internal GameState state
		{
			get => _state;
			set
			{
				_state = value;
				if (value != GameOver) return;
				GeneratorController generator = GetComponent<GeneratorController>();
				generator.StopGeneration();
				foreach (EnemyController enemy in generator.container.GetComponentsInChildren<IA.EnemyController>())
					enemy.StopCombat();
			}
		}
		GameState _checkedState = Check;
		
		int _remaining;
		float _previousSpeed = 1f;
		bool _loading;
		static bool _retryOnLoad;

		void Awake()
		{
			ScoreController.ResetGame();
			if (!_retryOnLoad) return;
			_retryOnLoad = false;
			StartRound();
		}

		void Update()
		{
			if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
			{
				if (GetComponent<CanvasController>().Confirming) ConfirmExit(false);
				else if (state == Waiting) Pause();
				else if (state == Paused) Resume();
			}

			if (state == _checkedState) return;
			
			_checkedState = state;

			switch (state)
			{
				case SetRound: EnterSetRound(); break;
				case Waiting: EnterWaiting(); break;
				case GameOver: StartCoroutine(EnterGameOver()); break;
			}
		}
		
		public void StartRound()
		{
			if (state == Start && !GetComponent<CanvasController>().Confirming) state = SetRound;
		}

		internal void ResumeAfterUpgrade()
		{
			if (state == ClearRound) state = SetRound;
		}

		public void Pause()
		{
			if (state != Waiting || _remaining == 0) return;
			state = Paused;
			_previousSpeed = Time.timeScale;
			Time.timeScale = 0;
			GetComponent<CanvasController>().ShowPause(true);
		}

		public void Resume()
		{
			if (state != Paused) return;
			state = Waiting;
			Time.timeScale = _previousSpeed;
			GetComponent<CanvasController>().ShowPause(false);
		}

		public void ConfirmExit(bool show)
		{
			if (state is Start or Paused) GetComponent<CanvasController>().ShowConfirmation(show, state == Start);
		}

		public void AcceptExit()
		{
			if (!GetComponent<CanvasController>().Confirming) return;
			if (state == Paused) ReturnHome();
			else if (state == Start) Application.Quit();
		}

		public void Retry()
		{
			if (state == GameOver && GetComponent<CanvasController>().ShowingDefeat) Reload(true);
		}

		public void ReturnHome()
		{
			CanvasController canvas = GetComponent<CanvasController>();
			if (state == GameOver && canvas.ShowingDefeat || state == Paused && canvas.Confirming)
				Reload(false);
		}

		void Reload(bool retry)
		{
			if (_loading) return;
			_loading = true;
			_retryOnLoad = retry;
			Time.timeScale = 1;
			SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		}

		void OnDisable()
		{
			if (!_loading && state is Paused or GameOver) Time.timeScale = _previousSpeed;
		}

		public void EnemyKilled()
		{
			if (state != GameOver && _remaining > 0) _remaining--;
		}

		void EnterSetRound()
		{
			GetComponent<RoundController>().StartRound(out List<SpawnStruct> spawn, out int round, out int boost);
			GetComponent<GeneratorController>().Initialize(spawn, boost, out _remaining);
			GetComponent<CanvasController>().InitialDisplay(round, _remaining);
			state = Waiting;
			GameObject player = GameObject.FindWithTag("Player");
			if (player && player.TryGetComponent(out PlayerController controller) && controller.state == PlayerState.LevelUp)
			{
				controller.state = PlayerState.Wait;
				player.GetComponent<Player.Modules.CanvasModule>().OpenControls();
			}
		}

		void EnterWaiting()
		{
			_checkedState = Check;
			GetComponent<CanvasController>().UpdateRemining(_remaining);
			if (_remaining > 0 || !GetComponent<GeneratorController>().Finished) return;
			
			PlayerController player = GameObject.FindWithTag("Player")?.GetComponent<PlayerController>();
			if (!player || player.state == PlayerState.Dead ||
			    !player.TryGetComponent(out Player.Modules.HealthModule health) || health.currentHealth <= 0)
			{
				state = GameOver;
				return;
			}

			EnterClearRound(player);
		}

		void EnterClearRound(PlayerController player)
		{
			state = ClearRound;
			GetComponent<CanvasController>().HideHud();
			player.GetComponent<Player.Modules.CanvasModule>().CloseControls();
			player.state = PlayerState.LevelUp;
		}
		
		IEnumerator EnterGameOver()
		{
			if (Time.timeScale > 0) _previousSpeed = Time.timeScale;
			Time.timeScale = 0;
			CanvasController canvas = GetComponent<CanvasController>();
			canvas.HideHud();
			if (defeatDelay > 0) yield return new WaitForSecondsRealtime(defeatDelay);
			canvas.ShowDefeat(GetComponent<RoundController>().CurrentRound, ScoreController.TotalScore);
		}
	}
}
