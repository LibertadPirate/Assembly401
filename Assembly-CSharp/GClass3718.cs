using System;
using System.Collections.Generic;
using System.Linq;
using EFT.Interactive;

// Token: 0x02001D0D RID: 7437
public class GClass3718 : GClass3717
{
	// Token: 0x1700275B RID: 10075
	// (get) Token: 0x0600E3DB RID: 58331 RVA: 0x0020F7AA File Offset: 0x0020D9AA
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

	// Token: 0x0600E3DC RID: 58332 RVA: 0x0020F7B7 File Offset: 0x0020D9B7
	public override void SetFilter(IEnumerable<string> filters)
	{
		this.SetSelected(filters.Contains(this.Node.Id));
	}

	// Token: 0x0600E3DD RID: 58333 RVA: 0x0020F7D0 File Offset: 0x0020D9D0
	public override void SetSelected(bool value)
	{
		this.Bool_0 = value;
	}

	// Token: 0x0600E3DE RID: 58334 RVA: 0x0020F7D9 File Offset: 0x0020D9D9
	public override IEnumerable<GClass3717> GetSelected()
	{
		if (!this.Bool_0)
		{
			return Enumerable.Empty<GClass3717>();
		}
		return Enumerable.Repeat<GClass3717>(this, 1);
	}

	// Token: 0x0600E3DF RID: 58335 RVA: 0x0020F7F0 File Offset: 0x0020D9F0
	public override void GetSelectedLeavesNonAlloc(List<GClass3717> list)
	{
		if (this.Bool_0)
		{
			list.Add(this);
		}
	}

	// Token: 0x0400AC1A RID: 44058
	[NonSerialized]
	public bool Bool_0;
}
