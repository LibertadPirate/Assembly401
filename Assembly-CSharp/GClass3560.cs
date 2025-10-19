using System;

// Token: 0x02001BA2 RID: 7074
public class GClass3560 : GClass3542
{
	// Token: 0x170024A2 RID: 9378
	// (get) Token: 0x0600D6BF RID: 54975 RVA: 0x0020636C File Offset: 0x0020456C
	public int PlayerID
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x0600D6C0 RID: 54976 RVA: 0x00206374 File Offset: 0x00204574
	public void Invoke(int playerProfileID)
	{
		this.Int_0 = playerProfileID;
		base.Invoke();
	}

	// Token: 0x0600D6C1 RID: 54977 RVA: 0x00206383 File Offset: 0x00204583
	public override void Reset()
	{
		this.Int_0 = -1;
	}

	// Token: 0x0400A54C RID: 42316
	[NonSerialized]
	public int Int_0;
}
