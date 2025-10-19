using System;
using System.Runtime.CompilerServices;
using BitPacking;
using EFT;
using UnityEngine;

// Token: 0x020010F7 RID: 4343
public struct GStruct235 : GInterface217<GStruct235>
{
	// Token: 0x06008727 RID: 34599 RVA: 0x0048E784 File Offset: 0x0048C984
	public static void Serialize(GInterface131 writer, ref GStruct235? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		GStruct235 valueOrDefault = packet.GetValueOrDefault();
		writer.WriteLimitedInt32(valueOrDefault.ChamberIndex, 0, 10, BitPackingTag.ChamberFireIndex);
		writer.Write((byte)valueOrDefault.AmmoAfterShot);
		writer.Write(valueOrDefault.IsPrimaryActive);
		writer.Write<EShotType>(valueOrDefault.EShotType);
		writer.Write(valueOrDefault.UnderbarrelShot);
		if (valueOrDefault.EShotType == EShotType.RegularShot || valueOrDefault.EShotType == EShotType.JamedShot || valueOrDefault.EShotType == EShotType.SoftSlidedShot || valueOrDefault.EShotType == EShotType.HardSlidedShot || valueOrDefault.EShotType == EShotType.Feed)
		{
			GClass1803.UsualPositionQuantizer.Write(writer, valueOrDefault.ShotPosition);
			GStruct235.Gclass1378_0.Write(writer, valueOrDefault.ShotDirection);
			Vector3 value = valueOrDefault.FireportPosition - valueOrDefault.ShotPosition;
			GStruct235.Gclass1378_1.Write(writer, value);
		}
		if (valueOrDefault.EShotType != EShotType.DryFire)
		{
			writer.WriteLimitedFloat(valueOrDefault.Overheat, 0f, 250f, 0.01f, BitPackingTag.Overheat);
		}
		writer.Serialize(valueOrDefault.Nested, new GClass2084.GDelegate67<GStruct235>(GStruct235.Serialize));
	}

	// Token: 0x06008728 RID: 34600 RVA: 0x0048E8A4 File Offset: 0x0048CAA4
	public static GStruct235? Deserialize(IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		GStruct235 gstruct = default(GStruct235);
		gstruct.ChamberIndex = reader.ReadLimitedInt32(0, 10);
		gstruct.AmmoAfterShot = (int)reader.ReadByte();
		gstruct.IsPrimaryActive = reader.ReadBool();
		gstruct.EShotType = reader.ReadEnum<EShotType>();
		gstruct.UnderbarrelShot = reader.ReadBool();
		if (gstruct.EShotType == EShotType.RegularShot || gstruct.EShotType == EShotType.JamedShot || gstruct.EShotType == EShotType.SoftSlidedShot || gstruct.EShotType == EShotType.HardSlidedShot || gstruct.EShotType == EShotType.Feed)
		{
			GClass1803.UsualPositionQuantizer.Read(reader, out gstruct.ShotPosition);
			GStruct235.Gclass1378_0.Read(reader, out gstruct.ShotDirection);
			Vector3 b;
			GStruct235.Gclass1378_1.Read(reader, out b);
			gstruct.FireportPosition = gstruct.ShotPosition + b;
		}
		if (gstruct.EShotType != EShotType.DryFire)
		{
			gstruct.Overheat = reader.ReadLimitedFloat(0f, 250f, 0.01f);
		}
		gstruct.Nested = reader.Deserialize(new GClass2084.GDelegate68<GStruct235>(GStruct235.Deserialize));
		return new GStruct235?(gstruct);
	}

	// Token: 0x06008729 RID: 34601 RVA: 0x001D213A File Offset: 0x001D033A
	public override string ToString()
	{
		return string.Format("AmmoAfterShot: {0}, EShotType: {1}, Next: {2}", this.AmmoAfterShot, this.EShotType, this.Nested);
	}

	// Token: 0x17001494 RID: 5268
	// (get) Token: 0x0600872A RID: 34602 RVA: 0x001D2162 File Offset: 0x001D0362
	// (set) Token: 0x0600872B RID: 34603 RVA: 0x001D216A File Offset: 0x001D036A
	public GInterface217<GStruct235> Nested { readonly get; set; }

	// Token: 0x040070BF RID: 28863
	[NonSerialized]
	public static GClass1378 Gclass1378_0 = new GClass1378(-1f, 1f, 0.00048828125f, -1f, 1f, 0.00048828125f, -1f, 1f, 0.00048828125f, false);

	// Token: 0x040070C0 RID: 28864
	[NonSerialized]
	public static GClass1378 Gclass1378_1 = new GClass1378(-2f, 2f, 0.00048828125f, -2f, 2f, 0.00048828125f, -2f, 2f, 0.00048828125f, false);

	// Token: 0x040070C1 RID: 28865
	public bool IsPrimaryActive;

	// Token: 0x040070C2 RID: 28866
	public int AmmoAfterShot;

	// Token: 0x040070C3 RID: 28867
	public EShotType EShotType;

	// Token: 0x040070C4 RID: 28868
	public Vector3 ShotPosition;

	// Token: 0x040070C5 RID: 28869
	public Vector3 ShotDirection;

	// Token: 0x040070C6 RID: 28870
	public Vector3 FireportPosition;

	// Token: 0x040070C7 RID: 28871
	public int ChamberIndex;

	// Token: 0x040070C8 RID: 28872
	public float Overheat;

	// Token: 0x040070C9 RID: 28873
	public bool UnderbarrelShot;

	// Token: 0x040070CA RID: 28874
	[CompilerGenerated]
	[NonSerialized]
	public GInterface217<GStruct235> Ginterface217_0;
}
