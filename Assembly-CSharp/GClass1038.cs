using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020009CF RID: 2511
public abstract class GClass1038
{
	// Token: 0x0600523F RID: 21055 RVA: 0x003D3E70 File Offset: 0x003D2070
	public static TweenerCore<float, float, FloatOptions> DORange(this Light target, float endValue, float duration)
	{
		GClass1038.Class723 @class = new GClass1038.Class723();
		@class.target = target;
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(new DOGetter<float>(@class.method_0), new DOSetter<float>(@class.method_1), endValue, duration);
		tweenerCore.SetTarget(@class.target);
		return tweenerCore;
	}

	// Token: 0x06005240 RID: 21056 RVA: 0x003D3EB8 File Offset: 0x003D20B8
	public static Tween FadeSwitchImages(Tween target, Image currentImage, Image newImage, float duration = 0.5f, float startAlpha = 0f, float endAlpha = 1f, bool forced = false)
	{
		if (target != null && target.IsActive())
		{
			target.Complete();
		}
		if (forced)
		{
			duration = 0f;
		}
		Color color = newImage.color;
		newImage.color = new Color(color.r, color.g, color.b, startAlpha);
		newImage.gameObject.SetActive(true);
		return DOTween.Sequence().Append(currentImage.DOFade(startAlpha, duration).From(endAlpha, true)).Join(newImage.DOFade(endAlpha, duration).From(startAlpha, true));
	}

	// Token: 0x02002620 RID: 9760
	[CompilerGenerated]
	public class Class723
	{
		// Token: 0x060118BA RID: 71866 RVA: 0x002368D4 File Offset: 0x00234AD4
		public float method_0()
		{
			return this.target.range;
		}

		// Token: 0x060118BB RID: 71867 RVA: 0x002368E1 File Offset: 0x00234AE1
		public void method_1(float x)
		{
			this.target.range = x;
		}

		// Token: 0x0400DF81 RID: 57217
		public Light target;
	}
}
