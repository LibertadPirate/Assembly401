using System;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT;
using EFT.Tripwire;
using UnityEngine;

// Token: 0x0200151E RID: 5406
public class GClass2580 : GInterface268, IDisposable
{
	// Token: 0x0600AC05 RID: 44037 RVA: 0x001EA56C File Offset: 0x001E876C
	public GClass2580(IPlayer player)
	{
		this.Iplayer_0 = player;
		this.Bool_0 = player.IsYourPlayer;
		this.BetterAudio_0 = MonoBehaviourSingleton<BetterAudio>.Instance;
		this.TripwireSoundStorageSO_0 = Singleton<IEasyAssets>.Instance.GetAsset("assets/content/audio/data/soundcontainers/tripwiresoundstorage.bundle", null);
	}

	// Token: 0x0600AC06 RID: 44038 RVA: 0x00501D64 File Offset: 0x004FFF64
	public void PlayInteractionSound(bool hasSpecialItem = false)
	{
		if (this.Iplayer_0 == null || !this.Iplayer_0.HealthController.IsAlive)
		{
			Debug.LogWarning("Dead player can't interact!");
			return;
		}
		IAudioClipContainer defuseLoopSound = this.TripwireSoundStorageSO_0.GetDefuseLoopSound();
		if (!this.method_2(this.Iplayer_0.Position, (float)defuseLoopSound.GetMaxDistance(), 2f))
		{
			return;
		}
		this.BetterSource_0 = this.BetterAudio_0.GetSource(BetterAudio.AudioSourceGroupType.Character, true, true);
		this.BetterSource_0.Loop = true;
		this.BetterSource_0.StartTrackingPosition(this.Iplayer_0.PlayerBones.BodyTransform.Original, default(Vector3));
		this.BetterSource_0.EnableStereo(this.Bool_0);
		this.BetterSource_0.EnabledEQ(!this.Bool_0);
		this.BetterSource_0.Play(defuseLoopSound.GetClip(), null, 1f, defuseLoopSound.GetVolume(), this.Bool_0, false);
		if (!this.Bool_0 && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
		{
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.Iplayer_0, this.BetterSource_0, false);
		}
	}

	// Token: 0x0600AC07 RID: 44039 RVA: 0x00501E84 File Offset: 0x00500084
	public void StopInteractionSound(bool interactionSuccess, bool hasSpecialItem = false)
	{
		if (this.BetterSource_0 == null)
		{
			Debug.LogWarning("Better Source is null, can't handle it on interaction end");
			return;
		}
		this.method_0();
		if (this.Iplayer_0 == null || !this.Iplayer_0.HealthController.IsAlive)
		{
			Debug.LogWarning("Dead player can't interact!");
			this.method_1();
			return;
		}
		if (!interactionSuccess || !hasSpecialItem)
		{
			this.method_1();
			return;
		}
		IAudioClipContainer defuseEndSound = this.TripwireSoundStorageSO_0.GetDefuseEndSound();
		if (!this.method_2(this.Iplayer_0.Position, (float)defuseEndSound.GetMaxDistance(), 2f))
		{
			return;
		}
		AudioClip clip = defuseEndSound.GetClip();
		this.BetterSource_0.Play(clip, null, 1f, defuseEndSound.GetVolume(), this.Bool_0, false);
		this.BetterSource_0.WaitSeconds(clip.length, new Action(this.method_1));
	}

	// Token: 0x0600AC08 RID: 44040 RVA: 0x001EA5A8 File Offset: 0x001E87A8
	public void method_0()
	{
		if (this.BetterSource_0 == null)
		{
			return;
		}
		this.BetterSource_0.source1.clip = null;
		this.BetterSource_0.source1.Stop();
		this.BetterSource_0.Loop = false;
	}

	// Token: 0x0600AC09 RID: 44041 RVA: 0x001EA5E6 File Offset: 0x001E87E6
	public void method_1()
	{
		if (this.BetterSource_0 == null)
		{
			return;
		}
		this.BetterSource_0.StopTrackingPosition();
		this.BetterSource_0.Release();
		this.BetterSource_0 = null;
	}

	// Token: 0x0600AC0A RID: 44042 RVA: 0x001EA614 File Offset: 0x001E8814
	public bool method_2(Vector3 position, float maxDistance, float mult = 1f)
	{
		return this.Bool_0 || CameraClass.Instance.SqrDistance(position) < maxDistance * maxDistance * mult;
	}

	// Token: 0x0600AC0B RID: 44043 RVA: 0x001EA632 File Offset: 0x001E8832
	public void Dispose()
	{
		this.method_0();
		this.method_1();
	}

	// Token: 0x04008A5A RID: 35418
	[NonSerialized]
	public const float Float_0 = 2f;

	// Token: 0x04008A5B RID: 35419
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008A5C RID: 35420
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x04008A5D RID: 35421
	[NonSerialized]
	public BetterAudio BetterAudio_0;

	// Token: 0x04008A5E RID: 35422
	[NonSerialized]
	public TripwireSoundStorageSO TripwireSoundStorageSO_0;

	// Token: 0x04008A5F RID: 35423
	[NonSerialized]
	public BetterSource BetterSource_0;
}
