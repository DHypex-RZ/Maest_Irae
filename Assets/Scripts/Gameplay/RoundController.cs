using System.Collections.Generic;
using Structure;
using UnityEngine;

namespace Gameplay
{
	public class RoundController: MonoBehaviour
	{
		[SerializeField, Min(1)] int roundsToPermanentUpgrade;
		[SerializeField, Min(0)] int extraEnemiesPerRound;
		[SerializeField] internal List<SpawnStruct> list;
		
		int _round;
		internal int CurrentRound => _round;

		internal void StartRound(out List<SpawnStruct> enemies, out int round, out int boost)
		{
			_round++;
			round = _round;

			boost = round / Mathf.Max(1, roundsToPermanentUpgrade);

			// Los grupos a cero pueden recibir unidades en las siguientes rondas.
			list.RemoveAll(spawn => !spawn.IsValid);
			int increase = extraEnemiesPerRound + boost;
			if (_round > 1 && increase > 0 && list.Count > 0) IncreaseEnemies(increase);

			enemies = list;
		}

		void IncreaseEnemies(int increase)
		{
			for (int i = 0; i < increase; i++)
			{
				int index = Random.Range(0, list.Count);
				SpawnStruct spawn = list[index];
				spawn.Increase(1);
				list[index] = spawn;
			}
		}
		
		
	}
}
