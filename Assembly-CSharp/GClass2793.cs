using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Animations;
using UnityEngine;

// Token: 0x020016E1 RID: 5857
public class GClass2793
{
	// Token: 0x0600B875 RID: 47221 RVA: 0x001F1664 File Offset: 0x001EF864
	public GClass2793(AnimVal values)
	{
		this.Values = values;
	}

	// Token: 0x0600B876 RID: 47222 RVA: 0x001F1673 File Offset: 0x001EF873
	public void SetupParentValues(float parentIntensity, float parentFrequency)
	{
		this.Float_0 = parentIntensity;
		this._frequency = parentFrequency;
	}

	// Token: 0x0600B877 RID: 47223 RVA: 0x0052A500 File Offset: 0x00528700
	public void Initialize(Spring rootRotation, Spring handsPosition, Spring handsRotation, float parentIntensity = 1f, float parentFrequency = 1f, bool isHeadbobbing = false)
	{
		this.Processors = this.Values.Vals.Select(new Func<EFT.Animations.Val, GClass2792>(GClass2793.Class2159.class2159_0.method_0)).ToArray<GClass2792>();
		GClass2792[] processors = this.Processors;
		for (int i = 0; i < processors.Length; i++)
		{
			processors[i].Initialize(rootRotation, handsPosition, handsRotation, isHeadbobbing);
		}
		this._time = this.Values.TimeShift;
		this.SetupParentValues(parentIntensity, parentFrequency);
	}

	// Token: 0x0600B878 RID: 47224 RVA: 0x0052A584 File Offset: 0x00528784
	public void Process(float deltaTime)
	{
		this._time += deltaTime * this._frequency;
		float num = this.Values.Curve.Evaluate(this._time) * this.Float_0;
		if (Mathf.Approximately(num, 0f))
		{
			return;
		}
		GClass2792[] processors = this.Processors;
		for (int i = 0; i < processors.Length; i++)
		{
			processors[i].Process(num);
		}
	}

	// Token: 0x0600B879 RID: 47225 RVA: 0x0052A5F0 File Offset: 0x005287F0
	public void ProcessAtTime(float time, float intensity = 1f)
	{
		float num = this.Values.Curve.Evaluate(time) * intensity;
		if (Mathf.Approximately(num, 0f))
		{
			return;
		}
		GClass2792[] processors = this.Processors;
		for (int i = 0; i < processors.Length; i++)
		{
			processors[i].ProcessRaw(num);
		}
	}

	// Token: 0x0600B87A RID: 47226 RVA: 0x0052A640 File Offset: 0x00528840
	public void ProcessRaw(float deltaTime, float intensity)
	{
		this._time += deltaTime;
		float num = this.Values.Curve.Evaluate(this._time) * intensity;
		if (Mathf.Approximately(num, 0f))
		{
			return;
		}
		GClass2792[] processors = this.Processors;
		for (int i = 0; i < processors.Length; i++)
		{
			processors[i].Process(num);
		}
	}

	// Token: 0x0600B87B RID: 47227 RVA: 0x001F1683 File Offset: 0x001EF883
	public void method_0()
	{
		this._time = 0f;
	}

	// Token: 0x0400944F RID: 37967
	public AnimVal Values;

	// Token: 0x04009450 RID: 37968
	[NonSerialized]
	public float Float_0;

	// Token: 0x04009451 RID: 37969
	public float _frequency;

	// Token: 0x04009452 RID: 37970
	public float _time;

	// Token: 0x04009453 RID: 37971
	public GClass2792[] Processors;

	// Token: 0x02002F42 RID: 12098
	[CompilerGenerated]
	[Serializable]
	public class Class2159
	{
		// Token: 0x06013896 RID: 80022 RVA: 0x0024C21D File Offset: 0x0024A41D
		public GClass2792 method_0(EFT.Animations.Val val)
		{
			return new GClass2792(val);
		}

		// Token: 0x040104E1 RID: 66785
		public static readonly GClass2793.Class2159 class2159_0 = new GClass2793.Class2159();

		// Token: 0x040104E2 RID: 66786
		public static Func<EFT.Animations.Val, GClass2792> func_0;
	}
}
