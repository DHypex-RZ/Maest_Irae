using TMPro;
using UnityEngine;

namespace IA.Modules.Base
{
	public class CanvasModule: ModuleController
	{
		[SerializeField] TMP_Text points;
		
		internal void DisplayHealth(int health) { if (points) points.text = health.ToString(); }
	}
}