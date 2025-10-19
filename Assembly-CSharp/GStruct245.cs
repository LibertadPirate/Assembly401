using System;
using BitPacking;

// Token: 0x02001101 RID: 4353
public struct GStruct245
{
	// Token: 0x0600873F RID: 34623 RVA: 0x0048F480 File Offset: 0x0048D680
	public void Serialize(GInterface131 writer)
	{
		writer.Write(this.Reload);
		if (this.Reload)
		{
			writer.WriteLimitedString(this.MagId, ' ', 'z', BitPackingTag.ReloadMagPacketMagId, new uint?(1600U));
			writer.WriteBytesAndSize(this.LocationDescription ?? new byte[0]);
		}
	}

	// Token: 0x06008740 RID: 34624 RVA: 0x0048F4D8 File Offset: 0x0048D6D8
	public void Deserialize(IDataReader reader)
	{
		this.Reload = reader.ReadBool();
		if (this.Reload)
		{
			this.MagId = reader.ReadLimitedString(' ', 'z', new uint?(1600U));
			this.LocationDescription = reader.ReadBytesAlloc(new uint?(1600U));
		}
	}

	// Token: 0x06008741 RID: 34625 RVA: 0x001D223E File Offset: 0x001D043E
	public static void DeserializeDiffUsing(IDataReader reader, ref GStruct245 reloadMagPacket, GStruct245 reloadMagPacket1)
	{
		reloadMagPacket.Deserialize(reader);
	}

	// Token: 0x06008742 RID: 34626 RVA: 0x001D2247 File Offset: 0x001D0447
	public static void SerializeDiffUsing(GInterface131 writer, GStruct245 reloadMagPacket, GStruct245 reloadMagPacket1)
	{
		reloadMagPacket.Serialize(writer);
	}

	// Token: 0x06008743 RID: 34627 RVA: 0x001D2251 File Offset: 0x001D0451
	public override string ToString()
	{
		return string.Format("Reload: {0}, MagId: {1}, LocationDescription: {2}", this.Reload, this.MagId, this.LocationDescription);
	}

	// Token: 0x04007104 RID: 28932
	public bool Reload;

	// Token: 0x04007105 RID: 28933
	public string MagId;

	// Token: 0x04007106 RID: 28934
	public byte[] LocationDescription;
}
