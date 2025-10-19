using System;
using EFT;

// Token: 0x0200037E RID: 894
public class GClass323 : BaseBrain
{
	// Token: 0x06001D0F RID: 7439 RVA: 0x002E8FB4 File Offset: 0x002E71B4
	public GClass323(BotOwner owner) : base(owner)
	{
		GClass135 layer = new GClass135(owner, 11, true, CoverLevel.Sit, false);
		base.method_0(2, layer, true);
	}

	// Token: 0x06001D10 RID: 7440 RVA: 0x0018A330 File Offset: 0x00188530
	public override string ShortName()
	{
		return "InfectedAssault";
	}

	// Token: 0x06001D11 RID: 7441 RVA: 0x0018A337 File Offset: 0x00188537
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, -1, -1, -1, -1, -1);
	}

	// Token: 0x0400144A RID: 5194
	[NonSerialized]
	public const int Int_0 = 2;
}
