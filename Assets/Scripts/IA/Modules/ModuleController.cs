using UnityEngine;

namespace IA.Modules
{
	[RequireComponent(typeof(EnemyController))]
	public abstract class ModuleController: MonoBehaviour
	{
		protected EnemyController controller;

		protected virtual void Awake() => controller = GetComponent<EnemyController>();
	}
}