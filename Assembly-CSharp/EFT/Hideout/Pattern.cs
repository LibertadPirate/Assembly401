using System;
using EFT.Utilities;

namespace EFT.Hideout
{
	// Token: 0x0200138F RID: 5007
	[Serializable]
	public class Pattern<T>
	{
		// Token: 0x0600A012 RID: 40978 RVA: 0x001E2700 File Offset: 0x001E0900
		public Pattern()
		{
			this.Probability = 100f;
			this.Delay = new RandomBetweenFloats(0f, 0f);
		}

		// Token: 0x040082D0 RID: 33488
		public T Value;

		// Token: 0x040082D1 RID: 33489
		public float Probability;

		// Token: 0x040082D2 RID: 33490
		public RandomBetweenFloats Delay;
	}
}
