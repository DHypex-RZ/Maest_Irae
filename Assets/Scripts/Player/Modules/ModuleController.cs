using UnityEngine;

namespace Player.Modules
{
	public class ModuleController: MonoBehaviour
	{
		protected PlayerController controller;
		
		protected virtual void Awake() => controller = GetComponent<PlayerController>();
	}
}