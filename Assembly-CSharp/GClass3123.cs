using System;
using Comfort.Common;
using EFT.InventoryLogic;

// Token: 0x02001912 RID: 6418
public class GClass3123 : IResult
{
	// Token: 0x1700206E RID: 8302
	// (get) Token: 0x0600C7A6 RID: 51110 RVA: 0x001FB9C6 File Offset: 0x001F9BC6
	public bool Failed
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700206F RID: 8303
	// (get) Token: 0x0600C7A7 RID: 51111 RVA: 0x001FB9C9 File Offset: 0x001F9BC9
	public bool Succeed
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17002070 RID: 8304
	// (get) Token: 0x0600C7A8 RID: 51112 RVA: 0x001FB9CC File Offset: 0x001F9BCC
	public int ErrorCode
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x17002071 RID: 8305
	// (get) Token: 0x0600C7A9 RID: 51113 RVA: 0x001FB9CF File Offset: 0x001F9BCF
	public string Error
	{
		get
		{
			return this.InventoryError_0.GetLocalizedDescription();
		}
	}

	// Token: 0x0600C7AA RID: 51114 RVA: 0x001FB9DC File Offset: 0x001F9BDC
	public GClass3123(InventoryError error)
	{
		this.InventoryError_0 = error;
	}

	// Token: 0x04009C8B RID: 40075
	[NonSerialized]
	public InventoryError InventoryError_0;
}
