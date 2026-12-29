using Interfaces;
using Structure;
using UnityEngine;
using static IA.EnemyController;
using static IA.EnemyState;
using static Structure.MovementStruct;
using static Structure.MovementStruct.TypeOfMovement;

namespace IA.Modules.Base
{
	[RequireComponent(typeof(SpriteRenderer))]
	public class MovementModule: ModuleController, IUpgradable
	{
		[SerializeField] float speed;
		[SerializeField] float stop;
		[SerializeField] bool isAdvance;
		[SerializeField] MovementStruct movement;

		Vector2 _target;
		Vector2 _actionTarget;
		EnemyState _handledAction = Check;

		void Start()
		{
			Vector2 target = Target;
			if (transform.position.x < target.x) Flip();
			_target = target + Vector2.right * stop;
		}

		void FixedUpdate()
		{
			bool acting = controller.state == Action;
			
			if (!acting && controller.state != Walk) return;

			Vector2 target = acting ? _actionTarget : _target;
			float velocity = acting ? movement.inertia : speed;
			Vector2 next = Vector2.MoveTowards(transform.position, target, velocity * Time.fixedDeltaTime);
			transform.position = next;

			if (next == target) controller.state = acting ? _handledAction : Stop;
		}

		internal void StartAction()
		{
			Vector2 position = transform.position;
			
			if (!isAdvance)
			{
				controller.state = position == _target ? Stop : Walk;
				return;
			}

			TypeOfMovement type = movement.type == ZigZag ? Random.Range(0, 2) == 0 ? Backwards : Sliding : movement.type;

			switch (type)
			{
				case Backwards:
					_actionTarget = position + Vector2.right * (Mathf.Sign(stop) * movement.distance);
					_handledAction = Walk;
					break;
				case Sliding:
					Flip();
					_actionTarget = _target = Target + Vector2.right * stop;
					_handledAction = Stop;
					break;
			}

			controller.state = position == _actionTarget ? _handledAction : Action;
		}
		
		void Flip()
		{
			stop = -stop;
			if (TryGetComponent(out SpriteRenderer sprite)) sprite.flipX = !sprite.flipX;
		}

		public void Upgrade(int boost) => speed += boost;
	}
}
