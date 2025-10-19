using System;
using EFT;
using EFT.InventoryLogic;
using EFT.UI.Ragfair;

// Token: 0x020012D2 RID: 4818
public class GClass2356 : ISerializer<HandoverRequirement>
{
	// Token: 0x06009BC7 RID: 39879 RVA: 0x001DF595 File Offset: 0x001DD795
	public HandoverRequirement Deserialize()
	{
		return new HandoverRequirement(this._tpl, this.count, this.onlyFunctional, false)
		{
			Level = this.level,
			Side = this.side
		};
	}

	// Token: 0x06009BC8 RID: 39880 RVA: 0x001DF5C7 File Offset: 0x001DD7C7
	public object Serialize(HandoverRequirement t)
	{
		throw new NotImplementedException();
	}

	// Token: 0x04007E24 RID: 32292
	public string _tpl;

	// Token: 0x04007E25 RID: 32293
	public double count;

	// Token: 0x04007E26 RID: 32294
	public int level;

	// Token: 0x04007E27 RID: 32295
	public EDogtagExchangeSide side;

	// Token: 0x04007E28 RID: 32296
	public bool onlyFunctional;
}
