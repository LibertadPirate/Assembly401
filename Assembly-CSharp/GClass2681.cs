using System;
using System.Collections.Generic;
using AnimationEventSystem;
using Audio.SpatialSystem;
using EFT;
using EFT.Vaulting;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02001603 RID: 5635
public abstract class GClass2681 : IDisposable
{
	// Token: 0x0600B267 RID: 45671 RVA: 0x005190D4 File Offset: 0x005172D4
	public GClass2681(Sounds sounds, BetterAudio betterAudio, SpatialAudioSystem spatialSystem, IVaultingSoundsEvents vaultingEvents, IVaultingParameters vaultingParams, IPlayer player, EVaultingSoundType vaultingSoundType)
	{
		this.Iplayer_0 = player;
		this.IvaultingSoundsEvents_0 = vaultingEvents;
		this.EvaultingSoundType_0 = vaultingSoundType;
		this.LayerMask_0 = LayerMaskClass.AudioControllerStepLayerMask;
		this.Sounds_0 = sounds;
		this.IvaultingParameters_0 = vaultingParams;
		this.BetterAudio_0 = betterAudio;
		this.SpatialAudioSystem_0 = spatialSystem;
		this.method_0();
	}

	// Token: 0x0600B268 RID: 45672
	public abstract float GetDistanceToCamera();

	// Token: 0x0600B269 RID: 45673 RVA: 0x001EE53F File Offset: 0x001EC73F
	public void SetBaseVolume(float volume)
	{
		this.Float_3 = volume;
	}

	// Token: 0x0600B26A RID: 45674 RVA: 0x001EE548 File Offset: 0x001EC748
	public void method_0()
	{
		this.Subscribe();
		this.method_2();
		this.method_1();
	}

	// Token: 0x0600B26B RID: 45675 RVA: 0x00519144 File Offset: 0x00517344
	public void method_1()
	{
		switch (this.EvaultingSoundType_0)
		{
		case EVaultingSoundType.None:
			return;
		case EVaultingSoundType.Vault:
			this.SoundBank_0 = this.Sounds_0.GearVault;
			return;
		case EVaultingSoundType.SprintVault:
			this.SoundBank_0 = this.Sounds_0.GearSprintVault;
			return;
		case EVaultingSoundType.Climb:
			this.SoundBank_0 = this.Sounds_0.GearClimb;
			return;
		default:
			Debug.LogError(string.Format("can't handle vaulting sound type: {0}", this.EvaultingSoundType_0));
			return;
		}
	}

	// Token: 0x0600B26C RID: 45676 RVA: 0x005191C0 File Offset: 0x005173C0
	public virtual void Subscribe()
	{
		this.IvaultingSoundsEvents_0.OnStartEvent += this.OnStart;
		this.IvaultingSoundsEvents_0.OnGrabEvent += this.OnGrab;
		this.IvaultingSoundsEvents_0.OnSlideEvent += this.OnSlide;
		this.IvaultingSoundsEvents_0.OnEndEvent += this.OnEnd;
	}

	// Token: 0x0600B26D RID: 45677 RVA: 0x00519230 File Offset: 0x00517430
	public virtual void Unsubscribe()
	{
		this.IvaultingSoundsEvents_0.OnStartEvent -= this.OnStart;
		this.IvaultingSoundsEvents_0.OnGrabEvent -= this.OnGrab;
		this.IvaultingSoundsEvents_0.OnSlideEvent -= this.OnSlide;
		this.IvaultingSoundsEvents_0.OnEndEvent -= this.OnEnd;
	}

	// Token: 0x0600B26E RID: 45678 RVA: 0x001EE55C File Offset: 0x001EC75C
	public virtual void OnStart(IAnimatorEventParameter eventParameter)
	{
		this.method_7();
		this.method_8();
	}

	// Token: 0x0600B26F RID: 45679 RVA: 0x001EE56A File Offset: 0x001EC76A
	public virtual void OnGrab(IAnimatorEventParameter eventParameter)
	{
	}

	// Token: 0x0600B270 RID: 45680 RVA: 0x001EE56C File Offset: 0x001EC76C
	public virtual void OnSlide(IAnimatorEventParameter eventParameter)
	{
	}

	// Token: 0x0600B271 RID: 45681 RVA: 0x001EE56E File Offset: 0x001EC76E
	public virtual void OnEnd(IAnimatorEventParameter eventParameter)
	{
		this.method_8();
	}

