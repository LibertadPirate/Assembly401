using System;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x02001454 RID: 5204
	[Serializable]
	public class SkillRequirement : Requirement
	{
		// Token: 0x1700190E RID: 6414
		// (get) Token: 0x0600A6CC RID: 42700 RVA: 0x001E6BC7 File Offset: 0x001E4DC7
		// (set) Token: 0x0600A6CD RID: 42701 RVA: 0x001E6BCF File Offset: 0x001E4DCF
		[JsonIgnore]
		public FakeSkill FakeSkill { get; set; }

		// Token: 0x1700190F RID: 6415
		// (get) Token: 0x0600A6CE RID: 42702 RVA: 0x004F5230 File Offset: 0x004F3430
		public ESkillId ESkillId_0
		{
			get
			{
				ESkillId result;
				Enum.TryParse<ESkillId>(this.SkillName, out result);
				return result;
			}
		}

		// Token: 0x17001910 RID: 6416
		// (get) Token: 0x0600A6CF RID: 42703 RVA: 0x001E6BD8 File Offset: 0x001E4DD8
		public override ERequirementType Type
		{
			get
			{
				return ERequirementType.Skill;
			}
		}

		// Token: 0x0600A6D0 RID: 42704 RVA: 0x004F524C File Offset: 0x004F344C
		public void Test(SkillManager value)
		{
			if (this.SkillManager != value)
			{
				this.SkillManager = value;
				this.RealSkill = this.SkillManager.GetSkill(this.ESkillId_0);
			}
			if (this.FakeSkill == null)
			{
				this.FakeSkill = new FakeSkill(value.GetSkill(this.ESkillId_0), this.SkillLevel);
			}
			base.TestRequirement(this.RealSkill.Level, this.SkillLevel);
		}

		// Token: 0x040086F3 RID: 34547
		[JsonProperty("skillName")]
		public string SkillName;

		// Token: 0x040086F4 RID: 34548
		[JsonProperty("skillLevel")]
		public int SkillLevel;

		// Token: 0x040086F6 RID: 34550
		[NonSerialized]
		public SkillManager SkillManager;

		// Token: 0x040086F7 RID: 34551
		[NonSerialized]
		public SkillClass RealSkill;
	}
}
