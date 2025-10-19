using System;
using System.Collections;
using UnityEngine;

// Token: 0x020000D2 RID: 210
public abstract class GClass7
{
	// Token: 0x06000576 RID: 1398 RVA: 0x001790F3 File Offset: 0x001772F3
	public static IEnumerator StartBehaviourTimer(this MonoBehaviour monoBehaviour, float delay, Action action)
	{
		return monoBehaviour.StartBehaviourTimer(new float?(delay), false, false, action);
	}

	// Token: 0x06000577 RID: 1399 RVA: 0x00179104 File Offset: 0x00177304
	public static IEnumerator StartBehaviourTimer(this MonoBehaviour monoBehaviour, float? delay, Action action)
	{
		return monoBehaviour.StartBehaviourTimer(delay, false, false, action);
	}

	// Token: 0x06000578 RID: 1400 RVA: 0x00179110 File Offset: 0x00177310
	public static IEnumerator StartBehaviourTimer(this MonoBehaviour monoBehaviour, float delay, bool repeatable, Action action)
	{
		return monoBehaviour.StartBehaviourTimer(new float?(delay), repeatable, false, action);
	}

	// Token: 0x06000579 RID: 1401 RVA: 0x0027DD98 File Offset: 0x0027BF98
	public static IEnumerator StartBehaviourTimer(this MonoBehaviour monoBehaviour, float? delay, bool repeatable, bool ignoreTimeScale, Action action)
	{
		IEnumerator enumerator = monoBehaviour.TimerBehaviourCoroutine(delay, repeatable, ignoreTimeScale, action);
		monoBehaviour.StartCoroutine(enumerator);
		return enumerator;
	}

	// Token: 0x0600057A RID: 1402 RVA: 0x00179121 File Offset: 0x00177321
	public static void StopBehaviourTimer(this MonoBehaviour monoBehaviour, ref IEnumerator timerCoroutine)
	{
		if (timerCoroutine == null)
		{
			return;
		}
		if (monoBehaviour != null)
		{
			monoBehaviour.StopCoroutine(timerCoroutine);
		}
		timerCoroutine = null;
	}

	// Token: 0x0600057B RID: 1403 RVA: 0x0017913C File Offset: 0x0017733C
	public static void TryStopCoroutine(this MonoBehaviour monoBehaviour, ref Coroutine coroutine)
	{
		if (coroutine == null)
		{
			return;
		}
		if (monoBehaviour != null)
		{
			monoBehaviour.StopCoroutine(coroutine);
		}
		coroutine = null;
	}

	// Token: 0x0600057C RID: 1404 RVA: 0x00179157 File Offset: 0x00177357
	public static IEnumerator TimerBehaviourCoroutine(this MonoBehaviour monoBehaviour, float? delay, bool repeatable, bool ignoreTimeScale, Action action)
	{
		GClass7.Class92 @class = new GClass7.Class92(0);
		@class.delay = delay;
		@class.repeatable = repeatable;
		@class.ignoreTimeScale = ignoreTimeScale;
		@class.action = action;
		return @class;
	}

	// Token: 0x0600057D RID: 1405 RVA: 0x0017917C File Offset: 0x0017737C
	public static bool IsNullOrDestroyed(this MonoBehaviour monoBehaviour)
	{
		return monoBehaviour == null || monoBehaviour == null;
	}
}
