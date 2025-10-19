using System;

// Token: 0x0200180F RID: 6159
public abstract class GClass2992
{
	// Token: 0x0600C1CF RID: 49615 RVA: 0x005408B8 File Offset: 0x0053EAB8
	public static void Serialize(this ISerializer stream, ref GStruct371 current)
	{
		stream.Serialize(ref current.CompassPacket);
		bool flag = current.Gesture > EInteraction.None;
		stream.Serialize(ref flag);
		if (flag)
		{
			stream.Serialize<EInteraction>(ref current.Gesture);
		}
		stream.Serialize(ref current.EnableInventoryPacket);
	}
}
