using System;
using System.Collections;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000B3D RID: 2877
public class GClass1186 : GInterface100
{
	// Token: 0x17000D2F RID: 3375
	// (get) Token: 0x06005B2A RID: 23338 RVA: 0x001B511D File Offset: 0x001B331D
	// (set) Token: 0x06005B2B RID: 23339 RVA: 0x001B5125 File Offset: 0x001B3325
	public bool IsCrossfadeStarted { get; set; }

	// Token: 0x17000D30 RID: 3376
	// (get) Token: 0x06005B2C RID: 23340 RVA: 0x001B512E File Offset: 0x001B332E
	// (set) Token: 0x06005B2D RID: 23341 RVA: 0x001B5136 File Offset: 0x001B3336
	public AudioSource CurrentSource { get; set; }

	// Token: 0x17000D31 RID: 3377
	// (get) Token: 0x06005B2E RID: 23342 RVA: 0x001B513F File Offset: 0x001B333F
	public AudioSource MixSource
	{
		get
		{
			if (this.CurrentSource.GetHashCode() != this.AudioSource_0.GetHashCode())
			{
				return this.AudioSource_0;
			}
			return this.AudioSource_1;
		}
	}

	// Token: 0x06005B2F RID: 23343 RVA: 0x001B5166 File Offset: 0x001B3366
	public GClass1186(AudioSource sourceA, AudioSource sourceB)
	{
		this.AudioSource_0 = sourceA;
		this.AudioSource_1 = sourceB;
		this.CurrentSource = sourceA;
	}

	// Token: 0x06005B30 RID: 23344 RVA: 0x003EFEEC File Offset: 0x003EE0EC
	public void StartCrossfade(float duration = 1f, float speed = 1f, float startVolume = 1f, float endVolume = 0f, bool startFromRndTime = true, Action callback = null)
	{
		StaticManager instance = StaticManager.Instance;
		if (!this.IsCrossfadeStarted && !(instance == null))
		{
			this.IsCrossfadeStarted = true;
			this.method_1();
			this.Coroutine_0 = instance.StartCoroutine(this.method_0(duration, speed, startVolume, endVolume, startFromRndTime, callback));
			return;
		}
	}

	// Token: 0x06005B31 RID: 23345 RVA: 0x001B5183 File Offset: 0x001B3383
	public IEnumerator method_0(float duration, float speed, float startVolume, float endVolume, bool startFromRndTime = true, Action callback = null)
	{
		GClass1186.Class817 @class = new GClass1186.Class817(0);
		@class.gclass1186_0 = this;
		@class.duration = duration;
		@class.speed = speed;
		@class.startVolume = startVolume;
		@class.endVolume = endVolume;
		@class.startFromRndTime = startFromRndTime;
		@class.callback = callback;
		return @class;
	}

	// Token: 0x06005B32 RID: 23346 RVA: 0x001B51BF File Offset: 0x001B33BF
	public void Stop()
	{
		this.method_1();
		this.IsCrossfadeStarted = false;
	}

	// Token: 0x06005B33 RID: 23347 RVA: 0x003EFF3C File Offset: 0x003EE13C
	public void method_1()
	{
		StaticManager instance = StaticManager.Instance;
		if (this.Coroutine_0 != null && instance != null)
		{
			instance.StopCoroutine(this.Coroutine_0);
			this.Coroutine_0 = null;
		}
	}

	// Token: 0x0400507B RID: 20603
	[NonSerialized]
	public AudioSource AudioSource_0;

	// Token: 0x0400507C RID: 20604
	[NonSerialized]
	public AudioSource AudioSource_1;

	// Token: 0x0400507D RID: 20605
	[NonSerialized]
	public Coroutine Coroutine_0;

	// Token: 0x0400507E RID: 20606
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400507F RID: 20607
	[CompilerGenerated]
	[NonSerialized]
	public AudioSource AudioSource_2;
}
