using System;
using System.Runtime.CompilerServices;

// Token: 0x02001B9B RID: 7067
public class GClass3554 : GClass3542
{
	// Token: 0x17002495 RID: 9365
	// (get) Token: 0x0600D695 RID: 54933 RVA: 0x00206115 File Offset: 0x00204315
	// (set) Token: 0x0600D696 RID: 54934 RVA: 0x0020611D File Offset: 0x0020431D
	public HeadphonesTemplateClass Template { get; set; }

	// Token: 0x0600D697 RID: 54935 RVA: 0x00206126 File Offset: 0x00204326
	public void Invoke(HeadphonesTemplateClass template)
	{
		this.Template = template;
		base.Invoke();
	}

	// Token: 0x0600D698 RID: 54936 RVA: 0x00206135 File Offset: 0x00204335
	public override void Reset()
	{
		this.Template = null;
	}

	// Token: 0x0400A53F RID: 42303
	[CompilerGenerated]
	[NonSerialized]
	public HeadphonesTemplateClass HeadphonesTemplateClass;
}
