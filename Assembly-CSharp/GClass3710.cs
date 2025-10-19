using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Interactive;

// Token: 0x02001CDF RID: 7391
public class GClass3710 : GClass3709
{
	// Token: 0x170026F0 RID: 9968
	// (get) Token: 0x0600E208 RID: 57864 RVA: 0x0020E582 File Offset: 0x0020C782
	public override ENodeStatus CurrentStatus
	{
		get
		{
			if (!this.Bool_0)
			{
				return ENodeStatus.Unselected;
			}
			return ENodeStatus.FullySelected;
		}
	}

	// Token: 0x0600E209 RID: 57865 RVA: 0x0020E58F File Offset: 0x0020C78F
	public override void SetSelectedRecursive(bool value)
	{
		this.Bool_0 = value;
	}

	// Token: 0x0600E20A RID: 57866 RVA: 0x0020E598 File Offset: 0x0020C798
	public override IEnumerable<GClass3709> GetSelected()
	{
		if (!this.Bool_0)
		{
			return Enumerable.Empty<GClass3709>();
		}
		return Enumerable.Repeat<GClass3709>(this, 1);
	}

	// Token: 0x0600E20B RID: 57867 RVA: 0x0059CCA8 File Offset: 0x0059AEA8
	public override void SetFilter(IEnumerable<LootableContainerParameters> filters)
	{
		if (filters.Select(new Func<LootableContainerParameters, string>(GClass3710.Class2683.class2683_0.method_0)).Contains(this.Node.Id))
		{
			LootableContainerParameters lootableContainerParameters = filters.FirstOrDefault(new Func<LootableContainerParameters, bool>(this.method_0));
			this.SetSelectedRecursive(true);
			this.Quantity = lootableContainerParameters.Quantity;
			this.SpawnProbability = lootableContainerParameters.SpawnModifier;
		}
	}

	// Token: 0x0600E20D RID: 57869 RVA: 0x0020E5B7 File Offset: 0x0020C7B7
	[CompilerGenerated]
	public bool method_0(LootableContainerParameters x)
	{
		return x.Id == this.Node.Id;
	}

	// Token: 0x0400AADE RID: 43742
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02003356 RID: 13142
	[CompilerGenerated]
	[Serializable]
	public class Class2683
	{
		// Token: 0x060147D8 RID: 83928 RVA: 0x0025687B File Offset: 0x00254A7B
		public string method_0(LootableContainerParameters x)
		{
			return x.Id;
		}

		// Token: 0x04011265 RID: 70245
		public static readonly GClass3710.Class2683 class2683_0 = new GClass3710.Class2683();

		// Token: 0x04011266 RID: 70246
		public static Func<LootableContainerParameters, string> func_0;
	}
}
