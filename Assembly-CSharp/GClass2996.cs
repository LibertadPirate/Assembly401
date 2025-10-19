using System;

// Token: 0x02001813 RID: 6163
public abstract class GClass2996
{
	// Token: 0x0600C1D4 RID: 49620 RVA: 0x001F8966 File Offset: 0x001F6B66
	public static void Serialize(this ISerializer writer, ref GStruct384 rocketShotInfo)
	{
		writer.Serialize(ref rocketShotInfo.HasCriticalData);
		if (rocketShotInfo.HasCriticalData)
		{
			writer.Serialize(ref rocketShotInfo.ShotPosition);
			writer.Serialize(ref rocketShotInfo.ShotForward);
		}
	}
}
