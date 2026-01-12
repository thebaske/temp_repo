using System.Collections.Generic;

using UnityEngine;

namespace BasicTools
{
    public class TODO_Tracker : MonoBehaviour
    {

        public List<string> todos = new List<string>();
        
        private void OnEnable()
        {
            for (int i = 0; i < todos.Count; i++)
            {
                //DDBDbug.LogTODO(todos[i]);
            }
        }
    }
}
