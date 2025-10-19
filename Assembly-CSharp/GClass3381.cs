using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001A74 RID: 6772
public abstract class GClass3381
{
	// Token: 0x0600CE72 RID: 52850 RVA: 0x001FFFC3 File Offset: 0x001FE1C3
	static GClass3381()
	{
		GClass3381.Init();
	}

	// Token: 0x0600CE73 RID: 52851 RVA: 0x00561010 File Offset: 0x0055F210
	public static void Init()
	{
		GClass3381.Class2440 @class = new GClass3381.Class2440();
		if (GClass3381.List_0.Count > 0)
		{
			return;
		}
		@class.itemType = typeof(Item);
		List<Type> totalTypes = @class.itemType.Assembly.GetExportedTypes().Where(new Func<Type, bool>(@class.method_0)).OrderBy(new Func<Type, string>(GClass3381.Class2439.class2439_0.method_0)).ToList<Type>();
		GClass3381.smethod_0(typeof(AmmoBox), totalTypes);
		GClass3381.smethod_0(typeof(AmmoItemClass), totalTypes);
		GClass3381.smethod_0(typeof(ThrowWeapItemClass), totalTypes);
		GClass3381.smethod_0(typeof(MagazineItemClass), totalTypes);
		GClass3381.smethod_0(typeof(MedsItemClass), totalTypes);
		GClass3381.smethod_0(typeof(Mod), totalTypes);
		GClass3381.smethod_0(typeof(Weapon), totalTypes);
		GClass3381.smethod_0(typeof(Item), totalTypes);
	}

	// Token: 0x0600CE74 RID: 52852 RVA: 0x0056110C File Offset: 0x0055F30C
	public static void smethod_0(Type baseType, List<Type> totalTypes)
	{
		GClass3381.Class2441 @class = new GClass3381.Class2441();
		@class.baseType = baseType;
		if (!GClass3381.List_0.Contains(@class.baseType))
		{
			GClass3381.List_0.Add(@class.baseType);
		}
		@class.children = totalTypes.Where(new Func<Type, bool>(@class.method_0)).ToArray<Type>();
		totalTypes.Remove(@class.baseType);
		totalTypes.RemoveAll(new Predicate<Type>(@class.method_1));
		Type[] children = @class.children;
		for (int i = 0; i < children.Length; i++)
		{
			GClass3381.smethod_0(children[i], totalTypes);
		}
	}

	// Token: 0x0600CE75 RID: 52853 RVA: 0x001FFFDE File Offset: 0x001FE1DE
	public static int IndexOf(Type t)
	{
		return GClass3381.List_0.IndexOf(t);
	}

	// Token: 0x0600CE76 RID: 52854 RVA: 0x005611A4 File Offset: 0x0055F3A4
	public static List<Item> Sort(IEnumerable<Item> items)
	{
		GClass3381.Class2442 @class = new GClass3381.Class2442();
		List<Item> list = items.OrderBy(new Func<Item, int>(GClass3381.Class2439.class2439_0.method_1)).ThenBy(new Func<Item, Item>(GClass3381.Class2439.class2439_0.method_2), GClass3381.Class2438_0).ToList<Item>();
		@class.delimiter = GClass3381.IndexOf(typeof(Item));
		@class.mustToBeFirst = new HashSet<Item>(list.Where(new Func<Item, bool>(@class.method_0)));
		list.RemoveAll(new Predicate<Item>(@class.method_1));
		IEnumerable<IGrouping<int, Item>> source = list.GroupBy(new Func<Item, int>(GClass3381.Class2439.class2439_0.method_3));
		List<Item> list2 = new List<Item>(@class.mustToBeFirst);
		foreach (IGrouping<int, Item> collection in source.OrderBy(new Func<IGrouping<int, Item>, double>(GClass3381.Class2439.class2439_0.method_4)))
		{
			list2.AddRange(collection);
		}
		return list2;
	}

	// Token: 0x0600CE77 RID: 52855 RVA: 0x005612E4 File Offset: 0x0055F4E4
	[CompilerGenerated]
	public static int smethod_1(Item item)
	{
		XYCellSizeStruct xycellSizeStruct = item.CalculateCellSize();
		return xycellSizeStruct.X * xycellSizeStruct.Y;
	}

	// Token: 0x0400A114 RID: 41236
	[NonSerialized]
	public static List<Type> List_0 = new List<Type>();

	// Token: 0x0400A115 RID: 41237
	[NonSerialized]
	public static GClass3381.Class2438 Class2438_0 = new GClass3381.Class2438();

