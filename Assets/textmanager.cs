using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class textmanager : MonoBehaviour
{
    [SerializeField] private VisualElementReference<Label> textReference;
    private Label text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textReference.RegisterReferenceResolvedCallback(GetTextReference);
        ShowText();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void GetTextReference(Label newText)
    {
        text = newText;
    }


    void ShowText() {
        text.text = "we are testing the system";

    }
}
