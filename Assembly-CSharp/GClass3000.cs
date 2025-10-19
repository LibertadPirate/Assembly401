using System;

// Token: 0x02001817 RID: 6167
public abstract class GClass3000
{
	// Token: 0x0600C1DA RID: 49626 RVA: 0x00540E58 File Offset: 0x0053F058
	public static void Serialize(this ISerializer stream, ref GrenadePacketStruct packet)
	{
		stream.Serialize(ref packet.LowThrow);
		stream.Serialize(ref packet.PullRingForLowThrow);
		stream.Serialize(ref packet.ExamineWeapon);
		stream.Serialize(ref packet.PullRingForHighThrow);
		stream.Serialize(ref packet.HighThrow);
		stream.Serialize(ref packet.HideGrenade);
		stream.Serialize(ref packet.Cook);
		stream.Serialize(ref packet.DiscardThrow);
		stream.Serialize(ref packet.PlantTripwire);
		stream.Serialize(ref packet.ChangeFireModeToPlant);
		stream.Serialize(ref packet.ChangeFireModeToIdle);
		stream.Serialize(ref packet.GrenadeThrowData);
		stream.Serialize(ref packet.EnableInventoryPacket);
		stream.Serialize(ref packet.CompassPacket);
		bool flag = packet.Gesture > EInteraction.None;
		stream.Serialize(ref flag);
		if (flag)
		{
			stream.Serialize<EInteraction>(ref packet.Gesture);
		}
	}
}
