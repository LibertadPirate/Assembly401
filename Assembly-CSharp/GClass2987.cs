using System;

// Token: 0x0200180A RID: 6154
public abstract class GClass2987
{
	// Token: 0x0600C1CA RID: 49610 RVA: 0x001F88D2 File Offset: 0x001F6AD2
	public static void Serialize(this ISerializer stream, ref GStruct376 packet)
	{
		stream.Serialize(ref packet.HideWeapon);
		if (packet.HideWeapon)
		{
			stream.Serialize(ref packet.FastDrop);
			stream.Serialize(ref packet.ItemId, new uint?(1600U));
		}
	}
}
