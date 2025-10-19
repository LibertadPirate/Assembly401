using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x020019D3 RID: 6611
public class MoneyItemClass : StackableItemItemClass
{
	// Token: 0x0600CB0F RID: 51983 RVA: 0x00559C18 File Offset: 0x00557E18
	public MoneyItemClass(string id, MoneyTemplateClass template) : base(id, template)
	{
		ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.MoneySum);
		itemAttributeClass.Name = EItemAttributeId.MoneySum.GetName();
		itemAttributeClass.Base = new Func<float>(this.method_5);
		itemAttributeClass.StringValue = new Func<string>(this.method_6);
		itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(MoneyItemClass.Class2375.class2375_0.method_0);
		base.SafelyAddAttributeToList(itemAttributeClass);
	}

	// Token: 0x170021DA RID: 8666
	// (get) Token: 0x0600CB10 RID: 51984 RVA: 0x001FE0B7 File Offset: 0x001FC2B7
	// (set) Token: 0x0600CB11 RID: 51985 RVA: 0x001FE0BA File Offset: 0x001FC2BA
	public override bool SpawnedInSession
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	// Token: 0x0600CB12 RID: 51986 RVA: 0x001FE0BC File Offset: 0x001FC2BC
	[CompilerGenerated]
	public float method_5()
	{
		return (float)this.StackObjectsCount;
	}

	// Token: 0x0600CB13 RID: 51987 RVA: 0x001FE0C5 File Offset: 0x001FC2C5
	[CompilerGenerated]
	public string method_6()
	{
		return this.StackObjectsCount.ToString();
	}

	// Token: 0x02003152 RID: 12626
	[CompilerGenerated]
	[Serializable]
	public class Class2375
	{
		// Token: 0x0601407B RID: 82043 RVA: 0x00251A8E File Offset: 0x0024FC8E
		public EItemAttributeDisplayType method_0()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x04010AD2 RID: 68306
		public static readonly MoneyItemClass.Class2375 class2375_0 = new MoneyItemClass.Class2375();

		// Token: 0x04010AD3 RID: 68307
		public static Func<EItemAttributeDisplayType> func_0;
	}
}
