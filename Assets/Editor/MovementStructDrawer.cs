using Structure;
using UnityEditor;
using UnityEngine;

namespace Editor
{
	[CustomPropertyDrawer(typeof(MovementStruct))]
	public class MovementStructDrawer : PropertyDrawer
	{
		static readonly GUIContent TypeLabel = new("Type Of Movement");

		static bool ShowMovement(SerializedProperty property)
		{
			SerializedProperty advance = property.serializedObject.FindProperty("isAdvance");
			return advance == null || (!advance.hasMultipleDifferentValues && advance.boolValue);
		}

		static bool ShowDistance(SerializedProperty type)
		{
			int index = type.enumValueIndex;
			return !type.hasMultipleDifferentValues && index >= 0 && type.enumNames[index] != "Sliding";
		}

		public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
		{
			if (!ShowMovement(property)) return 0f;

			int rows = ShowDistance(property.FindPropertyRelative("type")) ? 3 : 2;
			return rows * EditorGUIUtility.singleLineHeight + (rows - 1) * EditorGUIUtility.standardVerticalSpacing;
		}

		public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
		{
			if (!ShowMovement(property)) return;

			EditorGUI.BeginProperty(position, label, property);
			SerializedProperty type = property.FindPropertyRelative("type");
			float step = EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
			position.height = EditorGUIUtility.singleLineHeight;

			using (new EditorGUI.IndentLevelScope())
			{
				EditorGUI.PropertyField(position, type, TypeLabel);
				position.y += step;
				EditorGUI.PropertyField(position, property.FindPropertyRelative("inertia"));

				if (ShowDistance(type))
				{
					position.y += step;
					EditorGUI.PropertyField(position, property.FindPropertyRelative("distance"));
				}
			}
			EditorGUI.EndProperty();
		}
	}
}
