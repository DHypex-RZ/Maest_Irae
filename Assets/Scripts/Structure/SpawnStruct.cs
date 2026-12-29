using System;
using IA;
using UnityEngine;

namespace Structure
{
	[Serializable]
	public struct SpawnStruct
	{
		[SerializeField] EnemyController controller;
		[SerializeField] internal GameObject enemy;
		[SerializeField, Min(0)] internal int quantity;

		internal bool IsValid => quantity >= 0 && enemy && enemy.activeSelf &&
		                         enemy.TryGetComponent(out EnemyController enemyController) && enemyController.enabled;

		public void Decrease() => quantity = Mathf.Clamp(quantity - 1, 0, quantity);
		public void Increase(int increase) => quantity +=  Mathf.Abs(increase);
	}
}
