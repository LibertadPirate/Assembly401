using System;
using Audio.AmbientSubsystem.Data;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200123B RID: 4667
	public class Sounds : ScriptableObject
	{
		// Token: 0x06009346 RID: 37702 RVA: 0x004B7268 File Offset: 0x004B5468
		public SurfaceSet GetSurfaceSet(BaseBallistic.ESurfaceSound surfaceSound)
		{
			foreach (SurfaceSet surfaceSet in this.Sets)
			{
				if (surfaceSound == surfaceSet.Surface)
				{
					return surfaceSet;
				}
			}
			return null;
		}

		// Token: 0x06009347 RID: 37703 RVA: 0x001DAB15 File Offset: 0x001D8D15
		public bool TryGetSeasonMovementSet(ESeasonStatus season, out SurfaceSet set)
		{
			return this.SeasonSounds.TryGetContent(season, out set);
		}

		// Token: 0x04007ABA RID: 31418
		public SurfaceSet[] Sets;

		// Token: 0x04007ABB RID: 31419
		public SoundBank Gear;

		// Token: 0x04007ABC RID: 31420
		public SoundBank GearMedium;

		// Token: 0x04007ABD RID: 31421
		public SoundBank GearFast;

		// Token: 0x04007ABE RID: 31422
		public SoundBank GearVault;

		// Token: 0x04007ABF RID: 31423
		public SoundBank GearSprintVault;

		// Token: 0x04007AC0 RID: 31424
		public SoundBank GearClimb;

		// Token: 0x04007AC1 RID: 31425
		public SoundBank BackpackDrop;

		// Token: 0x04007AC2 RID: 31426
		public AudioClip TinnitusSound;

		// Token: 0x04007AC3 RID: 31427
		public AudioClip FractureSound;

		// Token: 0x04007AC4 RID: 31428
		public AudioClip FaceShieldOn;

		// Token: 0x04007AC5 RID: 31429
		public AudioClip FaceShieldOff;

		// Token: 0x04007AC6 RID: 31430
		public AudioClip NightVisionOn;

		// Token: 0x04007AC7 RID: 31431
		public AudioClip NightVisionOff;

		// Token: 0x04007AC8 RID: 31432
		public AudioClip ThermalVisionOn;

		// Token: 0x04007AC9 RID: 31433
		public AudioClip ThermalVisionOff;

		// Token: 0x04007ACA RID: 31434
		public AudioClip PropIn;

		// Token: 0x04007ACB RID: 31435
		public AudioClip PropOut;

		// Token: 0x04007ACC RID: 31436
		public AudioClip SwitchHeadlights;

		// Token: 0x04007ACD RID: 31437
		public SeasonSurfaceSetContainer SeasonSounds;
	}
}
