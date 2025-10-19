using System;

// Token: 0x02000BC2 RID: 3010
public class GClass1220 : GInterface113
{
	// Token: 0x06005DDE RID: 24030 RVA: 0x001B6B87 File Offset: 0x001B4D87
	public GInterface112 CreateSampleSet()
	{
		return new GClass1218();
	}

	// Token: 0x06005DDF RID: 24031 RVA: 0x001B6B8E File Offset: 0x001B4D8E
	public GInterface112 CreateSampleSet(GStruct109 result)
	{
		return new GClass1218(result);
	}

	// Token: 0x06005DE0 RID: 24032 RVA: 0x001B6B96 File Offset: 0x001B4D96
	public GInterface114 CreateSamplingTaskResult(int numCells)
	{
		return new GClass1219(numCells);
	}
}
