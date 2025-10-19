using System;

// Token: 0x02001B9F RID: 7071
public class GClass3557 : GClass3542
{
	// Token: 0x1700249D RID: 9373
	// (get) Token: 0x0600D6B1 RID: 54961 RVA: 0x002062C7 File Offset: 0x002044C7
	public bool InsideZone
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x1700249E RID: 9374
	// (get) Token: 0x0600D6B2 RID: 54962 RVA: 0x002062CF File Offset: 0x002044CF
	public bool AfterReconnect
	{
		get
		{
			return this.Bool_1;
		}
	}

	// Token: 0x0600D6B3 RID: 54963 RVA: 0x002062D7 File Offset: 0x002044D7
	public void Invoke(bool insideZone, bool afterReconnect = false)
	{
		this.Bool_0 = insideZone;
		this.Bool_1 = afterReconnect;
		base.Invoke();
	}

	// Token: 0x0600D6B4 RID: 54964 RVA: 0x002062ED File Offset: 0x002044ED
	public override void Reset()
	{
		this.Bool_0 = false;
		this.Bool_1 = false;
	}

	// Token: 0x0400A547 RID: 42311
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A548 RID: 42312
	[NonSerialized]
	public bool Bool_1;
}
