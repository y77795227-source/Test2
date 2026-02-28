using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

/*
录屏路径：`Assets/Q2/CandyCrush.MP4`

请仔细观察根目录中提供的知名消除游戏 Candy Crush 录屏中，选关界面对话框 Play 按钮的动画效果，请复刻这一效果，使用代码实现或者 Animation 均可，动画包括：
1. 按钮出现
2. 按钮按下
3. 按钮弹起
*/

public class Q2 : MonoBehaviour
{
    [SerializeField]
    private Button button = null;

    private RectTransform btnRect;

    private float scaleTime = 0.2f;
    private float shakeTime = 0.05f;
    private int shakeAngle = 5;

    private Vector2 baseSize = new Vector2(218, 79);
    private Vector2 changeSize = new Vector2(6, -2);
    private float changeTime = 0.03f;
    private float jellyTime = 0.3f;


    private float buttonScale = 0.6f;
    private float bigScale = 1.05f;
    private float smallScale = 0.95f;

    private void InitButton()
    {
        button.transform.localScale = Vector3.one;
        button.transform.rotation = Quaternion.identity;
        button.GetComponent<Image>().color = Color.white;

        btnRect = button.GetComponent<RectTransform>();

        DOTween.KillAll();
    }

    public void OnShowBtnClick()
    {
        InitButton();

        button.transform.localScale = Vector3.zero;

        Sequence totalSequence = DOTween.Sequence();

        totalSequence.Append(button.transform.DOScale(Vector3.one, scaleTime));

        Sequence sequence = DOTween.Sequence();

        sequence.Append(button.transform.DORotate(new Vector3(0, 0, shakeAngle), shakeTime))
            .Append(button.transform.DORotate(new Vector3(0, 0, -shakeAngle), shakeTime))
            .Append(button.transform.DORotate(Vector3.zero, shakeTime / 2));

        sequence.SetLoops(2);

        totalSequence.Join(sequence);

        Sequence sequence2 = DOTween.Sequence();

        sequence2.Append(btnRect.DOSizeDelta(baseSize + changeSize, changeTime))
                .Append(btnRect.DOSizeDelta(baseSize - changeSize, changeTime))
                .Append(btnRect.DOSizeDelta(baseSize, changeTime / 2));

        sequence2.SetLoops(2);

        totalSequence.Append(sequence2);

        totalSequence.Append(JellySequence());
    }

    public void OnTouchDownBtnClick()
    {
        InitButton();

        button.GetComponent<Image>().color = Color.gray;

        Sequence totalSequence = DOTween.Sequence();

        totalSequence.Append(button.transform.DOScale(new Vector3(buttonScale, buttonScale, buttonScale), scaleTime));

        Sequence sequence = DOTween.Sequence();

        sequence.Append(button.transform.DOScale(new Vector3(buttonScale * bigScale, buttonScale * bigScale, buttonScale * bigScale), changeTime))
                .Append(button.transform.DOScale(new Vector3(buttonScale * smallScale, buttonScale * smallScale, buttonScale * smallScale), changeTime))
                .Append(button.transform.DOScale(new Vector3(buttonScale, buttonScale, buttonScale), changeTime / 2));

        sequence.SetLoops(2);

        totalSequence.Append(sequence);

        totalSequence.Append(JellySequence());
    }

    public void OnTouchUpBtnClick()
    {
        InitButton();

        button.transform.localScale = new Vector3(buttonScale, buttonScale, buttonScale);

        Sequence totalSequence = DOTween.Sequence();

        totalSequence.Append(button.transform.DOScale(Vector3.one, scaleTime));

        Sequence sequence = DOTween.Sequence();

        sequence.Append(button.transform.DOScale(new Vector3(bigScale, bigScale, bigScale), changeTime))
                .Append(button.transform.DOScale(new Vector3(smallScale, smallScale, smallScale), changeTime))
                .Append(button.transform.DOScale(Vector3.one, changeTime / 2));

        sequence.SetLoops(2);

        totalSequence.Append(sequence);

        totalSequence.Append(JellySequence());
    }

    public Sequence JellySequence()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(btnRect.DOSizeDelta(baseSize + changeSize, jellyTime))
                .Append(btnRect.DOSizeDelta(baseSize - changeSize, jellyTime))
                .Append(btnRect.DOSizeDelta(baseSize, jellyTime / 2))
                .SetLoops(-1);

        return sequence;
    }
}
