using System;
using Audio.SpatialSystem;
using EFT;
using EFT.EnvironmentEffect;
using UnityEngine;

// Token: 0x02002107 RID: 8455
public class GClass3984
{
	// Token: 0x0601087B RID: 67707 RVA: 0x00630A34 File Offset: 0x0062EC34
	public void Initialize(RocketSettings rocketSettings, Transform ownerTransform)
	{
		this.RocketSettings_0 = rocketSettings;
		this.Transform_0 = ownerTransform;
		this.Release();
		BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
		this.BetterSource_0 = instance.GetSource(BetterAudio.AudioSourceGroupType.Grenades, true, true);
		SpatialAudioSystem instance2 = MonoBehaviourSingleton<SpatialAudioSystem>.Instance;
		if (instance2 != null)
		{
			instance2.ProcessSourceOcclusion(ownerTransform.gameObject, this.BetterSource_0, EOcclusionTest.ContinuousPropagated, 30000f, default(Vector3), false);
		}
	}

	// Token: 0x0601087C RID: 67708 RVA: 0x0022C193 File Offset: 0x0022A393
	public void Release()
	{
		if (MonoBehaviourSingleton<BetterAudio>.Instantiated)
		{
			this.method_0(ref this.BetterSource_0);
		}
	}

	// Token: 0x0601087D RID: 67709 RVA: 0x00630AA0 File Offset: 0x0062ECA0
	public void PlayExplosionSound(Vector3 position)
	{
		if (MonoBehaviourSingleton<BetterAudio>.Instantiated && !(EnvironmentManager.Instance == null) && !(this.BetterSource_0 == null))
		{
			this.BetterSource_0.Position = position;
			EnvironmentType environmentByPos = EnvironmentManager.Instance.GetEnvironmentByPos(position);
			SoundBank explosionSoundBank = this.RocketSettings_0.ExplosionSoundBank;
			float distance = CameraClass.Instance.Distance(position);
			float num = explosionSoundBank.PlayOn(this.BetterSource_0, environmentByPos, distance, explosionSoundBank.RandomVolume, true, true);
			MonoBehaviourSingleton<BetterAudio>.Instance.AddToAudioSourceQueue(this.BetterSource_0, AudioSettings.dspTime + (double)num);
			return;
		}
	}

	// Token: 0x0601087E RID: 67710 RVA: 0x0022C1A8 File Offset: 0x0022A3A8
	public void method_0(ref BetterSource source)
	{
		if (source == null)
		{
			return;
		}
		source.Stop(0f);
		source.Release();
		source = null;
	}

	// Token: 0x0400CB9D RID: 52125
	[NonSerialized]
	public RocketSettings RocketSettings_0;

	// Token: 0x0400CB9E RID: 52126
	[NonSerialized]
	public BetterSource BetterSource_0;

	// Token: 0x0400CB9F RID: 52127
	[NonSerialized]
	public Transform Transform_0;
}
