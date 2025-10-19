using System;
using Unity.Jobs;

// Token: 0x020017A6 RID: 6054
public struct GStruct338 : IJobParallelFor
{
	// Token: 0x0600BF62 RID: 48994 RVA: 0x005394FC File Offset: 0x005376FC
	public void Execute(int observedPlayerIndex)
	{
		if (!GStruct338.ObservedPlayerControllerExists[observedPlayerIndex])
		{
			return;
		}
		GStruct338.ObservedPlayerModels[observedPlayerIndex].CommandsCount = 0;
		for (int i = 0; i < GStruct338.CommandsMessageCount; i++)
		{
			if (GStruct338.CommandsMessageExists[observedPlayerIndex, i])
			{
				for (int j = 0; j < GStruct338.CommandsMessages[observedPlayerIndex, i].Count; j++)
				{
					GStruct338.ObservedPlayerModels[observedPlayerIndex].Commands[GStruct338.ObservedPlayerModels[observedPlayerIndex].CommandsCount] = GStruct338.CommandsMessages[observedPlayerIndex, i][j];
					GStruct341[] observedPlayerModels = GStruct338.ObservedPlayerModels;
					observedPlayerModels[observedPlayerIndex].CommandsCount = observedPlayerModels[observedPlayerIndex].CommandsCount + 1;
				}
			}
		}
		if (!GStruct338.ObservedPlayerModels[observedPlayerIndex].IsNeedProcessMovement)
		{
			return;
		}
		int snapshotMessageCount = GStruct338.SnapshotMessageCount;
		while (snapshotMessageCount-- > 0)
		{
			if (GStruct338.SnapshotMessageExists[observedPlayerIndex, snapshotMessageCount])
			{
				GStruct329 gstruct = GStruct338.SnapshotMessages[observedPlayerIndex, snapshotMessageCount];
				gstruct.WorldTime = GStruct338.SnapshotMessageWorldTimes[snapshotMessageCount];
				gstruct.remoteTime = (double)gstruct.ClientTime;
				GStruct338.ObservedPlayerInterpolators[observedPlayerIndex].Add(gstruct);
				IL_109:
				GStruct329 gstruct2 = GStruct338.ObservedPlayerInterpolators[observedPlayerIndex].Interpolate(GStruct338.LocalDeltaTime, new Func<GStruct329, GStruct329, float, GStruct329>(GStruct329.Interpolate));
				GStruct338.ObservedPlayerModels[observedPlayerIndex].WorldTime = gstruct2.WorldTime;
				GStruct338.ObservedPlayerModels[observedPlayerIndex].Movement = new GStruct342
				{
					BodyPosition = gstruct2.BodyPosition,
					HeadRotation = gstruct2.HeadRotation,
					AimRotation = gstruct2.AimRotation,
					FootRotation = gstruct2.FootRotation,
					MovementDirection = gstruct2.MovementDirection,
					Velocity = gstruct2.Velocity,
					Tilt = gstruct2.Tilt,
					Step = gstruct2.Step,
					BlindFire = gstruct2.BlindFire,
					StateAnimatorIndex = gstruct2.StateAnimatorIndex,
					State = gstruct2.State,
					PhysicalCondition = gstruct2.PhysicalCondition,
					MovementSpeed = gstruct2.MovementSpeed,
					SprintSpeed = gstruct2.SprintSpeed,
					MaxSpeed = gstruct2.MaxSpeed,
					Pose = gstruct2.Pose,
					PoseLevel = gstruct2.PoseLevel,
					InHandsObjectOverlap = gstruct2.InHandsObjectOverlap,
					IsGrounded = gstruct2.IsGrounded,
					JumpHeight = gstruct2.JumpHeight,
					FallHeight = gstruct2.FallHeight,
					FallTime = gstruct2.FallTime,
					LeftStance = gstruct2.LeftStance
				};
				return;
			}
		}
		goto IL_109;
	}

	// Token: 0x04009821 RID: 38945
	public static int ObservedPlayerCount;

	// Token: 0x04009822 RID: 38946
	public static int[] ObservedPlayers;

	// Token: 0x04009823 RID: 38947
	public static bool[] ObservedPlayerControllerExists;

	// Token: 0x04009824 RID: 38948
	public static GStruct341[] ObservedPlayerModels = new GStruct341[255];

	// Token: 0x04009825 RID: 38949
	public static GClass3076[] ObservedPlayerInterpolators = new GClass3076[255];

	// Token: 0x04009826 RID: 38950
	public static int SnapshotMessageCount;

	// Token: 0x04009827 RID: 38951
	public static float[] SnapshotMessageWorldTimes;

	// Token: 0x04009828 RID: 38952
	public static GStruct329[,] SnapshotMessages;

	// Token: 0x04009829 RID: 38953
	public static bool[,] SnapshotMessageExists;

	// Token: 0x0400982A RID: 38954
	public static int CommandsMessageCount;

	// Token: 0x0400982B RID: 38955
	public static float[] CommandsMessageWorldTimes;

	// Token: 0x0400982C RID: 38956
	public static GClass2900[,] CommandsMessages;

	// Token: 0x0400982D RID: 38957
	public static bool[,] CommandsMessageExists;

	// Token: 0x0400982E RID: 38958
	public static double LocalTime;

	// Token: 0x0400982F RID: 38959
	public static float LocalDeltaTime;
}
