using Gameplay;
using Player.Modules;
using UnityEngine;
using static Player.PlayerState;

namespace Player
{
	[RequireComponent(typeof(AttackModule), typeof(HealthModule))]
	public class PlayerController: MonoBehaviour
	{
		PlayerState _state = Wait;
		bool _stateChanged = true;

		internal GameController Game => GameObject.FindWithTag("GameController")?.GetComponent<GameController>();
		internal bool CanAttack => state is not (Dead or LevelUp) && Game?.state is not (GameState.GameOver or GameState.Paused);

		internal PlayerState state
		{
			get => _state;
			set
			{
				if (_state == Dead) return;
				_state = value;
				_stateChanged = true;
				if (_state == Dead) EnterDead();
			}
		}

		void Update()
		{
			if (!_stateChanged) return;
			_stateChanged = false;

			switch (state)
			{
				case Wait: PlayAnimation("Idle"); break;
				case Attack: PlayAnimation("Attack"); break;
				case Struck: PlayAnimation("Struck"); break;
				case LevelUp: EnterLevelUp(); break;
			}
		}

		void EnterLevelUp() => GetComponent<UpgradeModule>().OpenSelection();

		void PlayAnimation(string animationName)
		{
			if (TryGetComponent(out Animator animator) && animator.runtimeAnimatorController)
				animator.Play(animationName, 0, 0f);
			else
				FinishAction();
		}

		// Evento al final de los clips Attack y Struck.
		void FinishAction()
		{
			if (!_stateChanged && state is Attack or Struck) state = Wait;
		}

		void EnterDead()
		{
			GameController game = Game;
			if (game) game.state = GameState.GameOver;

			if (TryGetComponent(out CanvasModule canvas) && canvas.upgradeMenu) canvas.upgradeMenu.SetActive(false);
			if (TryGetComponent(out BoxCollider2D hitbox)) hitbox.enabled = false;
			foreach (ModuleController module in GetComponents<ModuleController>()) module.enabled = false;
			if (TryGetComponent(out Animator animator) && animator.runtimeAnimatorController &&
			    animator.HasState(0, Animator.StringToHash("Die")))
			{
				animator.updateMode = AnimatorUpdateMode.UnscaledTime;
				animator.Play("Die", 0, 0f);
			}
		}
	}
}
