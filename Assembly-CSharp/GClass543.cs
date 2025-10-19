using System;
using System.Globalization;
using System.Runtime.CompilerServices;

// Token: 0x020003CB RID: 971
public class GClass543
{
	// Token: 0x1700052C RID: 1324
	// (get) Token: 0x06001F51 RID: 8017 RVA: 0x0018BB26 File Offset: 0x00189D26
	// (set) Token: 0x06001F52 RID: 8018 RVA: 0x0018BB2E File Offset: 0x00189D2E
	public bool Visible { get; set; }

	// Token: 0x1700052D RID: 1325
	// (get) Token: 0x06001F54 RID: 8020 RVA: 0x0018BB4F File Offset: 0x00189D4F
	// (set) Token: 0x06001F53 RID: 8019 RVA: 0x0018BB37 File Offset: 0x00189D37
	public EEnemyPartVisibleType VisibleType
	{
		get
		{
			return this.EenemyPartVisibleType_0;
		}
		set
		{
			this.EenemyPartVisibleType_0 = value;
			this.Visible = (this.EenemyPartVisibleType_0 > EEnemyPartVisibleType.NotVisible);
		}
	}

	// Token: 0x06001F55 RID: 8021 RVA: 0x0018BB57 File Offset: 0x00189D57
	public GClass543(EEnemyPartVisibleType visibleType, bool canShoot, float visibilityLevel)
	{
		this.VisibleType = visibleType;
		this.CanShoot = canShoot;
		this.VisibilityLevel = visibilityLevel;
	}

	// Token: 0x06001F56 RID: 8022 RVA: 0x002F3BC8 File Offset: 0x002F1DC8
	public override string ToString()
	{
		return string.Format("vis: {0,-5} | type: {1} | shoot: {2,-5} | lvl: {3,-6}", new object[]
		{
			this.Visible,
			this.VisibleType.GetSymbol(),
			this.CanShoot,
			this.VisibilityLevel.ToString("F2", CultureInfo.InvariantCulture)
		});
	}

	// Token: 0x04001694 RID: 5780
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001695 RID: 5781
	public bool CanShoot;

	// Token: 0x04001696 RID: 5782
	public float VisibilityLevel;

	// Token: 0x04001697 RID: 5783
	[NonSerialized]
	public EEnemyPartVisibleType EenemyPartVisibleType_0;
}
