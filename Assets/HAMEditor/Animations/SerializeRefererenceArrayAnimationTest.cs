using System.Collections.Generic;
using UnityEngine;

namespace HAMEditor.Animations
{
    public class SerializedReferenceArrayAnimationTestScript : MonoBehaviour
    {
        [System.Serializable]
        public class MyRefClass
        {
            [SerializeField]
            public int intField;
            [SerializeField]
            public bool boolField;
            [SerializeField]
            public Vector3 v3Field;
        }
        [SerializeReference] [SerializeField] 
        private List<MyRefClass> myRefClassList; 
        // I think you can't animate a struct

        private void Reset()
        {
            myRefClassList = new();
            myRefClassList.Add(new MyRefClass());
            myRefClassList.Add(new MyRefClass());
            myRefClassList.Add(new MyRefClass());
        }
    }
}