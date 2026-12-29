using Interfaces;
using UnityEngine;
using Game = Player.Modules;
using Gameplay;
using static IA.EnemyController;
using static IA.EnemyState;

namespace IA.Modules.Base
{
	public class AttackModule: ModuleController, IUpgradable
	{
		[SerializeField] int damage;
		[SerializeField] float cooldown;
		
		const float Range = 2.5f;
		float _nextAttack;

		bool GameOver => GameObject.FindWithTag("GameController")?.GetComponent<GameController>()?.state == GameState.GameOver;

		void Update()
		{
			if (Time.timeScale > 0 && controller.state == Prepare && Time.time >= _nextAttack && !GameOver)
				controller.state = Attack;
		}

		internal void WaitToAttack()
		{
			controller.state = Prepare;
			_nextAttack = Time.time + cooldown;
		}

		internal bool TryPunish()
		{
			if (controller.state is not (Stop or Prepare) || GameOver || !FindPlayer(out _)) return false;

			controller.state = Attack;
			return true;
		}

		internal void RealizeAttack()
		{
			if (controller.state != Attack) return;

			WaitToAttack();
			if (!GameOver && FindPlayer(out Game.HealthModule player)) player.ReceiveDamage(damage);
		}
		
		bool FindPlayer(out Game.HealthModule player)
		{
			player = null;
			Vector2 origin = transform.position;
			foreach (RaycastHit2D hit in Physics2D.RaycastAll(origin, Target - origin, Range))
			{
				if (hit.collider.TryGetComponent(out EnemyController _)) continue;
				return hit.collider.TryGetComponent(out player) && player.currentHealth > 0;
			}
			return false;
		}

		public void Upgrade(int boost) => damage += boost * 5;
	}
}
