using System;

// Token: 0x02001122 RID: 4386
public class GClass2090 : GClass2089
{
	// Token: 0x170014B6 RID: 5302
	// (get) Token: 0x060088BB RID: 35003 RVA: 0x001D311A File Offset: 0x001D131A
	public override int MagazineCount
	{
		get
		{
			return this.MagazineItemClass.ObservedMagazineCount;
		}
	}

	// Token: 0x060088BC RID: 35004 RVA: 0x001D3127 File Offset: 0x001D1327
	public override void InitializeVisualOnStart()
	{
		this.Int_4 = this.MagazineItemClass.Count;
		this.MagazineItemClass.ObservedMagazineCount = this.Int_4;
		base.InitializeVisualOnStart();
	}

	// Token: 0x060088BD RID: 35005 RVA: 0x001D3151 File Offset: 0x001D1351
	public override int GetBulletPositionForSpawnInBelt()
	{
		return this.MagazineItemClass.ObservedMagazineCount - 1;
	}

	// Token: 0x040071D7 RID: 29143
	[NonSerialized]
	public int Int_4;
}
