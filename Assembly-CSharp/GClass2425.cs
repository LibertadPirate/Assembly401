using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Hideout;

// Token: 0x020013BB RID: 5051
public class GClass2425
{
	// Token: 0x0600A1D2 RID: 41426 RVA: 0x004E6CB8 File Offset: 0x004E4EB8
	public void Init(Profile profile, HideoutClass hideout)
	{
		this.SkillManager_0 = profile.Skills;
		this.HideoutClass = hideout;
		this.Gclass2437_0 = this.HideoutClass.ProductionController;
		this.SkillManager_0.OnSkillLevelChanged += this.method_0;
		foreach (AreaData areaData in this.HideoutClass.AreaDatas)
		{
			List<GClass2431> areaProducers = this.Gclass2437_0.GetAreaProducers(areaData);
			if (!areaProducers.IsNullOrEmpty<GClass2431>())
			{
				this.Dictionary_0.Add(areaData, areaProducers);
			}
			GClass2447 areaBehaviour = areaData.Template.AreaBehaviour;
			GInterface253 ginterface = areaData.Template.AreaBehaviour as GInterface253;
			if (ginterface != null)
			{
				EAreaType type = areaBehaviour.Data.Template.Type;
				this.Dictionary_1.Add(type, ginterface.ResourceConsumer);
			}
		}
		this.method_1(this.SkillManager_0.HideoutManagement);
		this.method_1(this.SkillManager_0.Crafting);
		this.method_1(this.SkillManager_0.Charisma);
	}

	// Token: 0x0600A1D3 RID: 41427 RVA: 0x004E6DE4 File Offset: 0x004E4FE4
	public void DeInit()
	{
		this.SkillManager_0.OnSkillLevelChanged -= this.method_0;
		this.HideoutClass = null;
		this.Gclass2437_0 = null;
		this.SkillManager_0 = null;
		this.Dictionary_1.Clear();
		this.Dictionary_0.Clear();
	}

	// Token: 0x0600A1D4 RID: 41428 RVA: 0x001E3845 File Offset: 0x001E1A45
	public void method_0(AbstractSkillClass baseSkill)
	{
		this.method_1(baseSkill as SkillClass);
	}

