using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using EFT.Hideout;
using Newtonsoft.Json;

// Token: 0x020013BF RID: 5055
public class GClass2427
{
	// Token: 0x170017E7 RID: 6119
	// (get) Token: 0x0600A1E1 RID: 41441 RVA: 0x001E3879 File Offset: 0x001E1A79
	public bool Processing
	{
		get
		{
			return !this.Completed && this.CompleteTimestamp != 0;
		}
	}

	// Token: 0x170017E8 RID: 6120
	// (get) Token: 0x0600A1E2 RID: 41442 RVA: 0x001E388E File Offset: 0x001E1A8E
	public bool Waiting
	{
		get
		{
			return !this.Completed && this.CompleteTimestamp == 0;
		}
	}

	// Token: 0x0600A1E3 RID: 41443 RVA: 0x004E71B8 File Offset: 0x004E53B8
	[OnSerializing]
	public void method_0(StreamingContext context)
	{
		SkillBonusAbstractClass[] bonuses = this.Bonuses;
		ProfileBonusesClass[] gclass2228_;
		if (bonuses != null)
		{
			if ((gclass2228_ = bonuses.Select(new Func<SkillBonusAbstractClass, ProfileBonusesClass>(GClass2427.Class1927.class1927_0.method_0)).ToArray<ProfileBonusesClass>()) != null)
			{
				goto IL_40;
			}
		}
		gclass2228_ = Array.Empty<ProfileBonusesClass>();
		IL_40:
		this.Gclass2228_0 = gclass2228_;
	}

	// Token: 0x0600A1E4 RID: 41444 RVA: 0x004E720C File Offset: 0x004E540C
	[OnDeserialized]
	public void method_1(StreamingContext context)
	{
		ProfileBonusesClass[] gclass2228_ = this.Gclass2228_0;
		SkillBonusAbstractClass[] bonuses;
		if (gclass2228_ != null)
		{
			if ((bonuses = gclass2228_.Select(new Func<ProfileBonusesClass, SkillBonusAbstractClass>(GClass2427.Class1927.class1927_0.method_1)).ToArray<SkillBonusAbstractClass>()) != null)
			{
				goto IL_40;
			}
		}
		bonuses = Array.Empty<SkillBonusAbstractClass>();
		IL_40:
		this.Bonuses = bonuses;
	}

	// Token: 0x0600A1E5 RID: 41445 RVA: 0x001E38A3 File Offset: 0x001E1AA3
	public int TimeLeft()
	{
		if (this.CompleteTimestamp == 0)
		{
			return 0;
		}
		return this.CompleteTimestamp - EFTDateTimeClass.UtcNowUnixInt;
	}

	// Token: 0x0600A1E6 RID: 41446 RVA: 0x001E38BB File Offset: 0x001E1ABB
	public int TimePassed()
	{
		if (this.CompleteTimestamp == 0)
		{
			return this.ImprovementTime;
		}
		return this.ImprovementTime - this.TimeLeft();
	}

	// Token: 0x0600A1E7 RID: 41447 RVA: 0x001E38D9 File Offset: 0x001E1AD9
	public void UpdateData(HideoutImprovementsDataClass value)
	{
		this.Completed = value.Completed;
		this.CompleteTimestamp = value.CompleteTimestamp;
	}

	// Token: 0x0600A1E8 RID: 41448 RVA: 0x001E38F3 File Offset: 0x001E1AF3
	public void ClearData()
	{
		this.Completed = false;
		this.CompleteTimestamp = 0;
	}

	// Token: 0x040083E5 RID: 33765
	[JsonProperty("id")]
	public string Id;

	// Token: 0x040083E6 RID: 33766
	[JsonProperty("requirements")]
	public Requirement[] Requirements;

	// Token: 0x040083E7 RID: 33767
	[JsonProperty("bonuses")]
	public ProfileBonusesClass[] Gclass2228_0;

	// Token: 0x040083E8 RID: 33768
	[JsonIgnore]
	public SkillBonusAbstractClass[] Bonuses;

	// Token: 0x040083E9 RID: 33769
	[JsonProperty("improvementTime")]
	public int ImprovementTime;

	// Token: 0x040083EA RID: 33770
	[JsonIgnore]
	public bool Completed;

	// Token: 0x040083EB RID: 33771
	[JsonIgnore]
	public int CompleteTimestamp;

	// Token: 0x02002D8C RID: 11660
	[CompilerGenerated]
	[Serializable]
	public class Class1927
	{
		// Token: 0x060133D4 RID: 78804 RVA: 0x00248E2A File Offset: 0x0024702A
		public ProfileBonusesClass method_0(SkillBonusAbstractClass bonus)
		{
			return bonus.ToDescriptor();
		}

		// Token: 0x060133D5 RID: 78805 RVA: 0x00248E32 File Offset: 0x00247032
		public SkillBonusAbstractClass method_1(ProfileBonusesClass bonus)
		{
			return bonus.ToBonus();
		}

		// Token: 0x0400FE13 RID: 65043
		public static readonly GClass2427.Class1927 class1927_0 = new GClass2427.Class1927();

		// Token: 0x0400FE14 RID: 65044
		public static Func<SkillBonusAbstractClass, ProfileBonusesClass> func_0;

		// Token: 0x0400FE15 RID: 65045
		public static Func<ProfileBonusesClass, SkillBonusAbstractClass> func_1;
	}
}
