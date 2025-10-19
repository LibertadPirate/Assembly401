using System;

// Token: 0x02001AFC RID: 6908
public class GException22 : GException19
{
	// Token: 0x170023EC RID: 9196
	// (get) Token: 0x0600D237 RID: 53815 RVA: 0x002029DC File Offset: 0x00200BDC
	public override string Description
	{
		get
		{
			return "Operation is Client-Backend only.";
		}
	}

	// Token: 0x0600D238 RID: 53816 RVA: 0x002029E3 File Offset: 0x00200BE3
	public GException22(GInterface438 operation) : base(operation)
	{
	}
}