	// Token: 0x0600A1D5 RID: 41429 RVA: 0x004E6E34 File Offset: 0x004E5034
	public void method_1(SkillClass skill)
	{
		if (skill == null)
		{
			return;
		}
		SkillManager.SkillBuffAbstractClass[] buffs = skill.Buffs;
		int i = 0;
		while (i < buffs.Length)
		{
			SkillManager.SkillBuffAbstractClass skillBuffAbstractClass = buffs[i];
			EBuffId id = skillBuffAbstractClass.Id;
			if (id != EBuffId.CharismaScavCaseDiscount)
			{
				switch (id)
				{
				case EBuffId.HideoutResourceConsumption:
					HideoutClass.Class404.Instance.LogInfo("Consumption reduction buff: {0}", new object[]
					{
						skillBuffAbstractClass.ValueObj
					});
					using (Dictionary<EAreaType, GClass2418>.Enumerator enumerator = this.Dictionary_1.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<EAreaType, GClass2418> keyValuePair = enumerator.Current;
							EAreaType eareaType;
							GClass2418 gclass;
							keyValuePair.Deconstruct(out eareaType, out gclass);
							gclass.ConsumptionReduction = (float)skillBuffAbstractClass.ValueObj;
						}
						goto IL_2FE;
					}
					break;
				case EBuffId.HideoutZoneBonusBoost:
				case EBuffId.HideoutExtraSlots:
					goto IL_2FE;
				case EBuffId.CraftingElite:
					break;
				case EBuffId.CraftingSingleTimeReduce:
					goto IL_165;
				case EBuffId.CraftingContinueTimeReduce:
					goto IL_1E4;
				default:
					goto IL_2FE;
				}
				if ((bool)skillBuffAbstractClass.ValueObj == this.Bool_0)
				{
					goto IL_2FE;
				}
				this.Bool_0 = (bool)skillBuffAbstractClass.ValueObj;
				if (!this.Bool_0)
				{
					goto IL_2FE;
				}
				using (Dictionary<AreaData, List<GClass2431>>.Enumerator enumerator2 = this.Dictionary_0.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						KeyValuePair<AreaData, List<GClass2431>> keyValuePair2 = enumerator2.Current;
						AreaData areaData;
						List<GClass2431> source;
						keyValuePair2.Deconstruct(out areaData, out source);
						foreach (GClass2433 gclass2 in source.OfType<GClass2433>())
						{
							gclass2.SetExtraAvailableProductions();
						}
					}
					goto IL_2FE;
				}
				IL_165:
				using (Dictionary<AreaData, List<GClass2431>>.Enumerator enumerator2 = this.Dictionary_0.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						KeyValuePair<AreaData, List<GClass2431>> keyValuePair2 = enumerator2.Current;
						AreaData areaData;
						List<GClass2431> source;
						keyValuePair2.Deconstruct(out areaData, out source);
						foreach (GClass2433 gclass3 in source.OfType<GClass2433>())
						{
							gclass3.UpdateProductionTimeReduction((float)skillBuffAbstractClass.ValueObj);
						}
					}
					goto IL_2FE;
				}
				IL_1E4:
				using (Dictionary<AreaData, List<GClass2431>>.Enumerator enumerator2 = this.Dictionary_0.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						KeyValuePair<AreaData, List<GClass2431>> keyValuePair2 = enumerator2.Current;
						AreaData areaData;
						List<GClass2431> source;
						keyValuePair2.Deconstruct(out areaData, out source);
						foreach (GClass2431 gclass4 in source.Where(new Func<GClass2431, bool>(GClass2425.Class1926.class1926_0.method_0)))
						{
							gclass4.UpdateProductionTimeReduction((float)skillBuffAbstractClass.ValueObj);
						}
					}
					goto IL_2FE;
				}
				goto IL_282;
			}
			goto IL_282;
			IL_2FE:
			i++;
			continue;
			IL_282:
			foreach (KeyValuePair<AreaData, List<GClass2431>> keyValuePair2 in this.Dictionary_0)
			{
				KeyValuePair<AreaData, List<GClass2431>> keyValuePair2;
				AreaData areaData;
				List<GClass2431> source;
				keyValuePair2.Deconstruct(out areaData, out source);
				foreach (GClass2436 gclass5 in source.OfType<GClass2436>())
				{
					gclass5.UpdateScavCaseDiscount((float)skillBuffAbstractClass.ValueObj);
				}
			}
			goto IL_2FE;
		}
	}

	// Token: 0x040083DE RID: 33758
	[NonSerialized]
	public Dictionary<AreaData, List<GClass2431>> Dictionary_0 = new Dictionary<AreaData, List<GClass2431>>();

	// Token: 0x040083DF RID: 33759
	[NonSerialized]
	public Dictionary<EAreaType, GClass2418> Dictionary_1 = new Dictionary<EAreaType, GClass2418>();

	// Token: 0x040083E0 RID: 33760
	[NonSerialized]
	public SkillManager SkillManager_0;

	// Token: 0x040083E1 RID: 33761
	[NonSerialized]
	public GClass2437 Gclass2437_0;

	// Token: 0x040083E2 RID: 33762
	[NonSerialized]
	public HideoutClass HideoutClass;

	// Token: 0x040083E3 RID: 33763
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002D8B RID: 11659
	[CompilerGenerated]
	[Serializable]
	public class Class1926
	{
		// Token: 0x060133D1 RID: 78801 RVA: 0x006BB96C File Offset: 0x006B9B6C
		public bool method_0(GClass2431 x)
		{
			GClass2434 gclass = x as GClass2434;
			return gclass != null && !(gclass is GClass2435);
		}

		// Token: 0x0400FE11 RID: 65041
		public static readonly GClass2425.Class1926 class1926_0 = new GClass2425.Class1926();

		// Token: 0x0400FE12 RID: 65042
		public static Func<GClass2431, bool> func_0;
	}
}
