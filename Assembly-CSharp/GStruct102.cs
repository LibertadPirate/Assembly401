using System;
using Audio.SpatialSystem.SpatialAudioCalculator;

// Token: 0x02000ADB RID: 2779
public struct GStruct102
{
	// Token: 0x17000CEA RID: 3306
	// (get) Token: 0x0600592D RID: 22829 RVA: 0x003EB5AC File Offset: 0x003E97AC
	public static GStruct102 NoPath
	{
		get
		{
			return new GStruct102
			{
				pathLength = float.MaxValue,
				pathType = EPathType.Obstructed
			};
		}
	}

	// Token: 0x04004E96 RID: 20118
	public float pathLength;

	// Token: 0x04004E97 RID: 20119
	public EPathType pathType;
}
