using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class NPCDialogue : MonoBehaviour
{
    [Header("UI References")]
    public GameObject DialoguePanel;
    public TMP_Text DialogueText;
    public GameObject InteractPrompt;

    [Header("Choice Buttons")]
    public Button Choice1Button;
    public Button Choice2Button;

    [Header("Opening Lines")]
    [TextArea(2, 4)]
    public string[] Lines = new string[]
    {
        "Meow! Thank goodness you're here!",
        "I dropped my treasures. Will you help me find all 5?"
    };

    [Header("Choice 1 Settings")]
    public string Choice1Label = "Yes, I'll help!";
    [TextArea(2, 4)]
    public string Choice1Reply = "Thank You, careful off the enemies annd if you get hit have some cake!";

    [Header("Choice 2 Settings")]
    public string Choice2Label = "Nah.";
    [TextArea(2, 4)]
    public string Choice2Reply = "Oh...How dare you!!";

    private int _lineIndex = 0;
    private bool _playerInRange = false;
    private bool _isTalking = false;
    private bool _waitingForChoice = false;
    private bool _choiceAnswered = false;

    void Start()
    {
        if (DialoguePanel != null) DialoguePanel.SetActive(false);
        if (InteractPrompt != null) InteractPrompt.SetActive(false);

        HideChoices();

        // Hook up button click listeners automatically
        if (Choice1Button != null)
        {
            Choice1Button.onClick.AddListener(() => SelectChoice(Choice1Reply));
        }

        if (Choice2Button != null)
        {
            Choice2Button.onClick.AddListener(() => SelectChoice(Choice2Reply));
        }
    }

    void Update()
    {
        if (!_playerInRange || Keyboard.current == null)
            return;

        // Ignore 'E' while waiting for the player to click a button
        if (_waitingForChoice)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!_isTalking)
            {
                StartDialogue();
            }
            else if (_choiceAnswered)
            {
                EndDialogue();
            }
            else
            {
                NextLine();
            }
        }
    }

    void StartDialogue()
    {
        _isTalking = true;
        _waitingForChoice = false;
        _choiceAnswered = false;
        _lineIndex = 0;

        HideChoices();

        if (InteractPrompt != null) InteractPrompt.SetActive(false);
        if (DialoguePanel != null) DialoguePanel.SetActive(true);

        DialogueText.text = Lines[_lineIndex];
    }

    void NextLine()
    {
        _lineIndex++;

        if (_lineIndex < Lines.Length)
        {
            DialogueText.text = Lines[_lineIndex];
        }
        else
        {
            ShowChoices();
        }
    }

    void ShowChoices()
    {
        _waitingForChoice = true;

        // Unlock cursor so the player can click the buttons
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (Choice1Button != null)
        {
            Choice1Button.gameObject.SetActive(true);
            Choice1Button.GetComponentInChildren<TMP_Text>().text = Choice1Label;
        }

        if (Choice2Button != null)
        {
            Choice2Button.gameObject.SetActive(true);
            Choice2Button.GetComponentInChildren<TMP_Text>().text = Choice2Label;
        }
    }

    void SelectChoice(string reply)
    {
        _waitingForChoice = false;
        _choiceAnswered = true;

        HideChoices();

        // Re-lock cursor for FPS gameplay
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        DialogueText.text = reply + "\n\n[Press E to close]";
    }

    void HideChoices()
    {
        if (Choice1Button != null) Choice1Button.gameObject.SetActive(false);
        if (Choice2Button != null) Choice2Button.gameObject.SetActive(false);
    }

    void EndDialogue()
    {
        _isTalking = false;
        _waitingForChoice = false;
        _choiceAnswered = false;
        _lineIndex = 0;

        HideChoices();

        // Ensure cursor is locked again when walking away
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (DialoguePanel != null) DialoguePanel.SetActive(false);
        if (_playerInRange && InteractPrompt != null) InteractPrompt.SetActive(true);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.transform.root.name == "Player")
        {
            _playerInRange = true;
            if (!_isTalking && InteractPrompt != null)
            {
                InteractPrompt.SetActive(true);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") || other.transform.root.name == "Player")
        {
            _playerInRange = false;
            if (InteractPrompt != null) InteractPrompt.SetActive(false);
            EndDialogue();
        }
    }
}
