using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine;

public class Conversations : MonoBehaviour
{
    private List<GameObject> Interactable = new List<GameObject>();
    private float distance;
    private float nextDistance;
    [SerializeField] private bool isQuest = false;
    private TextAsset NPCDialogue;
    private TextAsset playerDialogue;
    private GameObject closestNPC;
    private DialogueHolder closestNPCScript;
    private TMP_Text UIText;
    private GameObject dialogueUI;
    public bool inDialogue = false;
    public bool dialogueFinished = true;

    void Awake()
    {
        UIText = GameObject.Find("Dialogue Text (TMP)").GetComponent<TMP_Text>();
        dialogueUI = GameObject.Find("Dialogue UI");
        dialogueUI.SetActive(false);
        foreach (DialogueHolder dialogueHolder in FindObjectsByType<DialogueHolder>())
        {
        Interactable.Add(dialogueHolder.gameObject);
        }
    }

    void Start()
    {

    }

    void Update()
    {
        
    }

    public void OnInteract()
    {
        Debug.Log("Interacted!");
        closestNPC = null;
        distance = float.PositiveInfinity;

        foreach (GameObject NPCs in Interactable)
        {
            if (NPCs == null) continue;

            nextDistance = Vector2.Distance(transform.position, NPCs.transform.position);
            if (nextDistance < distance)
            {
                distance = nextDistance;
                closestNPC = NPCs;
                closestNPCScript = closestNPC.GetComponent<DialogueHolder>();
            }
        }

        if(distance <= closestNPCScript.interactionRange)
        {
            Debug.Log("In Range!");
            NPCDialogue = closestNPCScript.NPCDialogueText;
            playerDialogue = closestNPCScript.playerDialogueText;

            string[] NPCLines = NPCDialogue.text.Split(
                new[] { "\r\n", "\n" },
                System.StringSplitOptions.None
            );

            dialogueUI.SetActive(true);
            UIText.text = NPCDialogue.text;

            foreach (string NPCLine in NPCLines)
            {
                Debug.Log(NPCLine);
            }
            dialogueFinished = false;
            inDialogue = true;
            Debug.Log(NPCDialogue);
        } else Debug.Log("Out Of Range!");
    }

    private IEnumerator talkiewalies()
    {
        yield return new WaitUntil(() => dialogueFinished);
    }
}
