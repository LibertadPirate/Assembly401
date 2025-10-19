using System;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x0200218C RID: 8588
public class GClass4057 : GClass4055<GClass4061>
{
	// Token: 0x06010B12 RID: 68370 RVA: 0x00638958 File Offset: 0x00636B58
	public override bool Contains(GClass4061 template)
	{
		GClass4057.Class3612 @class = new GClass4057.Class3612();
		@class.template = template;
		return this.List_0.Any(new Func<GClass4061, bool>(@class.method_0));
	}

	// Token: 0x06010B13 RID: 68371 RVA: 0x0063898C File Offset: 0x00636B8C
	public override void Remove(GClass4061 template)
	{
		GClass4057.Class3613 @class = new GClass4057.Class3613();
		@class.template = template;
		this.List_0.RemoveAll(new Predicate<GClass4061>(@class.method_0));
	}

	// Token: 0x020038D5 RID: 14549
	[CompilerGenerated]
	public class Class3612
	{
		// Token: 0x06015958 RID: 88408 RVA: 0x00263168 File Offset: 0x00261368
		public bool method_0(GClass4061 existingTemplate)
		{
			return existingTemplate.Id == this.template.Id;
		}

		// Token: 0x04012576 RID: 75126
		public GClass4061 template;
	}

	// Token: 0x020038D6 RID: 14550
	[CompilerGenerated]
	public class Class3613
	{
		// Token: 0x0601595A RID: 88410 RVA: 0x00263188 File Offset: 0x00261388
		public bool method_0(GClass4061 t)
		{
			return t.Id.Equals(this.template.Id);
		}

		// Token: 0x04012577 RID: 75127
		public GClass4061 template;
	}
}
