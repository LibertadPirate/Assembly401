using System;
using EFT;

// Token: 0x0200105C RID: 4188
[GAttribute29]
public class GClass1949
{
	// Token: 0x060080A1 RID: 32929 RVA: 0x001CD8CD File Offset: 0x001CBACD
	public GClass1949()
	{
	}

	// Token: 0x060080A2 RID: 32930 RVA: 0x001CD8D5 File Offset: 0x001CBAD5
	public GClass1949(string parentId, string containerId)
	{
		this.ParentId = parentId;
		this.ContainerId = containerId;
	}

	// Token: 0x060080A3 RID: 32931 RVA: 0x001CD8F0 File Offset: 0x001CBAF0
	public override string ToString()
	{
		return string.Format("ParentId: {0}, ContainerId: {1}", this.ParentId, this.ContainerId);
	}

	// Token: 0x04006CC2 RID: 27842
	[GAttribute30]
	public MongoID? ParentId;

	// Token: 0x04006CC3 RID: 27843
	public string ContainerId;
}
