using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x020001D1 RID: 465
public class GClass402
{
	// Token: 0x06000A99 RID: 2713 RVA: 0x0017CA84 File Offset: 0x0017AC84
	public GClass402(BotOwner owner)
	{
		this.BotOwner_0 = owner;
	}

	// Token: 0x06000A9A RID: 2714 RVA: 0x0017CA9E File Offset: 0x0017AC9E
	public string GetLastNode()
	{
		return "zero";
	}

	// Token: 0x06000A9B RID: 2715 RVA: 0x0017CAA5 File Offset: 0x0017ACA5
	public void Init()
	{
		this.DebugCoversChecker = new GClass409(this.BotOwner_0);
	}

	// Token: 0x06000A9C RID: 2716 RVA: 0x0017CAB8 File Offset: 0x0017ACB8
	public void Stuck(Vector3 position)
	{
	}

	// Token: 0x06000A9D RID: 2717 RVA: 0x0017CABA File Offset: 0x0017ACBA
	public void SetLastSearch(HashSet<CustomNavigationPoint> nearGroups, Vector3 CenterPos, CustomNavigationPoint betterPoint)
	{
	}

	// Token: 0x06000A9E RID: 2718 RVA: 0x0017CABC File Offset: 0x0017ACBC
	public void TryDrawLastSearchData()
	{
		if (this.Gclass401_0 != null)
		{
			GClass369.DrawGroups(this.Gclass401_0.AllSavePoints, this.Gclass401_0.CenterSearch, this.Gclass401_0.MaxPoint, this.Gclass401_0._searchBeforeHide);
		}
	}

	// Token: 0x06000A9F RID: 2719 RVA: 0x0017CAF7 File Offset: 0x0017ACF7
	public void SetLastSearchBeforeHide(HashSet<CustomNavigationPoint> nearGroups)
	{
	}

	// Token: 0x06000AA0 RID: 2720 RVA: 0x0017CAF9 File Offset: 0x0017ACF9
	public void Dispose()
	{
		GClass409 debugCoversChecker = this.DebugCoversChecker;
		if (debugCoversChecker != null)
		{
			debugCoversChecker.Dispose();
		}
		EditorsCoverPointDebugDataClass editorsCoverPointDebugData = this.EditorsCoverPointDebugData;
		if (editorsCoverPointDebugData != null)
		{
			editorsCoverPointDebugData.Dispose();
		}
		HashSet<GClass367> hashSet_ = this.HashSet_0;
		if (hashSet_ == null)
		{
			return;
		}
		hashSet_.Clear();
	}

	// Token: 0x040008C6 RID: 2246
	public GClass409 DebugCoversChecker;

	// Token: 0x040008C7 RID: 2247
	public EditorsCoverPointDebugDataClass EditorsCoverPointDebugData;

	// Token: 0x040008C8 RID: 2248
	[NonSerialized]
	public GClass401 Gclass401_0;

	// Token: 0x040008C9 RID: 2249
	[NonSerialized]
	public BotOwner BotOwner_0;

	// Token: 0x040008CA RID: 2250
	[NonSerialized]
	public HashSet<GClass367> HashSet_0 = new HashSet<GClass367>();
}
