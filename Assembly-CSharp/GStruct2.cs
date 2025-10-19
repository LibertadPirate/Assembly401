using System;

// Token: 0x020000DC RID: 220
public struct GStruct2
{
	// Token: 0x060005D5 RID: 1493 RVA: 0x00179598 File Offset: 0x00177798
	public GStruct2(string samplerName, bool divideBySamplesCount = false)
	{
		this.SamplerName = samplerName;
		this.DivideBySamplesCount = divideBySamplesCount;
	}

	// Token: 0x040005AD RID: 1453
	public readonly string SamplerName;

	// Token: 0x040005AE RID: 1454
	public readonly bool DivideBySamplesCount;
}
