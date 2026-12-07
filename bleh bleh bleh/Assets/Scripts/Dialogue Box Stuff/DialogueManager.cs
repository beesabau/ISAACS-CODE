using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public GameObject dialogueBox; // in inspector; drag the UI here
    public bool dialogueOpen = false;
    public Text nameText;
    public Text dialogueText; //first in first out queue
    private Queue<string> sentences;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sentences = new Queue< string > ();
        if (dialogueBox != null)
        {
            dialogueBox.SetActive(false); // keeps dialogue box hidden at the start
        }
    }

    public void StartDialogue(Dialogue dialogue)
    {
        dialogueOpen = true;
        dialogueBox.SetActive(true); // opens the dialogue box when dialogue begins
        nameText.text = dialogue.name;

        sentences.Clear();

        foreach (string sentence in dialogue.sentences)
        {
            sentences.Enqueue(sentence);
        }

        DisplayNextSentence();

    }

    public void DisplayNextSentence()
    {
        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        string sentence = sentences.Dequeue();
        dialogueText.text = sentence;
    }
    public void EndDialogue()
    {
        dialogueOpen = false;
        //Debug.Log("End of convo");
        dialogueBox.SetActive(false); //...closes dialogue when its done...?
    }
}
