using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Interactive;

// Token: 0x02001CE0 RID: 7392
public class GClass3711 : GClass3709
{
	// Token: 0x170026F1 RID: 9969
	// (get) Token: 0x0600E20E RID: 57870 RVA: 0x0059CD20 File Offset: 0x0059AF20
	public override ENodeStatus CurrentStatus
	{
		get
		{
			if (this.Children.All(new Func<GClass3709, bool>(GClass3711.Class2684.class2684_0.method_0)))
			{
				return ENodeStatus.FullySelected;
			}
			if (!this.Children.All(new Func<GClass3709, bool>(GClass3711.Class2684.class2684_0.method_1)))
			{
				return ENodeStatus.PartiallySelected;
			}
			return ENodeStatus.Unselected;
		}
	}

	// Token: 0x0600E20F RID: 57871 RVA: 0x0059CD8C File Offset: 0x0059AF8C
	public override void SetSelectedRecursive(bool value)
	{
		GClass3709[] children = this.Children;
		for (int i = 0; i < children.Length; i++)
		{
			children[i].SetSelectedRecursive(value);
		}
	}

	// Token: 0x0600E210 RID: 57872 RVA: 0x0020E5CF File Offset: 0x0020C7CF
	public override IEnumerable<GClass3709> GetSelected()
	{
		if (this.CurrentStatus != ENodeStatus.FullySelected)
		{
			return this.Children.SelectMany(new Func<GClass3709, IEnumerable<GClass3709>>(GClass3711.Class2684.class2684_0.method_2));
		}
		return Enumerable.Repeat<GClass3709>(this, 1);
	}

	// Token: 0x0600E211 RID: 57873 RVA: 0x0059CDB8 File Offset: 0x0059AFB8
	public override void SetFilter(IEnumerable<LootableContainerParameters> filters)
	{
		if (filters == null)
		{
			return;
		}
		LootableContainerParameters lootableContainerParameters = filters.FirstOrDefault(new Func<LootableContainerParameters, bool>(this.method_0));
		if (filters.Select(new Func<LootableContainerParameters, string>(GClass3711.Class2684.class2684_0.method_3)).Contains(this.Node.Id))
		{
			this.SetSelectedRecursive(true);
			this.Quantity = lootableContainerParameters.Quantity;
			this.SpawnProbability = lootableContainerParameters.SpawnModifier;
			return;
		}
		GClass3709[] children = this.Children;
		for (int i = 0; i < children.Length; i++)
		{
			children[i].SetFilter(filters);
		}
	}

	// Token: 0x0600E213 RID: 57875 RVA: 0x0020E613 File Offset: 0x0020C813
	[CompilerGenerated]
	public bool method_0(LootableContainerParameters x)
	{
		return x.Id == this.Node.Id;
	}

	// Token: 0x0400AADF RID: 43743
	public bool Open;

	// Token: 0x0400AAE0 RID: 43744
	public GClass3709[] Children;

	// Token: 0x02003357 RID: 13143
	[CompilerGenerated]
	[Serializable]
	public class Class2684
	{
		// Token: 0x060147DB RID: 83931 RVA: 0x00256897 File Offset: 0x00254A97
		public bool method_0(GClass3709 x)
		{
			return x.CurrentStatus == ENodeStatus.FullySelected;
		}

		// Token: 0x060147DC RID: 83932 RVA: 0x002568A2 File Offset: 0x00254AA2
		public bool method_1(GClass3709 x)
		{
			return x.CurrentStatus == ENodeStatus.Unselected;
		}

		// Token: 0x060147DD RID: 83933 RVA: 0x002568AD File Offset: 0x00254AAD
		public IEnumerable<GClass3709> method_2(GClass3709 x)
		{
			return x.GetSelected();
		}

		// Token: 0x060147DE RID: 83934 RVA: 0x002568B5 File Offset: 0x00254AB5
		public string method_3(LootableContainerParameters x)
		{
			return x.Id;
		}

		// Token: 0x04011267 RID: 70247
		public static readonly GClass3711.Class2684 class2684_0 = new GClass3711.Class2684();

		// Token: 0x04011268 RID: 70248
		public static Func<GClass3709, bool> func_0;

		// Token: 0x04011269 RID: 70249
		public static Func<GClass3709, bool> func_1;

		// Token: 0x0401126A RID: 70250
		public static Func<GClass3709, IEnumerable<GClass3709>> func_2;

		// Token: 0x0401126B RID: 70251
		public static Func<LootableContainerParameters, string> func_3;
	}
}
