using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 연습문제 1: 타이머 시스템 (초안)
/// - UniTask.Delay() 로 1초마다 시간 감소
/// - CancellationTokenSource 로 타이머 취소 관리 (일시정지 = 취소)
/// - OnDestroy 에서 안전한 리소스 정리
/// </summary>
public class exercise1 : MonoBehaviour
{
    [Header("UI 참조 (Inspector 연결)")]
    [SerializeField] private TMP_Text timerText;   // 00:10 표시
    [SerializeField] private TMP_Text statusText;  // 준비 / 진행 중 / 일시정지 / 완료
    [SerializeField] private Button startButton;   // 시작
    [SerializeField] private Button pauseButton;   // 정지(일시정지)
    [SerializeField] private Button resumeButton;  // 재개
    [SerializeField] private Button resetButton;   // 리셋

    [Header("설정")]
    [SerializeField] private int startSeconds = 10;

    private int remainingSeconds;
    private bool isRunning;
    private CancellationTokenSource timerCts;

    private void Start()
    {
        startButton.onClick.AddListener(OnStart);
        pauseButton.onClick.AddListener(OnPause);
        resumeButton.onClick.AddListener(OnResume);
        resetButton.onClick.AddListener(OnReset);

        ResetTimer();
    }

    private void OnStart()
    {
        if (isRunning)
        {
            return;
        }
        if (remainingSeconds <= 0)
        {
            remainingSeconds = startSeconds;
        }
        RunTimer().Forget();
    }

    // 일시정지: 현재 타이머만 취소하고 remainingSeconds 는 유지
    private void OnPause()
    {
        if (!isRunning)
        {
            return;
        }

        CancelTimer();
        SetStatus("일시정지");
    }

    // 재개: 남은 시간부터 다시 시작
    private void OnResume()
    {
        if (isRunning || remainingSeconds <= 0)
        {
            return;
        }

        RunTimer().Forget();
    }

    // 리셋: 취소 후 초기 시간으로 복귀
    private void OnReset()
    {
        CancelTimer();
        ResetTimer();
    }

    private async UniTaskVoid RunTimer()
    {
        CancelTimer();                              
        timerCts = new CancellationTokenSource();
        CancellationToken token = timerCts.Token;

        isRunning = true;
        SetStatus("진행 중");

        try
        {
            while (remainingSeconds > 0)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(1), cancellationToken: token);
                remainingSeconds--;
                UpdateTimerText();
            }

            isRunning = false;
            SetStatus("완료");
        }
        catch (OperationCanceledException)
        {
            isRunning = false;
        }
    }

    private void CancelTimer()
    {
        isRunning = false;

        if (timerCts != null)
        {
            timerCts.Cancel();
            timerCts.Dispose();
            timerCts = null;
        }
    }

    private void ResetTimer()
    {
        remainingSeconds = startSeconds;
        UpdateTimerText();
        SetStatus("준비");
    }

    private void UpdateTimerText()
    {
        if (timerText == null)
        {
            return;
        }

        int m = remainingSeconds / 60;
        int s = remainingSeconds % 60;

        timerText.text = $"{m:00}:{s:00}";
    }

    private void SetStatus(string text)
    {
        if (statusText != null)
        {
            statusText.text = text;
        }
    }

    private void OnDestroy()
    {
        CancelTimer();

        startButton.onClick.RemoveListener(OnStart);
        pauseButton.onClick.RemoveListener(OnPause);
        resumeButton.onClick.RemoveListener(OnResume);
        resetButton.onClick.RemoveListener(OnReset);
    }
}
