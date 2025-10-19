using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;

// Token: 0x020017A8 RID: 6056
public abstract class GClass2976
{
	// Token: 0x0600BF66 RID: 48998 RVA: 0x00539898 File Offset: 0x00537A98
	public static JobHandle Run(GClass2958 observedPlayerControllers, List<ArraySegment<byte>> snapshotMessageBuffers, List<ArraySegment<byte>> commandsMessageBuffers, float localTime, float localDeltaTime)
	{
		int num = Math.Max(0, snapshotMessageBuffers.Count - 64);
		for (int i = num; i < snapshotMessageBuffers.Count; i++)
		{
			GStruct340.ByteMessages[i - num] = snapshotMessageBuffers[i];
		}
		GStruct340.ByteMessageCount = snapshotMessageBuffers.Count - num;
		int num2 = Math.Min(512, commandsMessageBuffers.Count);
		for (int j = 0; j < num2; j++)
		{
			GStruct339.ByteMessages[j] = commandsMessageBuffers[j];
		}
		GStruct339.ByteMessageCount = num2;
		GClass2976.Int_0 = 255;
		for (int k = 0; k < GClass2976.Int_0; k++)
		{
			GClass2976.Int_1[k] = k;
			GClass2976.Bool_0[k] = observedPlayerControllers.ContainsKey(k);
			if (GClass2976.Bool_0[k])
			{
				GStruct338.ObservedPlayerModels[k] = observedPlayerControllers[k].Model;
				GStruct338.ObservedPlayerInterpolators[k] = observedPlayerControllers[k].Interpolator;
			}
		}
		GStruct340.ObservedPlayerCount = (GStruct339.ObservedPlayerCount = (GStruct338.ObservedPlayerCount = GClass2976.Int_0));
		GStruct340.ObservedPlayers = (GStruct339.ObservedPlayers = (GStruct338.ObservedPlayers = GClass2976.Int_1));
		GStruct338.SnapshotMessageCount = GStruct340.ByteMessageCount;
		GStruct338.CommandsMessageCount = GStruct339.ByteMessageCount;
		GStruct338.SnapshotMessageWorldTimes = GStruct340.WorldTimes;
		GStruct338.CommandsMessageWorldTimes = GStruct339.WorldTimes;
		GStruct338.SnapshotMessages = GStruct340.Messages;
		GStruct338.CommandsMessages = GStruct339.Messages;
		GStruct338.SnapshotMessageExists = GStruct340.MessageExists;
		GStruct338.CommandsMessageExists = GStruct339.MessageExists;
		GStruct338.ObservedPlayerControllerExists = GClass2976.Bool_0;
		GStruct338.LocalTime = (double)localTime;
		GStruct338.LocalDeltaTime = localDeltaTime;
		GStruct340 jobData = default(GStruct340);
		GStruct339 jobData2 = default(GStruct339);
		GStruct338 jobData3 = default(GStruct338);
		GClass2976.NativeArray_0[0] = jobData.Schedule(default(JobHandle));
		GClass2976.NativeArray_0[1] = jobData2.Schedule(default(JobHandle));
		JobHandle dependsOn = JobHandle.CombineDependencies(GClass2976.NativeArray_0);
		return jobData3.Schedule(GStruct338.ObservedPlayerCount, 8, dependsOn);
	}

	// Token: 0x04009838 RID: 38968
	public const int OBSERVED_PLAYER_SIZE = 255;

	// Token: 0x04009839 RID: 38969
	public const int SNAPSHOT_MESSAGE_SIZE = 64;

	// Token: 0x0400983A RID: 38970
	public const int COMMANDS_MESSAGE_SIZE = 512;

	// Token: 0x0400983B RID: 38971
	[NonSerialized]
	public static NativeArray<JobHandle> NativeArray_0 = new NativeArray<JobHandle>(2, Allocator.Persistent, NativeArrayOptions.ClearMemory);

	// Token: 0x0400983C RID: 38972
	[NonSerialized]
	public static int Int_0;

	// Token: 0x0400983D RID: 38973
	[NonSerialized]
	public static int[] Int_1 = new int[255];

	// Token: 0x0400983E RID: 38974
	[NonSerialized]
	public static bool[] Bool_0 = new bool[255];
}
