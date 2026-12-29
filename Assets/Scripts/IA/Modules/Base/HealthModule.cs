using Gameplay;
using Interfaces;
using UnityEngine;
using static IA.EnemyState;

namespace IA.Modules.Base
{
	[RequireComponent(typeof(CanvasModule))]
	public class HealthModule: ModuleController, IUpgradable
	{
		[SerializeField] internal int health;
		
		public void ReceiveDamage(out bool dead, int damage, bool instakill = false)
		{
			dead = false;
			if (!isActiveAndEnabled || health <= 0 || (!instakill && damage <= 0)) return;

			health = instakill ? 0 : Mathf.Max(0, health - damage);
			
			if (health <= 0)
			{
				controller.state = Dead;
				dead = true;
				GameObject.FindWithTag("GameController")?.GetComponent<GameController>()?.EnemyKilled();
			}
			else controller.state = Struck;
		}

		public void ReceiveDamage(bool instakill) => ReceiveDamage(out _, 0 , instakill);
		
		public void Upgrade(int boost) => health += boost;
	}
}
