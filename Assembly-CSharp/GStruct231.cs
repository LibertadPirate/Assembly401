using System;
using UnityEngine;

// Token: 0x020010F0 RID: 4336
public struct GStruct231
{
	// Token: 0x06008717 RID: 34583 RVA: 0x001D2073 File Offset: 0x001D0273
	public void Serialize(GInterface131 writer)
	{
		writer.Write(this.FrameId);
		writer.Write(this.TimeStamp);
		writer.Write(this.Position);
	}

	// Token: 0x06008718 RID: 34584 RVA: 0x0048DF18 File Offset: 0x0048C118
	public static GStruct231 Deserialize(IDataReader reader)
	{
		return new GStruct231
		{
			FrameId = reader.ReadInt32(),
			TimeStamp = reader.ReadFloat(),
			Position = reader.ReadVector3()
		};
	}

	// Token: 0x040070A0 RID: 28832
	public int FrameId;

	// Token: 0x040070A1 RID: 28833
	public float TimeStamp;

	// Token: 0x040070A2 RID: 28834
	public Vector3 Position;
}
