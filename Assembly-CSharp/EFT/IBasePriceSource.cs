using System;

namespace EFT
{
	// Token: 0x0200127A RID: 4730
	public interface IBasePriceSource
	{
		// Token: 0x06009687 RID: 38535
		double GetBasePrice(MongoID itemId);
	}
}
