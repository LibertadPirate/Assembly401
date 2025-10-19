using System;
using System.Collections.Generic;
using EFT;
using EFT.Hideout;

// Token: 0x0200218F RID: 8591
public class GClass1637 : GClass1634<HideoutCustomizationOffer>, IDisposable
{
	// Token: 0x06010B1D RID: 68381 RVA: 0x0022D946 File Offset: 0x0022BB46
	public GClass1637(IEnumerable<HideoutCustomizationOffer> offers, string profileId, EPlayerSide profileGroup) : base(profileId, profileGroup, null)
	{
		this.Ienumerable_0 = offers;
	}

	// Token: 0x06010B1E RID: 68382 RVA: 0x0022D958 File Offset: 0x0022BB58
	public override void LoadAll()
	{
		base.AddRange(this.Ienumerable_0);
	}

	// Token: 0x06010B1F RID: 68383 RVA: 0x0022D966 File Offset: 0x0022BB66
	public override void RemoveConditionalsWithoutTemplate()
	{
	}

	// Token: 0x06010B20 RID: 68384 RVA: 0x0022D968 File Offset: 0x0022BB68
	public override void Dispose()
	{
	}

	// Token: 0x0400CCF8 RID: 52472
	[NonSerialized]
	public IEnumerable<HideoutCustomizationOffer> Ienumerable_0;
}
