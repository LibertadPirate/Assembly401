using System;
using BitPacking;

// Token: 0x0200180D RID: 6157
public abstract class GClass2990
{
	// Token: 0x0600C1CD RID: 49613 RVA: 0x00540740 File Offset: 0x0053E940
	public static void Serialize(this ISerializer stream, ref GStruct380 current)
	{
		stream.Serialize(ref current.ExamineWeapon);
		stream.Serialize(ref current.BrakeCombo);
		stream.Serialize(ref current.MakeKnifeKick);
		stream.Serialize(ref current.AlternativeKick);
		stream.Serialize(ref current.CompassPacket);
		bool flag = current.Gesture > EInteraction.None;
		stream.Serialize(ref flag);
		if (flag)
		{
			stream.Serialize<EInteraction>(ref current.Gesture);
		}
		stream.Serialize(ref current.EnableInventoryPacket);
		int length = current.HitsForApproval.Length;
		bool flag2 = length > 0;
		stream.Serialize(ref flag2);
		if (flag2)
		{
			stream.SerializeLimitedInt32(ref length, 0, 7, BitPackingTag.HandsChangePacket16);
			bool flag3;
			if (!(flag3 = (stream.StreamMode == EBitStreamMode.Writing)))
			{
				current.HitsForApproval = default(GStruct382<GStruct379>);
			}
			for (int i = 0; i < length; i++)
			{
				GStruct379 item = flag3 ? current.HitsForApproval[i] : default(GStruct379);
				stream.Serialize(ref item);
				if (!flag3)
				{
					current.HitsForApproval.Add(item);
				}
			}
		}
	}

	// Token: 0x040099CA RID: 39370
	[NonSerialized]
	public const int Int_0 = 7;
}
