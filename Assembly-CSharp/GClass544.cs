using System;
using System.Globalization;
using UnityEngine;

// Token: 0x020003CC RID: 972
public class GClass544 : IDisposable
{
	// Token: 0x1700052E RID: 1326
	// (get) Token: 0x06001F58 RID: 8024 RVA: 0x0018BB94 File Offset: 0x00189D94
	// (set) Token: 0x06001F57 RID: 8023 RVA: 0x0018BB74 File Offset: 0x00189D74
	public bool BotToTargetLineOfSight
	{
		get
		{
			return this.Bool_0;
		}
		set
		{
			this.Bool_0 = value;
			this.HasLineOfSight = (this.Bool_0 && this.Bool_1);
		}
	}

	// Token: 0x1700052F RID: 1327
	// (get) Token: 0x06001F5A RID: 8026 RVA: 0x0018BBBC File Offset: 0x00189DBC
	// (set) Token: 0x06001F59 RID: 8025 RVA: 0x0018BB9C File Offset: 0x00189D9C
	public bool TargetToBotLineOfSight
	{
		get
		{
			return this.Bool_1;
		}
		set
		{
			this.Bool_1 = value;
			this.HasLineOfSight = (this.Bool_0 && this.Bool_1);
		}
	}

	// Token: 0x06001F5B RID: 8027 RVA: 0x002F3C28 File Offset: 0x002F1E28
	public void Dispose()
	{
		this.BotToTargetLineOfSight = false;
		this.TargetToBotHit = default(RaycastHit);
		this.TargetToBotLineOfSight = false;
		this.BotToTargetHit = default(RaycastHit);
		this.BotToTargetObstacleType = ELookObstacleType.None;
		this.TargetToBotObstacleType = ELookObstacleType.None;
		this.IsGreen = false;
		this.Bool_0 = false;
		this.Bool_1 = false;
	}

	// Token: 0x06001F5C RID: 8028 RVA: 0x002F3C80 File Offset: 0x002F1E80
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"los_all: ",
			this.HasLineOfSight.ToString(),
			" los_b-t: ",
			this.BotToTargetLineOfSight.ToString(),
			" los_t-b: ",
			this.TargetToBotLineOfSight.ToString(),
			" isGreen:",
			this.IsGreen.ToString(),
			" greenK:",
			this.GreenK.ToString(CultureInfo.InvariantCulture),
			" grassDistance:",
			this.GreenDistance.ToString(CultureInfo.InvariantCulture)
		});
	}

	// Token: 0x04001698 RID: 5784
	public bool HasLineOfSight;

	// Token: 0x04001699 RID: 5785
	public RaycastHit TargetToBotHit;

	// Token: 0x0400169A RID: 5786
	public RaycastHit BotToTargetHit;

	// Token: 0x0400169B RID: 5787
	public ELookObstacleType BotToTargetObstacleType;

	// Token: 0x0400169C RID: 5788
	public ELookObstacleType TargetToBotObstacleType;

	// Token: 0x0400169D RID: 5789
	public bool IsGreen;

	// Token: 0x0400169E RID: 5790
	public float GreenDistance;

	// Token: 0x0400169F RID: 5791
	public float GreenK;

	// Token: 0x040016A0 RID: 5792
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040016A1 RID: 5793
	[NonSerialized]
	public bool Bool_1;
}
