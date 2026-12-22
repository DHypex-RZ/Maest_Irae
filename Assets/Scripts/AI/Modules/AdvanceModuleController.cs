using UnityEngine;

namespace AI.Modules
{
	public abstract class AdvanceModuleController: ModuleController
	{
		protected internal bool done;

		protected internal override void Upgrade(int times) { }

		void Update()
		{
			if (controller.health.live) return;
			
			enabled = false;
			AnimatorStateInfo currentState = controller.animator.GetCurrentAnimatorStateInfo(0);
			if(!currentState.IsName("Die")) controller.animator.Play("Die");
		}
	}
}