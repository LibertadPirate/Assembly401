using System;
using System.Collections;
using System.Collections.Generic;
using CommonAssets.Scripts.Audio;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000B0F RID: 2831
public class GClass1179 : GInterface91, IDisposable
{
	// Token: 0x17000D0C RID: 3340
	// (get) Token: 0x060059F3 RID: 23027 RVA: 0x001B4265 File Offset: 0x001B2465
	public bool IsFading
	{
		get
		{
			return this.Short_0 > 0;
		}
	}

	// Token: 0x060059F4 RID: 23028 RVA: 0x001B4270 File Offset: 0x001B2470
	public GClass1179(MonoBehaviour behaviour, AudioMixer audioMixer)
	{
		this.MonoBehaviour_0 = behaviour;
		this.AudioMixer_0 = audioMixer;
	}

	// Token: 0x060059F5 RID: 23029 RVA: 0x001B4291 File Offset: 0x001B2491
	public void StartFade(string mixerParameter, float targetValue, AnimationCurve fadeCurve, float duration = 0f)
	{
		this.method_0(mixerParameter, targetValue, duration, new Func<float, float>(fadeCurve.Evaluate));
	}

	// Token: 0x060059F6 RID: 23030 RVA: 0x001B42A9 File Offset: 0x001B24A9
	public void StartFade(string mixerParameter, float targetValue, EAudioFadeType fadeType = EAudioFadeType.Linear, float duration = 0f)
	{
		this.method_0(mixerParameter, targetValue, duration, GClass2313.GetEasingFunction(fadeType));
	}

	// Token: 0x060059F7 RID: 23031 RVA: 0x001B42BB File Offset: 0x001B24BB
	public void StopFade()
	{
		this.method_5();
	}

	// Token: 0x060059F8 RID: 23032 RVA: 0x003EDEA4 File Offset: 0x003EC0A4
	public void method_0(string mixerParameter, float targetValue, float duration, Func<float, float> easingFunction)
	{
		Coroutine coroutine;
		if (this.Dictionary_0.TryGetValue(mixerParameter, out coroutine))
		{
			this.method_4(ref coroutine);
		}
		if (duration <= 0f)
		{
			this.method_3(mixerParameter, targetValue);
			return;
		}
		this.Dictionary_0[mixerParameter] = this.MonoBehaviour_0.StartCoroutine(this.method_1(mixerParameter, targetValue, duration, easingFunction));
		this.Short_0 += 1;
	}

	// Token: 0x060059F9 RID: 23033 RVA: 0x001B42C3 File Offset: 0x001B24C3
	public IEnumerator method_1(string mixerParameter, float targetValue, float duration, Func<float, float> easingFunction)
	{
		GClass1179.Class811 @class = new GClass1179.Class811(0);
		@class.gclass1179_0 = this;
		@class.mixerParameter = mixerParameter;
		@class.targetValue = targetValue;
		@class.duration = duration;
		@class.easingFunction = easingFunction;
		return @class;
	}

	// Token: 0x060059FA RID: 23034 RVA: 0x003EDF0C File Offset: 0x003EC10C
	public float method_2(string mixerParameter)
	{
		float result;
		this.AudioMixer_0.GetFloat(mixerParameter, out result);
		return result;
	}

	// Token: 0x060059FB RID: 23035 RVA: 0x001B42EF File Offset: 0x001B24EF
	public void method_3(string mixerParameter, float volume)
	{
		this.AudioMixer_0.SetFloat(mixerParameter, volume);
	}

	// Token: 0x060059FC RID: 23036 RVA: 0x001B42FF File Offset: 0x001B24FF
	public void method_4(ref Coroutine coroutine)
	{
		if (coroutine != null && !(this.MonoBehaviour_0 == null))
		{
			this.MonoBehaviour_0.StopCoroutine(coroutine);
			coroutine = null;
			if (this.Short_0 > 0)
			{
				this.Short_0 -= 1;
			}
			return;
		}
	}

	// Token: 0x060059FD RID: 23037 RVA: 0x003EDF2C File Offset: 0x003EC12C
	public void method_5()
	{
		foreach (KeyValuePair<string, Coroutine> keyValuePair in this.Dictionary_0)
		{
			string text;
			Coroutine coroutine;
			keyValuePair.Deconstruct(out text, out coroutine);
			Coroutine coroutine2 = coroutine;
			this.method_4(ref coroutine2);
		}
		this.Dictionary_0.Clear();
		this.Short_0 = 0;
	}

	// Token: 0x060059FE RID: 23038 RVA: 0x001B433C File Offset: 0x001B253C
	public void Dispose()
	{
		this.method_5();
	}

	// Token: 0x04004FC9 RID: 20425
	[NonSerialized]
	public Dictionary<string, Coroutine> Dictionary_0 = new Dictionary<string, Coroutine>();

	// Token: 0x04004FCA RID: 20426
	[NonSerialized]
	public AudioMixer AudioMixer_0;

	// Token: 0x04004FCB RID: 20427
	[NonSerialized]
	public MonoBehaviour MonoBehaviour_0;

	// Token: 0x04004FCC RID: 20428
	[NonSerialized]
	public short Short_0;
}
