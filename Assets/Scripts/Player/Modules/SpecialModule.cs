using Interfaces;
using UnityEngine;
using Enemy = IA.Modules.Base;

namespace Player.Modules
{
	[RequireComponent(typeof(AttackModule))]
	public class SpecialModule: ModuleController, IUpgradable
	{
		[SerializeField, Min(1)] int requirement;
		[SerializeField, Min(1)] int minimum;

		int _count;

		internal bool CanUpgrade => requirement > minimum;
		bool Available => _count >= requirement && controller.CanAttack;
		
		public void AttackOnRight() => RealizeAttack(Vector2.right);
		public void AttackOnLeft() => RealizeAttack(Vector2.left);

		void OnValidate()
		{
			minimum = Mathf.Max(1, minimum);
			requirement = Mathf.Max(minimum, requirement);
		}

		void OnEnable() => RefreshSpecial();

		internal void AddCharge()
		{
			if (_count >= requirement) return;
			_count++;
			RefreshSpecial();
		}

		internal void RefreshSpecial()
		{
			if (!TryGetComponent(out CanvasModule canvas)) return;
			canvas.DisplayCharge(_count, requirement);
			canvas.ActiveButtons(Available);
		}

		void RealizeAttack(Vector2 direction)
		{
			if (!Available) return;

			controller.state = PlayerState.Attack;
			_count = 0;
			RefreshSpecial();
			
			FindEnemy(direction, out RaycastHit2D[] enemies);
			foreach (RaycastHit2D enemy in enemies)
			{
				if (enemy.collider.TryGetComponent(out Enemy.HealthModule module)) module.ReceiveDamage(true);
			}
		}

		void FindEnemy(Vector2 direction, out RaycastHit2D[] enemies) => enemies = Physics2D.RaycastAll(transform.position, direction, Mathf.Infinity);

		public void Upgrade(int boost = 1)
		{
			if (!CanUpgrade || boost <= 0) return;
			requirement = Mathf.Max(minimum, requirement - boost);
			_count = Mathf.Min(_count, requirement);
			RefreshSpecial();
		}
	}
}
