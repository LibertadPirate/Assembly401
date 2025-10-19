using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200145C RID: 5212
	[Serializable]
	public class Stage
	{
		// Token: 0x1700191B RID: 6427
		// (get) Token: 0x0600A6F7 RID: 42743 RVA: 0x004F5728 File Offset: 0x004F3928
		[JsonIgnore]
		public Dictionary<EPanelType, Func<RelatedData>> Data
		{
			get
			{
				Dictionary<EPanelType, Func<RelatedData>> result;
				if ((result = this.Data_1) == null)
				{
					Dictionary<EPanelType, Func<RelatedData>> dictionary = new Dictionary<EPanelType, Func<RelatedData>>();
					dictionary.Add(EPanelType.Description, new Func<RelatedData>(Stage.Class2010.class2010_0.method_0));
					dictionary.Add(EPanelType.Requirements, new Func<RelatedData>(this.method_0));
					dictionary.Add(EPanelType.ConstructionTime, new Func<RelatedData>(this.method_1));
					dictionary.Add(EPanelType.Bonuses, new Func<RelatedData>(this.method_2));
					dictionary.Add(EPanelType.Boost, new Func<RelatedData>(this.method_3));
					dictionary.Add(EPanelType.FuelSupply, new Func<RelatedData>(this.method_4));
					dictionary.Add(EPanelType.Production, new Func<RelatedData>(this.method_5));
					dictionary.Add(EPanelType.Improvement, new Func<RelatedData>(this.method_6));
					dictionary.Add(EPanelType.UnitReady, new Func<RelatedData>(Stage.Class2010.class2010_0.method_1));
					dictionary.Add(EPanelType.CustomPrefab, new Func<RelatedData>(this.method_7));
					dictionary.Add(EPanelType.Interactions, new Func<RelatedData>(this.method_8));
					dictionary.Add(EPanelType.Decryption, new Func<RelatedData>(this.method_9));
					Dictionary<EPanelType, Func<RelatedData>> dictionary2 = dictionary;
					this.Data_1 = dictionary;
					result = dictionary2;
				}
				return result;
			}
		}

		// Token: 0x1700191C RID: 6428
		// (get) Token: 0x0600A6F8 RID: 42744 RVA: 0x001E6DE7 File Offset: 0x001E4FE7
		// (set) Token: 0x0600A6F9 RID: 42745 RVA: 0x001E6DEF File Offset: 0x001E4FEF
		public DateTime StartTime { get; set; }

		// Token: 0x1700191D RID: 6429
		// (get) Token: 0x0600A6FA RID: 42746 RVA: 0x001E6DF8 File Offset: 0x001E4FF8
		// (set) Token: 0x0600A6FB RID: 42747 RVA: 0x001E6E00 File Offset: 0x001E5000
		public int Level { get; set; }

		// Token: 0x1700191E RID: 6430
		// (get) Token: 0x0600A6FC RID: 42748 RVA: 0x001E6E09 File Offset: 0x001E5009
		// (set) Token: 0x0600A6FD RID: 42749 RVA: 0x001E6E11 File Offset: 0x001E5011
		public bool ActionGoing { get; set; }

		// Token: 0x1700191F RID: 6431
		// (get) Token: 0x0600A6FE RID: 42750 RVA: 0x001E6E1A File Offset: 0x001E501A
		// (set) Token: 0x0600A6FF RID: 42751 RVA: 0x001E6E22 File Offset: 0x001E5022
		public bool Waiting { get; set; }

		// Token: 0x17001920 RID: 6432
		// (get) Token: 0x0600A700 RID: 42752 RVA: 0x001E6E2B File Offset: 0x001E502B
		// (set) Token: 0x0600A701 RID: 42753 RVA: 0x001E6E33 File Offset: 0x001E5033
		public bool ActionReady { get; set; }

		// Token: 0x17001921 RID: 6433
		// (get) Token: 0x0600A702 RID: 42754 RVA: 0x001E6E3C File Offset: 0x001E503C
		// (set) Token: 0x0600A703 RID: 42755 RVA: 0x001E6E44 File Offset: 0x001E5044
		public bool AutoUpgrade { get; set; }

		// Token: 0x17001922 RID: 6434
		// (get) Token: 0x0600A704 RID: 42756 RVA: 0x001E6E4D File Offset: 0x001E504D
		// (set) Token: 0x0600A705 RID: 42757 RVA: 0x001E6E55 File Offset: 0x001E5055
		public bool DisplayInterface { get; set; }

		// Token: 0x0600A706 RID: 42758 RVA: 0x004F5860 File Offset: 0x004F3A60
		public void UpdateData(Stage stage)
		{
			this.Requirements = stage.Requirements;
			this.Bonuses = stage.Bonuses;
			this.ConstructionTime = stage.ConstructionTime;
			this.Boost = stage.Boost;
			this.FuelSupply = stage.FuelSupply;
			this.Production = stage.Production;
			this.Improvements = stage.Improvements;
			this.AutoUpgrade = stage.AutoUpgrade;
			this.DisplayInterface = stage.DisplayInterface;
			if (this.QteData == null)
			{
				this.QteData = stage.QteData;
			}
			this.QteData.UpdateClient(stage.QteData);
		}

		// Token: 0x0600A708 RID: 42760 RVA: 0x001E6E5E File Offset: 0x001E505E
		[CompilerGenerated]
		public RelatedData method_0()
		{
			return this.Requirements;
		}

		// Token: 0x0600A709 RID: 42761 RVA: 0x001E6E66 File Offset: 0x001E5066
		[CompilerGenerated]
		public RelatedData method_1()
		{
			return this.ConstructionTime;
		}

		// Token: 0x0600A70A RID: 42762 RVA: 0x001E6E6E File Offset: 0x001E506E
		[CompilerGenerated]
		public RelatedData method_2()
		{
			return this.Bonuses;
		}

		// Token: 0x0600A70B RID: 42763 RVA: 0x001E6E76 File Offset: 0x001E5076
		[CompilerGenerated]
		public RelatedData method_3()
		{
			return this.Boost;
		}

		// Token: 0x0600A70C RID: 42764 RVA: 0x001E6E7E File Offset: 0x001E507E
		[CompilerGenerated]
		public RelatedData method_4()
		{
			return this.FuelSupply;
		}

		// Token: 0x0600A70D RID: 42765 RVA: 0x001E6E86 File Offset: 0x001E5086
		[CompilerGenerated]
		public RelatedData method_5()
		{
			return this.Production;
		}

		// Token: 0x0600A70E RID: 42766 RVA: 0x001E6E8E File Offset: 0x001E508E
		[CompilerGenerated]
		public RelatedData method_6()
		{
			return this.Improvements;
		}

		// Token: 0x0600A70F RID: 42767 RVA: 0x001E6E96 File Offset: 0x001E5096
		[CompilerGenerated]
		public RelatedData method_7()
		{
			return this.CustomPrefab;
		}

		// Token: 0x0600A710 RID: 42768 RVA: 0x001E6E9E File Offset: 0x001E509E
		[CompilerGenerated]
		public RelatedData method_8()
		{
			return this.Interactions;
		}

		// Token: 0x0600A711 RID: 42769 RVA: 0x001E6EA6 File Offset: 0x001E50A6
		[CompilerGenerated]
		public RelatedData method_9()
		{
			return this.Decryption;
		}

		// Token: 0x0400870C RID: 34572
		[NonSerialized]
		public Dictionary<EPanelType, Func<RelatedData>> Data_1;

		// Token: 0x0400870D RID: 34573
		[JsonProperty("requirements")]
		public RelatedRequirements Requirements = new RelatedRequirements();

		// Token: 0x0400870E RID: 34574
		[JsonProperty("bonuses")]
		public RelatedBonuses Bonuses = new RelatedBonuses();

		// Token: 0x0400870F RID: 34575
		[JsonProperty("constructionTime")]
		public RelatedConstructionTime ConstructionTime = new RelatedConstructionTime();

		// Token: 0x04008710 RID: 34576
		public RelatedBoost Boost = new RelatedBoost();

		// Token: 0x04008711 RID: 34577
		public RelatedFuelSupply FuelSupply = new RelatedFuelSupply();

		// Token: 0x04008712 RID: 34578
		public RelatedProduction Production = new RelatedProduction();

		// Token: 0x04008713 RID: 34579
		public RelatedImprovement Improvements = new RelatedImprovement();

		// Token: 0x04008714 RID: 34580
		public RelatedSounds Sounds = new RelatedSounds();

		// Token: 0x04008715 RID: 34581
		public RelatedQteData QteData = new RelatedQteData();

		// Token: 0x04008716 RID: 34582
		[HideInInspector]
		public RelatedInteractions Interactions = new RelatedInteractions();

		// Token: 0x04008717 RID: 34583
		[HideInInspector]
		public RelatedProduction Decryption = new RelatedProduction();

		// Token: 0x04008718 RID: 34584
		public RelatedCustomPrefabData CustomPrefab = new RelatedCustomPrefabData();

		// Token: 0x04008719 RID: 34585
		[GAttribute13(0f)]
		public float HideoutProgress = 10f;

		// Token: 0x02002E14 RID: 11796
		[CompilerGenerated]
		[Serializable]
		public class Class2010
		{
			// Token: 0x0601357E RID: 79230 RVA: 0x0024A207 File Offset: 0x00248407
			public RelatedData method_0()
			{
				return new RelatedDescription();
			}

			// Token: 0x0601357F RID: 79231 RVA: 0x0024A20E File Offset: 0x0024840E
			public RelatedData method_1()
			{
				return new RelatedUnitReady();
			}

			// Token: 0x04010031 RID: 65585
			public static readonly Stage.Class2010 class2010_0 = new Stage.Class2010();

			// Token: 0x04010032 RID: 65586
			public static Func<RelatedData> func_0;

			// Token: 0x04010033 RID: 65587
			public static Func<RelatedData> func_1;
		}
	}
}
