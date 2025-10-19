using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;

namespace EFT.Hideout
{
	// Token: 0x020013F0 RID: 5104
	public class CircleOfCultistsBehaviour : BaseItemSlotsAreaBehaviour, GInterface254
	{
		// Token: 0x0600A429 RID: 42025 RVA: 0x001E4EE8 File Offset: 0x001E30E8
		public override void Init(AreaData area, GClass2204 profileInfo, InventoryController inventoryController, ISession session)
		{
			base.Init(area, profileInfo, inventoryController, session);
			base.InitializeItemSlots(profileInfo);
		}

		// Token: 0x0600A42A RID: 42026 RVA: 0x001E4EFC File Offset: 0x001E30FC
		public override void OnInitializeItemInserted(Item item, int slotIndex)
		{
		}

		// Token: 0x0600A42B RID: 42027 RVA: 0x001E4EFE File Offset: 0x001E30FE
		public override void InstallConsumableItems(Item[] installedSupplies)
		{
			base.InstallConsumableItems(installedSupplies);
			base.PlaySound(EAreaActivityType.ItemInstall);
		}

		// Token: 0x0600A42C RID: 42028 RVA: 0x001E4F0F File Offset: 0x001E310F
		public override void SetItems(Item[] installedSupplies)
		{
			base.SetItems(installedSupplies);
			this.method_11();
		}

		// Token: 0x0600A42D RID: 42029 RVA: 0x001E4F1E File Offset: 0x001E311E
		public override bool CanAcceptItem(Item item)
		{
			return item != null && this.IsItemMatchesFilters(item);
		}

		// Token: 0x0600A42E RID: 42030 RVA: 0x004EDB8C File Offset: 0x004EBD8C
		public void method_11()
		{
			double num = Math.Floor(this.ISession.Profile.GetTraderStanding("579dc571d53a0658a154fbec"));
			SortedDictionary<double, FenceLoyaltyLevel> loyaltyLevels = Singleton<BackendConfigSettingsClass>.Instance.FenceSettings.LoyaltyLevels;
			List<KeyValuePair<double, FenceLoyaltyLevel>> source = loyaltyLevels.ToList<KeyValuePair<double, FenceLoyaltyLevel>>();
			float circleOfCultistsBonusPercent = source.First<KeyValuePair<double, FenceLoyaltyLevel>>().Value.CircleOfCultistsBonusPercent;
			float circleOfCultistsBonusPercent2 = source.Last<KeyValuePair<double, FenceLoyaltyLevel>>().Value.CircleOfCultistsBonusPercent;
			FenceLoyaltyLevel fenceLoyaltyLevel;
			float num2;
			if (loyaltyLevels.TryGetValue(num, out fenceLoyaltyLevel))
			{
				num2 = fenceLoyaltyLevel.CircleOfCultistsBonusPercent;
			}
			else if (num < 0.0)
			{
				num2 = circleOfCultistsBonusPercent;
			}
			else
			{
				num2 = circleOfCultistsBonusPercent2;
			}
			float num3 = base.UsingItems.Any(new Func<Item, bool>(CircleOfCultistsBehaviour.Class1957.class1957_0.method_0)) ? Singleton<HideoutClass>.Instance.Settings.cultistAmuletBonusPercent : 0f;
			float num4 = (float)this.ISession.Profile.Skills.HideoutManagement.Level;
			float num5 = num2 + num3 + (num2 + num3) * num4 / 100f;
			GClass1850 gclass = base.Data.CurrentStage.Bonuses.Data.OfType<GClass1850>().FirstOrDefault<GClass1850>();
			if (gclass != null)
			{
				ProfileBonusesClass profileBonusesClass = gclass.ToDescriptor();
				profileBonusesClass.Value = Math.Round((double)num5, 1);
				GClass1850 gclass2 = new GClass1850(profileBonusesClass, new Func<string>(CircleOfCultistsBehaviour.Class1957.class1957_0.method_1));
				this.BonusController_0.RemoveBonus(gclass, false);
				base.Data.CurrentStage.Bonuses.Data.Remove(gclass);
				base.Data.CurrentStage.Bonuses.Data.Add(gclass2);
				this.BonusController_0.AddBonus(gclass2, false);
			}
		}

		// Token: 0x0600A42F RID: 42031 RVA: 0x004EDD48 File Offset: 0x004EBF48
		public bool TryGetTooltipText(out string tooltip)
		{
			float cultistAmuletBonusPercent = Singleton<HideoutClass>.Instance.Settings.cultistAmuletBonusPercent;
			float circleOfCultistsBonusPercent = Singleton<BackendConfigSettingsClass>.Instance.FenceSettings.LoyaltyLevels[1.0].CircleOfCultistsBonusPercent;
			float num = circleOfCultistsBonusPercent * 6f;
			tooltip = string.Format("EAreaType/{0}/Tooltip", base.HideoutArea_0.AreaTemplate.Type).Localized(null);
			tooltip = string.Format(tooltip, cultistAmuletBonusPercent, circleOfCultistsBonusPercent, num);
			return !tooltip.IsNullOrEmpty();
		}

		// Token: 0x02002DBA RID: 11706
		[CompilerGenerated]
		[Serializable]
		public class Class1957
		{
			// Token: 0x06013484 RID: 78980 RVA: 0x002496D0 File Offset: 0x002478D0
			public bool method_0(Item i)
			{
				return i != null;
			}

			// Token: 0x06013485 RID: 78981 RVA: 0x002496D6 File Offset: 0x002478D6
			public string method_1()
			{
				return "{0}%";
			}

			// Token: 0x0400FECD RID: 65229
			public static readonly CircleOfCultistsBehaviour.Class1957 class1957_0 = new CircleOfCultistsBehaviour.Class1957();

			// Token: 0x0400FECE RID: 65230
			public static Func<Item, bool> func_0;

			// Token: 0x0400FECF RID: 65231
			public static Func<string> func_1;
		}
	}
}
