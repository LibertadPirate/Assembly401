using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x020007A3 RID: 1955
public abstract class GClass928
{
	// Token: 0x17000A31 RID: 2609
	// (get) Token: 0x06004157 RID: 16727 RVA: 0x001A3204 File Offset: 0x001A1404
	public static int Default { get; } = "WHAT".GetHashCode();

	// Token: 0x06004158 RID: 16728 RVA: 0x001A320B File Offset: 0x001A140B
	public static int GetClothingHash(GClass3677 clothing)
	{
		return 17 ^ clothing.Name.GetHashCode() ^ clothing.Prefab.path.GetHashCode();
	}

	// Token: 0x06004159 RID: 16729 RVA: 0x0036FAF0 File Offset: 0x0036DCF0
	public static int GetItemHash(Item item)
	{
		int num = 17;
		foreach (int num2 in GClass928.smethod_0(item, 1).OrderBy(new Func<int, int>(GClass928.Class571.class571_0.method_0)))
		{
			num ^= num2;
		}
		AmmoItemClass ammoItemClass = item as AmmoItemClass;
		if (ammoItemClass != null)
		{
			num ^= 27 * (ammoItemClass.IsUsed ? 42 : 56);
		}
		return num;
	}

	// Token: 0x0600415A RID: 16730 RVA: 0x001A322C File Offset: 0x001A142C
	public static IEnumerable<int> smethod_0(Item topLevelItem, int hashSeed = 1)
	{
		GClass928.Class572 @class = new GClass928.Class572(-2);
		@class.item_1 = topLevelItem;
		@class.int_4 = hashSeed;
		return @class;
	}

	// Token: 0x0600415B RID: 16731 RVA: 0x0036FB84 File Offset: 0x0036DD84
	public static int smethod_1([CanBeNull] Item item)
	{
		int num = 0;
		if (item == null)
		{
			return num;
		}
		num ^= item.TemplateId.GetHashCode();
		TogglableComponent itemComponent = item.GetItemComponent<TogglableComponent>();
		if (itemComponent != null)
		{
			num ^= 23 + (itemComponent.On ? 1 : 0);
		}
		FoldableComponent itemComponent2 = item.GetItemComponent<FoldableComponent>();
		if (itemComponent2 != null)
		{
			num ^= 23 + (itemComponent2.Folded ? 1 : 0) << 1;
		}
		MagazineItemClass magazineItemClass = item as MagazineItemClass;
		if (magazineItemClass != null)
		{
			int maxVisibleAmmo = magazineItemClass.GetMaxVisibleAmmo();
			num ^= 23 + maxVisibleAmmo << 2;
		}
		return num;
	}

	// Token: 0x040034F2 RID: 13554
	[CompilerGenerated]
	[NonSerialized]
	public static int Int_0;

	// Token: 0x020024E1 RID: 9441
	[CompilerGenerated]
	[Serializable]
	public class Class571
	{
		// Token: 0x060115A5 RID: 71077 RVA: 0x00234582 File Offset: 0x00232782
		public int method_0(int subHash)
		{
			return subHash;
		}

		// Token: 0x0400DA04 RID: 55812
		public static readonly GClass928.Class571 class571_0 = new GClass928.Class571();

		// Token: 0x0400DA05 RID: 55813
		public static Func<int, int> func_0;
	}
}
