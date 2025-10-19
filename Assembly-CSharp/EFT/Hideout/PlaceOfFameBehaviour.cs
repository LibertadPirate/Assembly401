using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ChatShared;
using Comfort.Common;
using EFT.InventoryLogic;

namespace EFT.Hideout
{
	// Token: 0x020013FC RID: 5116
	public class PlaceOfFameBehaviour : GClass2447, GInterface254
	{
		// Token: 0x0600A461 RID: 42081 RVA: 0x004EE300 File Offset: 0x004EC500
		public override void Init(AreaData data)
		{
			base.Init(data);
			CompoundItem compoundItem_;
			if (base.InventoryController_0.Inventory.HideoutAreaStashes.TryGetValue(EAreaType.PlaceOfFame, out compoundItem_))
			{
				this.CompoundItem_0 = compoundItem_;
				base.InventoryController_0.AddItemEvent += this.method_12;
				base.InventoryController_0.RemoveItemEvent += this.method_11;
				this.Int_0 = Singleton<BackendConfigSettingsClass>.Instance.Experience.Level.Table.Length;
				this.Float_0 = Singleton<BackendConfigSettingsClass>.Instance.Experience.ExpForLevelOneDogtag;
				this.method_15();
			}
		}

		// Token: 0x0600A462 RID: 42082 RVA: 0x001E5140 File Offset: 0x001E3340
		public override void ReleaseSubscriptions()
		{
			base.InventoryController_0.AddItemEvent -= this.method_12;
			base.InventoryController_0.RemoveItemEvent -= this.method_11;
			base.ReleaseSubscriptions();
		}

		// Token: 0x0600A463 RID: 42083 RVA: 0x001E5176 File Offset: 0x001E3376
		public void method_11(GEventArgs3 removeInfo)
		{
			this.method_13(removeInfo.Item, removeInfo.From.Container, removeInfo.Status);
		}

		// Token: 0x0600A464 RID: 42084 RVA: 0x001E5195 File Offset: 0x001E3395
		public void method_12(GEventArgs2 addInfo)
		{
			this.method_13(addInfo.Item, addInfo.To.Container, addInfo.Status);
		}

		// Token: 0x0600A465 RID: 42085 RVA: 0x001E51B4 File Offset: 0x001E33B4
		public void method_13(Item item, EFT.InventoryLogic.IContainer itemContainer, CommandStatus status)
		{
			if (status != CommandStatus.Succeed)
			{
				return;
			}
			if (item.GetItemComponent<DogtagComponent>() != null && this.method_14(itemContainer))
			{
				this.method_15();
			}
		}

		// Token: 0x0600A466 RID: 42086 RVA: 0x001E51D2 File Offset: 0x001E33D2
		public bool method_14(EFT.InventoryLogic.IContainer container)
		{
			return container.ParentItem.GetAllParentItemsAndSelf(false).Any(new Func<Item, bool>(this.method_16));
		}

		// Token: 0x0600A467 RID: 42087 RVA: 0x004EE3A0 File Offset: 0x004EC5A0
		public override void ConfigureBonusesCustom(ref RelatedBonuses relatedBonuses, ELevelType levelType)
		{
			GClass1829 gclass = relatedBonuses.Data.FirstOrDefault(new Func<SkillBonusAbstractClass, bool>(PlaceOfFameBehaviour.Class1958.class1958_0.method_0)) as GClass1829;
			if (gclass != null && levelType == ELevelType.Next)
			{
				relatedBonuses.Data.Remove(gclass);
			}
		}

