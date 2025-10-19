using System;

// Token: 0x02001A05 RID: 6661
public class SearchableItemTemplateClass : CompoundItemTemplateClass, GInterface405
{
	// Token: 0x17002216 RID: 8726
	// (get) Token: 0x0600CB92 RID: 52114 RVA: 0x001FE576 File Offset: 0x001FC776
	public bool BlocksEarpiece
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17002217 RID: 8727
	// (get) Token: 0x0600CB93 RID: 52115 RVA: 0x001FE579 File Offset: 0x001FC779
	public bool BlocksEyewear
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17002218 RID: 8728
	// (get) Token: 0x0600CB94 RID: 52116 RVA: 0x001FE57C File Offset: 0x001FC77C
	public bool BlocksFaceCover
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17002219 RID: 8729
	// (get) Token: 0x0600CB95 RID: 52117 RVA: 0x001FE57F File Offset: 0x001FC77F
	public bool BlocksHeadwear
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700221A RID: 8730
	// (get) Token: 0x0600CB96 RID: 52118 RVA: 0x001FE582 File Offset: 0x001FC782
	public bool BlocksArmorVest
	{
		get
		{
			return this.BlocksArmorVest;
		}
	}

	// Token: 0x04009EE0 RID: 40672
	public string SearchSound;

	// Token: 0x04009EE1 RID: 40673
	public bool BlocksArmorVest;
}