	// Token: 0x0600B272 RID: 45682 RVA: 0x005192A0 File Offset: 0x005174A0
	public void method_2()
	{
		this.Dictionary_0.Clear();
		foreach (SurfaceSet surfaceSet in this.Sounds_0.Sets)
		{
			this.Dictionary_0[surfaceSet.Surface] = surfaceSet;
		}
	}

	// Token: 0x0600B273 RID: 45683 RVA: 0x005192E8 File Offset: 0x005174E8
	public bool method_3(EVaultingSoundState soundState, BaseBallistic.ESurfaceSound surfaceSound, out VaultingSoundSet.VaultingSoundElement soundElement)
	{
		soundElement = null;
		SurfaceSet surfaceSet;
		VaultingSoundSet vaultingSoundSet;
		return this.method_4(surfaceSound, out surfaceSet) && surfaceSet.TryGetVaultingSoundSet(this.EvaultingSoundType_0, out vaultingSoundSet) && vaultingSoundSet.TryGetSoundElement(soundState, out soundElement);
	}

	// Token: 0x0600B274 RID: 45684 RVA: 0x001EE576 File Offset: 0x001EC776
	public bool method_4(BaseBallistic.ESurfaceSound surface, out SurfaceSet surfaceSet)
	{
		return this.Dictionary_0.TryGetValue(surface, out surfaceSet);
	}

	// Token: 0x0600B275 RID: 45685 RVA: 0x001EE585 File Offset: 0x001EC785
	public virtual void PlayGearSound(bool stereo = true)
	{
		if (this.SoundBank_0 == null)
		{
			return;
		}
		this.method_6(this.SoundBank_0, 0.1f, 1f, stereo);
	}

	// Token: 0x0600B276 RID: 45686 RVA: 0x001EE5AD File Offset: 0x001EC7AD
	public void method_5(SoundBank bank, in VolumeRange volumeRange, bool stereo = true)
	{
		this.method_6(bank, volumeRange.MinVolume, volumeRange.MaxVolume, stereo);
	}

	// Token: 0x0600B277 RID: 45687 RVA: 0x00519320 File Offset: 0x00517520
	public void method_6(SoundBank bank, float minVolume = 0.1f, float maxVolume = 1f, bool stereo = true)
	{
		if (bank == null)
		{
			return;
		}
		float vaultingHeight = this.IvaultingParameters_0.VaultingHeight;
		float volume = Mathf.Lerp(minVolume, maxVolume, vaultingHeight) * this.Float_3 * bank.BaseVolume;
		float distanceToCamera = this.GetDistanceToCamera();
		AudioMixerGroup mixerGroup = stereo ? this.BetterAudio_0.ClientPlayerMovementMixer : this.BetterAudio_0.ObservedPlayerMovementMixer;
		BetterSource betterSource = this.BetterAudio_0.PlayAtPoint(this.Iplayer_0.Position, bank, 3, distanceToCamera, volume, distanceToCamera, EnvironmentType.Outdoor, EOcclusionTest.None, true, true, stereo);
		if (betterSource != null)
		{
			betterSource.SetMixerGroup(mixerGroup);
			betterSource.StartTrackingPosition(this.Iplayer_0.Transform.Original, default(Vector3));
			if (!stereo)
			{
				this.SpatialAudioSystem_0.ProcessSourceOcclusion(this.Iplayer_0, betterSource, false);
			}
		}
	}

	// Token: 0x0600B278 RID: 45688 RVA: 0x005193F0 File Offset: 0x005175F0
	public void method_7()
	{
		Vector3 maxWeightPointPosition = this.IvaultingParameters_0.MaxWeightPointPosition;
		Vector3 vector = new Vector3(maxWeightPointPosition.x, maxWeightPointPosition.y + 0.1f, maxWeightPointPosition.z);
		float maxDistance = Vector3.Distance(vector, maxWeightPointPosition) + 0.5f;
		Vector3 direction = maxWeightPointPosition - vector;
		BaseBallistic.ESurfaceSound esurfaceSound_;
		if (this.method_9(vector, direction, 0.1f, maxDistance, out esurfaceSound_))
		{
			this.EsurfaceSound_0 = esurfaceSound_;
		}
	}

	// Token: 0x0600B279 RID: 45689 RVA: 0x00519458 File Offset: 0x00517658
	public void method_8()
	{
		if (this.Iplayer_0 != null && this.Iplayer_0.HealthController.IsAlive)
		{
			Vector3 vector = this.Iplayer_0.PlayerColliderPointOnCenterAxis(0.5f);
			float num = this.Iplayer_0.CharacterController.height + 0.5f;
			Vector3 endPos = vector + Vector3.down * num;
			BaseBallistic.ESurfaceSound esurfaceSound_;
			if (this.method_10(vector, endPos, num, out esurfaceSound_))
			{
				this.EsurfaceSound_1 = esurfaceSound_;
			}
			return;
		}
	}

