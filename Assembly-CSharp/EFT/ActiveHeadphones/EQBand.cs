using System;

namespace EFT.ActiveHeadphones
{
	// Token: 0x02001533 RID: 5427
	[Serializable]
	public class EQBand
	{
		// Token: 0x0600AC8A RID: 44170 RVA: 0x001EAA7A File Offset: 0x001E8C7A
		public EQBand()
		{
		}

		// Token: 0x0600AC8B RID: 44171 RVA: 0x001EAAA3 File Offset: 0x001E8CA3
		public EQBand(float frequency, float gain, float q)
		{
			this.Frequency = frequency;
			this.Gain = gain;
			this.Q = q;
		}

		// Token: 0x04008AC3 RID: 35523
		public float Frequency = 200f;

		// Token: 0x04008AC4 RID: 35524
		public float Gain = 1f;

		// Token: 0x04008AC5 RID: 35525
		public float Q = 1f;
	}
}
