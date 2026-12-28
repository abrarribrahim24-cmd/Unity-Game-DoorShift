using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameEnding : MonoBehaviour
{
    public static GameEnding Instance;

    [Header("Final Fall")]
    [SerializeField] private float delayBeforeFall = 2f;
    [SerializeField] private float fallDelay = 1f;
    [SerializeField] private float fallSpeed = 18f;
    [SerializeField] private float fallDistance = 25f;

    [Header("Death Screen")]
    [SerializeField] private Image deathScreen;
    [SerializeField] private TMP_Text youDiedText;

    [Header("Sarcastic Message")]
    [SerializeField] private TMP_Text sarcasticText;
    [SerializeField] private float sarcasticFadeInTime = 0.8f;
    [SerializeField] private float sarcasticStayTime = 4f;
    [SerializeField] private float sarcasticFadeOutTime = 1.2f;

    [Header("Creator Message")]
    [SerializeField] private TMP_Text creatorMessageText;
    [SerializeField] private float creatorCharactersPerSecond = 25f;
    [SerializeField] private float creatorStayTime = 5f;
    [SerializeField] private float creatorFadeOutTime = 2f;

    [Header("Typing Sound")]
    [SerializeField] private AudioSource typingAudioSource;
    [SerializeField] private AudioClip typingSound;

    [Header("Death Screen Timing")]
    [SerializeField] private float blackFadeInTime = 1.5f;
    [SerializeField] private float youDiedFadeInTime = 0.8f;
    [SerializeField] private float youDiedStayTime = 2.5f;
    [SerializeField] private float youDiedFadeOutTime = 1.2f;

    private bool endingStarted = false;
    private bool playerReachedFinalArea = false;

    private readonly string creatorMessage =
        "Thanks for playing this game, bro.\n\n" +
        "You were really patient.\n\n" +
        "Seeing someone this patient nowadays feels like a dream.\n\n" +
        "Nowadays, nobody has patience for anything anymore.\n\n" +
        "And somehow, you spent yours here. \n\n" +
        "Honestly… thank you for that.\n\n" +
        "Have a nice day, bro.\n\n" +
        "Stay safe, stay patient.\n\n" +
        "Much love.\n\n" +
        "— HUMANBOY";

    public bool IsEndingStarted
    {
        get { return endingStarted; }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (deathScreen != null)
        {
            Color color = deathScreen.color;
            color.a = 0f;
            deathScreen.color = color;
        }

        if (youDiedText != null)
        {
            Color color = youDiedText.color;
            color.a = 0f;
            youDiedText.color = color;
        }

        if (sarcasticText != null)
        {
            sarcasticText.text = "YOU DIED BRO!!.";

            Color color = sarcasticText.color;
            color.a = 0f;
            sarcasticText.color = color;
        }

        if (creatorMessageText != null)
        {
            creatorMessageText.text = "";

            Color color = creatorMessageText.color;
            color.a = 0f;
            creatorMessageText.color = color;
        }
    }

    public void StartEnding()
    {
        if (endingStarted)
            return;

        endingStarted = true;

        Debug.Log(
            "5,000 REACHED — FINAL ENDING ACTIVATED!"
        );
    }

    public void PlayerReachedFinalArea(
        DoorEncounter finalEncounter
    )
    {
        if (!endingStarted)
            return;

        if (playerReachedFinalArea)
            return;

        playerReachedFinalArea = true;

        Debug.Log(
            "PLAYER REACHED FINAL ENDING AREA!"
        );

        StartCoroutine(
            BeginFinalFall(finalEncounter)
        );
    }

    private IEnumerator BeginFinalFall(
        DoorEncounter finalEncounter
    )
    {
        yield return new WaitForSeconds(
            delayBeforeFall
        );

        Debug.Log(
            "FINAL FALL WILL BEGIN HERE."
        );

        if (finalEncounter == null)
        {
            Debug.LogError(
                "GameEnding: Final encounter is missing!"
            );

            yield break;
        }

        finalEncounter.RemoveFloorForEnding();

        StartCoroutine(
            FadeToBlackDuringFall()
        );

        yield return new WaitForSeconds(
            fallDelay
        );

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
        {
            Debug.LogError(
                "GameEnding: Player with tag 'Player' was not found!"
            );

            yield break;
        }

        CharacterController characterController =
            playerObject.GetComponent<CharacterController>();

        if (characterController != null)
        {
            characterController.enabled = false;
        }

        Debug.Log(
            "PLAYER FALL STARTED!"
        );

        float fallenDistance = 0f;

        while (fallenDistance < fallDistance)
        {
            float movement =
                fallSpeed *
                Time.deltaTime;

            playerObject.transform.position +=
                Vector3.down *
                movement;

            fallenDistance += movement;

            yield return null;
        }

        Debug.Log(
            "PLAYER FINISHED FALLING."
        );

        yield return StartCoroutine(
            ShowDeathScreen()
        );
    }

    private IEnumerator ShowDeathScreen()
    {
        // BLACK SCREEN FADE IN
        if (deathScreen != null)
        {
            float timer = 0f;

            while (timer < blackFadeInTime)
            {
                timer += Time.deltaTime;

                float alpha =
                    Mathf.Clamp01(
                        timer / blackFadeInTime
                    );

                Color color = deathScreen.color;
                color.a = alpha;
                deathScreen.color = color;

                yield return null;
            }

            Color finalColor = deathScreen.color;
            finalColor.a = 1f;
            deathScreen.color = finalColor;
        }

        // YOU DIED FADE IN
        if (youDiedText != null)
        {
            float timer = 0f;

            while (timer < youDiedFadeInTime)
            {
                timer += Time.deltaTime;

                float alpha =
                    Mathf.Clamp01(
                        timer / youDiedFadeInTime
                    );

                Color color = youDiedText.color;
                color.a = alpha;
                youDiedText.color = color;

                yield return null;
            }

            Color finalColor = youDiedText.color;
            finalColor.a = 1f;
            youDiedText.color = finalColor;
        }

        yield return new WaitForSeconds(
            youDiedStayTime
        );

        // YOU DIED FADE OUT
        if (youDiedText != null)
        {
            float timer = 0f;

            while (timer < youDiedFadeOutTime)
            {
                timer += Time.deltaTime;

                float alpha =
                    1f -
                    Mathf.Clamp01(
                        timer / youDiedFadeOutTime
                    );

                Color color = youDiedText.color;
                color.a = alpha;
                youDiedText.color = color;

                yield return null;
            }

            Color finalColor = youDiedText.color;
            finalColor.a = 0f;
            youDiedText.color = finalColor;
        }

        // SARCASTIC MESSAGE
        if (sarcasticText != null)
        {
            float timer = 0f;

            while (timer < sarcasticFadeInTime)
            {
                timer += Time.deltaTime;

                float alpha =
                    Mathf.Clamp01(
                        timer / sarcasticFadeInTime
                    );

                Color color = sarcasticText.color;
                color.a = alpha;
                sarcasticText.color = color;

                yield return null;
            }

            Color visibleColor = sarcasticText.color;
            visibleColor.a = 1f;
            sarcasticText.color = visibleColor;

            yield return new WaitForSeconds(
                sarcasticStayTime
            );

            timer = 0f;

            while (timer < sarcasticFadeOutTime)
            {
                timer += Time.deltaTime;

                float alpha =
                    1f -
                    Mathf.Clamp01(
                        timer / sarcasticFadeOutTime
                    );

                Color color = sarcasticText.color;
                color.a = alpha;
                sarcasticText.color = color;

                yield return null;
            }

            Color hiddenColor = sarcasticText.color;
            hiddenColor.a = 0f;
            sarcasticText.color = hiddenColor;
        }

        // CREATOR MESSAGE — TYPEWRITER + SOUND
        if (creatorMessageText != null)
        {
            creatorMessageText.text = "";

            Color textColor = creatorMessageText.color;
            textColor.a = 1f;
            creatorMessageText.color = textColor;

            float characterDelay =
                1f /
                Mathf.Max(
                    1f,
                    creatorCharactersPerSecond
                );

            for (int i = 0; i < creatorMessage.Length; i++)
            {
                creatorMessageText.text =
                    creatorMessage.Substring(
                        0,
                        i + 1
                    );

                if (typingAudioSource != null &&
                    typingSound != null &&
                    !char.IsWhiteSpace(
                        creatorMessage[i]
                    ))
                {
                    typingAudioSource.PlayOneShot(
                        typingSound
                    );
                }

                yield return new WaitForSeconds(
                    characterDelay
                );
            }

            yield return new WaitForSeconds(
                creatorStayTime
            );

            // CREATOR MESSAGE FADE OUT
            float timer = 0f;

            while (timer < creatorFadeOutTime)
            {
                timer += Time.deltaTime;

                float alpha =
                    1f -
                    Mathf.Clamp01(
                        timer / creatorFadeOutTime
                    );

                Color color =
                    creatorMessageText.color;

                color.a = alpha;

                creatorMessageText.color =
                    color;

                yield return null;
            }

            Color hiddenColor =
                creatorMessageText.color;

            hiddenColor.a = 0f;

            creatorMessageText.color =
                hiddenColor;
        }

        Debug.Log(
            "CREATOR MESSAGE FINISHED."
        );

        // Black screen remains.
    }

    private IEnumerator FadeToBlackDuringFall()
    {
        if (deathScreen == null)
            yield break;

        float timer = 0f;
        float fadeTime = 0.8f;

        Color color = deathScreen.color;
        color.a = 0f;
        deathScreen.color = color;

        while (timer < fadeTime)
        {
            timer += Time.deltaTime;

            float alpha =
                Mathf.Clamp01(
                    timer / fadeTime
                );

            color = deathScreen.color;
            color.a = alpha;
            deathScreen.color = color;

            yield return null;
        }

        color = deathScreen.color;
        color.a = 1f;
        deathScreen.color = color;
    }
}