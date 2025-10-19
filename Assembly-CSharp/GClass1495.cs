using System;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000E3B RID: 3643
public class GClass1495 : GClass1494
{
	// Token: 0x0600713B RID: 28987 RVA: 0x0044BE3C File Offset: 0x0044A03C
	public GClass1495(AudioSource source, GameObject lampGo, int rolloff) : base(lampGo, rolloff)
	{
		this.AudioSource_0 = source;
		if (!MonoBehaviourSingleton<BetterAudio>.Instantiated)
		{
			Debug.LogError("Lamp Sound Controller not properly initialized, because BetterAudio not exist!");
			return;
		}
		BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
		this.BetterSource_0 = instance.CreateBetterSourceWithParentSettings<SimpleSource>(source, BetterAudio.AudioSourceGroupType.Lamp, true, true);
		this.BetterSource_0.SetRolloff((float)this.Int_1);
		this.BetterSource_0.SetMixerGroup(instance.EnvTechnicalSoundsGroup);
		this.Action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3576>(new Action<GClass3576>(this.method_2));
	}

	// Token: 0x17000FC9 RID: 4041
	// (get) Token: 0x0600713C RID: 28988 RVA: 0x001C3F32 File Offset: 0x001C2132
	public override bool Enabled
	{
		get
		{
			return this.AudioSource_0.gameObject.activeInHierarchy && this.AudioSource_0.enabled;
		}
	}

	// Token: 0x17000FCA RID: 4042
	// (get) Token: 0x0600713D RID: 28989 RVA: 0x001C3F53 File Offset: 0x001C2153
	public override bool IsLoop
	{
		get
		{
			return this.AudioSource_0.loop;
		}
	}

	// Token: 0x17000FCB RID: 4043
	// (get) Token: 0x0600713E RID: 28990 RVA: 0x001C3F60 File Offset: 0x001C2160
	public override bool IsPlaying
	{
		get
		{
			return this.AudioSource_0.isPlaying && this.Enabled;
		}
	}

	// Token: 0x0600713F RID: 28991 RVA: 0x0044BEC0 File Offset: 0x0044A0C0
	public override void SetPitch(int seed, float pitch)
	{
		float pitch2 = 1f + ((float)seed / 1000f - 0.5f) * pitch;
		this.AudioSource_0.pitch = pitch2;
		base.SetPitch(seed, pitch);
	}

	// Token: 0x06007140 RID: 28992 RVA: 0x001C3F77 File Offset: 0x001C2177
	public override void Stop()
	{
		if (this.AudioSource_0 == null)
		{
			return;
		}
		this.method_1();
		this.AudioSource_0.Stop();
		base.Stop();
	}

	// Token: 0x06007141 RID: 28993 RVA: 0x001C3F9F File Offset: 0x001C219F
	public override void ContinuePlay()
	{
		if (!this.Enabled)
		{
			return;
		}
		this.AudioSource_0.Play();
		base.ContinuePlay();
	}

	// Token: 0x06007142 RID: 28994 RVA: 0x001C3FBB File Offset: 0x001C21BB
	public override void Release()
	{
		if (this.BetterSource_0 != null && MonoBehaviourSingleton<BetterAudio>.Instantiated)
		{
			this.BetterSource_0.Release();
		}
		base.Release();
	}

	// Token: 0x06007143 RID: 28995 RVA: 0x0044BEF8 File Offset: 0x0044A0F8
	public override void OnLoopPlay(AudioClip clip, float volume)
	{
		if (this.AudioSource_0.clip == clip && this.IsPlaying)
		{
			return;
		}
		this.AudioSource_0.loop = true;
		this.AudioSource_0.maxDistance = (float)this.Int_1;
		this.AudioSource_0.Play();
	}

	// Token: 0x06007144 RID: 28996 RVA: 0x0044BF4C File Offset: 0x0044A14C
	public void method_1()
	{
		GameWorld instance = Singleton<GameWorld>.Instance;
		AudioSourceCulling audioSourceCulling = (instance != null) ? instance.AudioSourceCulling : null;
		if (audioSourceCulling != null && this.AudioSource_0 != null)
		{
			audioSourceCulling.EnableRestart(this.AudioSource_0.GetInstanceID(), false);
		}
	}

	// Token: 0x06007145 RID: 28997 RVA: 0x001C3FE3 File Offset: 0x001C21E3
	public void method_2(GClass3576 initializedEvent)
	{
		this.method_3();
		this.method_4();
	}

	// Token: 0x06007146 RID: 28998 RVA: 0x001C3FF1 File Offset: 0x001C21F1
	public void method_3()
	{
		if (MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated && SpatialAudioSystem.Initialized)
		{
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.GameObject_0, this.BetterSource_0, EOcclusionTest.ContinuousPropagated, 30000f, this.Vector3_0, true);
		}
	}

	// Token: 0x06007147 RID: 28999 RVA: 0x001C4025 File Offset: 0x001C2225
	public void method_4()
	{
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		this.Action_0 = null;
	}

	// Token: 0x06007148 RID: 29000 RVA: 0x001C403F File Offset: 0x001C223F
	public override void Dispose()
	{
		this.method_4();
		base.Dispose();
	}

	// Token: 0x06007149 RID: 29001 RVA: 0x0044BF94 File Offset: 0x0044A194
	public ~GClass1495()
	{
		this.Release();
		this.method_4();
	}

	// Token: 0x04006233 RID: 25139
	[NonSerialized]
	public AudioSource AudioSource_0;

	// Token: 0x04006234 RID: 25140
	[NonSerialized]
	public BetterSource BetterSource_0;

	// Token: 0x04006235 RID: 25141
	[NonSerialized]
	public Action Action_0;
}
