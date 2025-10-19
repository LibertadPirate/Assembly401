using System;
using AnimationEventSystem;
using Audio.SpatialSystem;
using EFT;
using EFT.Vaulting;

// Token: 0x02001606 RID: 5638
public class GClass2682 : GClass2681
{
	// Token: 0x0600B27F RID: 45695 RVA: 0x001EE5D6 File Offset: 0x001EC7D6
	public GClass2682(Sounds sounds, BetterAudio betterAudio, SpatialAudioSystem spatialSystem, IVaultingSoundsEvents vaultingEvents, IVaultingParameters vaultingParams, IPlayer player, EVaultingSoundType vaultingSoundType) : base(sounds, betterAudio, spatialSystem, vaultingEvents, vaultingParams, player, vaultingSoundType)
	{
	}

	// Token: 0x0600B280 RID: 45696 RVA: 0x001EE5E9 File Offset: 0x001EC7E9
	public override float GetDistanceToCamera()
	{
		return 0f;
	}

	// Token: 0x0600B281 RID: 45697 RVA: 0x0051959C File Offset: 0x0051779C
	public override void OnStart(IAnimatorEventParameter eventParameter)
	{
		base.OnStart(eventParameter);
		VaultingSoundSet.VaultingSoundElement vaultingSoundElement;
		if (base.method_3(EVaultingSoundState.Start, this.EsurfaceSound_1, out vaultingSoundElement))
		{
			base.method_5(vaultingSoundElement.SoundBank, vaultingSoundElement.VolumeRange, true);
		}
	}

	// Token: 0x0600B282 RID: 45698 RVA: 0x005195D4 File Offset: 0x005177D4
	public override void OnGrab(IAnimatorEventParameter eventParameter)
	{
		base.OnGrab(eventParameter);
		this.PlayGearSound(true);
		VaultingSoundSet.VaultingSoundElement vaultingSoundElement;
		if (base.method_3(EVaultingSoundState.Grab, this.EsurfaceSound_0, out vaultingSoundElement))
		{
			base.method_5(vaultingSoundElement.SoundBank, vaultingSoundElement.VolumeRange, true);
		}
	}

	// Token: 0x0600B283 RID: 45699 RVA: 0x00519614 File Offset: 0x00517814
	public override void OnSlide(IAnimatorEventParameter eventParameter)
	{
		base.OnSlide(eventParameter);
		VaultingSoundSet.VaultingSoundElement vaultingSoundElement;
		if (base.method_3(EVaultingSoundState.Slide, this.EsurfaceSound_0, out vaultingSoundElement))
		{
			base.method_5(vaultingSoundElement.SoundBank, vaultingSoundElement.VolumeRange, true);
		}
	}

	// Token: 0x0600B284 RID: 45700 RVA: 0x0051964C File Offset: 0x0051784C
	public override void OnEnd(IAnimatorEventParameter eventParameter)
	{
		base.OnEnd(eventParameter);
		this.PlayGearSound(true);
		VaultingSoundSet.VaultingSoundElement vaultingSoundElement;
		if (base.method_3(EVaultingSoundState.End, this.EsurfaceSound_1, out vaultingSoundElement))
		{
			base.method_5(vaultingSoundElement.SoundBank, vaultingSoundElement.VolumeRange, true);
		}
	}
}
