using System;
using Unity.Jobs;

// Token: 0x020017A9 RID: 6057
public struct GStruct340 : IJob
{
	// Token: 0x0600BF68 RID: 49000 RVA: 0x00539A98 File Offset: 0x00537C98
	public void Execute()
	{
		for (int i = 0; i < GStruct340.ByteMessageCount; i++)
		{
			GStruct340.EFTReaderClass.SetBuffer(GStruct340.ByteMessages[i]);
			GClass2897 gclass = GClass2899.Get();
			gclass.Deserialize(GStruct340.EFTReaderClass);
			GStruct340.WorldTime = gclass.WorldTime;
			GStruct340.WorldTimes[i] = gclass.WorldTime;
			for (int j = 0; j < GStruct340.ObservedPlayerCount; j++)
			{
				int num = GStruct340.ObservedPlayers[j];
				GStruct329 gstruct;
				GStruct340.MessageExists[j, i] = gclass.TryGetValue((byte)num, out gstruct);
				if (GStruct340.MessageExists[j, i])
				{
					GStruct340.Messages[j, i] = gstruct;
				}
			}
		}
	}

	// Token: 0x0400983F RID: 38975
	public static int ByteMessageCount;

	// Token: 0x04009840 RID: 38976
	public static readonly ArraySegment<byte>[] ByteMessages = new ArraySegment<byte>[64];

	// Token: 0x04009841 RID: 38977
	[NonSerialized]
	public static EFTReaderClass EFTReaderClass = new EFTReaderClass(Array.Empty<byte>());

	// Token: 0x04009842 RID: 38978
	public static int ObservedPlayerCount;

	// Token: 0x04009843 RID: 38979
	public static int[] ObservedPlayers;

	// Token: 0x04009844 RID: 38980
	public static float WorldTime;

	// Token: 0x04009845 RID: 38981
	public static readonly float[] WorldTimes = new float[64];

	// Token: 0x04009846 RID: 38982
	public static readonly GStruct329[,] Messages = new GStruct329[255, 64];

	// Token: 0x04009847 RID: 38983
	public static readonly bool[,] MessageExists = new bool[255, 64];
}
