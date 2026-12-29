using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class CountdownController : MonoBehaviour
{
    [SerializeField] private TMP_Text countdownText;
    [SerializeField] private float stepDuration = 1.0f;
    [SerializeField] private float goDuration = 0.8f;

    [Header("カウント中に無効化するコンポーネント（任意）")]
    [SerializeField] private Behaviour[] disableDuringCountdown;

    [Header("カウント完了時のイベント（任意）")]
    [SerializeField] private UnityEvent onCountdownFinished;

    private void Start()
    {
        StartCoroutine(CountdownRoutine());
    }

    private IEnumerator CountdownRoutine()
    {
        SetBehavioursEnabled(false);

        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(true);

            string[] steps = { "3", "2", "1" };
            foreach (string label in steps)
            {
                countdownText.text = label;
                yield return new WaitForSeconds(stepDuration);
            }

            countdownText.text = "GO!";
            yield return new WaitForSeconds(goDuration);

            countdownText.gameObject.SetActive(false);
        }

        SetBehavioursEnabled(true);
        onCountdownFinished?.Invoke();
    }

    private void SetBehavioursEnabled(bool enabled)
    {
        if (disableDuringCountdown == null) return;

        foreach (Behaviour component in disableDuringCountdown)
        {
            if (component != null)
            {
                component.enabled = enabled;
            }
        }
    }
}