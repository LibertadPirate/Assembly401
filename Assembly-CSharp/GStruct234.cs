using System;
using BitPacking;

// Token: 0x020010F5 RID: 4341
public struct GStruct234
{
	// Token: 0x06008721 RID: 34593 RVA: 0x0048E20C File Offset: 0x0048C40C
	public static void Serialize(ISerializer stream, ref GStruct234 handsChangePacket, GStruct234 prevFrame)
	{
		bool flag = handsChangePacket.Equals(prevFrame);
		stream.Serialize(ref flag);
		if (flag)
		{
			handsChangePacket = prevFrame;
			return;
		}
		stream.Serialize<GStruct234.EOperationType>(ref handsChangePacket.OperationType);
		stream.SerializeLimitedString(ref handsChangePacket.ItemId, ' ', 'z', BitPackingTag.HandsChangePacketItemId, new uint?(1600U));
		int callbackId = (int)handsChangePacket.CallbackId;
		stream.SerializeLimitedInt32(ref callbackId, 0, 2047, BitPackingTag.HandsChangePacket0);
		handsChangePacket.CallbackId = (uint)callbackId;
		if (handsChangePacket.OperationType == GStruct234.EOperationType.CreateMeds)
		{
			bool flag2;
			if (flag2 = (stream.StreamMode == EBitStreamMode.Reading))
			{
				handsChangePacket.MedsBodyParts = default(GStruct382<EBodyPart>);
			}
			int length = handsChangePacket.MedsBodyParts.Length;
			stream.Serialize(ref length);
			for (int i = 0; i < length; i++)
			{
				EBodyPart item = EBodyPart.Head;
				if (!flag2)
				{
					item = handsChangePacket.MedsBodyParts[i];
				}
				stream.Serialize<EBodyPart>(ref item);
				if (flag2)
				{
					handsChangePacket.MedsBodyParts.Add(item);
				}
			}
			stream.Serialize(ref handsChangePacket.MedsAmount);
		}
		stream.SerializeLimitedInt32(ref handsChangePacket.AnimationVariant, -1, 3, BitPackingTag.HandsChangePacket1);
	}

	// Token: 0x06008722 RID: 34594 RVA: 0x0048E30C File Offset: 0x0048C50C
	public bool Equals(GStruct234 other)
	{
		return this.OperationType == other.OperationType && this.CallbackId == other.CallbackId && this.ItemId == other.ItemId && this.MedsBodyParts.Equals(other.MedsBodyParts) && this.MedsAmount.Equals(other.MedsAmount) && this.AnimationVariant == other.AnimationVariant;
	}

	// Token: 0x06008723 RID: 34595 RVA: 0x0048E380 File Offset: 0x0048C580
	public override bool Equals(object obj)
	{
		if (obj is GStruct234)
		{
			GStruct234 other = (GStruct234)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x06008724 RID: 34596 RVA: 0x0048E3A8 File Offset: 0x0048C5A8
	public override int GetHashCode()
	{
		return (int)(((((this.OperationType * (GStruct234.EOperationType)397 ^ (GStruct234.EOperationType)this.CallbackId) * (GStruct234.EOperationType)397 ^ (GStruct234.EOperationType)((this.ItemId != null) ? this.ItemId.GetHashCode() : 0)) * (GStruct234.EOperationType)397 ^ (GStruct234.EOperationType)this.MedsBodyParts.GetHashCode()) * (GStruct234.EOperationType)397 ^ (GStruct234.EOperationType)this.MedsAmount.GetHashCode()) * (GStruct234.EOperationType)397 ^ (GStruct234.EOperationType)this.AnimationVariant);
	}

	// Token: 0x040070B8 RID: 28856
	[NonSerialized]
	public const int Int_0 = 2047;

	// Token: 0x040070B9 RID: 28857
	public GStruct234.EOperationType OperationType;

	// Token: 0x040070BA RID: 28858
	public uint CallbackId;

	// Token: 0x040070BB RID: 28859
	public string ItemId;

	// Token: 0x040070BC RID: 28860
	public GStruct382<EBodyPart> MedsBodyParts;

	// Token: 0x040070BD RID: 28861
	public float MedsAmount;

	// Token: 0x040070BE RID: 28862
	public int AnimationVariant;

	// Token: 0x020029F8 RID: 10744
	public enum EOperationType
	{
		// Token: 0x0400EF37 RID: 61239
		None,
		// Token: 0x0400EF38 RID: 61240
		Drop,
		// Token: 0x0400EF39 RID: 61241
		FastDrop,
		// Token: 0x0400EF3A RID: 61242
		CreateEmptyHands,
		// Token: 0x0400EF3B RID: 61243
		CreateFirearm,
		// Token: 0x0400EF3C RID: 61244
		CreateGrenade,
		// Token: 0x0400EF3D RID: 61245
		CreateMeds,
		// Token: 0x0400EF3E RID: 61246
		CreateKnife,
		// Token: 0x0400EF3F RID: 61247
		CreateQuickGrenadeThrow,
		// Token: 0x0400EF40 RID: 61248
		CreateQuickKnifeKick,
		// Token: 0x0400EF41 RID: 61249
		CreateQuickUseItem,
		// Token: 0x0400EF42 RID: 61250
		CreateUsableItem,
		// Token: 0x0400EF43 RID: 61251
		DropAndCreateEmptyHands,
		// Token: 0x0400EF44 RID: 61252
		DropAndCreateFirearm,
		// Token: 0x0400EF45 RID: 61253
		DropAndCreateGrenade,
		// Token: 0x0400EF46 RID: 61254
		DropAndCreateMeds,
		// Token: 0x0400EF47 RID: 61255
		DropAndCreateKnife,
		// Token: 0x0400EF48 RID: 61256
		DropAndCreateQuickGrenadeThrow,
		// Token: 0x0400EF49 RID: 61257
		DropAndCreateQuickKnifeKick,
		// Token: 0x0400EF4A RID: 61258
		DropAndCreateQuickUseItem,
		// Token: 0x0400EF4B RID: 61259
		DropAndCreateUsableItem
	}
}
