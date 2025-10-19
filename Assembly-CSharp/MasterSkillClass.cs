using System;
using EFT;
using UnityEngine;

// Token: 0x020011D9 RID: 4569
public class MasterSkillClass : AbstractSkillClass
{
	// Token: 0x170015D1 RID: 5585
	// (get) Token: 0x06008F67 RID: 36711 RVA: 0x001D8057 File Offset: 0x001D6257
	public int Int32_0
	{
		get
		{
			return this.MasteringGroup.Level2;
		}
	}

	// Token: 0x170015D2 RID: 5586
	// (get) Token: 0x06008F68 RID: 36712 RVA: 0x001D8064 File Offset: 0x001D6264
	public int Int32_1
	{
		get
		{
			return this.MasteringGroup.Level3;
		}
	}

	// Token: 0x06008F69 RID: 36713 RVA: 0x001D8071 File Offset: 0x001D6271
	public MasterSkillClass(BackendConfigSettingsClass.GClass1734 masteringGroup, SkillManager.SkillActionClass[] actions) : base(actions)
	{
		this.MasteringGroup = masteringGroup;
	}

	// Token: 0x06008F6A RID: 36714 RVA: 0x001D8081 File Offset: 0x001D6281
	public override int GetLevelForValue(float value)
	{
		if (value < (float)this.Int32_0)
		{
			return 0;
		}
		if (value >= (float)(this.Int32_0 + this.Int32_1))
		{
			return 2;
		}
		return 1;
	}

	// Token: 0x170015D3 RID: 5587
	// (get) Token: 0x06008F6B RID: 36715 RVA: 0x001D80A3 File Offset: 0x001D62A3
	public override float LevelProgress
	{
		get
		{
			if (base.Current >= (float)this.Int32_0)
			{
				return Mathf.Clamp01((base.Current - (float)this.Int32_0) / (float)this.Int32_1);
			}
			return base.Current / (float)this.Int32_0;
		}
	}

	// Token: 0x170015D4 RID: 5588
	// (get) Token: 0x06008F6C RID: 36716 RVA: 0x001D80DE File Offset: 0x001D62DE
	public int LevelingThreshold
	{
		get
		{
			if (base.Level != 0)
			{
				return this.Int32_1;
			}
			return this.Int32_0;
		}
	}

	// Token: 0x0400785C RID: 30812
	public readonly BackendConfigSettingsClass.GClass1734 MasteringGroup;
}
