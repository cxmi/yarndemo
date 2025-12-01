using UnityEngine;
using Yarn.Unity;

public class DialogueScript : MonoBehaviour
{
    public string yarnNode;
    public DialogueRunner dialogueRunner;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            dialogueRunner.StartDialogue(yarnNode);
        }
    }

}
