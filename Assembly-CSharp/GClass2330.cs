using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.UI.Ragfair;

// Token: 0x02002075 RID: 8309
public class GClass2330 : GClass2329<GStruct451>
{
	// Token: 0x17002AB8 RID: 10936
	// (get) Token: 0x060102B3 RID: 66227 RVA: 0x00617D00 File Offset: 0x00615F00
	public string HandbookId
	{
		get
		{
			FilterRule filterRule_ = this.FilterRule_0;
			return filterRule_.HandbookId;
		}
	}

	// Token: 0x060102B4 RID: 66228 RVA: 0x00227D73 File Offset: 0x00225F73
	public GClass2330(RagFairClass ragfair, bool updateCategories) : base(ragfair)
	{
		this.Bool_0 = updateCategories;
		this.FilterRule_0 = ragfair.FilterRule;
	}

	// Token: 0x060102B5 RID: 66229 RVA: 0x00617D1C File Offset: 0x00615F1C
	public override Task<Result<GStruct451>> ExecuteOnce()
	{
		GClass2330.Struct1233 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Result<GStruct451>>.Create();
		@struct.gclass2330_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2330.Struct1233>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0400C6B8 RID: 50872
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400C6B9 RID: 50873
	[NonSerialized]
	public FilterRule FilterRule_0;
}