		// Token: 0x0600A468 RID: 42088 RVA: 0x004EE3F4 File Offset: 0x004EC5F4
		public void method_15()
		{
			this.Double_0 = 0.0;
			using (List<DogtagComponent>.Enumerator enumerator = this.CompoundItem_0.GetAllItems().Where(new Func<Item, bool>(PlaceOfFameBehaviour.Class1958.class1958_0.method_1)).Select(new Func<Item, DogtagComponent>(PlaceOfFameBehaviour.Class1958.class1958_0.method_2)).ToList<DogtagComponent>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					PlaceOfFameBehaviour.Class1959 @class = new PlaceOfFameBehaviour.Class1959();
					@class.dogtag = enumerator.Current;
					if (@class.dogtag != null && !(@class.dogtag.KillerAccountId != this.ISession.Profile.AccountId) && @class.dogtag.Side != this.ISession.Profile.Side && !this.ISession.SocialNetwork.FriendsList.Any(new Func<UpdatableChatMember, bool>(@class.method_0)))
					{
						this.Double_0 += (double)(this.Float_0 * (float)@class.dogtag.Level);
					}
				}
			}
			GClass1827 gclass = base.Data.CurrentStage.Bonuses.Data.OfType<GClass1827>().FirstOrDefault<GClass1827>();
			if (gclass != null)
			{
				ProfileBonusesClass profileBonusesClass = gclass.ToDescriptor();
				profileBonusesClass.Value = Math.Round(this.Double_0, 1);
				GClass1827 gclass2 = new GClass1827(profileBonusesClass);
				gclass2.BoostValue = gclass.BoostValue;
				this.BonusController_0.RemoveBonus(gclass, false);
				base.Data.CurrentStage.Bonuses.Data.Remove(gclass);
				base.Data.CurrentStage.Bonuses.Data.Add(gclass2);
				this.BonusController_0.AddBonus(gclass2, false);
			}
		}

		// Token: 0x0600A469 RID: 42089 RVA: 0x004EE5E0 File Offset: 0x004EC7E0
		public bool TryGetTooltipText(out string tooltip)
		{
			tooltip = string.Format("EAreaType/{0}/Tooltip", base.HideoutArea_0.AreaTemplate.Type).Localized(null);
			tooltip = string.Format(tooltip, this.Float_0, this.Float_0 * (float)this.Int_0);
			return !tooltip.IsNullOrEmpty();
		}

		// Token: 0x0600A46B RID: 42091 RVA: 0x001E51F9 File Offset: 0x001E33F9
		[CompilerGenerated]
		public bool method_16(Item parent)
		{
			return parent.Equals(this.CompoundItem_0);
		}

		// Token: 0x0400851F RID: 34079
		[NonSerialized]
		public CompoundItem CompoundItem_0;

		// Token: 0x04008520 RID: 34080
		[NonSerialized]
		public double Double_0;

		// Token: 0x04008521 RID: 34081
		[NonSerialized]
		public int Int_0;

		// Token: 0x04008522 RID: 34082
		[NonSerialized]
		public float Float_0;

		// Token: 0x02002DBB RID: 11707
		[CompilerGenerated]
		[Serializable]
		public class Class1958
		{
			// Token: 0x06013488 RID: 78984 RVA: 0x002496F1 File Offset: 0x002478F1
			public bool method_0(SkillBonusAbstractClass bonus)
			{
				return bonus is GClass1829;
			}

			// Token: 0x06013489 RID: 78985 RVA: 0x002496FC File Offset: 0x002478FC
			public bool method_1(Item i)
			{
				return i.GetItemComponent<DogtagComponent>() != null;
			}

			// Token: 0x0601348A RID: 78986 RVA: 0x00249707 File Offset: 0x00247907
			public DogtagComponent method_2(Item dogtagItem)
			{
				return dogtagItem.GetItemComponent<DogtagComponent>();
			}

			// Token: 0x0400FED0 RID: 65232
			public static readonly PlaceOfFameBehaviour.Class1958 class1958_0 = new PlaceOfFameBehaviour.Class1958();

			// Token: 0x0400FED1 RID: 65233
			public static Func<SkillBonusAbstractClass, bool> func_0;

			// Token: 0x0400FED2 RID: 65234
			public static Func<Item, bool> func_1;

			// Token: 0x0400FED3 RID: 65235
			public static Func<Item, DogtagComponent> func_2;
		}

		// Token: 0x02002DBC RID: 11708
		[CompilerGenerated]
		public class Class1959
		{
			// Token: 0x0601348C RID: 78988 RVA: 0x00249717 File Offset: 0x00247917
			public bool method_0(UpdatableChatMember f)
			{
				return f.AccountId == this.dogtag.AccountId;
			}

			// Token: 0x0400FED4 RID: 65236
			public DogtagComponent dogtag;
		}
	}
}
