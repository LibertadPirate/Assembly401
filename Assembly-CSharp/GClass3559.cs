using System;

// Token: 0x02001BA1 RID: 7073
public class GClass3559 : GClass3542
{
	// Token: 0x170024A0 RID: 9376
	// (get) Token: 0x0600D6BA RID: 54970 RVA: 0x00206331 File Offset: 0x00204531
	public string ProfileId
	{
		get
		{
			return this.String_0;
		}
	}

	// Token: 0x170024A1 RID: 9377
	// (get) Token: 0x0600D6BB RID: 54971 RVA: 0x00206339 File Offset: 0x00204539
	public bool IsVisible
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x0600D6BC RID: 54972 RVA: 0x00206341 File Offset: 0x00204541
	public void Invoke(string victimProfileId, bool isVisible)
	{
		this.String_0 = victimProfileId;
		this.Bool_0 = isVisible;
		base.Invoke();
	}

	// Token: 0x0600D6BD RID: 54973 RVA: 0x00206357 File Offset: 0x00204557
	public override void Reset()
	{
		this.String_0 = string.Empty;
	}

	// Token: 0x0400A54A RID: 42314
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A54B RID: 42315
	[NonSerialized]
	public bool Bool_0;
}
