using Gameplay;
using UnityEngine;

namespace Player.Modules
{
	public class UpgradeModule: ModuleController
	{
		internal enum Option { Heal, Health, Attack, Special }

		[SerializeField] int healAmount;
		[SerializeField] int healthBoost;

		Option? _pending;

		internal void OpenSelection()
		{
			_pending = null;
			GetComponent<CanvasModule>().ShowOptions(GetComponent<AttackModule>().CanUpgrade,
			                                         GetComponent<SpecialModule>().CanUpgrade);
		}

		public void HealPlayer() => TrySelectUpgrade(Option.Heal);
		public void UpgradeHealth() => TrySelectUpgrade(Option.Health);
		public void UpgradeAttack() => TrySelectUpgrade(Option.Attack);
		public void UpgradeSpecial() => TrySelectUpgrade(Option.Special);

		bool Selecting => controller.state == PlayerState.LevelUp && controller.Game?.state == GameState.ClearRound &&
		                  GetComponent<CanvasModule>().upgradeMenu.activeInHierarchy;

		bool CanSelect(Option option)
		{
			if (!Selecting || GetComponent<HealthModule>().currentHealth <= 0) return false;
			return option switch
			{
				Option.Attack => GetComponent<AttackModule>().CanUpgrade,
				Option.Special => GetComponent<SpecialModule>().CanUpgrade,
				_ => true
			};
		}

		void TrySelectUpgrade(Option option)
		{
			if (!CanSelect(option)) return;
			_pending = _pending == option ? null : option;
			GetComponent<CanvasModule>().ShowSelection(_pending);
		}

		public void ContinueRound()
		{
			if (_pending is not Option option || !CanSelect(option)) return;
			_pending = null;
			switch (option)
			{
				case Option.Heal: GetComponent<HealthModule>().ReceiveHeal(healAmount); break;
				case Option.Health: GetComponent<HealthModule>().Upgrade(healthBoost); break;
				case Option.Attack: GetComponent<AttackModule>().Upgrade(); break;
				case Option.Special: GetComponent<SpecialModule>().Upgrade(); break;
			}
			GetComponent<CanvasModule>().upgradeMenu.SetActive(false);
			controller.Game.ResumeAfterUpgrade();
		}
	}
}
