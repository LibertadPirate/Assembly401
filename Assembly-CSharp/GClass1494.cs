using System;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000E39 RID: 3641
public class GClass1494 : GInterface145, IDisposable
{
	// Token: 0x06007127 RID: 28967 RVA: 0x001C3EDA File Offset: 0x001C20DA
	public GClass1494(GameObject lampGo, int rolloff)
	{
		this.GameObject_0 = lampGo;
		this.Int_1 = Mathf.Min(20, rolloff);
	}

	// Token: 0x17000FC3 RID: 4035
	// (get) Token: 0x06007128 RID: 28968 RVA: 0x001C3F11 File Offset: 0x001C2111
	public virtual bool Enabled
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000FC4 RID: 4036
	// (get) Token: 0x06007129 RID: 28969 RVA: 0x001C3F14 File Offset: 0x001C2114
	public virtual bool IsPlaying
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000FC5 RID: 4037
	// (get) Token: 0x0600712A RID: 28970 RVA: 0x001C3F17 File Offset: 0x001C2117
	public virtual bool IsLoop
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600712B RID: 28971 RVA: 0x001C3F1A File Offset: 0x001C211A
	public virtual void SetPitch(int seed, float pitch)
	{
	}

	// Token: 0x0600712C RID: 28972 RVA: 0x001C3F1C File Offset: 0x001C211C
	public virtual void Stop()
	{
	}

	// Token: 0x0600712D RID: 28973 RVA: 0x0044BD8C File Offset: 0x00449F8C
	public void Play(AudioClip clip, float volume, bool loop = false)
	{
		if (!this.Enabled || clip == null)
		{
			return;
		}
		Vector3 position = this.GameObject_0.transform.position + this.Vector3_0;
		if (!loop)
		{
			this.method_0(clip, position, volume);
			return;
		}
		this.OnLoopPlay(clip, volume);
	}

	// Token: 0x0600712E RID: 28974 RVA: 0x001C3F1E File Offset: 0x001C211E
	public virtual void ContinuePlay()
	{
	}

	// Token: 0x0600712F RID: 28975 RVA: 0x001C3F20 File Offset: 0x001C2120
	public virtual void Release()
	{
	}

	// Token: 0x06007130 RID: 28976 RVA: 0x001C3F22 File Offset: 0x001C2122
	public virtual void OnLoopPlay(AudioClip clip, float volume)
	{
	}

	// Token: 0x06007131 RID: 28977 RVA: 0x0044BDDC File Offset: 0x00449FDC
	public void method_0(AudioClip clip, Vector3 position, float volume)
	{
		if (!MonoBehaviourSingleton<BetterAudio>.Instantiated)
		{
			return;
		}
		BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
		BetterSource source;
		if (instance.TryPlayAtPoint(out source, position, clip, BetterAudio.AudioSourceGroupType.Impacts, this.Int_1, volume, EOcclusionTest.None, instance.EnvTechnicalSoundsGroup, true, true, true, true) && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
		{
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.GameObject_0, source, EOcclusionTest.OneShotPropagation, 30000f, this.Vector3_0, true);
		}
	}

	// Token: 0x06007132 RID: 28978 RVA: 0x001C3F24 File Offset: 0x001C2124
	public virtual void Dispose()
	{
		this.Stop();
		this.Release();
	}

	// Token: 0x0400622F RID: 25135
	[NonSerialized]
	public const int Int_0 = 20;

	// Token: 0x04006230 RID: 25136
	[NonSerialized]
	public GameObject GameObject_0;

	// Token: 0x04006231 RID: 25137
	[NonSerialized]
	public int Int_1;

	// Token: 0x04006232 RID: 25138
	[NonSerialized]
	public Vector3 Vector3_0 = new Vector3(0f, -0.5f, 0f);
}
