using UnityEngine;
using Gameplay;
using static Player.PlayerState;

namespace Player.Modules
{
	public class HealthModule: ModuleController
	{
		[SerializeField] internal int health;
		
		internal int currentHealth;
		
		void Start()
		{
			currentHealth = Mathf.Max(0, health);
			RefreshHealth();
		}

		void RefreshHealth()
		{
			if (TryGetComponent(out CanvasModule canvas)) canvas.DisplayHealth(health, currentHealth);
		}
		
		public void ReceiveDamage(int damage)
		{
			if (currentHealth <= 0 || damage <= 0) return;

			currentHealth = Mathf.Max(0, currentHealth - damage);
			controller.state = currentHealth > 0 ? Struck : Dead;
			RefreshHealth();
			ScoreController.Reset();
		}

		internal void ReceiveHeal(int heal)
		{
			if (currentHealth <= 0 || currentHealth >= health || heal <= 0) return;

			currentHealth += Mathf.Min(heal, health - currentHealth);
			RefreshHealth();
		}

		public void Upgrade(int increment)
		{
			if (currentHealth <= 0 || increment <= 0 || health > int.MaxValue - increment) return;

			health += increment;
			ReceiveHeal(increment);
		}
	}
}
