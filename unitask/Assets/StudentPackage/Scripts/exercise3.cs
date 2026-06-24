using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 연습문제 3: 리소스 병렬 로딩 (초안 / 스켈레톤)
///
/// [구현 목표]
/// - UniTask.WhenAll() 로 3개 리소스(3초/5초/4초) 병렬 로드
/// - 취소 버튼용 CTS 와 타임아웃용 CTS 를 "분리"해서 만들고
///   CancellationTokenSource.CreateLinkedTokenSource 로 합쳐서 전달
/// - Progress.Create<float> 로 개별 진행률 업데이트
/// - try-catch 에서 어느 CTS 가 취소됐는지 확인하여
///   "사용자 취소" 와 "타임아웃" 을 구분
///
/// 아래 // TODO 부분이 과제의 핵심입니다. 구조/배선/정리 코드는 작성되어 있습니다.
/// </summary>
public class exercise3 : MonoBehaviour
{
    [Header("UI 참조")]
    [SerializeField] private Button loadButton;   // 리소스 로드
    [SerializeField] private Button cancelButton; // 취소
    [SerializeField] private TMP_Text statusText;

    [Header("개별 진행률 (Slider, Min Value 0 / Max Value 1)")]
    [SerializeField] private Slider[] resourceSliders;   // 길이 3
    [SerializeField] private TMP_Text[] resourceLabels; // 길이 3 (예: "리소스 1: 0%")

    [Header("전체 진행률")]
    [SerializeField] private Slider overallSlider;
    [SerializeField] private TMP_Text overallLabel;

    [Header("설정")]
    [SerializeField] private float[] loadSeconds = { 3f, 5f, 4f };
    [SerializeField] private float timeoutSeconds = 10f;

    private readonly float[] progresses = new float[3];

    // 두 CTS 를 분리 보관
    private CancellationTokenSource userCts;     // 취소 버튼용
    private CancellationTokenSource timeoutCts;  // 타임아웃용
    private CancellationTokenSource linkedCts;   // 위 둘을 합친 것
    private IDisposable timeoutRegistration;     // CancelAfterSlim 이 예약한 타이머(중지용)

    private void Start()
    {
        loadButton.onClick.AddListener(OnLoad);
        cancelButton.onClick.AddListener(OnCancel);
        SetStatus("대기");
    }

    private void OnLoad()
    {
        LoadAll().Forget();
    }

    private void OnCancel()
    {
        // 사용자 취소: 취소 전용 CTS 만 취소 (타임아웃 CTS 와 구분 가능해야 함)
        userCts?.Cancel();
    }

    private async UniTaskVoid LoadAll()
    {
        DisposeTokens();
        ResetProgress();

        // === CTS 구성 ===
        userCts = new CancellationTokenSource();
        timeoutCts = new CancellationTokenSource();
        // TODO: timeoutCts 를 timeoutSeconds 후 자동 취소시키기
        //   힌트: timeoutCts.CancelAfterSlim(TimeSpan.FromSeconds(timeoutSeconds));
        timeoutRegistration = timeoutCts.CancelAfterSlim(TimeSpan.FromSeconds(timeoutSeconds));
        // TODO: userCts.Token 과 timeoutCts.Token 을 합쳐 linkedCts 생성
        //   힌트: linkedCts = CancellationTokenSource.CreateLinkedTokenSource(userCts.Token, timeoutCts.Token);
        linkedCts = CancellationTokenSource.CreateLinkedTokenSource(userCts.Token, timeoutCts.Token);
        CancellationToken token = linkedCts.Token; // (linkedCts 생성 후 유효)

        SetStatus("로딩 중...");
        try
        {
            // === 개별 진행률 Progress 생성 ===
            // TODO: 각 리소스별 IProgress<float> 를 Progress.Create<float> 로 만들고
            //       콜백에서 progresses[i] = p; UpdateResourceUI(i, p); UpdateOverall(); 호출
            // 예) var p0 = Progress.Create<float>(p => { progresses[0] = p; UpdateResourceUI(0, p); UpdateOverall(); });

            var p0 = Progress.Create<float>(p => { progresses[0] = p; UpdateResourceUI(0, p); UpdateOverall(); });
            var p1 = Progress.Create<float>(p => { progresses[1] = p; UpdateResourceUI(1, p); UpdateOverall(); });
            var p2 = Progress.Create<float>(p => { progresses[2] = p; UpdateResourceUI(2, p); UpdateOverall(); });

            // === 병렬 실행 ===
            // TODO: UniTask.WhenAll 로 3개 LoadResource 를 동시에 await
            // 예) await UniTask.WhenAll(
            //         LoadResource(0, loadSeconds[0], p0, token),
            //         LoadResource(1, loadSeconds[1], p1, token),
            //         LoadResource(2, loadSeconds[2], p2, token));

            await UniTask.WhenAll(                                    
                LoadResource(0, loadSeconds[0], p0, token),
                LoadResource(1, loadSeconds[1], p1, token),
                LoadResource(2, loadSeconds[2], p2, token)
            );

            SetStatus("완료");
        }
        catch (OperationCanceledException)
        {
            // === 취소 원인 구분 ===
            // TODO: 어느 CTS 가 취소됐는지 확인하여 메시지 분기
            //   - timeoutCts.IsCancellationRequested  -> "타임아웃"
            //   - userCts.IsCancellationRequested     -> "사용자 취소"
            //   주의: linked 토큰은 둘 중 하나라도 취소되면 같이 취소되므로
            //         반드시 개별 CTS 의 IsCancellationRequested 를 확인할 것

            if (timeoutCts.IsCancellationRequested)
            {
                SetStatus("타임아웃");
            }
            else if (userCts.IsCancellationRequested)
            {
                SetStatus("사용자 취소");
            }

            SetStatus("중단됨");
        }
        finally
        {
            DisposeTokens();
        }
    }