	// Token: 0x0600B27A RID: 45690 RVA: 0x005194D0 File Offset: 0x005176D0
	public bool method_9(Vector3 startPos, Vector3 direction, float radius, float maxDistance, out BaseBallistic.ESurfaceSound surface)
	{
		surface = BaseBallistic.ESurfaceSound.Concrete;
		RaycastHit raycastHit;
		return Physics.SphereCast(startPos, radius, direction, out raycastHit, maxDistance, this.LayerMask_0) && this.method_11(raycastHit, out surface);
	}

	// Token: 0x0600B27B RID: 45691 RVA: 0x00519508 File Offset: 0x00517708
	public bool method_10(Vector3 startPos, Vector3 endPos, float maxDistance, out BaseBallistic.ESurfaceSound surface)
	{
		surface = BaseBallistic.ESurfaceSound.Concrete;
		RaycastHit raycastHit;
		return GClass943.GetNearestHit(startPos, endPos, out raycastHit, maxDistance, this.LayerMask_0) && this.method_11(raycastHit, out surface);
	}

	// Token: 0x0600B27C RID: 45692 RVA: 0x0051953C File Offset: 0x0051773C
	public bool method_11(in RaycastHit hit, out BaseBallistic.ESurfaceSound surface)
	{
		surface = BaseBallistic.ESurfaceSound.Concrete;
		RaycastHit raycastHit = hit;
		if (raycastHit.collider == null)
		{
			return false;
		}
		raycastHit = hit;
		BaseBallistic component = raycastHit.collider.GetComponent<BaseBallistic>();
		if (component == null)
		{
			return false;
		}
		BaseBallistic baseBallistic = component;
		raycastHit = hit;
		surface = baseBallistic.GetSurfaceSound(raycastHit.point);
		return true;
	}

	// Token: 0x0600B27D RID: 45693 RVA: 0x001EE5C5 File Offset: 0x001EC7C5
	public void method_12(int rolloff)
	{
		this.Int_0 = rolloff;
	}

	// Token: 0x0600B27E RID: 45694 RVA: 0x001EE5CE File Offset: 0x001EC7CE
	public void Dispose()
	{
		this.Unsubscribe();
	}

	// Token: 0x04008FE6 RID: 36838
	[NonSerialized]
	public const float Float_0 = 0.5f;

	// Token: 0x04008FE7 RID: 36839
	[NonSerialized]
	public const float Float_1 = 0.1f;

	// Token: 0x04008FE8 RID: 36840
	[NonSerialized]
	public const float Float_2 = 0.1f;

	// Token: 0x04008FE9 RID: 36841
	[NonSerialized]
	public IVaultingParameters IvaultingParameters_0;

	// Token: 0x04008FEA RID: 36842
	[NonSerialized]
	public Sounds Sounds_0;

	// Token: 0x04008FEB RID: 36843
	[NonSerialized]
	public BetterAudio BetterAudio_0;

	// Token: 0x04008FEC RID: 36844
	[NonSerialized]
	public SpatialAudioSystem SpatialAudioSystem_0;

	// Token: 0x04008FED RID: 36845
	[NonSerialized]
	public Dictionary<BaseBallistic.ESurfaceSound, SurfaceSet> Dictionary_0 = new Dictionary<BaseBallistic.ESurfaceSound, SurfaceSet>();

	// Token: 0x04008FEE RID: 36846
	[NonSerialized]
	public LayerMask LayerMask_0;

	// Token: 0x04008FEF RID: 36847
	[NonSerialized]
	public int Int_0;

	// Token: 0x04008FF0 RID: 36848
	[NonSerialized]
	public SoundBank SoundBank_0;

	// Token: 0x04008FF1 RID: 36849
	[NonSerialized]
	public float Float_3 = 1f;

	// Token: 0x04008FF2 RID: 36850
	[NonSerialized]
	public EVaultingSoundType EvaultingSoundType_0;

	// Token: 0x04008FF3 RID: 36851
	[NonSerialized]
	public IVaultingSoundsEvents IvaultingSoundsEvents_0;

	// Token: 0x04008FF4 RID: 36852
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x04008FF5 RID: 36853
	[NonSerialized]
	public BaseBallistic.ESurfaceSound EsurfaceSound_0;

	// Token: 0x04008FF6 RID: 36854
	[NonSerialized]
	public BaseBallistic.ESurfaceSound EsurfaceSound_1;
}
