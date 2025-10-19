using System;
using UnityEngine;

// Token: 0x020010F2 RID: 4338
public struct GStruct233
{
	// Token: 0x0600871C RID: 34588 RVA: 0x0048E05C File Offset: 0x0048C25C
	public override string ToString()
	{
		return string.Format("HasData: {0}, Id: {1}, TStamp: {2}, [{3}:{4}] [{5:F5}:{6:F5}], ", new object[]
		{
			this.HasData,
			this.ProfileId,
			this.TimeStamp,
			this.PrevFrame.FrameId,
			this.CurrentFrame.FrameId,
			this.PrevFrame.TimeStamp,
			this.CurrentFrame.TimeStamp
		});
	}

	// Token: 0x0600871D RID: 34589 RVA: 0x0048E0F0 File Offset: 0x0048C2F0
	public static void Serialize(GStruct233 info, GInterface131 writer)
	{
		writer.Write(info.HasData);
		if (info.HasData)
		{
			writer.Write(info.ProfileId);
			writer.Write(info.TimeStamp);
			info.PrevFrame.Serialize(writer);
			info.CurrentFrame.Serialize(writer);
			writer.Write(info.InterpolatedPosition);
			writer.Write(info.InterpolatedStomachPosition);
			writer.Write(info.InterpolatedHeadPosition);
			writer.Write(info.Layer0NT);
		}
	}

	// Token: 0x0600871E RID: 34590 RVA: 0x0048E174 File Offset: 0x0048C374
	public static GStruct233 Deserialize(IDataReader reader)
	{
		if (reader.ReadBool())
		{
			return new GStruct233
			{
				HasData = true,
				ProfileId = reader.ReadInt32(),
				TimeStamp = reader.ReadFloat(),
				PrevFrame = GStruct231.Deserialize(reader),
				CurrentFrame = GStruct231.Deserialize(reader),
				InterpolatedPosition = reader.ReadVector3(),
				InterpolatedStomachPosition = reader.ReadVector3(),
				InterpolatedHeadPosition = reader.ReadVector3(),
				Layer0NT = reader.ReadFloat()
			};
		}
		return default(GStruct233);
	}

	// Token: 0x040070A6 RID: 28838
	public bool HasData;

	// Token: 0x040070A7 RID: 28839
	public int ProfileId;

	// Token: 0x040070A8 RID: 28840
	public float TimeStamp;

	// Token: 0x040070A9 RID: 28841
	public GStruct231 PrevFrame;

	// Token: 0x040070AA RID: 28842
	public GStruct231 CurrentFrame;

	// Token: 0x040070AB RID: 28843
	public Vector3 InterpolatedPosition;

	// Token: 0x040070AC RID: 28844
	public Vector3 InterpolatedStomachPosition;

	// Token: 0x040070AD RID: 28845
	public Vector3 InterpolatedHeadPosition;

	// Token: 0x040070AE RID: 28846
	public float Layer0NT;
}
