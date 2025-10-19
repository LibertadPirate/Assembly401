using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000B0E RID: 2830
public class GClass1178 : IDisposable
{
	// Token: 0x17000D09 RID: 3337
	// (get) Token: 0x060059E6 RID: 23014 RVA: 0x001B4187 File Offset: 0x001B2387
	// (set) Token: 0x060059E7 RID: 23015 RVA: 0x001B418F File Offset: 0x001B238F
	public float Volume { get; set; } = 1f;

	// Token: 0x17000D0A RID: 3338
	// (get) Token: 0x060059E8 RID: 23016 RVA: 0x001B4198 File Offset: 0x001B2398
	// (set) Token: 0x060059E9 RID: 23017 RVA: 0x001B41A0 File Offset: 0x001B23A0
	public float EndVolume { get; set; } = 1f;

	// Token: 0x17000D0B RID: 3339
	// (get) Token: 0x060059EA RID: 23018 RVA: 0x001B41A9 File Offset: 0x001B23A9
	// (set) Token: 0x060059EB RID: 23019 RVA: 0x001B41B1 File Offset: 0x001B23B1
	public float StartVolume { get; set; } = 1f;

	// Token: 0x060059EC RID: 23020 RVA: 0x001B41BA File Offset: 0x001B23BA
	public void Tick(float dt)
	{
		this.Float_4 += dt;
		this.Volume = this.method_0();
	}

	// Token: 0x060059ED RID: 23021 RVA: 0x003EDE28 File Offset: 0x003EC028
	public float method_0()
	{
		if (this.Float_1 > 0f && this.Float_4 < this.Float_1)
		{
			float t = this.Float_4 / this.Float_1;
			return Mathf.Lerp(this.StartVolume, this.EndVolume, t);
		}
		return this.EndVolume;
	}

	// Token: 0x060059EE RID: 23022 RVA: 0x001B41D6 File Offset: 0x001B23D6
	public void FadeTo(float target, float duration)
	{
		this.Float_1 = duration;
		this.Float_4 = 0f;
		this.StartVolume = this.Volume;
		this.EndVolume = target;
		if (duration <= 0f)
		{
			this.Volume = this.EndVolume;
		}
	}

	// Token: 0x060059EF RID: 23023 RVA: 0x001B4211 File Offset: 0x001B2411
	public void Reset()
	{
		this.Volume = 0f;
		this.StartVolume = 0f;
		this.EndVolume = 0f;
	}

	// Token: 0x060059F0 RID: 23024 RVA: 0x001B4234 File Offset: 0x001B2434
	public void Dispose()
	{
		this.Reset();
	}

	// Token: 0x060059F1 RID: 23025 RVA: 0x003EDE78 File Offset: 0x003EC078
	public ~GClass1178()
	{
		this.Dispose();
	}

	// Token: 0x04004FC4 RID: 20420
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04004FC5 RID: 20421
	[NonSerialized]
	public float Float_1;

	// Token: 0x04004FC6 RID: 20422
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x04004FC7 RID: 20423
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;

	// Token: 0x04004FC8 RID: 20424
	[NonSerialized]
	public float Float_4;
}
