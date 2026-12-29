using System;
using UnityEngine;

namespace Structure
{
	[Serializable]
	public struct MovementStruct
	{
		[SerializeField] internal TypeOfMovement type;
		[SerializeField] internal float inertia;
		[SerializeField] internal float distance;
		
		internal enum TypeOfMovement { Backwards, Sliding, ZigZag }
	}
}