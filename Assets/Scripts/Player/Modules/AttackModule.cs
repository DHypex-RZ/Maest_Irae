using IA;
using Interfaces;
using UnityEngine;
using static Player.PlayerState;
using Enemy = IA.Modules.Base;

namespace Player.Modules
{
	public class AttackModule: ModuleController, IUpgradable
	{
		[SerializeField] protected float distance;

		const int BaseDamage = 1;
		const int MaxDamage = BaseDamage + 3;
		int _damage = BaseDamage;
		float _nextPunish;

		internal bool CanUpgrade => _damage < MaxDamage;
		
		public void AttackOnRight() => RealizeAttack(Vector2.right);
		public void AttackOnLeft() => RealizeAttack(Vector2.left);

		void RealizeAttack(Vector2 direction)
		{
			if (!controller.CanAttack) return;

			controller.state = Attack;

			if (!FindTarget(direction, out Enemy.HealthModule health))
			{
				TryPunishOpposite(direction);
				return;
			}
			
			health.ReceiveDamage(out bool dead, _damage);
			
			if (dead && TryGetComponent(out SpecialModule module)) module.AddCharge();
		}

		void TryPunishOpposite(Vector2 direction)
		{
			if (Time.time < _nextPunish || !FindEnemy(-direction, out EnemyController enemy)) return;
			if (enemy.TryGetComponent(out Enemy.AttackModule attack) && attack.TryPunish())
				_nextPunish = Time.time + .5f;
		}

		internal bool FindTarget(Vector2 direction, out Enemy.HealthModule health)
		{
			health = null;
			return FindEnemy(direction, out EnemyController enemy) &&
			       enemy.TryGetComponent(out health) && health.health > 0;
		}

		bool FindEnemy(Vector2 direction, out EnemyController enemy)
		{
			RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance);
			
			if (hit) hit.collider.TryGetComponent(out enemy); 
			else enemy = null;
			
			return enemy;
		}

		public void Upgrade(int boost = 1)
		{
			if (!CanUpgrade || boost <= 0) return;
			_damage += Mathf.Min(boost, MaxDamage - _damage);
		}
	}
}
