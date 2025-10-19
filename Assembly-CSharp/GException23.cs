using System;

// Token: 0x02001AFD RID: 6909
public class GException23 : GException19
{
	// Token: 0x170023ED RID: 9197
	// (get) Token: 0x0600D239 RID: 53817 RVA: 0x002029EC File Offset: 0x00200BEC
	public override string Description
	{
		get
		{
			return "Operation is Client-Server only.";
		}
	}

	// Token: 0x0600D23A RID: 53818 RVA: 0x002029F3 File Offset: 0x00200BF3
	public GException23(GInterface438 operation) : base(operation)
	{
	}
}
