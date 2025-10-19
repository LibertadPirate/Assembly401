using System;

// Token: 0x02001B8B RID: 7051
public class GClass3546 : GClass3542
{
	// Token: 0x17002488 RID: 9352
	// (get) Token: 0x0600D64E RID: 54862 RVA: 0x00205DE6 File Offset: 0x00203FE6
	public bool IsPaused
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x17002489 RID: 9353
	// (get) Token: 0x0600D64F RID: 54863 RVA: 0x00205DEE File Offset: 0x00203FEE
	public string PlayerProfileID
	{
		get
		{
			return this.String_0;
		}
	}

	// Token: 0x0600D650 RID: 54864 RVA: 0x00205DF6 File Offset: 0x00203FF6
	public void Invoke(string playerProfileID, bool isPaused)
	{
		this.String_0 = playerProfileID;
		this.Bool_0 = isPaused;
		base.Invoke();
	}

	// Token: 0x0600D651 RID: 54865 RVA: 0x00205E0C File Offset: 0x0020400C
	public override void Reset()
	{
		this.String_0 = "";
		this.Bool_0 = false;
	}

	// Token: 0x0400A527 RID: 42279
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A528 RID: 42280
	[NonSerialized]
	public string String_0;
}
