using System;
using UnityEngine;

// Token: 0x0200061A RID: 1562
public struct SmokeGrenadeDataPacketStruct
{
	// Token: 0x06003440 RID: 13376 RVA: 0x0033E9A0 File Offset: 0x0033CBA0
	public static SmokeGrenadeDataPacketStruct Read(EFTReaderClass reader)
	{
		return new SmokeGrenadeDataPacketStruct
		{
			Id = reader.ReadString(),
			Position = reader.ReadVector3(),
			Template = reader.ReadString(),
			Time = reader.ReadInt(),
			Orientation = reader.ReadQuaternion(),
			PlatformId = reader.ReadShort()
		};
	}

	// Token: 0x06003441 RID: 13377 RVA: 0x0033EA04 File Offset: 0x0033CC04
	public void Write(EFTWriterClass writer)
	{
		writer.WriteString(this.Id);
		writer.WriteVector3(this.Position);
		writer.WriteString(this.Template);
		writer.WriteInt(this.Time);
		writer.WriteQuaternion(this.Orientation);
		writer.WriteShort(this.PlatformId);
	}

	// Token: 0x0400287A RID: 10362
	public Vector3 Position;

	// Token: 0x0400287B RID: 10363
	public string Id;

	// Token: 0x0400287C RID: 10364
	public string Template;

	// Token: 0x0400287D RID: 10365
	public int Time;

	// Token: 0x0400287E RID: 10366
	public Quaternion Orientation;

	// Token: 0x0400287F RID: 10367
	public short PlatformId;
}
