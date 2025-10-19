using System;
using System.Collections.Generic;
using Audio.SpatialSystem;
using Comfort.Common;
using CommonAssets.Scripts.Audio;
using EFT;
using EFT.EnvironmentEffect;
using UnityEngine;

// Token: 0x02000B57 RID: 2903
public class LocalPlayerStepAudioControllerClass : GInterface95, IDisposable
{
	// Token: 0x06005BB9 RID: 23481 RVA: 0x003F1870 File Offset: 0x003EFA70
	public LocalPlayerStepAudioControllerClass(SurfaceSet surfaceSet, IPlayer player, float minStepVolume = 0.1f, bool useOcclusion = false, ESeasonStatus season = ESeasonStatus.Summer)
	{
		this.method_1(surfaceSet, player, useOcclusion);
		this.Iplayer_0 = player;
		this.Float_2 = minStepVolume;
		if (Singleton<GClass1706>.Instantiated)
		{
			this.Float_3 = Singleton<GClass1706>.Instance.AudioSettings.EnvironmentSettings.GetSeasonSettings(season).StepsVolumeMultiplier;
		}
		EnvironmentManager.Instance.OnPlayerEnvironmentChanged += this.method_0;
	}

	// Token: 0x06005BBA RID: 23482 RVA: 0x001B5783 File Offset: 0x001B3983
	public void method_0(string profileID, EnvironmentType env)
	{
		if (this.Iplayer_0.ProfileId != profileID)
		{
			return;
		}
		if (env == EnvironmentType.Indoor)
		{
			this.method_5();
			return;
		}
		this.InitializeSource(this.Iplayer_0, !this.Iplayer_0.IsYourPlayer);
	}

	// Token: 0x06005BBB RID: 23483 RVA: 0x001B57BE File Offset: 0x001B39BE
	public void method_1(SurfaceSet surfaceSet, IPlayer player, bool useOcclusion)
	{
		this.method_2(surfaceSet);
		this.InitializeSource(player, useOcclusion);
	}

	// Token: 0x06005BBC RID: 23484 RVA: 0x003F18F0 File Offset: 0x003EFAF0
	public void method_2(SurfaceSet surfaceSet)
	{
		if (surfaceSet == null)
		{
			Debug.LogError("Surface set not initialized");
			return;
		}
		this.Dictionary_0 = new Dictionary<EAudioMovementState, SoundBank>
		{
			{
				EAudioMovementState.Run,
				surfaceSet.RunSoundBank
			},
			{
				EAudioMovementState.Sprint,
				surfaceSet.SprintSoundBank
			},
			{
				EAudioMovementState.Stop,
				surfaceSet.StopSoundBank
			},
			{
				EAudioMovementState.Land,
				surfaceSet.LandingSoundBank
			},
			{
				EAudioMovementState.Turn,
				surfaceSet.TurnSoundBank
			},
			{
				EAudioMovementState.Duck,
				surfaceSet.DuckSoundBank
			},
			{
				EAudioMovementState.Prone,
				surfaceSet.ProneSoundBank
			},
			{
				EAudioMovementState.Drop,
				surfaceSet.ProneDropSoundBank
			},
			{
				EAudioMovementState.Jump,
				surfaceSet.JumpSoundBank
			}
		};
	}

