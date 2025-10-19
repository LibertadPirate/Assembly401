using System;
using EFT;

// Token: 0x020011FC RID: 4604
public abstract class GClass2282
{
	// Token: 0x06009079 RID: 36985
	public abstract InteractPacketStruct GetInteractPacket(int objectId, EventObject.EInteraction interaction);

	// Token: 0x0600907A RID: 36986
	public abstract void InteractWithEventObject(Player player, InteractPacketStruct packet);

	// Token: 0x0600907B RID: 36987 RVA: 0x001D8B10 File Offset: 0x001D6D10
	public GClass2282()
	{
	}
}
