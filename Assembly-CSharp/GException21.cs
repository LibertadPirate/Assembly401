using System;

// Token: 0x02001AFB RID: 6907
public class GException21 : GException19
{
	// Token: 0x170023EB RID: 9195
	// (get) Token: 0x0600D235 RID: 53813 RVA: 0x002029CC File Offset: 0x00200BCC
	public override string Description
	{
		get
		{
			return "Operation is Client only.";
		}
	}

	// Token: 0x0600D236 RID: 53814 RVA: 0x002029D3 File Offset: 0x00200BD3
	public GException21(GInterface438 operation) : base(operation)
	{
	}
}
