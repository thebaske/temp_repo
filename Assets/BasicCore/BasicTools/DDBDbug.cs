
using UnityEngine;

public static class DDBDbug
{
    public static void Log(string message, string color)
    {
        if (Application.isEditor)
            Debug.Log("<color=" + color + ">" + " " + AbreviateName(Application.productName) + "_" + message + "</color>");
    }
    public static void Log(string message)
    {
        if (Application.isEditor)
            Debug.Log($"<color=" + "gray" + ">" + "#" + "</color>" + "<color=" + "white" + ">" + " " + AbreviateName(Application.productName) + "_" + message + "</color>");
    }

    public static void LogCritical(string message)
    {
        if (Application.isEditor)
            Debug.Log("<color=" + "magenta" + ">" + " [CRITICAL] " + AbreviateName(Application.productName) + "_" + message + "</color>");
    }
    public static void LogTODO(string message)
    {
        if (Application.isEditor)
            Debug.Log("<color=" + "cyan" + ">" + " [TODO] " + AbreviateName(Application.productName) + "_" + message + "</color>");
    }
    
    public static void LogLow(string message)
    {
        if (Application.isEditor)
            Debug.Log("<color=" + "green" + ">" + " [L] " + AbreviateName(Application.productName) + "_" + message + "</color>");
    }
    public static void LogMedium(string message)
    {
        if (Application.isEditor)
            Debug.Log("<color=" + "yellow" + ">" + " [M] " + AbreviateName(Application.productName) + "_" + message + "</color>");
    }
    public static void LogHigh(string message)
    {
        if (Application.isEditor)
            Debug.Log("<color=" + "red" + ">" + " [H] " + AbreviateName(Application.productName) + "_" + message + "</color>");
    }
    public static void Log(string message, object sender = null)
    {
        if (Application.isEditor)
        {
            if (sender != null)
            {
                Debug.Log("<color=" + "red" + ">" + "#" + "</color>" + "<color=" + "white" + ">" + " " + AbreviateName(Application.productName) + "_" + message + "  sender: " + sender + "</color>");
            }
            else
            {
                Debug.Log("<color=" + "red" + ">" + "#" + "</color>" + "<color=" + "white" + ">" + " " + AbreviateName(Application.productName) + "_" + message + "</color>");
            } 
        }   
    }
    public static void LogLow(string message, object sender = null)
    {
        if (Application.isEditor)
        {
            if (sender != null)
            {
                Debug.Log("<color=" + "green" + ">" + "#" + "</color>" + "<color=" + "green" + ">" + " " + AbreviateName(Application.productName) + "=> " + message + "  sender: " + sender + "</color>");
            }
            else
            {
                Debug.Log("<color=" + "green" + ">" + "#" + "</color>" + "<color=" + "green" + ">" + " " + AbreviateName(Application.productName) + "=> " + message + "</color>");
            } 
        }   
    }

    private static string AbreviateName(string name)
    {
        // Check if the name is longer than 10 characters or contains spaces
        if (name.Length > 10 || name.Contains(" "))
        {
            // Split the name into words using spaces
            string[] words = name.Split(' ');

            // Abbreviate by taking the first letter of each word in uppercase
            string abbreviation = "";
            foreach (string word in words)
            {
                if (!string.IsNullOrEmpty(word))
                {
                    abbreviation += char.ToUpper(word[0]);
                }
            }

            return abbreviation;
        }

        // If the name is not longer than 10 characters and has no spaces, return it as is
        return name;
    }

    public static void LogMedium(string message, object sender = null)
    {
        if (Application.isEditor)
        {
            if (sender != null)
            {
                Debug.Log("<color=" + "yellow" + ">" + "#" + "</color>" + "<color=" + "yellow" + ">" + " " + AbreviateName(Application.productName) + "=> " + message + "  sender: " + sender + "</color>");
            }
            else
            {
                Debug.Log("<color=" + "yellow" + ">" + "#" + "</color>" + "<color=" + "yellow" + ">" + " " + AbreviateName(Application.productName) + "=> " + message + "</color>");
            } 
        }   
    }
    public static void LogHigh(string message, object sender = null)
    {
        if (Application.isEditor)
        {
            if (sender != null)
            {
                Debug.Log("<color=" + "red" + ">" + "#" + "</color>" + "<color=" + "red" + ">" + " " + AbreviateName(Application.productName) + "=> " + message + "  sender: " + sender + "</color>");
            }
            else
            {
                Debug.Log("<color=" + "red" + ">" + "#" + "</color>" + "<color=" + "red" + ">" + " " + AbreviateName(Application.productName) + "=> " + message + "</color>");
            } 
        }   
    }
    public static void Log(string message, string color, object sender = null)
    {
        if (Application.isEditor)
        {
            if (sender != null)
            {
                Debug.Log("<color=" + color + ">" + "#" + "</color>" + "<color=" + color + ">" + " " + AbreviateName(Application.productName) + "_" + message + "  sender: " + sender + "</color>");
            }
            else
            {
                Debug.Log("<color=" + color + ">" + "#" + "</color>" + "<color=" + color + ">" + " " + AbreviateName(Application.productName) + "_" + message + "</color>");
            }
        }
            
    }
}
