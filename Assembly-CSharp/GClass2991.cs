using System;

// Token: 0x0200180E RID: 6158
public abstract class GClass2991
{
	// Token: 0x0600C1CE RID: 49614 RVA: 0x00540840 File Offset: 0x0053EA40
	public static void Serialize(this ISerializer stream, ref GStruct391 current)
	{
		stream.Serialize(ref current.ExamineWeapon);
		stream.Serialize(ref current.ToggleAim);
		stream.Serialize(ref current.HideItem);
		stream.Serialize(ref current.IsAiming);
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
