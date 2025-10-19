using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;

namespace EFT.InventoryLogic
{
	// Token: 0x020019D1 RID: 6609
	public class Mod : CompoundItem, GInterface409
	{
		// Token: 0x170021C7 RID: 8647
		// (get) Token: 0x0600CAE4 RID: 51940 RVA: 0x001FDF2F File Offset: 0x001FC12F
		public int EffectiveDistance
		{
			get
			{
				return base.GetTemplate<ModTemplate>().EffectiveDistance;
			}
		}

		// Token: 0x170021C8 RID: 8648
		// (get) Token: 0x0600CAE5 RID: 51941 RVA: 0x001FDF3C File Offset: 0x001FC13C
		public int Loudness
		{
			get
			{
				return base.GetTemplate<ModTemplate>().Loudness;
			}
		}

		// Token: 0x170021C9 RID: 8649
		// (get) Token: 0x0600CAE6 RID: 51942 RVA: 0x001FDF49 File Offset: 0x001FC149
		public int Accuracy
		{
			get
			{
				return base.GetTemplate<ModTemplate>().Accuracy;
			}
		}

		// Token: 0x170021CA RID: 8650
		// (get) Token: 0x0600CAE7 RID: 51943 RVA: 0x001FDF56 File Offset: 0x001FC156
		public float DoubleActionAccuracyPenaltyMult
		{
			get
			{
				return base.GetTemplate<ModTemplate>().DoubleActionAccuracyPenaltyMult;
			}
		}

		// Token: 0x170021CB RID: 8651
		// (get) Token: 0x0600CAE8 RID: 51944 RVA: 0x001FDF63 File Offset: 0x001FC163
		public float Recoil
		{
			get
			{
				return base.GetTemplate<ModTemplate>().Recoil;
			}
		}

		// Token: 0x170021CC RID: 8652
		// (get) Token: 0x0600CAE9 RID: 51945 RVA: 0x001FDF70 File Offset: 0x001FC170
		public float Ergonomics
		{
			get
			{
				return base.GetTemplate<ModTemplate>().Ergonomics;
			}
		}

		// Token: 0x170021CD RID: 8653
		// (get) Token: 0x0600CAEA RID: 51946 RVA: 0x001FDF7D File Offset: 0x001FC17D
		public float Velocity
		{
			get
			{
				return base.GetTemplate<ModTemplate>().Velocity;
			}
		}

		// Token: 0x170021CE RID: 8654
		// (get) Token: 0x0600CAEB RID: 51947 RVA: 0x001FDF8A File Offset: 0x001FC18A
		public bool RaidModdable
		{
			get
			{
				return base.GetTemplate<ModTemplate>().RaidModdable;
			}
		}

		// Token: 0x170021CF RID: 8655
		// (get) Token: 0x0600CAEC RID: 51948 RVA: 0x001FDF97 File Offset: 0x001FC197
		public bool ToolModdable
		{
			get
			{
				return base.GetTemplate<ModTemplate>().ToolModdable;
			}
		}

		// Token: 0x170021D0 RID: 8656
		// (get) Token: 0x0600CAED RID: 51949 RVA: 0x001FDFA4 File Offset: 0x001FC1A4
		public bool BlocksFolding
		{
			get
			{
				return base.GetTemplate<ModTemplate>().BlocksFolding;
			}
		}

		// Token: 0x170021D1 RID: 8657
		// (get) Token: 0x0600CAEE RID: 51950 RVA: 0x001FDFB1 File Offset: 0x001FC1B1
		public bool IsAnimated
		{
			get
			{
				return base.GetTemplate<ModTemplate>().IsAnimated;
			}
		}

		// Token: 0x170021D2 RID: 8658
		// (get) Token: 0x0600CAEF RID: 51951 RVA: 0x001FDFBE File Offset: 0x001FC1BE
		public float SightingRange
		{
			get
			{
				return base.GetTemplate<ModTemplate>().SightingRange;
			}
		}

		// Token: 0x170021D3 RID: 8659
		// (get) Token: 0x0600CAF0 RID: 51952 RVA: 0x001FDFCB File Offset: 0x001FC1CB
		public int UniqueAnimationModID
		{
			get
			{
				return base.GetTemplate<ModTemplate>().UniqueAnimationModID;
			}
		}

