using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


namespace Structure
{
	[Serializable]
	public struct ButtonStruct
	{
		[SerializeField] Button button;
		[SerializeField] EventTrigger trigger;
		
		public void SetActive(bool active)
		{
			if (button) button.interactable = active;
			if (trigger) trigger.enabled = active;
		}
	}
}
