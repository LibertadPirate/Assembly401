using System;

// Token: 0x02000AE6 RID: 2790
public struct GStruct107
{
	// Token: 0x17000CF0 RID: 3312
	// (get) Token: 0x0600594B RID: 22859 RVA: 0x003EC610 File Offset: 0x003EA810
	public static GStruct107 Obstructed
	{
		get
		{
			return new GStruct107
			{
				reflectionScore = 1f,
				diffractionScore = 1f,
				transmissionScore = 1f
			};
		}
	}

	// Token: 0x17000CF1 RID: 3313
	// (get) Token: 0x0600594C RID: 22860 RVA: 0x003EC64C File Offset: 0x003EA84C
	public static GStruct107 Clear
	{
		get
		{
			return new GStruct107
			{
				reflectionScore = 0f,
				diffractionScore = 0f,
				transmissionScore = 0f
			};
		}
	}

	// Token: 0x04004EF2 RID: 20210
	public float reflectionScore;

	// Token: 0x04004EF3 RID: 20211
	public float diffractionScore;

	// Token: 0x04004EF4 RID: 20212
	public float transmissionScore;
}