		// Token: 0x170021D4 RID: 8660
		// (get) Token: 0x0600CAF1 RID: 51953 RVA: 0x001FDFD8 File Offset: 0x001FC1D8
		public virtual float DurabilityBurnModificator
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x170021D5 RID: 8661
		// (get) Token: 0x0600CAF2 RID: 51954 RVA: 0x001FDFDF File Offset: 0x001FC1DF
		public virtual float HeatFactor
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x170021D6 RID: 8662
		// (get) Token: 0x0600CAF3 RID: 51955 RVA: 0x001FDFE6 File Offset: 0x001FC1E6
		public virtual float CoolFactor
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x170021D7 RID: 8663
		// (get) Token: 0x0600CAF4 RID: 51956 RVA: 0x001FDFED File Offset: 0x001FC1ED
		public virtual bool HasLightComponent
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600CAF5 RID: 51957 RVA: 0x005594C8 File Offset: 0x005576C8
		public Mod(string id, ModTemplate template) : base(id, template)
		{
			if (template.HasShoulderContact)
			{
				this.Components.Add(new ProtrudableComponent(this));
			}
			List<ItemAttributeClass> attributes = this.Attributes;
			ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.RaidModdable);
			itemAttributeClass.Name = EItemAttributeId.RaidModdable.GetName();
			itemAttributeClass.Base = new Func<float>(this.method_9);
			itemAttributeClass.StringValue = new Func<string>(this.method_10);
			itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(Mod.Class2373.class2373_0.method_0);
			attributes.Add(itemAttributeClass);
			ItemAttributeClass itemAttributeClass2 = new ItemAttributeClass(EItemAttributeId.EffectiveDistance);
			itemAttributeClass2.Name = EItemAttributeId.EffectiveDistance.GetName();
			itemAttributeClass2.Base = new Func<float>(this.method_11);
			itemAttributeClass2.StringValue = new Func<string>(this.EffectiveDistance.ToString);
			itemAttributeClass2.DisplayType = new Func<EItemAttributeDisplayType>(Mod.Class2373.class2373_0.method_1);
			base.SafelyAddAttributeToList(itemAttributeClass2);
			ItemAttributeClass itemAttributeClass3 = new ItemAttributeClass(EItemAttributeId.Loudness);
			itemAttributeClass3.Name = EItemAttributeId.Loudness.GetName();
			itemAttributeClass3.Base = new Func<float>(this.method_12);
			itemAttributeClass3.StringValue = new Func<string>(this.Loudness.ToString);
			itemAttributeClass3.DisplayType = new Func<EItemAttributeDisplayType>(Mod.Class2373.class2373_0.method_2);
			base.SafelyAddAttributeToList(itemAttributeClass3);
			ItemAttributeClass itemAttributeClass4 = new ItemAttributeClass(EItemAttributeId.Accuracy);
			itemAttributeClass4.Name = EItemAttributeId.Accuracy.GetName();
			itemAttributeClass4.Base = new Func<float>(this.method_13);
			itemAttributeClass4.StringValue = new Func<string>(this.method_14);
			itemAttributeClass4.DisplayType = new Func<EItemAttributeDisplayType>(Mod.Class2373.class2373_0.method_3);
			itemAttributeClass4.LabelVariations = EItemAttributeLabelVariations.Colored;
			base.SafelyAddAttributeToList(itemAttributeClass4);
			GClass3378 gclass = new GClass3378(EItemAttributeId.Recoil);
			gclass.Name = EItemAttributeId.Recoil.GetName();
			gclass.Base = new Func<float>(this.method_15);
			gclass.LessIsGood = true;
			gclass.StringValue = new Func<string>(this.method_16);
			gclass.DisplayType = new Func<EItemAttributeDisplayType>(Mod.Class2373.class2373_0.method_4);
			gclass.LabelVariations = EItemAttributeLabelVariations.Colored;
			base.SafelyAddAttributeToList(gclass);
			ItemAttributeClass itemAttributeClass5 = new ItemAttributeClass(EItemAttributeId.Ergonomics);
			itemAttributeClass5.Name = EItemAttributeId.Ergonomics.GetName();
			itemAttributeClass5.Base = new Func<float>(this.method_17);
			itemAttributeClass5.StringValue = new Func<string>(this.method_18);
			itemAttributeClass5.DisplayType = new Func<EItemAttributeDisplayType>(Mod.Class2373.class2373_0.method_5);
			itemAttributeClass5.LabelVariations = EItemAttributeLabelVariations.Colored;
			base.SafelyAddAttributeToList(itemAttributeClass5);
			ItemAttributeClass itemAttributeClass6 = new ItemAttributeClass(EItemAttributeId.Velocity);
			itemAttributeClass6.Name = EItemAttributeId.Velocity.GetName();
			itemAttributeClass6.Base = new Func<float>(this.method_19);
			itemAttributeClass6.StringValue = new Func<string>(this.Velocity.ToString);
			itemAttributeClass6.DisplayType = new Func<EItemAttributeDisplayType>(Mod.Class2373.class2373_0.method_6);
			itemAttributeClass6.LabelVariations = EItemAttributeLabelVariations.Colored;
			base.SafelyAddAttributeToList(itemAttributeClass6);
			ItemAttributeClass itemAttributeClass7 = new ItemAttributeClass(EItemAttributeId.SightingRange);
			itemAttributeClass7.Name = EItemAttributeId.SightingRange.GetName();
			itemAttributeClass7.Base = new Func<float>(this.method_20);
			itemAttributeClass7.StringValue = new Func<string>(this.SightingRange.ToString);
			itemAttributeClass7.DisplayType = new Func<EItemAttributeDisplayType>(Mod.Class2373.class2373_0.method_7);
			base.SafelyAddAttributeToList(itemAttributeClass7);
			ItemAttributeClass itemAttributeClass8 = new ItemAttributeClass(EItemAttributeId.DurabilityBurn);
			itemAttributeClass8.Name = EItemAttributeId.DurabilityBurn.GetName();
			itemAttributeClass8.Base = new Func<float>(this.method_21);
			itemAttributeClass8.StringValue = new Func<string>(this.method_22);
			itemAttributeClass8.DisplayType = new Func<EItemAttributeDisplayType>(Mod.Class2373.class2373_0.method_8);
			itemAttributeClass8.LabelVariations = EItemAttributeLabelVariations.Colored;
			itemAttributeClass8.LessIsGood = true;
			base.SafelyAddAttributeToList(itemAttributeClass8);
			ItemAttributeClass itemAttributeClass9 = new ItemAttributeClass(EItemAttributeId.HeatFactor);
			itemAttributeClass9.Name = EItemAttributeId.HeatFactor.GetName();
			itemAttributeClass9.Base = new Func<float>(this.method_23);
			itemAttributeClass9.StringValue = new Func<string>(this.method_24);
			itemAttributeClass9.DisplayType = new Func<EItemAttributeDisplayType>(Mod.Class2373.class2373_0.method_9);
			itemAttributeClass9.LabelVariations = EItemAttributeLabelVariations.Colored;
			itemAttributeClass9.LessIsGood = true;
			base.SafelyAddAttributeToList(itemAttributeClass9);
			ItemAttributeClass itemAttributeClass10 = new ItemAttributeClass(EItemAttributeId.CoolFactor);
			itemAttributeClass10.Name = EItemAttributeId.CoolFactor.GetName();
			itemAttributeClass10.Base = new Func<float>(this.method_25);
			itemAttributeClass10.StringValue = new Func<string>(this.method_26);
			itemAttributeClass10.DisplayType = new Func<EItemAttributeDisplayType>(Mod.Class2373.class2373_0.method_10);
			itemAttributeClass10.LabelVariations = EItemAttributeLabelVariations.Colored;
			base.SafelyAddAttributeToList(itemAttributeClass10);
		}

