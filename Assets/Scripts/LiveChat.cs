using System.Collections.Generic;
using UnityEngine;
using TMPro;

// generates a random message from a list on intervals and updates a visual chat log
public class LiveChat : MonoBehaviour
{
    [SerializeField]
    private List<string> chatters;
    [SerializeField]
    private List<string> messageOptions;
    [SerializeField]
    private List<TMP_Text> messageTMPs;

    private const int MAX_DISPLAYED_MESSAGES = 4;
    private string[] displayedMessages = new string[MAX_DISPLAYED_MESSAGES];

    // range in seconds for when a new message appears
    private float minTimeUntilMessage = 0.1f;
    private float maxTimeUntilMessage = 6f;

    private float timeUntilMessage;

    private void Awake()
    {
        for (int i = 0; i < MAX_DISPLAYED_MESSAGES; i++)
        {
            displayedMessages[i] = "";
        }
        timeUntilMessage = Random.Range(minTimeUntilMessage, maxTimeUntilMessage);
    }

    private void Update()
    {
        timeUntilMessage -= Time.deltaTime;
        if (timeUntilMessage <= 0)
        {
            DisplayMessage(GetRandomMessage());
            timeUntilMessage = Random.Range(minTimeUntilMessage, maxTimeUntilMessage);
        }
    }

    /// <summary>
    /// Displays a new message in the chat
    /// </summary>
    /// <param name="_message">new message to display</param>
    private void DisplayMessage(string _message)
    {
        // add message if chat is not already full
        for (int i = 0; i < MAX_DISPLAYED_MESSAGES; i++)
        {
            if (displayedMessages[i] == null || displayedMessages[i].Length == 0)
            {
                displayedMessages[i] = _message;
                UpdateUI();
                return;
            }
        }

        // otherwise move messages up
        for (int i = 0; i < MAX_DISPLAYED_MESSAGES - 1; i++)
        {
            displayedMessages[i] = displayedMessages[i + 1];
        }
        displayedMessages[MAX_DISPLAYED_MESSAGES - 1] = _message;

        UpdateUI();
    }

    /// <summary>
    /// updates the UI to match list of messages to display
    /// </summary>
    private void UpdateUI()
    {
        int len = messageTMPs.Count;
        if (messageTMPs == null || displayedMessages.Length != len)
            return;

        for (int i = 0; i < len; i++)
        {
            messageTMPs[i].text = displayedMessages[i];
        }
    }

    /// <summary>
    /// Returns a random message from a list of options
    /// </summary>
    /// <returns>A string with a random chatter saying a random message</returns>
    private string GetRandomMessage()
    {
        // return a default string if lists are empty
        if (messageOptions == null || chatters == null
            || messageOptions.Count == 0 || chatters.Count == 0)
            return "default message";

        // return a random chatter saying a random message
        string msg = chatters[Random.Range(0, chatters.Count)];
        msg += ": ";
        msg += messageOptions[Random.Range(0, messageOptions.Count)];
        return msg;
    }
}
