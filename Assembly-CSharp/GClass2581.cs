using System;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.Tripwire;
using UnityEngine;

// Token: 0x02001520 RID: 5408
public class GClass2581 : GInterface269, IDisposable
{
	// Token: 0x0600AC0E RID: 44046 RVA: 0x00501F5C File Offset: 0x0050015C
	public GClass2581(string profileID)
	{
		this.TripwireSoundStorageSO_0 = Singleton<IEasyAssets>.Instance.GetAsset("assets/content/audio/data/soundcontainers/tripwiresoundstorage.bundle", null);
		Player player;
		if (Singleton<GameWorld>.Instance.allAlivePlayersByID.TryGetValue(profileID, out player))
		{
			this.Bool_0 = player.FirstPersonPointOfView;
		}
	}

	// Token: 0x0600AC0F RID: 44047 RVA: 0x00501FA8 File Offset: 0x005001A8
	public void PlayPlantSound(Vector3 startPos)
	{
		float num = 1f;
		Vector3 endPos = startPos + Vector3.down * num;
		BaseBallistic.ESurfaceSound esurfaceSound = BaseBallistic.ESurfaceSound.Concrete;
		RaycastHit raycastHit;
		if (GClass943.GetNearestHit(startPos, endPos, out raycastHit, num, LayerMaskClass.AudioControllerStepLayerMask) && raycastHit.collider != null)
		{
			BallisticCollider component = raycastHit.collider.GetComponent<BallisticCollider>();
			if (component != null)
			{
				esurfaceSound = component.GetSurfaceSound(raycastHit.point);
				this.EsurfaceSound_0 = esurfaceSound;
			}
		}
		IAudioClipContainer clipContainer;
		if (this.TripwireSoundStorageSO_0.TryGetPlantSound(esurfaceSound, out clipContainer))
		{
			this.method_0(clipContainer, startPos, !this.Bool_0);
		}
	}

	// Token: 0x0600AC10 RID: 44048 RVA: 0x00502044 File Offset: 0x00500244
	public void PlayPinSound(Vector3 grenadePos)
	{
		IAudioClipContainer grenadePinSound = this.TripwireSoundStorageSO_0.GetGrenadePinSound();
		this.method_0(grenadePinSound, grenadePos, !this.Bool_0);
	}

	// Token: 0x0600AC11 RID: 44049 RVA: 0x00502070 File Offset: 0x00500270
	public void PlayFuzeSound(Vector3 grenadePos)
	{
		IAudioClipContainer fuzeSound = this.TripwireSoundStorageSO_0.GetFuzeSound();
		float fuzeDelaySeconds = this.TripwireSoundStorageSO_0.FuzeDelaySeconds;
		this.method_1(fuzeSound, grenadePos, fuzeDelaySeconds, !this.Bool_0);
	}

	// Token: 0x0600AC12 RID: 44050 RVA: 0x005020A8 File Offset: 0x005002A8
	public void PlayCollisionSound(Vector3 grenadePos)
	{
		IAudioClipContainer defuseCollisionSound = this.TripwireSoundStorageSO_0.GetDefuseCollisionSound();
		this.method_0(defuseCollisionSound, grenadePos, !this.Bool_0);
	}

	// Token: 0x0600AC13 RID: 44051 RVA: 0x005020D4 File Offset: 0x005002D4
	public void method_0(IAudioClipContainer clipContainer, Vector3 position, bool spatialize = false)
	{
		float distance = CameraClass.Instance.Distance(position);
		BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
		if (instance == null)
		{
			return;
		}
		instance.PlayAtPoint(position, clipContainer.GetClip(), distance, BetterAudio.AudioSourceGroupType.Weaponry, clipContainer.GetMaxDistance(), clipContainer.GetVolume(), this.method_3(), null, spatialize);
	}

	// Token: 0x0600AC14 RID: 44052 RVA: 0x00502124 File Offset: 0x00500324
	public void method_1(IAudioClipContainer clipContainer, Vector3 position, float delay, bool spatialize = false)
	{
		GClass2581.Class2081 @class = new GClass2581.Class2081();
		@class.gclass2581_0 = this;
		@class.betterSource = MonoBehaviourSingleton<BetterAudio>.Instance.GetSource(BetterAudio.AudioSourceGroupType.Weaponry, true, true);
		AudioSource source = @class.betterSource.source1;
		AudioClip clip = clipContainer.GetClip();
		@class.betterSource.Position = position;
		@class.betterSource.SetBaseVolume(clipContainer.GetVolume());
		@class.betterSource.ResetOcclusion();
		@class.betterSource.EnableSpatialization = spatialize;
		source.clip = clip;
		if (this.method_3() != EOcclusionTest.None && !MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
		{
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(@class.betterSource, EOcclusionTest.OneShotPropagation, default(Vector3));
		}
		source.PlayDelayed(delay);
		@class.betterSource.WaitSeconds(delay + clip.length + 0.5f, new Action(@class.method_0));
	}

	// Token: 0x0600AC15 RID: 44053 RVA: 0x001EA640 File Offset: 0x001E8840
	public void method_2(BetterSource source)
	{
		if (source == null)
		{
			return;
		}
		source.Release();
	}

	// Token: 0x0600AC16 RID: 44054 RVA: 0x001EA652 File Offset: 0x001E8852
	public EOcclusionTest method_3()
	{
		if (!this.Bool_0)
		{
			return EOcclusionTest.OneShotPropagation;
		}
		return EOcclusionTest.None;
	}

	// Token: 0x0600AC17 RID: 44055 RVA: 0x001EA65F File Offset: 0x001E885F
	public void Dispose()
	{
	}

	// Token: 0x0600AC18 RID: 44056 RVA: 0x005021F8 File Offset: 0x005003F8
	public ~GClass2581()
	{
		this.Dispose();
	}

	// Token: 0x04008A60 RID: 35424
	[NonSerialized]
	public const float Float_0 = 1f;

	// Token: 0x04008A61 RID: 35425
	[NonSerialized]
	public const float Float_1 = 0.5f;

	// Token: 0x04008A62 RID: 35426
	[NonSerialized]
	public TripwireSoundStorageSO TripwireSoundStorageSO_0;

	// Token: 0x04008A63 RID: 35427
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008A64 RID: 35428
	[NonSerialized]
	public BaseBallistic.ESurfaceSound EsurfaceSound_0;

	// Token: 0x02002ECE RID: 11982
	[CompilerGenerated]
	public class Class2081
	{
		// Token: 0x06013750 RID: 79696 RVA: 0x0024B4D0 File Offset: 0x002496D0
		public void method_0()
		{
			this.gclass2581_0.method_2(this.betterSource);
		}

		// Token: 0x04010331 RID: 66353
		public GClass2581 gclass2581_0;

		// Token: 0x04010332 RID: 66354
		public BetterSource betterSource;
	}
}
