using Structure;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Editor
{
	[CustomPropertyDrawer(typeof(ButtonStruct))]
	public class ButtonStructDrawer : PropertyDrawer
	{
		public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
		{
			EditorGUI.BeginProperty(position, label, property);

			SerializedProperty button = property.FindPropertyRelative("button");
			SerializedProperty trigger = property.FindPropertyRelative("trigger");

			EditorGUI.BeginChangeCheck();

			Button btn = (Button)EditorGUI.ObjectField(position, label, button.objectReferenceValue, typeof(Button), true);

			if (EditorGUI.EndChangeCheck())
			{
				button.objectReferenceValue = btn;
				trigger.objectReferenceValue = btn && btn.TryGetComponent(out EventTrigger evn) ? evn : null;
			}

			EditorGUI.EndProperty();
		}
	}
}
