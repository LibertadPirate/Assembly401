using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Hideout;

// Token: 0x020013C8 RID: 5064
public class GClass2432 : GClass2431
{
	// Token: 0x170017F0 RID: 6128
	// (get) Token: 0x0600A230 RID: 41520 RVA: 0x001E3C9A File Offset: 0x001E1E9A
	public override int CompleteItemsCount
	{
		get
		{
			return base.ProducingItems.Count(new Func<KeyValuePair<string, GClass2438>, bool>(GClass2432.Class1932.class1932_0.method_0));
		}
	}

	// Token: 0x170017F1 RID: 6129
	// (get) Token: 0x0600A231 RID: 41521 RVA: 0x001E3CC6 File Offset: 0x001E1EC6
	public override bool HasCompletedItems
	{
		get
		{
			if (base.ProducingItems.Count > 0)
			{
				return base.ProducingItems.Any(new Func<KeyValuePair<string, GClass2438>, bool>(GClass2432.Class1932.class1932_0.method_1));
			}
			return false;
		}
	}

	// Token: 0x170017F2 RID: 6130
	// (get) Token: 0x0600A232 RID: 41522 RVA: 0x001E3D02 File Offset: 0x001E1F02
	public override bool IsWorking
	{
		get
		{
			if (base.ProducingItems.Count > 0)
			{
				return base.ProducingItems.Any(new Func<KeyValuePair<string, GClass2438>, bool>(GClass2432.Class1932.class1932_0.method_2));
			}
			return false;
		}
	}

	// Token: 0x0600A233 RID: 41523 RVA: 0x001E3D3E File Offset: 0x001E1F3E
	public override bool ShouldCreateProductionItemOnInit(HideoutProductionsDataClass productionData, ProductionBuildAbstractClass activeScheme)
	{
		return activeScheme != null;
	}

	// Token: 0x0600A234 RID: 41524 RVA: 0x001E3D44 File Offset: 0x001E1F44
	public override void InitDetails(AreaData data)
	{
		base.InitDetails(data);
		this.Gclass2448_1.Type = EDetailsType.Sacrificing;
		this.Gclass2448_0.Type = EDetailsType.Bestowed;
	}

	// Token: 0x0600A235 RID: 41525 RVA: 0x004E841C File Offset: 0x004E661C
	public override void SetDetailsData()
	{
		if (this.IsWorking)
		{
			this.Gclass2448_1.IsActive = true;
			this.Gclass2448_1.Time = base.ProducingItems.Min(new Func<KeyValuePair<string, GClass2438>, int>(GClass2432.Class1932.class1932_0.method_3));
		}
		else
		{
			this.Gclass2448_1.IsActive = false;
		}
		this.Gclass2448_0.IsActive = (!this.IsWorking && this.HasCompletedItems);
	}

	// Token: 0x0600A236 RID: 41526 RVA: 0x001E3D67 File Offset: 0x001E1F67
	public override void BeforeProductionComplete(string doneItemId)
	{
		base.method_5();
		this.SetDetailsData();
	}

	// Token: 0x0600A237 RID: 41527 RVA: 0x001E3D75 File Offset: 0x001E1F75
	public override bool TryUpdateProduction(string schemeId, HideoutProductionsDataClass productionData)
	{
		bool result = base.TryUpdateProduction(schemeId, productionData);
		if (productionData == null)
		{
			this.SetDetailsData();
		}
		return result;
	}

	// Token: 0x02002D92 RID: 11666
	[CompilerGenerated]
	[Serializable]
	public class Class1932
	{
		// Token: 0x060133E6 RID: 78822 RVA: 0x00248F0D File Offset: 0x0024710D
		public bool method_0(KeyValuePair<string, GClass2438> i)
		{
			return i.Value.AvailableForFinish;
		}

		// Token: 0x060133E7 RID: 78823 RVA: 0x00248F1B File Offset: 0x0024711B
		public bool method_1(KeyValuePair<string, GClass2438> i)
		{
			return i.Value.AvailableForFinish;
		}

		// Token: 0x060133E8 RID: 78824 RVA: 0x00248F29 File Offset: 0x00247129
		public bool method_2(KeyValuePair<string, GClass2438> i)
		{
			return !i.Value.AvailableForFinish;
		}

		// Token: 0x060133E9 RID: 78825 RVA: 0x00248F3A File Offset: 0x0024713A
		public int method_3(KeyValuePair<string, GClass2438> x)
		{
			return x.Value.EstimatedTimeInt;
		}

		// Token: 0x0400FE22 RID: 65058
		public static readonly GClass2432.Class1932 class1932_0 = new GClass2432.Class1932();

		// Token: 0x0400FE23 RID: 65059
		public static Func<KeyValuePair<string, GClass2438>, bool> func_0;

		// Token: 0x0400FE24 RID: 65060
		public static Func<KeyValuePair<string, GClass2438>, bool> func_1;

		// Token: 0x0400FE25 RID: 65061
		public static Func<KeyValuePair<string, GClass2438>, bool> func_2;

		// Token: 0x0400FE26 RID: 65062
		public static Func<KeyValuePair<string, GClass2438>, int> func_3;
	}
}
