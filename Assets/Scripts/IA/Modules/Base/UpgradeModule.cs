using Interfaces;
using UnityEngine;

namespace IA.Modules.Base
{
	public class UpgradeModule: ModuleController
	{
		[SerializeField] internal int boost;

		internal void Upgrade()
		{
			controller.score += boost * 2;
			foreach (IUpgradable module in GetComponents<IUpgradable>()) { module.Upgrade(boost); }
		}
	}
}