		// Token: 0x170021D8 RID: 8664
		// (get) Token: 0x0600CAF6 RID: 51958 RVA: 0x001FDFF0 File Offset: 0x001FC1F0
		public override IEnumerable<EItemInfoButton> ItemInteractionButtons
		{
			get
			{
				IEnumerator<EItemInfoButton> enumerator = this.method_27().GetEnumerator();
				for (;;)
				{
					try
					{
						IL_55:
						if (!enumerator.MoveNext())
						{
							break;
						}
						goto IL_82;
						IL_4D:
						goto IL_55;
					}
					finally
					{
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
					break;
					IL_82:
					EItemInfoButton eitemInfoButton = enumerator.Current;
					yield return eitemInfoButton;
					goto IL_4D;
				}
				enumerator = null;
				yield return EItemInfoButton.Install;
				yield return EItemInfoButton.Uninstall;
				yield break;
				yield break;
			}
		}

		// Token: 0x0600CAF7 RID: 51959 RVA: 0x005599E0 File Offset: 0x00557BE0
		public GStruct156<bool> CanBeMoved(IContainer toContainer)
		{
			if (!GClass2340.InRaid)
			{
				return true;
			}
			Slot slot = toContainer as Slot;
			if (slot != null)
			{
				if (!this.RaidModdable)
				{
					return new GClass1554(this);
				}
				if (slot.Required)
				{
					return new GClass1556(slot);
				}
			}
			return true;
		}

		// Token: 0x0600CAF8 RID: 51960 RVA: 0x00559A34 File Offset: 0x00557C34
		public override bool Compare(Item item)
		{
			if (!base.Compare(item))
			{
				return false;
			}
			Mod mod = item as Mod;
			if (mod == null)
			{
				return false;
			}
			if (this.EffectiveDistance == mod.EffectiveDistance && this.Loudness == mod.Loudness && this.Accuracy == mod.Accuracy && this.Recoil == mod.Recoil && this.Ergonomics == mod.Ergonomics && this.Velocity == mod.Velocity && this.RaidModdable == mod.RaidModdable && this.ToolModdable == mod.ToolModdable)
			{
				if (this.SightingRange == mod.SightingRange)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x170021D9 RID: 8665
		// (get) Token: 0x0600CAF9 RID: 51961 RVA: 0x001FE000 File Offset: 0x001FC200
		public new ModTemplate Template
		{
			get
			{
				return base.GetTemplate<ModTemplate>();
			}
		}

		// Token: 0x0600CAFA RID: 51962 RVA: 0x00559ADC File Offset: 0x00557CDC
		public IEnumerable<Weapon> GetSuitableWeapons(CompoundItem[] collections)
		{
			Weapon[] array = collections.GetAllItemsFromCollections().Concat(collections).ToArray<Item>().OfType<Weapon>().Distinct<Weapon>().ToArray<Weapon>();
			List<Weapon> list = new List<Weapon>();
			foreach (Weapon weapon in array)
			{
				if (weapon.IsModSuitable(this))
				{
					list.Add(weapon);
				}
			}
			return list;
		}

		// Token: 0x0600CAFB RID: 51963 RVA: 0x001FE008 File Offset: 0x001FC208
		[CompilerGenerated]
		public float method_9()
		{
			return (float)(this.RaidModdable ? 1 : 0);
		}

		// Token: 0x0600CAFC RID: 51964 RVA: 0x001FE017 File Offset: 0x001FC217
		[CompilerGenerated]
		public string method_10()
		{
			if (!this.RaidModdable)
			{
				return "No".Localized(null).ToUpper();
			}
			return "Yes".Localized(null).ToUpper();
		}

		// Token: 0x0600CAFD RID: 51965 RVA: 0x001FE042 File Offset: 0x001FC242
		[CompilerGenerated]
		public float method_11()
		{
			return (float)this.EffectiveDistance;
		}

		// Token: 0x0600CAFE RID: 51966 RVA: 0x001FE04B File Offset: 0x001FC24B
		[CompilerGenerated]
		public float method_12()
		{
			return (float)this.Loudness;
		}

		// Token: 0x0600CAFF RID: 51967 RVA: 0x001FE054 File Offset: 0x001FC254
		[CompilerGenerated]
		public float method_13()
		{
			return (float)this.Accuracy;
		}

		// Token: 0x0600CB00 RID: 51968 RVA: 0x00559B34 File Offset: 0x00557D34
		[CompilerGenerated]
		public string method_14()
		{
			return this.Accuracy.ToString() + "%";
		}

		// Token: 0x0600CB01 RID: 51969 RVA: 0x001FE05D File Offset: 0x001FC25D
		[CompilerGenerated]
		public float method_15()
		{
			return this.Recoil;
		}

		// Token: 0x0600CB02 RID: 51970 RVA: 0x00559B5C File Offset: 0x00557D5C
		[CompilerGenerated]
		public string method_16()
		{
			return this.Recoil.ToString() + "%";
		}

		// Token: 0x0600CB03 RID: 51971 RVA: 0x001FE065 File Offset: 0x001FC265
		[CompilerGenerated]
		public float method_17()
		{
			return this.Ergonomics;
		}

		// Token: 0x0600CB04 RID: 51972 RVA: 0x00559B84 File Offset: 0x00557D84
		[CompilerGenerated]
		public string method_18()
		{
			return this.Ergonomics.ToString();
		}

		// Token: 0x0600CB05 RID: 51973 RVA: 0x001FE06D File Offset: 0x001FC26D
		[CompilerGenerated]
		public float method_19()
		{
			return this.Velocity;
		}

		// Token: 0x0600CB06 RID: 51974 RVA: 0x001FE075 File Offset: 0x001FC275
		[CompilerGenerated]
		public float method_20()
		{
			return this.SightingRange;
		}

		// Token: 0x0600CB07 RID: 51975 RVA: 0x001FE07D File Offset: 0x001FC27D
		[CompilerGenerated]
		public float method_21()
		{
			return this.DurabilityBurnModificator - 1f;
		}

		// Token: 0x0600CB08 RID: 51976 RVA: 0x00559BA0 File Offset: 0x00557DA0
		[CompilerGenerated]
		public string method_22()
		{
			return (this.DurabilityBurnModificator - 1f).ToString("P1");
		}

		// Token: 0x0600CB09 RID: 51977 RVA: 0x001FE08B File Offset: 0x001FC28B
		[CompilerGenerated]
		public float method_23()
		{
			return this.HeatFactor - 1f;
		}

		// Token: 0x0600CB0A RID: 51978 RVA: 0x00559BC8 File Offset: 0x00557DC8
		[CompilerGenerated]
		public string method_24()
		{
			return (this.HeatFactor - 1f).ToString("P1");
		}

		// Token: 0x0600CB0B RID: 51979 RVA: 0x001FE099 File Offset: 0x001FC299
		[CompilerGenerated]
		public float method_25()
		{
			return this.CoolFactor - 1f;
		}

		// Token: 0x0600CB0C RID: 51980 RVA: 0x00559BF0 File Offset: 0x00557DF0
		[CompilerGenerated]
		public string method_26()
		{
			return (this.CoolFactor - 1f).ToString("P1");
		}

		// Token: 0x0600CB0D RID: 51981 RVA: 0x001FE0A7 File Offset: 0x001FC2A7
		[CompilerGenerated]
		[DebuggerHidden]
		public IEnumerable<EItemInfoButton> method_27()
		{
			return base.ItemInteractionButtons;
		}

		// Token: 0x02003150 RID: 12624
		[CompilerGenerated]
		[Serializable]
		public class Class2373
		{
			// Token: 0x06014065 RID: 82021 RVA: 0x002519FF File Offset: 0x0024FBFF
			public EItemAttributeDisplayType method_0()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06014066 RID: 82022 RVA: 0x00251A02 File Offset: 0x0024FC02
			public EItemAttributeDisplayType method_1()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06014067 RID: 82023 RVA: 0x00251A05 File Offset: 0x0024FC05
			public EItemAttributeDisplayType method_2()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06014068 RID: 82024 RVA: 0x00251A08 File Offset: 0x0024FC08
			public EItemAttributeDisplayType method_3()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06014069 RID: 82025 RVA: 0x00251A0B File Offset: 0x0024FC0B
			public EItemAttributeDisplayType method_4()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0601406A RID: 82026 RVA: 0x00251A0E File Offset: 0x0024FC0E
			public EItemAttributeDisplayType method_5()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0601406B RID: 82027 RVA: 0x00251A11 File Offset: 0x0024FC11
			public EItemAttributeDisplayType method_6()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0601406C RID: 82028 RVA: 0x00251A14 File Offset: 0x0024FC14
			public EItemAttributeDisplayType method_7()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0601406D RID: 82029 RVA: 0x00251A17 File Offset: 0x0024FC17
			public EItemAttributeDisplayType method_8()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0601406E RID: 82030 RVA: 0x00251A1A File Offset: 0x0024FC1A
			public EItemAttributeDisplayType method_9()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x0601406F RID: 82031 RVA: 0x00251A1D File Offset: 0x0024FC1D
			public EItemAttributeDisplayType method_10()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x04010AC1 RID: 68289
			public static readonly Mod.Class2373 class2373_0 = new Mod.Class2373();

			// Token: 0x04010AC2 RID: 68290
			public static Func<EItemAttributeDisplayType> func_0;

			// Token: 0x04010AC3 RID: 68291
			public static Func<EItemAttributeDisplayType> func_1;

			// Token: 0x04010AC4 RID: 68292
			public static Func<EItemAttributeDisplayType> func_2;

			// Token: 0x04010AC5 RID: 68293
			public static Func<EItemAttributeDisplayType> func_3;

			// Token: 0x04010AC6 RID: 68294
			public static Func<EItemAttributeDisplayType> func_4;

			// Token: 0x04010AC7 RID: 68295
			public static Func<EItemAttributeDisplayType> func_5;

			// Token: 0x04010AC8 RID: 68296
			public static Func<EItemAttributeDisplayType> func_6;

			// Token: 0x04010AC9 RID: 68297
			public static Func<EItemAttributeDisplayType> func_7;

			// Token: 0x04010ACA RID: 68298
			public static Func<EItemAttributeDisplayType> func_8;

			// Token: 0x04010ACB RID: 68299
			public static Func<EItemAttributeDisplayType> func_9;

			// Token: 0x04010ACC RID: 68300
			public static Func<EItemAttributeDisplayType> func_10;
		}
	}
}
