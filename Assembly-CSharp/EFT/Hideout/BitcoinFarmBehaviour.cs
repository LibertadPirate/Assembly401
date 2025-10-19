using System;

namespace EFT.Hideout
{
	// Token: 0x020013ED RID: 5101
	public class BitcoinFarmBehaviour : GClass2447, GInterface250
	{
		// Token: 0x0600A425 RID: 42021 RVA: 0x001E4EC6 File Offset: 0x001E30C6
		public float GetProductionCoefficient(bool isEnergyOn)
		{
			return (float)(isEnergyOn ? 1 : 0);
		}
	}
}
