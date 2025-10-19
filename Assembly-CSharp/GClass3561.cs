using System;

// Token: 0x02001BA3 RID: 7075
public class GClass3561 : GClass3542
{
	// Token: 0x170024A3 RID: 9379
	// (get) Token: 0x0600D6C3 RID: 54979 RVA: 0x00206394 File Offset: 0x00204594
	public string ProfileID
	{
		get
		{
			return this.String_0;
		}
	}

	// Token: 0x0600D6C4 RID: 54980 RVA: 0x0020639C File Offset: 0x0020459C
	public void Invoke(string playerProfileID)
	{
		this.String_0 = playerProfileID;
		base.Invoke();
	}

	// Token: 0x0600D6C5 RID: 54981 RVA: 0x002063AB File Offset: 0x002045AB
	public override void Reset()
	{
		this.String_0 = string.Empty;
	}

	// Token: 0x0400A54D RID: 42317
	[NonSerialized]
	public string String_0;
}
