using System;

// Token: 0x02000ABB RID: 2747
public class GClass1156
{
	// Token: 0x060058B5 RID: 22709 RVA: 0x001B35DA File Offset: 0x001B17DA
	public float Compute(float heightDiff, float floorHeightSetting, LoggerClass logger)
	{
		if (floorHeightSetting > 0f)
		{
			return heightDiff / floorHeightSetting;
		}
		logger.LogWarn(string.Format("Incorrect floorHeight value ({0}), use base value {1}", floorHeightSetting, 3f), Array.Empty<object>());
		return heightDiff / 3f;
	}

	// Token: 0x04004D87 RID: 19847
	[NonSerialized]
	public const float Float_0 = 3f;
}
