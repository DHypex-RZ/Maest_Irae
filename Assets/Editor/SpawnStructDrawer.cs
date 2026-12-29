using IA;
using Structure;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    [CustomPropertyDrawer(typeof(SpawnStruct))]
    public class SpawnStructDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            SerializedProperty controller = property.FindPropertyRelative("controller");
            SerializedProperty prefab = property.FindPropertyRelative("enemy");
            SerializedProperty quantity = property.FindPropertyRelative("quantity");

            float reserved = EditorGUIUtility.labelWidth;
            float spacing = 5f;
            float width = 35f;

            Rect rect = new(position.x, position.y, reserved, position.height);
            Rect first = new(position.x + reserved, position.y, position.width - reserved - width - spacing, position.height );
            Rect second = new(first.xMax + spacing,position.y, width,position.height);

            EditorGUI.LabelField(rect, label);
            EditorGUI.BeginChangeCheck();
            GameObject selectedEnemy = (GameObject)EditorGUI.ObjectField(first, prefab.objectReferenceValue, typeof(GameObject), true);

            if (EditorGUI.EndChangeCheck())
            {
                EnemyController selectedController = null;
                if (!selectedEnemy || selectedEnemy.TryGetComponent(out selectedController))
                {
                    prefab.objectReferenceValue = selectedEnemy;
                    controller.objectReferenceValue = selectedController;
                }
            }

            EditorGUI.PropertyField(second, quantity, GUIContent.none);
            EditorGUI.EndProperty();
        }
    }
}
