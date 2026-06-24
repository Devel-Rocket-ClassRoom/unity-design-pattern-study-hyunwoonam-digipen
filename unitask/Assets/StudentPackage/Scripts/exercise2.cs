using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 연습문제 2: UI 애니메이션 시퀀스 (초안 / 스켈레톤)
/// 시퀀스: 페이드 인 -> 오른쪽 이동 -> 확대 -> 회전
///
/// [구현 목표]
/// - 각 단계를 await 로 순차 실행 (UniTask)
/// - "취소" 버튼은 CancellationTokenSource 로 시퀀스 중단
/// - "리셋" 버튼은 박스를 초기 상태로 복귀
///
/// 아래 메서드 본문의 // TODO 부분을 직접 채우는 것이 과제입니다.
/// 구조/배선/정리 코드는 미리 작성되어 있습니다.
/// </summary>
public class exercise2 : MonoBehaviour
{
    [Header("애니메이션 대상")]
    [SerializeField] private RectTransform box;        // "박스"
    [SerializeField] private CanvasGroup boxCanvasGroup; // 페이드용 (box 에 CanvasGroup 추가)

    [Header("UI 참조")]
    [SerializeField] private Button playButton;   // 재생
    [SerializeField] private Button resetButton;  // 리셋
    [SerializeField] private Button cancelButton; // 취소
    [SerializeField] private TMP_Text statusText;

    [Header("애니메이션 설정")]
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float moveDuration = 0.5f;
    [SerializeField] private float scaleDuration = 0.5f;
    [SerializeField] private float rotateDuration = 0.5f;
    [SerializeField] private float moveOffsetX = 300f;   // 오른쪽 이동 거리
    [SerializeField] private float targetScale = 1.5f;   // 확대 배율
    [SerializeField] private float targetAngle = 180f;   // 회전 각도(도)

    // 초기 상태 저장(리셋용)
    private Vector2 initialAnchoredPos;
    private Vector3 initialScale;
    private Quaternion initialRotation;

    private CancellationTokenSource sequenceCts;

    private void Start()
    {
        playButton.onClick.AddListener(OnPlay);
        resetButton.onClick.AddListener(OnReset);
        cancelButton.onClick.AddListener(OnCancel);

        // 초기 상태 캐싱
        initialAnchoredPos = box.anchoredPosition;
        initialScale = box.localScale;
        initialRotation = box.localRotation;

        ResetBox();
    }

    private void OnPlay()
    {
        // TODO: 이미 실행 중이면 무시할지, 재시작할지 정책 결정
        if (sequenceCts != null)
        {
            return;
        }
        PlaySequence().Forget();
    }

    private void OnCancel()
    {
        CancelSequence();
        SetStatus("취소됨");
    }

    private void OnReset()
    {
        CancelSequence();
        ResetBox();
    }

    private async UniTaskVoid PlaySequence()
    {
        CancelSequence();
        sequenceCts = new CancellationTokenSource();
        CancellationToken token = sequenceCts.Token;

        try
        {
            SetStatus("이동 중...");

            // ===== 여기부터 구현 (각 단계는 await 로 순차 실행) =====
            await FadeIn(token);
            await MoveRight(token);
            await ScaleUp(token);
            await Rotate(token);
            // ====================================================

            SetStatus("완료");
        }
        catch (OperationCanceledException)
        {
            // 취소·리셋·파괴로 인한 정상 중단
        }
    }

    // ---- 각 단계: TODO 로 채우기 ----
    // 권장 패턴(예시): 시작값/목표값을 잡고 경과시간 t 를 0->1 로 보간하며
    // 매 프레임 await UniTask.Yield(PlayerLoopTiming.Update, token) 으로 대기.

    private async UniTask FadeIn(CancellationToken token)
    {
        // TODO: boxCanvasGroup.alpha 를 0 -> 1 로 fadeDuration 동안 보간
        float t = 0f;
        float start = boxCanvasGroup.alpha;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;                                   
            boxCanvasGroup.alpha = Mathf.Lerp(start, 1f, t / fadeDuration); 
            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }

        boxCanvasGroup.alpha = 1f;
    }

    private async UniTask MoveRight(CancellationToken token)
    {
        // TODO: box.anchoredPosition 을 현재값 -> 현재값 + (moveOffsetX, 0) 으로 moveDuration 동안 보간
        float t = 0f;
        Vector2 start = box.anchoredPosition;                     
        Vector2 end = start + new Vector2(moveOffsetX, 0f);
        
        while (t < moveDuration)
        {
            t += Time.deltaTime;
            box.anchoredPosition = Vector2.Lerp(start, end, t / moveDuration);
            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }
        box.anchoredPosition = end;
    }

    private async UniTask ScaleUp(CancellationToken token)
    {
        // TODO: box.localScale 을 현재값 -> 현재값 * targetScale 로 scaleDuration 동안 보간
        float t = 0f;
        Vector3 start = box.localScale;                           
        Vector3 end = start * targetScale;
        
        while (t < scaleDuration)
        {
            t += Time.deltaTime;
            box.localScale = Vector3.Lerp(start, end, t / scaleDuration); 
            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }
        box.localScale = end;
    }

    private async UniTask Rotate(CancellationToken token)
    {
        // TODO: box.localRotation 을 현재값 -> 현재값 * Quaternion.Euler(0,0,targetAngle) 로 rotateDuration 동안 보간
        float t = 0f;
        Quaternion start = box.localRotation;                      
        Quaternion end = start * Quaternion.Euler(0f, 0f, targetAngle); 
        while (t < rotateDuration)
        {
            t += Time.deltaTime;
            box.localRotation = Quaternion.Lerp(start, end, t / rotateDuration); 
            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }
        box.localRotation = end;
    }
    // --------------------------------

    private void CancelSequence()
    {
        if (sequenceCts != null)
        {
            sequenceCts.Cancel();
            sequenceCts.Dispose();
            sequenceCts = null;
        }
    }

    private void ResetBox()
    {
        box.anchoredPosition = initialAnchoredPos;
        box.localScale = initialScale;
        box.localRotation = initialRotation;

        if (boxCanvasGroup != null)
        {
            boxCanvasGroup.alpha = 0f;
        }
        SetStatus("대기");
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
        CancelSequence();
        playButton.onClick.RemoveListener(OnPlay);
        resetButton.onClick.RemoveListener(OnReset);
        cancelButton.onClick.RemoveListener(OnCancel);
    }
}
