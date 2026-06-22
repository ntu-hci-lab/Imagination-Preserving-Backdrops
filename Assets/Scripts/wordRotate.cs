using TMPro;
using UnityEngine;

public class TMPTextFormatter : MonoBehaviour
{
    public TMP_Text textComponent;
    [TextArea]
    public string inputText;

    void Start()
    {
        if (textComponent != null)
        {
            textComponent.text = FormatText(inputText);
        }
    }

    string FormatText(string original)
    {
        string result = "<rotate=90>";
        foreach (char c in original)
        {
            if (c == '¡u' || c == '¡v' || c == '¡y' || c == '¡z' || c == '¡K' || c == '¢w' || c == '¡]' || c == '¡^' || c == '¡X' || c == '¡m' || c == '¡n')
            {
                result += $"<rotate=0>{c}<rotate=90>";
            }
            else
            {
                result += c;
            }
        }
        return result;
    }
}
