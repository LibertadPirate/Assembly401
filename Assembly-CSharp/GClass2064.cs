using System;
using System.IO;
using BitPacking;
using EFT;

// Token: 0x0200106B RID: 4203
public abstract class GClass2064
{
	// Token: 0x06008415 RID: 33813 RVA: 0x001CFEF5 File Offset: 0x001CE0F5
	public static void WriteMongoId(this EFTWriterClass writer, MongoID mongoId)
	{
		mongoId.Write(writer);
	}

	// Token: 0x06008416 RID: 33814 RVA: 0x00487750 File Offset: 0x00485950
	public static void WriteNullableMongoId(this EFTWriterClass writer, MongoID? mongoId)
	{
		writer.WriteBool(mongoId != null);
		if (mongoId != null)
		{
			mongoId.GetValueOrDefault().Write(writer);
		}
	}

	// Token: 0x06008417 RID: 33815 RVA: 0x001CFEFF File Offset: 0x001CE0FF
	public static void WriteMongoId(this BinaryWriter writer, MongoID mongoId)
	{
		mongoId.Write(writer);
	}

	// Token: 0x06008418 RID: 33816 RVA: 0x001CFF09 File Offset: 0x001CE109
	public static MongoID ReadMongoId(this EFTReaderClass reader)
	{
		return MongoID.Read(reader);
	}

	// Token: 0x06008419 RID: 33817 RVA: 0x00487784 File Offset: 0x00485984
	public static MongoID? ReadNullableMongoId(this EFTReaderClass reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		return new MongoID?(MongoID.Read(reader));
	}

	// Token: 0x0600841A RID: 33818 RVA: 0x001CFF11 File Offset: 0x001CE111
	public static MongoID ReadMongoId(this BinaryReader reader)
	{
		return MongoID.Read(reader);
	}

	// Token: 0x0600841B RID: 33819 RVA: 0x001CFF19 File Offset: 0x001CE119
	public static void Serialize(this ISerializer stream, ref MongoID mongoID)
	{
		if (stream.StreamMode == EBitStreamMode.Reading)
		{
			mongoID = MongoID.Read(stream);
			return;
		}
		mongoID.Write(stream);
	}
}
