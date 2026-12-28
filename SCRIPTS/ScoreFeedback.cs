using UnityEngine;
using TMPro;
using System.Collections;

public class ScoreFeedback : MonoBehaviour
{
    [SerializeField] private TMP_Text feedbackText;

    [Header("Voice")]
    [SerializeField] private AudioSource voiceAudio;
    [SerializeField] private AudioClip gainVoice;
    [SerializeField] private AudioClip penaltyVoice;

    [Header("Animation")]
    [SerializeField] private float fadeInTime = 0.25f;
    [SerializeField] private float stayTime = 0.7f;
    [SerializeField] private float fadeOutTime = 0.8f;
    [SerializeField] private float moveUpAmount = 35f;

    private Coroutine currentRoutine;
    private Vector3 originalPosition;

    private void Awake()
    {
        if (feedbackText == null)
            feedbackText = GetComponent<TMP_Text>();

        if (voiceAudio == null)
            voiceAudio = GetComponent<AudioSource>();

        if (feedbackText != null)
            originalPosition = feedbackText.rectTransform.anchoredPosition;
    }

    public void ShowGain(int amount)
    {
        ShowText("GAIN +" + amount);
        PlayVoice(gainVoice);
    }

    public void ShowPenalty(int amount)
    {
        ShowText("PENALTY -" + amount);
        PlayVoice(penaltyVoice);
    }

    private void PlayVoice(AudioClip clip)
    {
        if (voiceAudio == null || clip == null)
            return;

        voiceAudio.PlayOneShot(clip);
    }

    private void ShowText(string message)
    {
        if (feedbackText == null)
            return;

        // Activate the GameObject BEFORE playing the voice.
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(AnimateFeedback(message));
    }

    private IEnumerator AnimateFeedback(string message)
    {
        RectTransform rect =
            feedbackText.rectTransform;

        feedbackText.text = message;

        rect.anchoredPosition = originalPosition;

        Color textColor = feedbackText.color;
        textColor.a = 0f;
        feedbackText.color = textColor;

        float timer = 0f;

        // FADE IN
        while (timer < fadeInTime)
        {
            timer += Time.deltaTime;

            float progress =
                Mathf.Clamp01(timer / fadeInTime);

            textColor.a = progress;
            feedbackText.color = textColor;

            rect.anchoredPosition =
                originalPosition +
                Vector3.up *
                (moveUpAmount * progress);

            yield return null;
        }

        // STAY
        yield return new WaitForSeconds(stayTime);

        // FADE OUT
        timer = 0f;

        Vector3 fadeOutStart =
            rect.anchoredPosition;

        while (timer < fadeOutTime)
        {
            timer += Time.deltaTime;

            float progress =
                Mathf.Clamp01(timer / fadeOutTime);

            textColor.a = 1f - progress;
            feedbackText.color = textColor;

            rect.anchoredPosition =
                fadeOutStart +
                Vector3.up *
                (moveUpAmount * progress);

            yield return null;
        }

        textColor.a = 0f;
        feedbackText.color = textColor;

        feedbackText.gameObject.SetActive(false);

        rect.anchoredPosition = originalPosition;

        currentRoutine = null;
    }
    public float GetPenaltyVoiceDuration()
{
    if (penaltyVoice == null)
        return 0f;

    return penaltyVoice.length;
}
}