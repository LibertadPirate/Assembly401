using System;

// Token: 0x02001809 RID: 6153
public abstract class GClass2986
{
	// Token: 0x0600C1C9 RID: 49609 RVA: 0x001F88B0 File Offset: 0x001F6AB0
	public static void Serialize(this ISerializer stream, ref GStruct372 packet)
	{
		stream.Serialize(ref packet.EnableInventory);
		if (packet.EnableInventory)
		{
			stream.Serialize(ref packet.InventoryStatus);
		}
	}
}
