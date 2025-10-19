using System;
using UnityEngine;

// Token: 0x02000AF6 RID: 2806
public class GClass1173 : GInterface463
{
	// Token: 0x060059A5 RID: 22949 RVA: 0x001B3DE0 File Offset: 0x001B1FE0
	public SourceContainerClass GetContainer(Transform transform, EOcclusionTest test)
	{
		SourceContainerClass @object = this.Gclass944_0.GetObject();
		@object.Clear();
		@object.Initialize(transform, test, this.Int_2, false);
		this.Int_2++;
		return @object;
	}

	// Token: 0x060059A6 RID: 22950 RVA: 0x001B3E10 File Offset: 0x001B2010
	public void ReturnContainer(SourceContainerClass container)
	{
		container.Clear();
		this.Gclass944_0.PutObject(container);
	}

	// Token: 0x04004F5E RID: 20318
	[NonSerialized]
	public const int Int_0 = 50;

	// Token: 0x04004F5F RID: 20319
	[NonSerialized]
	public const int Int_1 = 5;

	// Token: 0x04004F60 RID: 20320
	[NonSerialized]
	public GClass944<SourceContainerClass> Gclass944_0 = new GClass944<SourceContainerClass>(50, 5);

	// Token: 0x04004F61 RID: 20321
	[NonSerialized]
	public int Int_2;
}
