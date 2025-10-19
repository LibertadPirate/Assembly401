using System;
using JsonType;

namespace EFT.ItemGameSounds
{
	// Token: 0x02001524 RID: 5412
	[Serializable]
	public class ItemDropSurfaceSet
	{
		// Token: 0x0600AC27 RID: 44071 RVA: 0x001EA6B1 File Offset: 0x001E88B1
		public SoundBank GetBank(EItemDropSoundType dropSoundType)
		{
			switch (dropSoundType)
			{
			case EItemDropSoundType.Pistol:
				return this.PistolDropSoundBank;
			case EItemDropSoundType.SubMachineGun:
				return this.SubGunDropSoundBank;
			case EItemDropSoundType.Rifle:
				return this.RiffleDropSoundBank;
			default:
				throw new ArgumentOutOfRangeException("dropSoundType", dropSoundType, "There is no associated sound bank for this type, you need to add!");
			}
		}

		// Token: 0x04008A70 RID: 35440
		public BaseBallistic.ESurfaceSound Surface;

		// Token: 0x04008A71 RID: 35441
		public SoundBank PistolDropSoundBank;

		// Token: 0x04008A72 RID: 35442
		public SoundBank RiffleDropSoundBank;

		// Token: 0x04008A73 RID: 35443
		public SoundBank SubGunDropSoundBank;
	}
}
