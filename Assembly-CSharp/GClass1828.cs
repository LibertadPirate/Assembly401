using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x02000FB5 RID: 4021
public class GClass1828 : GClass1817
{
	// Token: 0x17001273 RID: 4723
	// (get) Token: 0x06007D23 RID: 32035 RVA: 0x001CB8D7 File Offset: 0x001C9AD7
	public override Enum TargetType
	{
		get
		{
			return this.SkillName;
		}
	}

	// Token: 0x17001274 RID: 4724
	// (get) Token: 0x06007D24 RID: 32036 RVA: 0x001CB8E4 File Offset: 0x001C9AE4
	public override EBonusType BonusType
	{
		get
		{
			return EBonusType.SkillLevelingBoost;
		}
	}

	// Token: 0x17001275 RID: 4725
	// (get) Token: 0x06007D25 RID: 32037 RVA: 0x001CB8E8 File Offset: 0x001C9AE8
	public override string ValueFormat
	{
		get
		{
			return this.SkillName.ToString().Localized(null) + ", " + base.ValueFormat;
		}
	}

	// Token: 0x06007D26 RID: 32038 RVA: 0x001CB911 File Offset: 0x001C9B11
	public GClass1828(ProfileBonusesClass descriptor) : base(descriptor)
	{
		this.SkillName = descriptor.SkillName.Value;
	}

	// Token: 0x06007D27 RID: 32039 RVA: 0x001CB92B File Offset: 0x001C9B2B
	public override ProfileBonusesClass ToDescriptor()
	{
		ProfileBonusesClass profileBonusesClass = base.ToDescriptor();
		profileBonusesClass.SkillName = new ESkillId?(this.SkillName);
		return profileBonusesClass;
	}

	// Token: 0x04006A80 RID: 27264
	[JsonProperty("skillName")]
	public ESkillId SkillName;
}
