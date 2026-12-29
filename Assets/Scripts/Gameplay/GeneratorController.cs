using System.Collections.Generic;
using IA.Modules.Base;
using Structure;
using UnityEngine;

namespace Gameplay
{
	public class GeneratorController: MonoBehaviour
	{
		[SerializeField] Transform leftSpawn;
		[SerializeField] Transform rightSpawn;
		[SerializeField] internal Transform container;
		[SerializeField, Min(0.1f)] float minimumInterval;
		[SerializeField, Min(0.1f)] float maximumInterval;

		bool _stop = true;
		float _waitInterval;
		float _timer;
		readonly List<SpawnStruct> _enemies = new();
		int _boost;

		internal bool Finished => _enemies.Count == 0;

		void OnValidate()
		{
			minimumInterval = Mathf.Max(0.1f, minimumInterval);
			maximumInterval = Mathf.Max(minimumInterval, maximumInterval);
		}
		
		internal void Initialize(List<SpawnStruct> enemiesToGenerate, int boost, out int remaining)
		{
			remaining = 0;
			_timer = 0;

			_enemies.Clear();
			foreach (SpawnStruct spawn in enemiesToGenerate)
			{
				if (spawn.quantity <= 0 || !spawn.IsValid) continue;
				_enemies.Add(spawn);
				remaining += spawn.quantity;
			}

			_waitInterval = Random.Range(minimumInterval, maximumInterval);
			_boost = boost;
			_stop = false;
		}
		
		internal void StopGeneration() => _stop = true;

		void Update()
		{
			if (_stop || Finished || Time.timeScale == 0) return;
			
			_timer += Time.deltaTime;
			
			if (_timer < _waitInterval) return;
			
			int index = Random.Range(0, _enemies.Count);

			SpawnStruct spawn = _enemies[index];
			spawn.Decrease();
			if (spawn.quantity == 0) _enemies.RemoveAt(index);
			else _enemies[index] = spawn;
			GenerateEnemy(spawn.enemy);
			_timer = 0;
			_waitInterval = Random.Range(minimumInterval, maximumInterval);
		}

		void GenerateEnemy(GameObject enemy)
		{
			GameObject instance = Instantiate(enemy, Random.Range(0, 2) == 0 ? leftSpawn.position : rightSpawn.position, Quaternion.identity, container);
			if (instance.TryGetComponent(out UpgradeModule module)) module.boost = _boost;
		}
	}
}