    /// <summary>
    /// 단일 리소스 로드 시뮬레이션. duration 초에 걸쳐 progress 를 0->1 로 보고.
    /// </summary>
    private async UniTask LoadResource(int index, float duration, IProgress<float> progress, CancellationToken token)
    {
        // TODO: 경과시간을 누적하며 progress.Report(t) 호출, 완료 시 1.0 보고
        //   힌트: while 루프 + await UniTask.Yield(PlayerLoopTiming.Update, token)
        //         또는 UniTask.Delay 반복. 취소 시 자동으로 OperationCanceledException 발생.
        float t = 0f;    
        
        while (t < duration)                                      
        {
            t += Time.deltaTime;                                  
            progress.Report(Mathf.Clamp01(t / duration));         
            await UniTask.Yield(PlayerLoopTiming.Update, token);  
        }

        progress.Report(1f);                                      
    }

    // ---- UI 갱신 ----
    private void UpdateResourceUI(int index, float p)
    {
        if (resourceSliders != null && index < resourceSliders.Length && resourceSliders[index] != null)
        {
            resourceSliders[index].value = p;
        }
        if (resourceLabels != null && index < resourceLabels.Length && resourceLabels[index] != null)
        {
            resourceLabels[index].text = $"리소스 {index + 1}: {Mathf.RoundToInt(p * 100)}%";
        }
    }

    private void UpdateOverall()
    {
        float sum = 0f;

        for (int i = 0; i < progresses.Length; i++)
        {
            sum += progresses[i];
        }

        float avg = sum / progresses.Length;

        if (overallSlider != null)
        {
            overallSlider.value = avg;
        }
        if (overallLabel != null)
        {
            overallLabel.text = $"전체: {Mathf.RoundToInt(avg * 100)}%";
        }
    }

    private void ResetProgress()
    {
        for (int i = 0; i < progresses.Length; i++)
        {
            progresses[i] = 0f;
            UpdateResourceUI(i, 0f);
        }
        UpdateOverall();
    }

    private void SetStatus(string text)
    {
        if (statusText != null) statusText.text = text;
    }

    private void DisposeTokens()
    {
        // 예약된 타임아웃 타이머를 먼저 중지해야 Dispose 후 Cancel 호출(ObjectDisposedException) 방지
        timeoutRegistration?.Dispose(); timeoutRegistration = null;

        linkedCts?.Dispose();  linkedCts = null;
        timeoutCts?.Dispose(); timeoutCts = null;
        userCts?.Dispose();    userCts = null;
    }

    private void OnDestroy()
    {
        userCts?.Cancel();
        DisposeTokens();
        loadButton.onClick.RemoveListener(OnLoad);
        cancelButton.onClick.RemoveListener(OnCancel);
    }
}
