using System;
using EFT.Interactive;

// Token: 0x02001D14 RID: 7444
public struct GStruct437
{
	// Token: 0x17002763 RID: 10083
	// (get) Token: 0x0600E400 RID: 58368 RVA: 0x0020F964 File Offset: 0x0020DB64
	public bool HasSelfFlag
	{
		get
		{
			return (this.RelationType & EVolumeRelationsMask.Self) > (EVolumeRelationsMask)0;
		}
	}

	// Token: 0x17002764 RID: 10084
	// (get) Token: 0x0600E401 RID: 58369 RVA: 0x0020F971 File Offset: 0x0020DB71
	public bool HasConnectedFlag
	{
		get
		{
			return (this.RelationType & EVolumeRelationsMask.Connected) > (EVolumeRelationsMask)0;
		}
	}

	// Token: 0x17002765 RID: 10085
	// (get) Token: 0x0600E402 RID: 58370 RVA: 0x0020F97E File Offset: 0x0020DB7E
	public bool HasVerticalFlag
	{
		get
		{
			return (this.RelationType & EVolumeRelationsMask.Vertical) > (EVolumeRelationsMask)0;
		}
	}

	// Token: 0x17002766 RID: 10086
	// (get) Token: 0x0600E403 RID: 58371 RVA: 0x0020F98B File Offset: 0x0020DB8B
	public bool HasStairsFlag
	{
		get
		{
			return (this.RelationType & EVolumeRelationsMask.Stairs) > (EVolumeRelationsMask)0;
		}
	}

	// Token: 0x17002767 RID: 10087
	// (get) Token: 0x0600E404 RID: 58372 RVA: 0x0020F999 File Offset: 0x0020DB99
	public bool HasIsolatedFlag
	{
		get
		{
			return (this.RelationType & EVolumeRelationsMask.Isolated) > (EVolumeRelationsMask)0;
		}
	}

	// Token: 0x17002768 RID: 10088
	// (get) Token: 0x0600E405 RID: 58373 RVA: 0x0020F9A7 File Offset: 0x0020DBA7
	public bool HasNone
	{
		get
		{
			return this.RelationType == EVolumeRelationsMask.NotRelative;
		}
	}

	// Token: 0x0400AC2C RID: 44076
	public EVolumeRelationsMask RelationType;

	// Token: 0x0400AC2D RID: 44077
	public float Audibility;

	// Token: 0x0400AC2E RID: 44078
	public bool UseManualAudibilitySettings;
}
