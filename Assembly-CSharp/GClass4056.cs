using System;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x0200218B RID: 8587
public class GClass4056 : GClass4055<RawQuestClass>
{
	// Token: 0x06010B0F RID: 68367 RVA: 0x006388F0 File Offset: 0x00636AF0
	public override bool Contains(RawQuestClass template)
	{
		GClass4056.Class3610 @class = new GClass4056.Class3610();
		@class.template = template;
		return this.List_0.Any(new Func<RawQuestClass, bool>(@class.method_0));
	}

	// Token: 0x06010B10 RID: 68368 RVA: 0x00638924 File Offset: 0x00636B24
	public override void Remove(RawQuestClass template)
	{
		GClass4056.Class3611 @class = new GClass4056.Class3611();
		@class.template = template;
		this.List_0.RemoveAll(new Predicate<RawQuestClass>(@class.method_0));
	}

	// Token: 0x020038D3 RID: 14547
	[CompilerGenerated]
	public class Class3610
	{
		// Token: 0x06015954 RID: 88404 RVA: 0x00263128 File Offset: 0x00261328
		public bool method_0(RawQuestClass existingTemplate)
		{
			return existingTemplate.Id == this.template.Id;
		}

		// Token: 0x04012574 RID: 75124
		public RawQuestClass template;
	}

	// Token: 0x020038D4 RID: 14548
	[CompilerGenerated]
	public class Class3611
	{
		// Token: 0x06015956 RID: 88406 RVA: 0x00263148 File Offset: 0x00261348
		public bool method_0(RawQuestClass t)
		{
			return t.Id.Equals(this.template.Id);
		}

		// Token: 0x04012575 RID: 75125
		public RawQuestClass template;
	}
}
