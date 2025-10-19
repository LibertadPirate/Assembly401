using System;

namespace EFT.Airdrop
{
	// Token: 0x020015C3 RID: 5571
	[Serializable]
	public class AirdropSurfaceSet
	{
		// Token: 0x17001AFB RID: 6907
		// (get) Token: 0x0600B02B RID: 45099 RVA: 0x001ED35E File Offset: 0x001EB55E
		public bool IsFull
		{
			get
			{
				return this.LandingSoundBank != null;
			}
		}

		// Token: 0x04008EC0 RID: 36544
		public BaseBallistic.ESurfaceSound Surface;

		// Token: 0x04008EC1 RID: 36545
		public SoundBank LandingSoundBank;
	}
}
