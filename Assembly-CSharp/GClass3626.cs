using System;
using System.Runtime.CompilerServices;

// Token: 0x02001C3C RID: 7228
public class GClass3626 : GClass3625
{
	// Token: 0x0600DB46 RID: 56134 RVA: 0x002090B7 File Offset: 0x002072B7
	public GClass3626(GClass3666 template, GInterface460 dialogContext, GClass3623 lineTextConstructor = null) : base(template, dialogContext)
	{
		this.Gclass3653_0 = template.Trigger;
		this.LineTextConstructor = (lineTextConstructor ?? new GClass3623(template.DescriptionLocalized, dialogContext, null, true));
	}

	// Token: 0x170025E0 RID: 9696
	// (get) Token: 0x0600DB47 RID: 56135 RVA: 0x002090E6 File Offset: 0x002072E6
	public override GClass3623 LineTextConstructor { get; }

	// Token: 0x0400A77F RID: 42879
	[NonSerialized]
	public GClass3653 Gclass3653_0;

	// Token: 0x0400A780 RID: 42880
	[CompilerGenerated]
	[NonSerialized]
	public GClass3623 Gclass3623_0;
}
