using System;
using Microsoft.Extensions.ObjectPool;

// Token: 0x020010B6 RID: 4278
public class GClass2071 : PooledObjectPolicy<GStruct210[]>
{
	// Token: 0x060085FE RID: 34302 RVA: 0x001D1396 File Offset: 0x001CF596
	public override GStruct210[] Create()
	{
		return new GStruct210[5000];
	}

	// Token: 0x060085FF RID: 34303 RVA: 0x001D13A2 File Offset: 0x001CF5A2
	public override bool Return(GStruct210[] obj)
	{
		return true;
	}

	// Token: 0x04006F87 RID: 28551
	public const int CLIENT_INPUT_PACKETS_QUEUE_LENGTH = 5000;
}
