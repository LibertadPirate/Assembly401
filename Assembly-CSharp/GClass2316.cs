using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Hideout;
using Newtonsoft.Json;

// Token: 0x0200124D RID: 4685
public class GClass2316 : ISerializer<Stage>
{
	// Token: 0x0600939A RID: 37786 RVA: 0x004B7F44 File Offset: 0x004B6144
	public Stage Deserialize()
	{
		Requirement[] source = this.Requirement_0 ?? Array.Empty<Requirement>();
		ProfileBonusesClass[] gclass2228_ = this.Gclass2228_0;
		List<SkillBonusAbstractClass> list_;
		if (gclass2228_ != null)
		{
			if ((list_ = gclass2228_.Select(new Func<ProfileBonusesClass, SkillBonusAbstractClass>(GClass2316.Class1535.class1535_0.method_0)).ToList<SkillBonusAbstractClass>()) != null)
			{
				goto IL_50;
			}
		}
		list_ = new List<SkillBonusAbstractClass>();
		IL_50:
		this.List_0 = list_;
		Requirement[] source2 = this.Requirement_1 ?? Array.Empty<Requirement>();
		HideoutControllerClass[] source3 = this.Gclass2450_0 ?? Array.Empty<HideoutControllerClass>();
		GClass2427[] source4 = this.Gclass2427_0 ?? Array.Empty<GClass2427>();
		return new Stage
		{
			Requirements = new RelatedRequirements
			{
				Data = source.ToList<Requirement>()
			},
			Bonuses = new RelatedBonuses
			{
				Data = this.List_0
			},
			ConstructionTime = new RelatedConstructionTime
			{
				Data = this.Float_0
			},
			Boost = new RelatedBoost
			{
				Data = source2.ToList<Requirement>()
			},
			FuelSupply = new RelatedFuelSupply
			{
				Data = source3.ToList<HideoutControllerClass>()
			},
			Improvements = new RelatedImprovement
			{
				Data = source4.ToList<GClass2427>()
			},
			StartTime = EFTDateTimeClass.UniversalDateTimeFromUnixTime(this.Double_0),
			AutoUpgrade = this.Bool_0,
			DisplayInterface = this.Bool_1
		};
	}

	// Token: 0x0600939B RID: 37787 RVA: 0x004B8090 File Offset: 0x004B6290
	public object Serialize(Stage stage)
	{
		this.Requirement_0 = stage.Requirements.Data.ToArray();
		RelatedBonuses bonuses = stage.Bonuses;
		ProfileBonusesClass[] gclass2228_;
		if (bonuses != null)
		{
			if ((gclass2228_ = bonuses.Data.Select(new Func<SkillBonusAbstractClass, ProfileBonusesClass>(GClass2316.Class1535.class1535_0.method_1)).ToArray<ProfileBonusesClass>()) != null)
			{
				goto IL_5B;
			}
		}
		gclass2228_ = Array.Empty<ProfileBonusesClass>();
		IL_5B:
		this.Gclass2228_0 = gclass2228_;
		this.Float_0 = stage.ConstructionTime.Data;
		this.Requirement_1 = stage.Boost.Data.ToArray();
		this.Gclass2450_0 = stage.FuelSupply.Data.ToArray();
		this.Double_0 = stage.StartTime.ToUnixTime();
		this.Bool_0 = stage.AutoUpgrade;
		this.Bool_1 = stage.DisplayInterface;
		return this;
	}

	// Token: 0x04007B43 RID: 31555
	[JsonProperty("requirements")]
	public Requirement[] Requirement_0;

	// Token: 0x04007B44 RID: 31556
	[JsonProperty("bonuses")]
	public ProfileBonusesClass[] Gclass2228_0;

	// Token: 0x04007B45 RID: 31557
	[JsonProperty("constructionTime")]
	public float Float_0;

	// Token: 0x04007B46 RID: 31558
	[JsonProperty("boost")]
	public Requirement[] Requirement_1;

	// Token: 0x04007B47 RID: 31559
	[JsonProperty("fuelSupply")]
	public HideoutControllerClass[] Gclass2450_0;

	// Token: 0x04007B48 RID: 31560
	[JsonProperty("improvements")]
	public GClass2427[] Gclass2427_0;

	// Token: 0x04007B49 RID: 31561
	[JsonProperty("startTime")]
	public double Double_0;

	// Token: 0x04007B4A RID: 31562
	[JsonProperty("autoUpgrade")]
	public bool Bool_0;

	// Token: 0x04007B4B RID: 31563
	[JsonProperty("displayInterface")]
	public bool Bool_1;

	// Token: 0x04007B4C RID: 31564
	[NonSerialized]
	public List<SkillBonusAbstractClass> List_0;

	// Token: 0x02002B38 RID: 11064
	[CompilerGenerated]
	[Serializable]
	public class Class1535
	{
		// Token: 0x06012C16 RID: 76822 RVA: 0x00244016 File Offset: 0x00242216
		public SkillBonusAbstractClass method_0(ProfileBonusesClass bonus)
		{
			return bonus.ToBonus();
		}

		// Token: 0x06012C17 RID: 76823 RVA: 0x0024401E File Offset: 0x0024221E
		public ProfileBonusesClass method_1(SkillBonusAbstractClass bonus)
		{
			return bonus.ToDescriptor();
		}

		// Token: 0x0400F54A RID: 62794
		public static readonly GClass2316.Class1535 class1535_0 = new GClass2316.Class1535();

		// Token: 0x0400F54B RID: 62795
		public static Func<ProfileBonusesClass, SkillBonusAbstractClass> func_0;

		// Token: 0x0400F54C RID: 62796
		public static Func<SkillBonusAbstractClass, ProfileBonusesClass> func_1;
	}
}
