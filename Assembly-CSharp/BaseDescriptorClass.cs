using System;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02001064 RID: 4196
[GAttribute29]
public abstract class BaseDescriptorClass : GInterface192
{
	// Token: 0x17001317 RID: 4887
	// (get) Token: 0x060080B1 RID: 32945 RVA: 0x001CD9A8 File Offset: 0x001CBBA8
	// (set) Token: 0x060080B2 RID: 32946 RVA: 0x001CD9B0 File Offset: 0x001CBBB0
	public ushort OperationId { get; set; }

	// Token: 0x17001318 RID: 4888
	// (get) Token: 0x060080B3 RID: 32947 RVA: 0x001CD9B9 File Offset: 0x001CBBB9
	// (set) Token: 0x060080B4 RID: 32948 RVA: 0x001CD9C1 File Offset: 0x001CBBC1
	public MongoID OwnerId { get; set; }

	// Token: 0x17001319 RID: 4889
	// (set) Token: 0x060080B5 RID: 32949 RVA: 0x001CD9CA File Offset: 0x001CBBCA
	public GInterface192 Operation
	{
		set
		{
			this.OperationId = value.OperationId;
			this.OwnerId = value.OwnerId;
		}
	}

	// Token: 0x060080B6 RID: 32950
	public abstract GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player);

	// Token: 0x060080B7 RID: 32951 RVA: 0x001CD9E4 File Offset: 0x001CBBE4
	public override string ToString()
	{
		return base.GetType().ToString();
	}

	// Token: 0x060080B8 RID: 32952 RVA: 0x001CD9F1 File Offset: 0x001CBBF1
	public BaseDescriptorClass()
	{
	}

	// Token: 0x04006CCC RID: 27852
	[CompilerGenerated]
	[NonSerialized]
	public ushort Ushort_0;

	// Token: 0x04006CCD RID: 27853
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;
}
