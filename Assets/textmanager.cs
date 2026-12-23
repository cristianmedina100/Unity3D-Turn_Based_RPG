using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

[RequireComponent(typeof(AudioSource))]
public class textmanager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private VisualElementReference<Label> textReference;
    private Label text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textReference.RegisterReferenceResolvedCallback(GetTextReference);
        audioSource=GetComponent<AudioSource>();
        StartCoroutine(  ShowText("We are testing the input"));
    }

    // Update is called once per frame
    void Update()
    {

    }

    void GetTextReference(Label newText)
    {
        text = newText;
    }


    private void OnAnimatorIK(int layerIndex)
    {
        
    }
 public IEnumerator ShowText(string newTEXT) {
        text.text = "";
        
        
        for (int letter = 0; letter <= newTEXT.Length; letter++)
        {
                // Set the text to a portion of the full text (that gets bigger each time)
                text.text = newTEXT.Substring(0, letter);
            yield return new WaitForSeconds(0.1F);
            audioSource.Play();
        }
    }
}
