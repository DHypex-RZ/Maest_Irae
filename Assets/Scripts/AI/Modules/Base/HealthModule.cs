using TMPro;
using UnityEngine;
using Game = Player.PlayerController;
using static Gameplay.ScoreController;

namespace AI.Modules.Base
{
	public class HealthModule: ModuleController
	{
		[SerializeField, Min(0)] internal int healthPoints;
		[SerializeField] TMP_Text points;
		[SerializeField] ParticleSystem particles;

		internal bool hit;
		internal bool live => healthPoints > 0;
		
		protected override void Awake()
		{
			base.Awake();
			points.text = healthPoints.ToString();
			particles.Stop();
		}

		public void ReceiveAttack(bool instakill = false)
		{
			healthPoints = instakill ? 0 : Mathf.Max(0, healthPoints - 1);
			points.text = healthPoints.ToString();
			hit = true;
			particles.Play();

			if (live) return;
			if (!instakill) Game.Player.special.UpdateCount();
			
			controller.EnableModules(false);
			controller.EnableSpecialModules(false);
			gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
			Score.UpdateScore(controller.score, false);
			Score.UpdateRemaining();
			controller.animator.Play("Die");
		}
		
		protected internal override void Upgrade(int times)
		{
			healthPoints += times;
			points.text = healthPoints.ToString();
		}
	}
}