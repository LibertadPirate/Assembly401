using System;

// Token: 0x02001AF9 RID: 6905
public abstract class GException19 : NotImplementedException
{
	// Token: 0x170023E8 RID: 9192
	// (get) Token: 0x0600D230 RID: 53808 RVA: 0x00202996 File Offset: 0x00200B96
	public override string Message
	{
		get
		{
			return "RestrictedOperationException: (_operationType) " + this.Description;
		}
	}

	// Token: 0x170023E9 RID: 9193
	// (get) Token: 0x0600D231 RID: 53809
	public abstract string Description { get; }

	// Token: 0x0600D232 RID: 53810 RVA: 0x002029A8 File Offset: 0x00200BA8
	public GException19(GInterface438 operation)
	{
		this.Type_0 = operation.GetType();
	}

	// Token: 0x0400A2B5 RID: 41653
	[NonSerialized]
	public Type Type_0;
}
