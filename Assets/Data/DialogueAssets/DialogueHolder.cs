using UnityEngine;

public class DialogueHolder : MonoBehaviour
{
    [SerializeField] public TextAsset NPCDialogueText;
    [SerializeField] public TextAsset playerDialogueText;
    [SerializeField] public float interactionRange;
    private bool onValidateSet = false;
    private void OnValidate()
    {
        if (!onValidateSet)
        {
            interactionRange = 1.5f;
            onValidateSet = true;
        }
    }

    void Start()
    {
        if (NPCDialogueText == null && playerDialogueText == null)
        {
            Debug.LogWarning("No dialogue in holder!");
        }
    }
}
