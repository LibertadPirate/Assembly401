using System;
using EFT;

// Token: 0x02000FB4 RID: 4020
public class GClass1827 : GClass1817
{
	// Token: 0x17001270 RID: 4720
	// (get) Token: 0x06007D1E RID: 32030 RVA: 0x001CB86A File Offset: 0x001C9A6A
	public override Enum TargetType
	{
		get
		{
			return this.SkillType;
		}
	}

	// Token: 0x17001271 RID: 4721
	// (get) Token: 0x06007D1F RID: 32031 RVA: 0x001CB877 File Offset: 0x001C9A77
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.SkillGroupLevelingBoost;
		}
	}

	// Token: 0x17001272 RID: 4722
	// (get) Token: 0x06007D20 RID: 32032 RVA: 0x001CB87B File Offset: 0x001C9A7B
	public override string ValueFormat
	{
		get
		{
			return this.SkillType.ToString().Localized(null) + ", " + base.ValueFormat;
		}
	}

	// Token: 0x06007D21 RID: 32033 RVA: 0x001CB8A4 File Offset: 0x001C9AA4
	public GClass1827(ProfileBonusesClass descriptor) : base(descriptor)
	{
		this.SkillType = descriptor.SkillType.Value;
	}

	// Token: 0x06007D22 RID: 32034 RVA: 0x001CB8BE File Offset: 0x001C9ABE
	public override ProfileBonusesClass ToDescriptor()
	{
		ProfileBonusesClass profileBonusesClass = base.ToDescriptor();
		profileBonusesClass.SkillType = new ESkillClass?(this.SkillType);
		return profileBonusesClass;
	}

	// Token: 0x04006A7F RID: 27263
	public readonly ESkillClass SkillType;
}
