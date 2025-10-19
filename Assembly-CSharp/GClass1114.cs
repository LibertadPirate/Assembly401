using System;
using System.Collections.Generic;
using Audio.Data;
using UnityEngine;

// Token: 0x02000A69 RID: 2665
public class GClass1114 : GClass1113
{
	// Token: 0x17000C65 RID: 3173
	// (get) Token: 0x060055BC RID: 21948 RVA: 0x001B164D File Offset: 0x001AF84D
	public override bool IsPlaying
	{
		get
		{
			return this.BetterSource_0.PlayBackState == BetterSource.EPlayBackState.Playing;
		}
	}

	// Token: 0x060055BD RID: 21949 RVA: 0x003DD774 File Offset: 0x003DB974
	public GClass1114(Transform speakerTransform, BetterSource source)
	{
		this.Transform_0 = speakerTransform;
		this.BetterSource_0 = source;
		this.BetterSource_0.SetParent(this.Transform_0, false);
		this.BetterSource_0.SetActive(true);
	}

	// Token: 0x060055BE RID: 21950 RVA: 0x003DD7C8 File Offset: 0x003DB9C8
	public override void OnPlay(SoundBankWithSettings bank, bool stereo = false)
	{
		GClass1114.Struct202 item = new GClass1114.Struct202(bank, stereo);
		this.Queue_0.Enqueue(item);
	}

	// Token: 0x060055BF RID: 21951 RVA: 0x003DD7EC File Offset: 0x003DB9EC
	public override void OnUpdate(float dt)
	{
		if (this.Queue_0.Count == 0)
		{
			return;
		}
		GClass1114.Struct202 @struct = this.Queue_0.Peek();
		if (Time.realtimeSinceStartup < this.Float_1)
		{
			return;
		}
		if (this.BetterSource_0.PlayBackState == BetterSource.EPlayBackState.Playing && @struct.Bank.Importance <= this.Int_0)
		{
			return;
		}
		GClass1114.Struct202 struct2 = this.Queue_0.Dequeue();
		this.Int_0 = struct2.Bank.Importance;
		AudioClip audioClip;
		if (struct2.Bank.TryGetRandomClip(out audioClip, false))
		{
			this.BetterSource_0.source1.transform.rotation = this.Transform_0.rotation;
			this.BetterSource_0.SetRolloff(@struct.Bank.Rolloff);
			this.BetterSource_0.Play(audioClip, null, 1f, struct2.Bank.BaseVolume, struct2.Stereo, false);
			this.Float_1 = Time.realtimeSinceStartup + audioClip.length + 1f;
		}
		if (this.Queue_0.Count == 0)
		{
			this.Int_0 = -1;
		}
	}

	// Token: 0x060055C0 RID: 21952 RVA: 0x001B165D File Offset: 0x001AF85D
	public override void OnStop()
	{
		this.BetterSource_0.Stop(0f);
		this.Int_0 = -1;
	}

	// Token: 0x060055C1 RID: 21953 RVA: 0x001B1676 File Offset: 0x001AF876
	public override void Dispose()
	{
		base.Stop();
		this.Queue_0.Clear();
		this.BetterSource_0.Release();
		base.Dispose();
	}

	// Token: 0x04004B94 RID: 19348
	[NonSerialized]
	public const float Float_0 = 1f;

	// Token: 0x04004B95 RID: 19349
	[NonSerialized]
	public Queue<GClass1114.Struct202> Queue_0 = new Queue<GClass1114.Struct202>();

	// Token: 0x04004B96 RID: 19350
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04004B97 RID: 19351
	[NonSerialized]
	public BetterSource BetterSource_0;

	// Token: 0x04004B98 RID: 19352
	[NonSerialized]
	public float Float_1;

	// Token: 0x04004B99 RID: 19353
	[NonSerialized]
	public int Int_0 = -1;

	// Token: 0x0200268E RID: 9870
	public readonly struct Struct202
	{
		// Token: 0x060119E8 RID: 72168 RVA: 0x002375E2 File Offset: 0x002357E2
		public Struct202(SoundBankWithSettings bank, bool stereo)
		{
			this.Bank = bank;
			this.Stereo = stereo;
		}

		// Token: 0x0400E128 RID: 57640
		public readonly SoundBankWithSettings Bank;

		// Token: 0x0400E129 RID: 57641
		public readonly bool Stereo;
	}
}
