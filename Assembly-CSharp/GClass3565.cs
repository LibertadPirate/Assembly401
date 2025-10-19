using System;

// Token: 0x02001BA8 RID: 7080
public class GClass3565 : GClass3542
{
	// Token: 0x170024AA RID: 9386
	// (get) Token: 0x0600D6DD RID: 55005 RVA: 0x002064B7 File Offset: 0x002046B7
	public bool Show
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x0600D6DE RID: 55006 RVA: 0x002064BF File Offset: 0x002046BF
	public void Invoke(bool show)
	{
		this.Bool_0 = show;
		base.Invoke();
	}

	// Token: 0x0600D6DF RID: 55007 RVA: 0x002064CE File Offset: 0x002046CE
	public override void Reset()
	{
		this.Bool_0 = false;
	}

	// Token: 0x0400A55A RID: 42330
	[NonSerialized]
	public bool Bool_0;
}
