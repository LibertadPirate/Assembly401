using System;

// Token: 0x02001AFA RID: 6906
public class GException20 : GException19
{
	// Token: 0x170023EA RID: 9194
	// (get) Token: 0x0600D233 RID: 53811 RVA: 0x002029BC File Offset: 0x00200BBC
	public override string Description
	{
		get
		{
			return "Operation is Server only.";
		}
	}

	// Token: 0x0600D234 RID: 53812 RVA: 0x002029C3 File Offset: 0x00200BC3
	public GException20(GInterface438 operation) : base(operation)
	{
	}
}
