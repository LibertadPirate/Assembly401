using System;
using System.Collections.Generic;
using System.Linq;
using EFT.Interactive;

// Token: 0x02001D0C RID: 7436
public abstract class GClass3717
{
	// Token: 0x0600E3D4 RID: 58324 RVA: 0x005A2840 File Offset: 0x005A0A40
	public static GClass3717 CreateReferenceTree(GClass3714 root)
	{
		if (root.Children.Count != 0)
		{
			return new GClass3719
			{
				Node = root,
				Children = root.Children.Select(new Func<GClass3714, GClass3717>(GClass3717.CreateReferenceTree)).ToArray<GClass3717>()
			};
		}
		return new GClass3718
		{
			Node = root
		};
	}

	// Token: 0x1700275A RID: 10074
	// (get) Token: 0x0600E3D5 RID: 58325
	public abstract ENodeStatus CurrentStatus { get; }

	// Token: 0x0600E3D6 RID: 58326
	public abstract void SetSelected(bool value);

	// Token: 0x0600E3D7 RID: 58327
	public abstract void SetFilter(IEnumerable<string> filters);

	// Token: 0x0600E3D8 RID: 58328
	public abstract IEnumerable<GClass3717> GetSelected();

	// Token: 0x0600E3D9 RID: 58329
	public abstract void GetSelectedLeavesNonAlloc(List<GClass3717> list);

	// Token: 0x0600E3DA RID: 58330 RVA: 0x0020F7A2 File Offset: 0x0020D9A2
	public GClass3717()
	{
	}

	// Token: 0x0400AC19 RID: 44057
	public GClass3714 Node;
}
