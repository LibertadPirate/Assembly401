using System;
using Unity.Jobs;

// Token: 0x020017A7 RID: 6055
public struct GStruct339 : IJob
{
	// Token: 0x0600BF64 RID: 48996 RVA: 0x00539790 File Offset: 0x00537990
	public void Execute()
	{
		for (int i = 0; i < GStruct339.ByteMessageCount; i++)
		{
			GStruct339.EFTReaderClass.SetBuffer(GStruct339.ByteMessages[i]);
			GClass2895 gclass = GClass2898.Get();
			gclass.Deserialize(GStruct339.EFTReaderClass);
			GStruct339.WorldTimes[i] = gclass.WorldTime;
			for (int j = 0; j < GStruct339.ObservedPlayerCount; j++)
			{
				int num = GStruct339.ObservedPlayers[j];
				GClass2900 gclass2;
				GStruct339.MessageExists[j, i] = gclass.TryGetValue((byte)num, out gclass2);
				if (GStruct339.MessageExists[j, i])
				{
					GStruct339.Messages[j, i] = gclass2;
				}
			}
		}
	}

	// Token: 0x04009830 RID: 38960
	public static int ByteMessageCount;

	// Token: 0x04009831 RID: 38961
	public static readonly ArraySegment<byte>[] ByteMessages = new ArraySegment<byte>[512];

	// Token: 0x04009832 RID: 38962
	[NonSerialized]
	public static EFTReaderClass EFTReaderClass = new EFTReaderClass(Array.Empty<byte>());

	// Token: 0x04009833 RID: 38963
	public static int ObservedPlayerCount;

	// Token: 0x04009834 RID: 38964
	public static int[] ObservedPlayers;

	// Token: 0x04009835 RID: 38965
	public static readonly float[] WorldTimes = new float[512];

	// Token: 0x04009836 RID: 38966
	public static readonly GClass2900[,] Messages = new GClass2900[255, 512];

	// Token: 0x04009837 RID: 38967
	public static readonly bool[,] MessageExists = new bool[255, 512];
}
