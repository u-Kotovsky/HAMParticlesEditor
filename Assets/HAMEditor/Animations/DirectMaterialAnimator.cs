using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace HAMEditor.Animations
{
    [ExecuteInEditMode]
    public class DirectMaterialAnimator : MonoBehaviour
    {
    [System.Serializable]
    public class DirectProperty<TKey, TValue>
    {
        [SerializeField]
        public TKey key;
        [SerializeField]
        public TValue value;
    }

    [System.Serializable]
    public class FloatProperty
    {
        [SerializeField]
        public string name;
        [SerializeField]
        public float value;
    }
        public Material targetMaterial;
        
        // Properties
        [SerializeReference] [SerializeField] 
        private List<DirectProperty<string, Vector4>> vectors;

        [SerializeReference] [SerializeField] 
        private List<DirectProperty<string, float>> floats;

        [SerializeReference] [SerializeField]
        private List<DirectProperty<string, int>> ints;

        private void OnDidApplyAnimationProperties()
        {
            // since we do not know what changed = write everytthing.. uh
            ApplyAllProperties();
        }

        private void ApplyAllProperties()
        {
            foreach (var directProperty in vectors)
            {
                targetMaterial.SetVector(directProperty.key, directProperty.value);
            }
            foreach (var directProperty in floats)
            {
                targetMaterial.SetFloat(directProperty.key, directProperty.value);
            }
            foreach (var directProperty in ints)
            {
                targetMaterial.SetInt(directProperty.key, directProperty.value);
            }
        }

        [ContextMenu("Set data")]
        public void SetData()
        {
            vectors = new();
            floats = new();
            ints = new();
            
            var floatPropertyNames = targetMaterial.GetPropertyNames(MaterialPropertyType.Float);
            var intPropertyNames = targetMaterial.GetPropertyNames(MaterialPropertyType.Int);
            var vectorPropertyNames = targetMaterial.GetPropertyNames(MaterialPropertyType.Vector);
                
            foreach (var propertyName in floatPropertyNames)
            {
                AddRange(floats, propertyName, targetMaterial.GetFloat(propertyName));
            }
            foreach (var propertyName in intPropertyNames)
            {
                AddRange(ints, propertyName, targetMaterial.GetInt(propertyName));
            }
            foreach (var propertyName in vectorPropertyNames)
            {
                AddRange(vectors, propertyName, targetMaterial.GetVector(propertyName));
            }
        }
        
        private void AddRange<TKey, TValue>(List<DirectProperty<TKey, TValue>> list, TKey key, TValue value)
        {
            list.Add(new DirectProperty<TKey, TValue>() { key = key, value = value });
        }
    }

#if UNITY_EDITOR
    //[CustomEditor(typeof(DirectMaterialAnimator))]
    public class DirectMaterialAnimatorEditor : Editor
    {
        private SerializedObject _serializedObject;

        private void OnEnable()
        {
            _serializedObject = new SerializedObject((DirectMaterialAnimator)target);
        }
        
        private bool[] _flags = new bool[3];
        private Vector2[] _scrollPositions = new Vector2[3];

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            
            EditorGUILayout.Space();
            
            var animator = (DirectMaterialAnimator)target;
        
            // todo: add properties from selected material
            // todo: view all properties of material
            // todo: manual click to add property from material
            // todo: better ui of material editor?
            
            _serializedObject.Update();
            
            /*EditorGUI.BeginChangeCheck();

            var ints = _serializedObject.FindProperty(nameof(animator.Ints));
            var vectors = _serializedObject.FindProperty(nameof(animator.Vectors));
            var floats = _serializedObject.FindProperty(nameof(animator.Floats));
            
            Display<string, float>(floats, MaterialPropertyType.Float, out _scrollPositions[0], out _flags[0]);
            Display<string, int>(ints, MaterialPropertyType.Int, out _scrollPositions[1], out _flags[1]);
            Display<string, Vector4>(vectors, MaterialPropertyType.Vector, out _scrollPositions[2], out _flags[2]);

            if (EditorGUI.EndChangeCheck())
            {
                Debug.Log($"change found");
                _serializedObject.ApplyModifiedProperties();
            }*/

            if (GUILayout.Button("Add all material properties"))
            {
                var material = animator.targetMaterial;
                
                var floatPropertyNames = material.GetPropertyNames(MaterialPropertyType.Float);
                var intPropertyNames = material.GetPropertyNames(MaterialPropertyType.Int);
                var vectorPropertyNames = material.GetPropertyNames(MaterialPropertyType.Vector);
                
                foreach (var propertyName in floatPropertyNames)
                {
                    /*animator.Floats.Add(
                        new DirectProperty<string, float> 
                        {
                            key = propertyName,
                            value = material.GetFloat(propertyName)
                        });*/
                    //AddRange(animator.floats, propertyName, material.GetFloat(propertyName));
                }
                foreach (var propertyName in intPropertyNames)
                {
                    /*animator.Ints.Add(
                        new DirectProperty<string, int>
                        {
                            key = propertyName,
                            value = material.GetInt(propertyName)
                        });*/
                    //AddRange(animator.ints, propertyName, material.GetInt(propertyName));
                }
                foreach (var propertyName in vectorPropertyNames)
                {
                    /*animator.Vectors.Add(
                        new DirectProperty<string, Vector4>
                        {
                            key = propertyName, 
                            value = material.GetVector(propertyName)
                        });*/
                    //AddRange(animator.vectors, propertyName, material.GetVector(propertyName));
                }
            }

            if (GUILayout.Button($"Clear all material properties"))
            {
                //animator.floats.Clear();
                //animator.ints.Clear();
                //animator.vectors.Clear();
            }
        }

        /*private void AddRange<TKey, TValue>(List<DirectProperty<TKey, TValue>> list, TKey key, TValue value)
        {
            //list.Add(new DirectProperty<TKey, TValue>() { key = key, value = value });
        }*/

        /*private static void Display<TKey, TValue>(SerializedProperty arrayProperty, MaterialPropertyType propertyType, 
            out Vector2 scrollPosition, out bool foldout)
        {
            foldout = false;
            foldout = EditorGUILayout.BeginFoldoutHeaderGroup(foldout, arrayProperty.displayName + $" ({arrayProperty.arraySize})");
            
            scrollPosition = default;
            
            if (foldout)
            {
                EditorGUILayout.EndFoldoutHeaderGroup();
                return;
            }

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            for (int i = 0; i < arrayProperty.arraySize; i++)
            {
                var element = arrayProperty.GetArrayElementAtIndex(i);
                var key = element.FindPropertyRelative(nameof(DirectProperty<TKey, TValue>.key));
                var value = element.FindPropertyRelative(nameof(DirectProperty<TKey, TValue>.value));

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"{i}", GUILayout.MaxWidth(20));
                switch (propertyType)
                {
                    case MaterialPropertyType.Float:
                        value.floatValue = EditorGUILayout.FloatField(key.stringValue, value.floatValue);
                        break;
                    case MaterialPropertyType.Int:
                        value.intValue = EditorGUILayout.IntField(key.stringValue, value.intValue);
                        break;
                    case MaterialPropertyType.Vector:
                        value.vector4Value = EditorGUILayout.Vector4Field(key.stringValue, value.vector4Value);
                        break;
                    default:
                        EditorGUILayout.LabelField($"{key.stringValue} has unsupported type {propertyType}");
                        break;
                }
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndFoldoutHeaderGroup();
        }*/
    }
#endif
}