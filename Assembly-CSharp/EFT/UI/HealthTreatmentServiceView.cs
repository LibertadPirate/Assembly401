using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.Health;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001F0E RID: 7950
	public class HealthTreatmentServiceView : ServiceView
	{
		// Token: 0x17002927 RID: 10535
		// (get) Token: 0x0600F493 RID: 62611 RVA: 0x005E46AC File Offset: 0x005E28AC
		public IEnumerable<Item> IEnumerable_0
		{
			get
			{
				return this.inventoryController_0.Inventory.Stash.Grid.ContainedItems.Keys.SelectMany(new Func<Item, IEnumerable<Item>>(HealthTreatmentServiceView.Class3108.class3108_0.method_0));
			}
		}

		// Token: 0x0600F494 RID: 62612 RVA: 0x005E46FC File Offset: 0x005E28FC
		public void Awake()
		{
			HealthTreatmentServiceView.Class3109 @class = new HealthTreatmentServiceView.Class3109();
			@class.healthTreatmentServiceView_0 = this;
			@class.tooltip = ItemUiContext.Instance.MultiLineTooltip;
			HoverTrigger orAddComponent = this._costTotalField.GetOrAddComponent<HoverTrigger>();
			orAddComponent.OnHoverStart += @class.method_0;
			orAddComponent.OnHoverEnd += @class.method_1;
		}

		// Token: 0x0600F495 RID: 62613 RVA: 0x0021C9CE File Offset: 0x0021ABCE
		public static string FormatRublesString(float value)
		{
			value = (float)((int)Math.Ceiling((double)value));
			return value.SplitCurrencyNumber(" ") + " ₽";
		}

		// Token: 0x0600F496 RID: 62614 RVA: 0x005E4754 File Offset: 0x005E2954
		public void Preview(Profile profile, InventoryController inventoryController, HealthControllerClass healthController)
		{
			base.ShowGameObject();
			this.method_0(profile, inventoryController, healthController);
			this._loadingIndicator.gameObject.SetActive(true);
			this._damageList.gameObject.SetActive(false);
			this._nothingToHealMessage.gameObject.SetActive(false);
			this._applyButton.Interactable = false;
		}

		// Token: 0x0600F497 RID: 62615 RVA: 0x005E47B0 File Offset: 0x005E29B0
		public override void Show(TraderClass trader, Profile profile, InventoryController inventoryController, HealthControllerClass healthController, QuestBookClass quests, GClass1638 achievements, ItemUiContext context, ISession session)
		{
			this.traderClass = trader;
			this.profile_0 = profile;
			this.inventoryController_0 = inventoryController;
			this.healthControllerClass = healthController;
			this.iSession = session;
			SkillManager skills = this.profile_0.Skills;
			int num = Math.Min(skills.Charisma.Level, 50);
			float healthRestoreTraderDiscount = skills.Settings.Charisma.BonusSettings.LevelBonusSettings.HealthRestoreTraderDiscount;
			this.double_0 = 1.0 - ((double)skills.CharismaHealingDiscount + (double)(num * (this.traderClass.LoyaltyLevel - 1)) / 3.0 * (double)healthRestoreTraderDiscount);
			base.ShowGameObject();
			this.method_0(this.profile_0, this.inventoryController_0, this.healthControllerClass);
			this.gclass1628_0.Clear();
			while (this._healthConditionsContainer.childCount > 0)
			{
				UnityEngine.Object.DestroyImmediate(this._healthConditionsContainer.GetChild(0).gameObject);
			}
			this._selectAllToggle.UpdateValue(false, true, null, null);
			this.UI.AddDisposable<GClass3824<GClass3851, HealthTreatmentView>>(new GClass3824<GClass3851, HealthTreatmentView>(this.gclass1628_0, GClass3851.Comparer, new Func<GClass3851, HealthTreatmentView>(HealthTreatmentServiceView.Class3108.class3108_0.method_1), new Func<GClass3851, Transform>(this.method_12), new Action<GClass3851, HealthTreatmentView>(this.method_13)));
			this.method_6(HealthTreatmentServiceView.smethod_1(this.profile_0, healthController, this.traderClass.Info));
			this.method_5(HealthTreatmentServiceView.smethod_0(this.profile_0, healthController, this.traderClass.Info));
			this._selectAllToggle.onValueChanged.AddListener(new UnityAction<bool>(this.method_9));
			this._applyButton.OnClick.AddListener(new UnityAction(this.method_1));
			this._applyButton.Interactable = true;
			this._loadingIndicator.gameObject.SetActive(false);
			this._quickHealNote.text = "UI/HealthTreatmentScreen_Description".Localized(null);
			BackendConfigSettingsClass.GClass1728.GClass1730 healPrice = Singleton<BackendConfigSettingsClass>.Instance.Health.HealPrice;
			if (healPrice.IsFastHealFree(profile))
			{
				TextMeshProUGUI quickHealNote = this._quickHealNote;
				quickHealNote.text += string.Format("UI/HealthTreatmentScreen_TrialDescription".Localized(null), healPrice.TrialLevels, healPrice.TrialRaids);
			}
			this.UI.AddDisposable(new Action(this.method_14));
			this.UI.AddDisposable(new Action(this.method_15));
			this.method_3();
			this.method_2();
			this.method_9(true);
		}

		// Token: 0x0600F498 RID: 62616 RVA: 0x005E4A58 File Offset: 0x005E2C58
		public void method_0(Profile profile, InventoryController inventoryController, HealthControllerClass healthController)
		{
			this.UI.Dispose();
			this.UI.AddDisposable<InventoryScreenHealthPanel>(this._bodyPreview);
			this._bodyPreview.Show(healthController, inventoryController.Inventory, profile.Skills, profile.EftStats.DamageHistory);
			this.bool_2 = false;
		}

		// Token: 0x0600F499 RID: 62617 RVA: 0x0021C9F2 File Offset: 0x0021ABF2
		public override bool CheckAvailable(TraderClass trader)
		{
			return trader.Settings.Medic;
		}

		// Token: 0x0600F49A RID: 62618 RVA: 0x005E4AAC File Offset: 0x005E2CAC
		public void method_1()
		{
			this.healthControllerClass.ApplyRegenerationImmediately();
			if (this.int_0 > this.int_1)
			{
				return;
			}
			TreatmentDataClass treatmentDataClass = new TreatmentDataClass();
			foreach (EBodyPart key in GClass3058.RealBodyParts)
			{
				treatmentDataClass.BodyParts.Add(key, new GClass3052());
			}
			float num = 0f;
			List<GClass3851> list = new List<GClass3851>();
			foreach (GClass3851 gclass in this.gclass1628_0)
			{
				if (gclass.Active && gclass.Selected)
				{
					float num2;
					gclass.Store(treatmentDataClass, out num2);
					num += num2;
					list.Add(gclass);
				}
			}
			foreach (GClass3851 gclass2 in list)
			{
				gclass2.Apply();
			}
			int num3 = (int)Math.Ceiling((double)num * this.double_0);
			List<Item> list2 = this.IEnumerable_0.Where(new Func<Item, bool>(HealthTreatmentServiceView.Class3108.class3108_0.method_2)).Where(new Func<Item, bool>(HealthTreatmentServiceView.Class3108.class3108_0.method_3)).OrderBy(new Func<Item, int>(HealthTreatmentServiceView.Class3108.class3108_0.method_4)).ToList<Item>();
			List<GClass1433> list3 = new List<GClass1433>();
			foreach (Item item in list2)
			{
				if (num <= 0f)
				{
					break;
				}
				GClass1433 gclass3 = new GClass1433(item, item.StackObjectsCount);
				if (num3 >= item.StackObjectsCount)
				{
					num3 -= item.StackObjectsCount;
					InteractionsHandlerClass.Remove(item, this.inventoryController_0, false);
				}
				else
				{
					item.StackObjectsCount -= num3;
					gclass3.count = num3;
					num = 0f;
				}
				list3.Add(gclass3);
			}
			this.method_3();
			this.iSession.RestoreHealth(treatmentDataClass, list3, this.traderClass.Settings.Id);
		}

		// Token: 0x0600F49B RID: 62619 RVA: 0x0021C9FF File Offset: 0x0021ABFF
		public static IEnumerable<GInterface492> GetHealthObservers(Profile profile, HealthControllerClass healthController, Profile.TraderInfo trader)
		{
			List<GInterface492> list = new List<GInterface492>();
			list.AddRange(HealthTreatmentServiceView.smethod_0(profile, healthController, trader));
			list.AddRange(HealthTreatmentServiceView.smethod_1(profile, healthController, trader));
			return list;
		}

		// Token: 0x0600F49C RID: 62620 RVA: 0x005E4D28 File Offset: 0x005E2F28
		public static List<GClass3850> smethod_0(Profile profile, HealthControllerClass healthController, Profile.TraderInfo trader)
		{
			List<GClass3850> list = new List<GClass3850>();
			foreach (Type effectType in HealthControllerClass.TreatableEffectTypes)
			{
				GClass3850 item = new GClass3850(effectType, profile, healthController, trader);
				list.Add(item);
			}
			return list;
		}

		// Token: 0x0600F49D RID: 62621 RVA: 0x005E4D8C File Offset: 0x005E2F8C
		public static List<GInterface493> smethod_1(Profile profile, HealthControllerClass healthController, Profile.TraderInfo trader)
		{
			List<GInterface493> list = new List<GInterface493>();
			foreach (GInterface493 ginterface in HealthTreatmentServiceView.list_0)
			{
				GInterface493 item = ginterface.Clone(profile, healthController, trader);
				list.Add(item);
			}
			return list;
		}

		// Token: 0x0600F49E RID: 62622 RVA: 0x005E4DF0 File Offset: 0x005E2FF0
		public void method_2()
		{
			float overallHealthRegenTime = this.healthControllerClass.GetOverallHealthRegenTime();
			this._regenTimeCanvasGroup.alpha = (overallHealthRegenTime.Positive() ? 1f : 0f);
			if (!overallHealthRegenTime.Positive())
			{
				return;
			}
			string text = "∞";
			if (!float.IsInfinity(overallHealthRegenTime))
			{
				text = TimeSpan.FromSeconds((double)overallHealthRegenTime).TraderFormat();
			}
			this._regenTimeField.SetMonospaceText(text, true);
		}

		// Token: 0x0600F49F RID: 62623 RVA: 0x005E4E5C File Offset: 0x005E305C
		public void method_3()
		{
			Dictionary<ECurrencyType, int> moneySums = GClass3373.GetMoneySums(this.inventoryController_0.Inventory.Stash.Grid.ContainedItems.Keys);
			this.int_1 = moneySums[ECurrencyType.RUB];
			this.method_4();
		}

		// Token: 0x0600F4A0 RID: 62624 RVA: 0x005E4EA4 File Offset: 0x005E30A4
		public void method_4()
		{
			bool flag = this.int_0 > this.int_1;
			string text = HealthTreatmentServiceView.FormatRublesString((float)this.int_1);
			if (flag)
			{
				text = "<color=red>" + text + "</color>";
			}
			this._damageList.gameObject.SetActive(!this.bool_0);
			this._nothingToHealMessage.gameObject.SetActive(this.bool_0);
			this._applyButton.Interactable = (!flag && !this.bool_0 && !this.bool_1);
			this._cashInStashField.SetMonospaceText(text, true);
			string tooltip = string.Empty;
			if (flag)
			{
				tooltip = "UI/HealthTreatmentScreen_NotEnoughMoney";
			}
			else if (this.bool_0 || this.bool_1)
			{
				tooltip = "UI/HealthTreatmentScreen_NoTreatmentSelected";
			}
			this._applyButton.SetDisabledTooltip(tooltip, false);
		}

		// Token: 0x0600F4A1 RID: 62625 RVA: 0x005E4F74 File Offset: 0x005E3174
		public void method_5(List<GClass3850> effectObservers)
		{
			foreach (GClass3850 effectObserver in effectObservers)
			{
				GClass3851 treatment = new GClass3851(effectObserver, this._healthEffectTemplate);
				this.method_7(treatment);
			}
		}

		// Token: 0x0600F4A2 RID: 62626 RVA: 0x005E4FD0 File Offset: 0x005E31D0
		public void method_6(List<GInterface493> factorObservers)
		{
			foreach (GInterface493 factorObserver in factorObservers)
			{
				GClass3851 treatment = new GClass3851(factorObserver, this._healthFactorTemplate);
				this.method_7(treatment);
			}
		}

		// Token: 0x0600F4A3 RID: 62627 RVA: 0x005E502C File Offset: 0x005E322C
		public void method_7(GClass3851 treatment)
		{
			this.gclass1628_0.Add(treatment);
			this.UI.AddDisposable<GClass3851>(treatment);
			this.UI.AddDisposable(treatment.Subscribe(new Action(this.method_10)));
			this.UI.AddDisposable(treatment.OnSelect.Subscribe(new Action(this.method_10)));
			this.method_10();
		}

		// Token: 0x0600F4A4 RID: 62628 RVA: 0x0021CA22 File Offset: 0x0021AC22
		public void method_8(GClass3851 treatment)
		{
			this.gclass1628_0.Remove(treatment);
			treatment.Unsubscribe(new Action(this.method_10));
			treatment.Dispose();
			this.method_10();
		}

		// Token: 0x0600F4A5 RID: 62629 RVA: 0x005E5098 File Offset: 0x005E3298
		public void method_9(bool selected)
		{
			foreach (GClass3851 gclass in this.gclass1628_0)
			{
				gclass.Select(selected);
			}
		}

		// Token: 0x0600F4A6 RID: 62630 RVA: 0x005E50E4 File Offset: 0x005E32E4
		public void method_10()
		{
			bool selected = true;
			this.int_0 = 0;
			int num = 0;
			this.bool_0 = true;
			this.bool_1 = true;
			foreach (GClass3851 gclass in this.gclass1628_0)
			{
				if (gclass.Active)
				{
					this.bool_0 = false;
					if (gclass.Selected)
					{
						this.int_0 += (int)Math.Ceiling((double)gclass.CurrentTreatmentCost * this.double_0);
						num += (int)Math.Ceiling((double)gclass.CurrentTreatmentCost);
						this.bool_1 = false;
					}
					else
					{
						selected = false;
					}
				}
			}
			if (!this.double_0.ApproxEquals(1.0))
			{
				this.gclass3843_0 = new GClass3843(ECurrencyType.RUB, ECharismaDiscountType.PostRaidHealingCharismaDiscount, num, this.int_0, this.int_1, "");
				if (this.bool_2)
				{
					ItemUiContext.Instance.MultiLineTooltip.Show(this.gclass3843_0);
				}
			}
			else
			{
				this.gclass3843_0 = null;
			}
			this.method_11(selected, false);
			this._costTotalField.SetMonospaceText(HealthTreatmentServiceView.FormatRublesString((float)this.int_0), true);
			this.method_4();
			this.method_2();
		}

		// Token: 0x0600F4A7 RID: 62631 RVA: 0x005E5220 File Offset: 0x005E3420
		public void method_11(bool selected, bool sentCallback)
		{
			this._selectAllToggle.UpdateValue(selected, sentCallback, null, null);
			this._treatAllField.text = (selected ? "UI/HealthTreatmentScreen_TreatNone" : "UI/HealthTreatmentScreen_TreatAll").Localized(null);
		}

		// Token: 0x0600F4AA RID: 62634 RVA: 0x0021CA79 File Offset: 0x0021AC79
		[CompilerGenerated]
		public Transform method_12(GClass3851 treatmentWrapper)
		{
			return this._healthConditionsContainer;
		}

		// Token: 0x0600F4AB RID: 62635 RVA: 0x0021CA81 File Offset: 0x0021AC81
		[CompilerGenerated]
		public void method_13(GClass3851 treatmentWrapper, HealthTreatmentView treatmentView)
		{
			treatmentWrapper.ShowViewAction(this.healthControllerClass, this.traderClass.Info, treatmentView);
		}

		// Token: 0x0600F4AC RID: 62636 RVA: 0x0021CAA0 File Offset: 0x0021ACA0
		[CompilerGenerated]
		public void method_14()
		{
			this._selectAllToggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.method_9));
		}

		// Token: 0x0600F4AD RID: 62637 RVA: 0x0021CABE File Offset: 0x0021ACBE
		[CompilerGenerated]
		public void method_15()
		{
			this._applyButton.OnClick.RemoveListener(new UnityAction(this.method_1));
		}

		// Token: 0x0400BB57 RID: 47959
		private const string string_0 = "UI/HealthTreatmentScreen_TreatAll";

		// Token: 0x0400BB58 RID: 47960
		private const string string_1 = "UI/HealthTreatmentScreen_TreatNone";

		// Token: 0x0400BB59 RID: 47961
		private const string string_2 = "UI/HealthTreatmentScreen_NotEnoughMoney";

		// Token: 0x0400BB5A RID: 47962
		private const string string_3 = "UI/HealthTreatmentScreen_NoTreatmentSelected";

		// Token: 0x0400BB5B RID: 47963
		private const string string_4 = "UI/HealthTreatmentScreen_Description";

		// Token: 0x0400BB5C RID: 47964
		private const string string_5 = "UI/HealthTreatmentScreen_TrialDescription";

		// Token: 0x0400BB5D RID: 47965
		private static readonly List<GInterface493> list_0 = new List<GInterface493>
		{
			new GClass3847()
		};

		// Token: 0x0400BB5E RID: 47966
		[SerializeField]
		private InventoryScreenHealthPanel _bodyPreview;

		// Token: 0x0400BB5F RID: 47967
		[SerializeField]
		private RectTransform _healthConditionsContainer;

		// Token: 0x0400BB60 RID: 47968
		[SerializeField]
		private RectTransform _damageList;

		// Token: 0x0400BB61 RID: 47969
		[SerializeField]
		private RectTransform _nothingToHealMessage;

		// Token: 0x0400BB62 RID: 47970
		[SerializeField]
		private RectTransform _loadingIndicator;

		// Token: 0x0400BB63 RID: 47971
		[SerializeField]
		private HealthTreatmentFactorView _healthFactorTemplate;

		// Token: 0x0400BB64 RID: 47972
		[SerializeField]
		private HealthTreatmentEffectView _healthEffectTemplate;

		// Token: 0x0400BB65 RID: 47973
		[SerializeField]
		private TextMeshProUGUI _quickHealNote;

		// Token: 0x0400BB66 RID: 47974
		[SerializeField]
		private TextMeshProUGUI _regenTimeField;

		// Token: 0x0400BB67 RID: 47975
		[SerializeField]
		private TextMeshProUGUI _cashInStashField;

		// Token: 0x0400BB68 RID: 47976
		[SerializeField]
		private TextMeshProUGUI _costTotalField;

		// Token: 0x0400BB69 RID: 47977
		[SerializeField]
		private TextMeshProUGUI _treatAllField;

		// Token: 0x0400BB6A RID: 47978
		[SerializeField]
		private CanvasGroup _regenTimeCanvasGroup;

		// Token: 0x0400BB6B RID: 47979
		[SerializeField]
		private UpdatableToggle _selectAllToggle;

		// Token: 0x0400BB6C RID: 47980
		[SerializeField]
		private DefaultUIButton _applyButton;

		// Token: 0x0400BB6D RID: 47981
		private TraderClass traderClass;

		// Token: 0x0400BB6E RID: 47982
		private Profile profile_0;

		// Token: 0x0400BB6F RID: 47983
		private InventoryController inventoryController_0;

		// Token: 0x0400BB70 RID: 47984
		private HealthControllerClass healthControllerClass;

		// Token: 0x0400BB71 RID: 47985
		private ISession iSession;

		// Token: 0x0400BB72 RID: 47986
		private int int_0;

		// Token: 0x0400BB73 RID: 47987
		private int int_1;

		// Token: 0x0400BB74 RID: 47988
		private bool bool_0;

		// Token: 0x0400BB75 RID: 47989
		private bool bool_1;

		// Token: 0x0400BB76 RID: 47990
		private double double_0;

		// Token: 0x0400BB77 RID: 47991
		private bool bool_2;

		// Token: 0x0400BB78 RID: 47992
		private GClass3843 gclass3843_0;

		// Token: 0x0400BB79 RID: 47993
		private GClass1628<GClass3851> gclass1628_0 = new GClass1628<GClass3851>();

		// Token: 0x0200360B RID: 13835
		[CompilerGenerated]
		[Serializable]
		public class Class3108
		{
			// Token: 0x0601503E RID: 86078 RVA: 0x0025C5CC File Offset: 0x0025A7CC
			public IEnumerable<Item> method_0(Item x)
			{
				return x.GetAllItems();
			}

			// Token: 0x0601503F RID: 86079 RVA: 0x0025C5D4 File Offset: 0x0025A7D4
			public HealthTreatmentView method_1(GClass3851 treatmentWrapper)
			{
				return treatmentWrapper.TreatmentView;
			}

			// Token: 0x06015040 RID: 86080 RVA: 0x0025C5DC File Offset: 0x0025A7DC
			public bool method_2(Item item)
			{
				return GClass3130.CurrencyIndex[ECurrencyType.RUB].HasId(item.TemplateId);
			}

			// Token: 0x06015041 RID: 86081 RVA: 0x0025C5F4 File Offset: 0x0025A7F4
			public bool method_3(Item item)
			{
				return item.PinLockState != EItemPinLockState.Locked;
			}

			// Token: 0x06015042 RID: 86082 RVA: 0x0025C602 File Offset: 0x0025A802
			public int method_4(Item item)
			{
				return item.StackObjectsCount;
			}

			// Token: 0x04011C02 RID: 72706
			public static readonly HealthTreatmentServiceView.Class3108 class3108_0 = new HealthTreatmentServiceView.Class3108();

			// Token: 0x04011C03 RID: 72707
			public static Func<Item, IEnumerable<Item>> func_0;

			// Token: 0x04011C04 RID: 72708
			public static Func<GClass3851, HealthTreatmentView> func_1;

			// Token: 0x04011C05 RID: 72709
			public static Func<Item, bool> func_2;

			// Token: 0x04011C06 RID: 72710
			public static Func<Item, bool> func_3;

			// Token: 0x04011C07 RID: 72711
			public static Func<Item, int> func_4;
		}

		// Token: 0x0200360C RID: 13836
		[CompilerGenerated]
		public class Class3109
		{
			// Token: 0x06015044 RID: 86084 RVA: 0x0025C612 File Offset: 0x0025A812
			public void method_0(PointerEventData arg)
			{
				if (this.healthTreatmentServiceView_0.gclass3843_0 != null)
				{
					this.tooltip.Show(this.healthTreatmentServiceView_0.gclass3843_0);
					this.healthTreatmentServiceView_0.bool_2 = true;
				}
			}

			// Token: 0x06015045 RID: 86085 RVA: 0x0025C643 File Offset: 0x0025A843
			public void method_1(PointerEventData arg)
			{
				if (this.tooltip != null && this.tooltip.isActiveAndEnabled)
				{
					this.tooltip.Close();
					this.healthTreatmentServiceView_0.bool_2 = false;
				}
			}

			// Token: 0x04011C08 RID: 72712
			public HealthTreatmentServiceView healthTreatmentServiceView_0;

			// Token: 0x04011C09 RID: 72713
			public MultiLineTooltip tooltip;
		}
	}
}
