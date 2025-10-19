using System;
using System.Runtime.CompilerServices;
using EFT.UI.Ragfair;

// Token: 0x02002083 RID: 8323
public class GClass3940
{
	// Token: 0x17002AED RID: 10989
	// (get) Token: 0x060103AF RID: 66479 RVA: 0x002288E4 File Offset: 0x00226AE4
	public string Name { get; }

	// Token: 0x17002AEE RID: 10990
	// (get) Token: 0x060103B0 RID: 66480 RVA: 0x002288EC File Offset: 0x00226AEC
	public EFilterType Type { get; }

	// Token: 0x17002AEF RID: 10991
	// (get) Token: 0x060103B1 RID: 66481 RVA: 0x002288F4 File Offset: 0x00226AF4
	public Action<bool> OnCancel { get; }

	// Token: 0x060103B2 RID: 66482 RVA: 0x0061CDC8 File Offset: 0x0061AFC8
	public GClass3940(string name, EFilterType type, Action<GClass3940, bool> onCancel)
	{
		GClass3940.Class3439 @class = new GClass3940.Class3439();
		@class.onCancel = onCancel;
		base..ctor();
		@class.gclass3940_0 = this;
		this.Name = name;
		this.Type = type;
		this.OnCancel = new Action<bool>(@class.method_0);
	}

	// Token: 0x0400C753 RID: 51027
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400C754 RID: 51028
	[CompilerGenerated]
	[NonSerialized]
	public EFilterType EfilterType_0;

	// Token: 0x0400C755 RID: 51029
	[CompilerGenerated]
	[NonSerialized]
	public Action<bool> Action_0;

	// Token: 0x020037E8 RID: 14312
	[CompilerGenerated]
	public class Class3439
	{
		// Token: 0x06015651 RID: 87633 RVA: 0x00260C9A File Offset: 0x0025EE9A
		public void method_0(bool arg)
		{
			this.onCancel(this.gclass3940_0, arg);
		}

		// Token: 0x0401222A RID: 74282
		public Action<GClass3940, bool> onCancel;

		// Token: 0x0401222B RID: 74283
		public GClass3940 gclass3940_0;
	}
}
