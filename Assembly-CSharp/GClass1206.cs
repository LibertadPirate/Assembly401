using System;

// Token: 0x02000BAA RID: 2986
public class GClass1206 : GInterface113
{
	// Token: 0x06005D3B RID: 23867 RVA: 0x001B66A2 File Offset: 0x001B48A2
	public GInterface112 CreateSampleSet()
	{
		return new GClass1205();
	}

	// Token: 0x06005D3C RID: 23868 RVA: 0x001B66A9 File Offset: 0x001B48A9
	public GInterface112 CreateSampleSet(GStruct109 result)
	{
		return new GClass1205(result);
	}

	// Token: 0x06005D3D RID: 23869 RVA: 0x001B66B1 File Offset: 0x001B48B1
	public GInterface114 CreateSamplingTaskResult(int numCells)
	{
		return new GClass1207(numCells);
	}
}
