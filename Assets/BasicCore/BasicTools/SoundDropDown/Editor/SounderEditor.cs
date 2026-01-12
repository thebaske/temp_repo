using UnityEditor;
using UnityEngine;

namespace BasicCore.BasicTools.SoundDropDown.Editor
{
    [CustomPropertyDrawer(typeof(Sounder.SoundData))]
    public class SoundDataDrawer : PropertyDrawer
    {
        // Define the height of the row (standard single line)
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            // 1. Setup
            EditorGUI.BeginProperty(position, label, property);

            // Calculate rects for 3 columns: Name (30%), Clip (50%), Button (20%)
            float totalWidth = position.width;
            float padding = 5f;
        
            // Adjust these percentages to taste
            float nameWidth = totalWidth * 0.3f; 
            float btnWidth = 45f; // Fixed width for the button
            float clipWidth = totalWidth - nameWidth - btnWidth - (padding * 2);

            // Define specific rectangles
            Rect nameRect = new Rect(position.x, position.y, nameWidth, position.height);
            Rect clipRect = new Rect(position.x + nameWidth + padding, position.y, clipWidth, position.height);
            Rect btnRect = new Rect(position.x + nameWidth + clipWidth + (padding * 2), position.y, btnWidth, position.height);

            // 2. Find Properties
            SerializedProperty nameProp = property.FindPropertyRelative("name");
            SerializedProperty clipProp = property.FindPropertyRelative("clip");

            // 3. Draw Fields
            // A. Name Field (We use GUIContent.none to hide the default label)
            string namePlaceholder = string.IsNullOrEmpty(nameProp.stringValue) ? "Name..." : "";
            EditorGUI.PropertyField(nameRect, nameProp, GUIContent.none);
        
            // Optional: Draw gray placeholder text if name is empty
            if (!string.IsNullOrEmpty(namePlaceholder))
            {
                using (new EditorGUI.DisabledScope(true))
                {
                    GUI.Label(nameRect, " Name ID"); 
                }
            }

            // B. Audio Clip Field
            EditorGUI.PropertyField(clipRect, clipProp, GUIContent.none);

            // 4. Draw Play Button
            // Only clickable if a clip exists
            bool hasClip = clipProp.objectReferenceValue != null;
        
            using (new EditorGUI.DisabledScope(!hasClip))
            {
                if (GUI.Button(btnRect, "▶", EditorStyles.miniButton))
                {
                    PlayClip(property, (AudioClip)clipProp.objectReferenceValue);
                }
            }

            EditorGUI.EndProperty();
        }

        private void PlayClip(SerializedProperty property, AudioClip clip)
        {
            // We need to find the actual Sounder component to use its AudioSource
            // property.serializedObject.targetObject gives us the Component being inspected
            Sounder sounderScript = property.serializedObject.targetObject as Sounder;

            if (sounderScript != null)
            {
                sounderScript.Play(clip);
            }
        }
    }
}