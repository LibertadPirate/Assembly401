using System;
using EFT.Vaulting;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200123C RID: 4668
	[Serializable]
	public class SurfaceSet
	{
		// Token: 0x17001635 RID: 5685
		// (get) Token: 0x06009349 RID: 37705 RVA: 0x004B729C File Offset: 0x004B549C
		public bool IsFull
		{
			get
			{
				return this.RunSoundBank != null && this.SprintSoundBank != null && this.StopSoundBank != null && this.LandingSoundBank != null && this.TurnSoundBank != null && this.DuckSoundBank != null && this.ProneSoundBank != null && this.ProneDropSoundBank != null && this.JumpSoundBank != null;
			}
		}

		// Token: 0x0600934A RID: 37706 RVA: 0x004B7328 File Offset: 0x004B5528
		public bool TryGetVaultingSoundSet(EVaultingSoundType soundType, out VaultingSoundSet vaultingSet)
		{
			vaultingSet = null;
			switch (soundType)
			{
			case EVaultingSoundType.None:
				return false;
			case EVaultingSoundType.Vault:
				vaultingSet = this.VaultSoundSet;
				break;
			case EVaultingSoundType.SprintVault:
				vaultingSet = this.SprintVaultSoundSet;
				break;
			case EVaultingSoundType.Climb:
				vaultingSet = this.ClimbSoundSet;
				break;
			default:
				Debug.LogError(string.Format("Can't find bank for type: {0}", soundType));
				break;
			}
			return vaultingSet != null;
		}

		// Token: 0x04007ACE RID: 31438
		public BaseBallistic.ESurfaceSound Surface;

		// Token: 0x04007ACF RID: 31439
		public SoundBank RunSoundBank;

		// Token: 0x04007AD0 RID: 31440
		public SoundBank SprintSoundBank;

		// Token: 0x04007AD1 RID: 31441
		public SoundBank StopSoundBank;

		// Token: 0x04007AD2 RID: 31442
		public SoundBank LandingSoundBank;

		// Token: 0x04007AD3 RID: 31443
		public SoundBank TurnSoundBank;

		// Token: 0x04007AD4 RID: 31444
		public SoundBank DuckSoundBank;

		// Token: 0x04007AD5 RID: 31445
		public SoundBank ProneSoundBank;

		// Token: 0x04007AD6 RID: 31446
		public SoundBank ProneDropSoundBank;

		// Token: 0x04007AD7 RID: 31447
		public SoundBank JumpSoundBank;

		// Token: 0x04007AD8 RID: 31448
		[Space]
		[Header("Vaulting Sounds")]
		public VaultingSoundSet VaultSoundSet = new VaultingSoundSet();

		// Token: 0x04007AD9 RID: 31449
		public VaultingSoundSet SprintVaultSoundSet = new VaultingSoundSet();

		// Token: 0x04007ADA RID: 31450
		public VaultingSoundSet ClimbSoundSet = new VaultingSoundSet();
	}
}
