using System;

// Token: 0x02001812 RID: 6162
public abstract class GClass2995
{
	// Token: 0x0600C1D3 RID: 49619 RVA: 0x001F892C File Offset: 0x001F6B2C
	public static void Serialize(this ISerializer writer, ref GStruct373 flareShotInfo)
	{
		writer.Serialize(ref flareShotInfo.StartOneShotFire);
		writer.Serialize(ref flareShotInfo.WasShot);
		if (flareShotInfo.WasShot)
		{
			writer.Serialize(ref flareShotInfo.ShotPosition);
			writer.Serialize(ref flareShotInfo.ShotForward);
		}
	}
}
