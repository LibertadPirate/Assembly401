using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

// Token: 0x020006DD RID: 1757
public class GClass873 : ABSTweenPlugin<GStruct56, GStruct56, NoOptions>
{
	// Token: 0x06003A20 RID: 14880 RVA: 0x0019DF90 File Offset: 0x0019C190
	public override void Reset(TweenerCore<GStruct56, GStruct56, NoOptions> t)
	{
	}

	// Token: 0x06003A21 RID: 14881 RVA: 0x00352A70 File Offset: 0x00350C70
	public override void SetFrom(TweenerCore<GStruct56, GStruct56, NoOptions> t, bool isRelative)
	{
		GStruct56 endValue = t.endValue;
		t.endValue = t.getter();
		t.startValue = (isRelative ? (t.endValue + endValue) : endValue);
		t.setter(t.startValue);
	}

	// Token: 0x06003A22 RID: 14882 RVA: 0x0019DF92 File Offset: 0x0019C192
	public override void SetFrom(TweenerCore<GStruct56, GStruct56, NoOptions> t, GStruct56 fromValue, bool setImmediately)
	{
	}

	// Token: 0x06003A23 RID: 14883 RVA: 0x0019DF94 File Offset: 0x0019C194
	public override GStruct56 ConvertToStartValue(TweenerCore<GStruct56, GStruct56, NoOptions> t, GStruct56 value)
	{
		return value;
	}

	// Token: 0x06003A24 RID: 14884 RVA: 0x0019DF97 File Offset: 0x0019C197
	public override void SetRelativeEndValue(TweenerCore<GStruct56, GStruct56, NoOptions> t)
	{
		t.endValue = t.startValue + t.changeValue;
	}

	// Token: 0x06003A25 RID: 14885 RVA: 0x0019DFB0 File Offset: 0x0019C1B0
	public override void SetChangeValue(TweenerCore<GStruct56, GStruct56, NoOptions> t)
	{
		t.changeValue = t.endValue - t.startValue;
	}

	// Token: 0x06003A26 RID: 14886 RVA: 0x0019DFC9 File Offset: 0x0019C1C9
	public override float GetSpeedBasedDuration(NoOptions options, float unitsXSecond, GStruct56 changeValue)
	{
		return unitsXSecond;
	}

	// Token: 0x06003A27 RID: 14887 RVA: 0x00352AC0 File Offset: 0x00350CC0
	public override void EvaluateAndApply(NoOptions options, Tween t, bool isRelative, DOGetter<GStruct56> getter, DOSetter<GStruct56> setter, float elapsed, GStruct56 startValue, GStruct56 changeValue, float duration, bool usingInversePosition, UpdateNotice updateNotice)
	{
		float num = EaseManager.Evaluate(t, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
		startValue.min += changeValue.min * num;
		startValue.max += changeValue.max * num;
		setter(startValue);
	}
}
