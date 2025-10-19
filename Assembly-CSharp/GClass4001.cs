using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020015D5 RID: 5589
public abstract class GClass4001 : AbstractPrestigeControllerClass
{
	// Token: 0x0600B0B8 RID: 45240 RVA: 0x001ED9B5 File Offset: 0x001EBBB5
	public GClass4001(Profile profile, InventoryController inventoryController, IBackEndSession session) : base(profile, inventoryController)
	{
		this.IBackEndSession = session;
	}

	// Token: 0x04008F23 RID: 36643
	[NonSerialized]
	public IBackEndSession IBackEndSession;
}
