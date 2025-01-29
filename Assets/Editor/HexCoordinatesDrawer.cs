using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

// custom UI for HexCoordinates inspector display (in Hex Cell)
// allows the 3 coordinates to show
[CustomPropertyDrawer(typeof(HexCoordinates))]
public class HexCoordinatesDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        HexCoordinates coordinates = new HexCoordinates(
            property.FindPropertyRelative("x").intValue,
            property.FindPropertyRelative("z").intValue
            );

        EditorGUI.LabelField(position, label);
        position = EditorGUI.PrefixLabel(position, label);
        GUI.Label(position, coordinates.ToString());
    }
}
