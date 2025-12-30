using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System;
using System.Collections.Generic;
using System.Linq;
public class TTPLogEventData
{
    public string Message { get;  }
    public bool Expanded { get; set; }
    public List<KeyValuePair<string, string>> Parameters { get;  }

    public TTPLogEventData(string message, IDictionary<string, object> eventParams)
    {
        Message = message;
        Expanded = false;
        Parameters = new List<KeyValuePair<string, string>>();
        foreach (KeyValuePair<string, object> kvp in eventParams)
        {
            Parameters.Add(new KeyValuePair<string,string>(kvp.Key, kvp.Value?.ToString() ?? "null" ));
        }
    }
}