	// Token: 0x02003199 RID: 12697
	public class Class2438 : IComparer<Item>
	{
		// Token: 0x06014211 RID: 82449 RVA: 0x006E3C38 File Offset: 0x006E1E38
		public int Compare(Item x, Item y)
		{
			int num = string.Compare(x.TemplateId, y.TemplateId, StringComparison.Ordinal);
			if (num != 0)
			{
				return num;
			}
			DogtagComponent dogtagComponent;
			DogtagComponent dogtagComponent2;
			if (x.TryGetItemComponent<DogtagComponent>(out dogtagComponent) && y.TryGetItemComponent<DogtagComponent>(out dogtagComponent2))
			{
				num = dogtagComponent.Level.CompareTo(dogtagComponent2.Level);
				if (num != 0)
				{
					return num;
				}
				num = dogtagComponent.Time.CompareTo(dogtagComponent2.Time);
				if (num != 0)
				{
					return num;
				}
			}
			return string.Compare(x.Id, y.Id, StringComparison.Ordinal);
		}
	}

	// Token: 0x0200319A RID: 12698
	[CompilerGenerated]
	[Serializable]
	public class Class2439
	{
		// Token: 0x06014215 RID: 82453 RVA: 0x00252B2A File Offset: 0x00250D2A
		public string method_0(Type t)
		{
			return t.AssemblyQualifiedName;
		}

		// Token: 0x06014216 RID: 82454 RVA: 0x00252B32 File Offset: 0x00250D32
		public int method_1(Item x)
		{
			return x.GetIndexOfItemType();
		}

		// Token: 0x06014217 RID: 82455 RVA: 0x00252B3A File Offset: 0x00250D3A
		public Item method_2(Item x)
		{
			return x;
		}

		// Token: 0x06014218 RID: 82456 RVA: 0x00252B3D File Offset: 0x00250D3D
		public int method_3(Item i)
		{
			return i.GetIndexOfItemType();
		}

		// Token: 0x06014219 RID: 82457 RVA: 0x00252B45 File Offset: 0x00250D45
		public double method_4(IGrouping<int, Item> g)
		{
			return g.Average(new Func<Item, int>(GClass3381.smethod_1));
		}

		// Token: 0x04010C39 RID: 68665
		public static readonly GClass3381.Class2439 class2439_0 = new GClass3381.Class2439();

		// Token: 0x04010C3A RID: 68666
		public static Func<Type, string> func_0;

		// Token: 0x04010C3B RID: 68667
		public static Func<Item, int> func_1;

		// Token: 0x04010C3C RID: 68668
		public static Func<Item, Item> func_2;

		// Token: 0x04010C3D RID: 68669
		public static Func<Item, int> func_3;

		// Token: 0x04010C3E RID: 68670
		public static Func<IGrouping<int, Item>, double> func_4;
	}

	// Token: 0x0200319B RID: 12699
	[CompilerGenerated]
	public class Class2440
	{
		// Token: 0x0601421B RID: 82459 RVA: 0x00252B61 File Offset: 0x00250D61
		public bool method_0(Type t)
		{
			return this.itemType.IsAssignableFrom(t);
		}

		// Token: 0x04010C3F RID: 68671
		public Type itemType;
	}

	// Token: 0x0200319C RID: 12700
	[CompilerGenerated]
	public class Class2441
	{
		// Token: 0x0601421D RID: 82461 RVA: 0x00252B77 File Offset: 0x00250D77
		public bool method_0(Type t)
		{
			return t.BaseType == this.baseType;
		}

		// Token: 0x0601421E RID: 82462 RVA: 0x00252B8A File Offset: 0x00250D8A
		public bool method_1(Type t)
		{
			return this.children.Contains(t);
		}

		// Token: 0x04010C40 RID: 68672
		public Type baseType;

		// Token: 0x04010C41 RID: 68673
		public Type[] children;
	}

	// Token: 0x0200319D RID: 12701
	[CompilerGenerated]
	public class Class2442
	{
		// Token: 0x06014220 RID: 82464 RVA: 0x00252BA0 File Offset: 0x00250DA0
		public bool method_0(Item t)
		{
			return t.GetIndexOfItemType() < this.delimiter;
		}

		// Token: 0x06014221 RID: 82465 RVA: 0x00252BB0 File Offset: 0x00250DB0
		public bool method_1(Item t)
		{
			return this.mustToBeFirst.Contains(t);
		}

		// Token: 0x04010C42 RID: 68674
		public int delimiter;

		// Token: 0x04010C43 RID: 68675
		public HashSet<Item> mustToBeFirst;
	}
}
