using System;

// Token: 0x02001BA0 RID: 7072
public class GClass3558 : GClass3542
{
	// Token: 0x1700249F RID: 9375
	// (get) Token: 0x0600D6B6 RID: 54966 RVA: 0x00206305 File Offset: 0x00204505
	public string ProfileId
	{
		get
		{
			return this.String_0;
		}
	}

	// Token: 0x0600D6B7 RID: 54967 RVA: 0x0020630D File Offset: 0x0020450D
	public void Invoke(string victimProfileId)
	{
		this.String_0 = victimProfileId;
		base.Invoke();
	}

	// Token: 0x0600D6B8 RID: 54968 RVA: 0x0020631C File Offset: 0x0020451C
	public override void Reset()
	{
		this.String_0 = string.Empty;
	}

	// Token: 0x0400A549 RID: 42313
	[NonSerialized]
	public string String_0;
}
