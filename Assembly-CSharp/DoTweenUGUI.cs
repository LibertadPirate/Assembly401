using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020006DE RID: 1758
public class DoTweenUGUI : MonoBehaviour
{
	// Token: 0x06003A29 RID: 14889 RVA: 0x00352B18 File Offset: 0x00350D18
	public void Start()
	{
		this.dotweenLogo.DOFade(0f, 1.5f).SetAutoKill(false).Pause<TweenerCore<Color, Color, ColorOptions>>();
		this.circleOutline.DOColor(this.method_0(), 1.5f).SetEase(Ease.Linear).Pause<TweenerCore<Color, Color, ColorOptions>>();
		this.circleOutline.DOFillAmount(0f, 1.5f).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo).OnStepComplete(new TweenCallback(this.method_1)).Pause<TweenerCore<float, float, FloatOptions>>();
		this.text.DOText("This text will replace the existing one", 2f, true, ScrambleMode.None, null).SetEase(Ease.Linear).SetAutoKill(false).Pause<TweenerCore<string, string, StringOptions>>();
		this.relativeText.DOText(" - This text will be added to the existing one", 2f, true, ScrambleMode.None, null).SetRelative<TweenerCore<string, string, StringOptions>>().SetEase(Ease.Linear).SetAutoKill(false).Pause<TweenerCore<string, string, StringOptions>>();
		this.scrambledText.DOText("This text will appear from scrambled chars", 2f, true, ScrambleMode.All, null).SetEase(Ease.Linear).SetAutoKill(false).Pause<TweenerCore<string, string, StringOptions>>();
		this.slider.DOValue(1f, 1.5f, false).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo).Pause<TweenerCore<float, float, FloatOptions>>();
	}

	// Token: 0x06003A2A RID: 14890 RVA: 0x0019DFD4 File Offset: 0x0019C1D4
	public void StartTweens()
	{
		DOTween.PlayAll();
	}

	// Token: 0x06003A2B RID: 14891 RVA: 0x0019DFDC File Offset: 0x0019C1DC
	public void RestartTweens()
	{
		DOTween.RestartAll(true);
	}

	// Token: 0x06003A2C RID: 14892 RVA: 0x0019DFE5 File Offset: 0x0019C1E5
	public Color method_0()
	{
		return new Color(UnityEngine.Random.Range(0f, 1f), UnityEngine.Random.Range(0f, 1f), UnityEngine.Random.Range(0f, 1f), 1f);
	}

	// Token: 0x06003A2E RID: 14894 RVA: 0x0019E026 File Offset: 0x0019C226
	[CompilerGenerated]
	public void method_1()
	{
		this.circleOutline.fillClockwise = !this.circleOutline.fillClockwise;
		this.circleOutline.DOColor(this.method_0(), 1.5f).SetEase(Ease.Linear);
	}

	// Token: 0x04002E80 RID: 11904
	public Image dotweenLogo;

	// Token: 0x04002E81 RID: 11905
	public Image circleOutline;

	// Token: 0x04002E82 RID: 11906
	public Text text;

	// Token: 0x04002E83 RID: 11907
	public Text relativeText;

	// Token: 0x04002E84 RID: 11908
	public Text scrambledText;

	// Token: 0x04002E85 RID: 11909
	public Slider slider;
}
