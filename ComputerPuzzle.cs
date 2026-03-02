using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ComputerPuzzle : KeypadManagerBase
{
    [Header("Code Settings")]
    public int[] correctCode;

    [Header("Screens")]
    public GameObject screen1; // user screen
    public GameObject screen2; // keypad screen
    public GameObject screen3; // code to next puzzle

    [Header("UI Elements")]
    public TextMeshProUGUI codeDisplay; // shows numbers as they're typed
    public Color normalColor = Color.white;
    public Color errorColor = Color.red;
    public Color successColor = Color.green;

    [Header("Audio")]
    public AudioClip successSound;
    public AudioClip errorSound;
    public float volume = 1f;

    [Header("World Objects")]
    public GameObject worldObject; // ui keypad for the treasure chest

    private List<int> inputCode = new List<int>();

    void Start()
    {
        // start on user screen
        ShowScreen(1);
    }

    public void ShowScreen(int screenNumber)
    {
        screen1.SetActive(screenNumber == 1);
        screen2.SetActive(screenNumber == 2);
        screen3.SetActive(screenNumber == 3);
    }

    public override void ReceiveInput(int number, string keyName)
    {
        if (keyName == "Enter")
        {
            CheckCode();
        }
        else if (keyName == "Clear")
        {
            inputCode.Clear();
            UpdateDisplay();
        }
        else if (keyName == "Image1")
        {
            // show the keypad screen
            ShowScreen(2);
        }
        else
        {
            inputCode.Add(number);
            UpdateDisplay();
        }
    }

    void UpdateDisplay()
    {
        if (codeDisplay == null) return;
        codeDisplay.color = normalColor;

        string display = "";
        foreach (int n in inputCode)
        {
            display += n.ToString();
        }
        codeDisplay.text = display;
    }

    void CheckCode()
    {
        if (inputCode.Count != correctCode.Length)
        {
            StartCoroutine(ShowError());
            return;
        }

        for (int i = 0; i < correctCode.Length; i++)
        {
            if (inputCode[i] != correctCode[i])
            {
                StartCoroutine(ShowError());
                return;
            }
        }
        StartCoroutine(ShowSuccess());
    }

    IEnumerator ShowSuccess()
    {
        if (codeDisplay != null)
            codeDisplay.color = successColor;

        if (successSound != null)
            AudioSource.PlayClipAtPoint(successSound, transform.position, volume);

        yield return new WaitForSeconds(1f);

        inputCode.Clear();
        UpdateDisplay();
        ShowScreen(3);

        // Activate the pin keypad for the treasure chest in the world
        if (worldObject != null)
            worldObject.SetActive(true);
    }

    IEnumerator ShowError()
    {
        // turn text red
        if (codeDisplay != null)
            codeDisplay.color = errorColor;

        yield return new WaitForSeconds(1f);

        // clear and reset
        inputCode.Clear();
        UpdateDisplay();
    }
}