using System;
using AnimationEventSystem;
using Audio.SpatialSystem;
using CommonAssets.Scripts.Audio;
using EFT;
using EFT.EnvironmentEffect;
using EFT.Vaulting;

// Token: 0x02001607 RID: 5639
public class GClass2683 : GClass2681
{
	// Token: 0x0600B285 RID: 45701 RVA: 0x0051968C File Offset: 0x0051788C
	public GClass2683(Sounds sounds, BetterAudio betterAudio, SpatialAudioSystem spatialSystem, IVaultingSoundsEvents vaultingEvents, IVaultingParameters vaultingParams, IPlayer player, EVaultingSoundType vaultingSoundType, GClass1096.GClass1104 audioSettings) : base(sounds, betterAudio, spatialSystem, vaultingEvents, vaultingParams, player, vaultingSoundType)
	{
		this.Gclass1104_0 = audioSettings;
		this.EnvironmentType_0 = EnvironmentManager.Instance.GetPlayerCurrentEnvironmentType(player.ProfileId);
		EnvironmentManager.Instance.OnPlayerEnvironmentChanged += this.method_13;
	}

	// Token: 0x0600B286 RID: 45702 RVA: 0x001EE5F0 File Offset: 0x001EC7F0
	public void method_13(string profileID, EnvironmentType environment)
	{
		if (profileID == this.Iplayer_0.ProfileId)
		{
			this.EnvironmentType_0 = environment;
		}
	}

	// Token: 0x0600B287 RID: 45703 RVA: 0x001EE60C File Offset: 0x001EC80C
	public override float GetDistanceToCamera()
	{
		CameraClass instance = CameraClass.Instance;
		if (instance == null)
		{
			return float.MaxValue;
		}
		return instance.Distance(this.Iplayer_0.Position);
	}

	// Token: 0x0600B288 RID: 45704 RVA: 0x005196E0 File Offset: 0x005178E0
	public override void OnStart(IAnimatorEventParameter eventParameter)
	{
		base.OnStart(eventParameter);
		VaultingSoundSet.VaultingSoundElement vaultingSoundElement;
		if (base.method_3(EVaultingSoundState.Start, this.EsurfaceSound_1, out vaultingSoundElement))
		{
			SoundBank soundBank = vaultingSoundElement.SoundBank;
			this.method_14(EAudioMovementState.VaultGeneric);
			base.method_5(soundBank, vaultingSoundElement.VolumeRange, false);
		}
	}

	// Token: 0x0600B289 RID: 45705 RVA: 0x00519724 File Offset: 0x00517924
	public override void OnGrab(IAnimatorEventParameter eventParameter)
	{
		base.OnGrab(eventParameter);
		this.PlayGearSound(false);
		VaultingSoundSet.VaultingSoundElement vaultingSoundElement;
		if (base.method_3(EVaultingSoundState.Grab, this.EsurfaceSound_0, out vaultingSoundElement))
		{
			SoundBank soundBank = vaultingSoundElement.SoundBank;
			this.method_14(EAudioMovementState.VaultGeneric);
			base.method_5(soundBank, vaultingSoundElement.VolumeRange, false);
		}
	}

	// Token: 0x0600B28A RID: 45706 RVA: 0x00519770 File Offset: 0x00517970
	public override void OnSlide(IAnimatorEventParameter eventParameter)
	{
		base.OnSlide(eventParameter);
		VaultingSoundSet.VaultingSoundElement vaultingSoundElement;
		if (base.method_3(EVaultingSoundState.Slide, this.EsurfaceSound_0, out vaultingSoundElement))
		{
			SoundBank soundBank = vaultingSoundElement.SoundBank;
			this.method_14(EAudioMovementState.VaultGeneric);
			base.method_5(soundBank, vaultingSoundElement.VolumeRange, false);
		}
	}

	// Token: 0x0600B28B RID: 45707 RVA: 0x005197B4 File Offset: 0x005179B4
	public override void OnEnd(IAnimatorEventParameter eventParameter)
	{
		base.OnEnd(eventParameter);
		this.PlayGearSound(false);
		VaultingSoundSet.VaultingSoundElement vaultingSoundElement;
		if (base.method_3(EVaultingSoundState.End, this.EsurfaceSound_1, out vaultingSoundElement))
		{
			SoundBank soundBank = vaultingSoundElement.SoundBank;
			this.method_14(EAudioMovementState.VaultLand);
			base.method_5(soundBank, vaultingSoundElement.VolumeRange, false);
		}
	}

	// Token: 0x0600B28C RID: 45708 RVA: 0x00519800 File Offset: 0x00517A00
	public void method_14(EAudioMovementState movementState)
	{
		float multByMovement = this.Gclass1104_0.GetMultByMovement(movementState);
		float rolloffMultByEnvironment = this.Gclass1104_0.GetRolloffMultByEnvironment(this.EnvironmentType_0);
		float num = this.Gclass1104_0.BaseMaxMovementRolloff * multByMovement * rolloffMultByEnvironment;
		base.method_12((int)num);
	}

	// Token: 0x0600B28D RID: 45709 RVA: 0x001EE62D File Offset: 0x001EC82D
	public override void Unsubscribe()
	{
		if (EnvironmentManager.Instance != null)
		{
			EnvironmentManager.Instance.OnPlayerEnvironmentChanged -= this.method_13;
		}
		base.Unsubscribe();
	}

	// Token: 0x04009002 RID: 36866
	[NonSerialized]
	public GClass1096.GClass1104 Gclass1104_0;

	// Token: 0x04009003 RID: 36867
	[NonSerialized]
	public EnvironmentType EnvironmentType_0;
}