	// Token: 0x06005BBD RID: 23485 RVA: 0x003F198C File Offset: 0x003EFB8C
	public virtual void InitializeSource(IPlayer player, bool useOcclusion)
	{
		BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
		this.BetterSource_0 = instance.GetSource(BetterAudio.AudioSourceGroupType.Character, true, true);
		this.BetterSource_0.StartTrackingPosition(player.Transform.Original, default(Vector3));
		this.BetterSource_0.LocalPosition = new Vector3(0f, 0.1f, 0f);
		this.BetterSource_0.EnabledEQ(!player.IsYourPlayer);
		this.BetterSource_0.SetMixerGroup(useOcclusion ? instance.ObservedPlayerMovementMixer : instance.ClientPlayerMovementMixer);
		if (useOcclusion && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
		{
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(player, this.BetterSource_0, false);
		}
		this.Bool_1 = true;
	}

	// Token: 0x06005BBE RID: 23486 RVA: 0x001B57CF File Offset: 0x001B39CF
	public void UpdateSoundRolloff(float rolloff)
	{
		if (this.BetterSource_0 != null)
		{
			this.BetterSource_0.SetRolloff(rolloff);
		}
	}

	// Token: 0x06005BBF RID: 23487 RVA: 0x001B57EB File Offset: 0x001B39EB
	public void UpdateSurface(BaseBallistic.ESurfaceSound surface)
	{
		this.EsurfaceSound_0 = surface;
	}

	// Token: 0x06005BC0 RID: 23488 RVA: 0x001B57F4 File Offset: 0x001B39F4
	public void UpdateUnderRoofStatus(bool isUnderRoof)
	{
		this.Bool_0 = isUnderRoof;
	}

	// Token: 0x06005BC1 RID: 23489 RVA: 0x003F1A40 File Offset: 0x003EFC40
	public virtual void Play(EAudioMovementState movementState, EnvironmentType environment, float distance = 0f, float baseStepVolume = 1f, float blendParameter = 0f, bool stereo = false)
	{
		if (environment == EnvironmentType.Indoor || movementState == EAudioMovementState.None)
		{
			return;
		}
		SoundBank soundBank;
		if (!this.method_4(movementState, out soundBank))
		{
			Debug.LogError(string.Format("Can't find bank for movement state: {0}", movementState));
			return;
		}
		if (this.Bool_0)
		{
			return;
		}
		if (!this.Bool_1)
		{
			this.InitializeSource(this.Iplayer_0, !this.Iplayer_0.IsYourPlayer);
		}
		float volume = this.CalculateFinalVolume(baseStepVolume, soundBank);
		soundBank.Play(this.BetterSource_0, EnvironmentType.Outdoor, distance, volume, blendParameter, stereo, true);
	}

	// Token: 0x06005BC2 RID: 23490 RVA: 0x003F1AC0 File Offset: 0x003EFCC0
	public virtual float CalculateFinalVolume(float baseStepVolume, SoundBank bank)
	{
		float num = this.method_3();
		float num2 = this.Iplayer_0.IsYourPlayer ? 1f : bank.BaseVolume;
		return Mathf.Clamp(baseStepVolume * num * num2, this.Float_2, 1f) * this.Float_3;
	}

	// Token: 0x06005BC3 RID: 23491 RVA: 0x003F1B0C File Offset: 0x003EFD0C
	public float method_3()
	{
		float result = 0f;
		if (!Singleton<BackendConfigSettingsClass>.Instantiated)
		{
			return result;
		}
		return Singleton<GClass1706>.Instance.AudioSettings.EnvironmentSettings.GetMultBySurface(this.EsurfaceSound_0);
	}

	// Token: 0x06005BC4 RID: 23492 RVA: 0x001B57FD File Offset: 0x001B39FD
	public bool method_4(EAudioMovementState movementState, out SoundBank bank)
	{
		return this.Dictionary_0.TryGetValue(movementState, out bank);
	}

	// Token: 0x06005BC5 RID: 23493 RVA: 0x001B580C File Offset: 0x001B3A0C
	public virtual void Dispose()
	{
		if (EnvironmentManager.Instance != null)
		{
			EnvironmentManager.Instance.OnPlayerEnvironmentChanged -= this.method_0;
		}
		this.method_5();
	}

	// Token: 0x06005BC6 RID: 23494 RVA: 0x001B5837 File Offset: 0x001B3A37
	public void method_5()
	{
		if (this.BetterSource_0 != null)
		{
			this.BetterSource_0.Release();
			this.BetterSource_0 = null;
		}
		this.Bool_1 = false;
	}

	// Token: 0x0400510E RID: 20750
	[NonSerialized]
	public const float Float_0 = 0f;

	// Token: 0x0400510F RID: 20751
	[NonSerialized]
	public const float Float_1 = 1f;

	// Token: 0x04005110 RID: 20752
	[NonSerialized]
	public float Float_2;

	// Token: 0x04005111 RID: 20753
	[NonSerialized]
	public float Float_3 = 1f;

	// Token: 0x04005112 RID: 20754
	[NonSerialized]
	public Dictionary<EAudioMovementState, SoundBank> Dictionary_0 = new Dictionary<EAudioMovementState, SoundBank>();

	// Token: 0x04005113 RID: 20755
	[NonSerialized]
	public BetterSource BetterSource_0;

	// Token: 0x04005114 RID: 20756
	[NonSerialized]
	public BaseBallistic.ESurfaceSound EsurfaceSound_0;

	// Token: 0x04005115 RID: 20757
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04005116 RID: 20758
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x04005117 RID: 20759
	[NonSerialized]
	public bool Bool_1;
}
