using System;
using System.Collections.Generic;
using System.Linq;
using EFT.Interactive;

// Token: 0x02001CDE RID: 7390
public abstract class GClass3709
{
	// Token: 0x0600E202 RID: 57858 RVA: 0x0059CC50 File Offset: 0x0059AE50
	public static GClass3709 CreateReferenceTree(GClass3714 root)
	{
		if (root.Children.Count != 0)
		{
			return new GClass3711
			{
				Node = root,
				Children = root.Children.Select(new Func<GClass3714, GClass3709>(GClass3709.CreateReferenceTree)).ToArray<GClass3709>()
			};
		}
		return new GClass3710
		{
			Node = root
		};
	}

	// Token: 0x170026EF RID: 9967
	// (get) Token: 0x0600E203 RID: 57859
	public abstract ENodeStatus CurrentStatus { get; }

	// Token: 0x0600E204 RID: 57860
	public abstract void SetSelectedRecursive(bool value);

	// Token: 0x0600E205 RID: 57861
	public abstract IEnumerable<GClass3709> GetSelected();

	// Token: 0x0600E206 RID: 57862
	public abstract void SetFilter(IEnumerable<LootableContainerParameters> filters);

	// Token: 0x0600E207 RID: 57863 RVA: 0x0020E57A File Offset: 0x0020C77A
	public GClass3709()
	{
	}

	// Token: 0x0400AADB RID: 43739
	public GClass3714 Node;

	// Token: 0x0400AADC RID: 43740
	public int Quantity;

	// Token: 0x0400AADD RID: 43741
	public int SpawnProbability;
}
