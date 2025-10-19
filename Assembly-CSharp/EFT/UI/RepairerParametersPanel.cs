using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E38 RID: 7736
	public class RepairerParametersPanel : UIElement
	{
		// Token: 0x17002895 RID: 10389
		// (get) Token: 0x0600ED75 RID: 60789 RVA: 0x0021729A File Offset: 0x0021549A
		public IEnumerable<Item> IEnumerable_0
		{
			get
			{
				return this.inventory_0.Stash.Grid.ContainedItems.Keys;
			}
		}

		// Token: 0x17002896 RID: 10390
		// (get) Token: 0x0600ED76 RID: 60790 RVA: 0x002172B6 File Offset: 0x002154B6
		public float Single_0
		{
			get
			{
				return this._conditionSlider.RealCurrentDurability;
			}
		}

		// Token: 0x17002897 RID: 10391
		// (get) Token: 0x0600ED77 RID: 60791 RVA: 0x002172C3 File Offset: 0x002154C3
		public IRepairer CurrentRepairer
		{
			get
			{
				return this.ginterface37_0.CurrentRepairer;
			}
		}

		// Token: 0x17002898 RID: 10392
		// (get) Token: 0x0600ED78 RID: 60792 RVA: 0x002172D0 File Offset: 0x002154D0
		public float RepairAmount
		{
			get
			{
				return this._conditionSlider.Value;
			}
		}

		// Token: 0x0600ED79 RID: 60793 RVA: 0x005C5E9C File Offset: 0x005C409C
		public void Awake()
		{
			this._tradersDropDown.OnValueChanged.Subscribe(new Action<int>(this.method_7));
			this._conditionSlider.OnSliderValueChangedEvent += this.method_14;
			this.sprite_0 = this._cashInStashIcon.sprite;
		}

		// Token: 0x0600ED7A RID: 60794 RVA: 0x002172DD File Offset: 0x002154DD
		public void LateUpdate()
		{
			if (Mathf.Abs(this.float_0 - this.RepairAmount) < 0.1f)
			{
				return;
			}
			this.float_0 = this.RepairAmount;
			this.method_6(this.RepairAmount, false);
		}

		// Token: 0x0600ED7B RID: 60795 RVA: 0x005C5EF0 File Offset: 0x005C40F0
		public void Show(GInterface37 repairStrategy, RepairControllerClass repairController, Item item, Inventory inventory, RepairKitsItemClass draggedRepairKit)
		{
			RepairerParametersPanel.Class2896 @class = new RepairerParametersPanel.Class2896();
			@class.repairerParametersPanel_0 = this;
			this.repairControllerClass = repairController;
			this.repairKitsItemClass = draggedRepairKit;
			this.inventory_0 = inventory;
			this.repairKitsItemClass_1 = draggedRepairKit;
			this.ginterface37_0 = repairStrategy;
			this.item_0 = item;
			if (this.repairKitsItemClass != null)
			{
				this.ginterface37_0.AddRepairKitToRepairers(this.repairKitsItemClass);
			}
			this._conditionSlider.Show(this.ginterface37_0);
			List<string> values = this.ginterface37_0.Repairers.Select(new Func<IRepairer, string>(RepairerParametersPanel.Class2895.class2895_0.method_0)).ToList<string>();
			this._tradersDropDown.Show(values, null);
			this._tradersDropDown.UpdateValue(this.method_5(this.CurrentRepairer), true, null, null);
			@class.itemOwner = item.Parent.GetOwner();
			@class.itemOwner.AddItemEvent += this.ItemAddedHandler;
			@class.itemOwner.RemoveItemEvent += this.ItemRemovedHandler;
			@class.itemOwner.RefreshItemEvent += this.method_3;
			this.repairControllerClass.OnSuccessfulRepairChangedEvent += this.UpdateRepairKitLabels;
			this.UpdateBuffState();
			this.repairControllerClass.OnSuccessfulRepairChangedEvent += this.UpdateBuffState;
			this.UI.AddDisposable(new Action(@class.method_0));
			this.UI.AddDisposable<CompositeDisposableClass>(this.compositeDisposableClass);
			this.UI.AddDisposable<ConditionCharacteristicsSlider>(this._conditionSlider);
			this.UI.AddDisposable<DropDownBox>(this._tradersDropDown);
			this.UpdateRepairers();
		}

		// Token: 0x0600ED7C RID: 60796 RVA: 0x005C60AC File Offset: 0x005C42AC
		public void ItemAddedHandler(GEventArgs2 eventArgs)
		{
			if (eventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			Item item = eventArgs.Item;
			this.UpdateTraderLabels();
			RepairKitsItemClass repairKitsItemClass = item as RepairKitsItemClass;
			if (repairKitsItemClass == null)
			{
				return;
			}
			this.method_0(repairKitsItemClass);
			this.UpdateRepairers();
			this.UpdateRepairKitLabels();
		}

		// Token: 0x0600ED7D RID: 60797 RVA: 0x005C60EC File Offset: 0x005C42EC
		public void method_0(RepairKitsItemClass repairKit)
		{
			if (repairKit == this.repairKitsItemClass_1)
			{
				this.repairKitsItemClass = repairKit;
			}
			if (!this.inventory_0.Stash.Contains(repairKit) && repairKit != this.repairKitsItemClass)
			{
				return;
			}
			if (!this.method_1(repairKit, this.item_0))
			{
				return;
			}
			this.ginterface37_0.AddRepairKitToRepairers(repairKit);
		}

		// Token: 0x0600ED7E RID: 60798 RVA: 0x005C6144 File Offset: 0x005C4344
		public bool method_1(RepairKitsItemClass repairKit, Item item)
		{
			if (repairKit.CanRepair(this.item_0))
			{
				return true;
			}
			foreach (RepairableComponent repairableComponent in item.GetItemComponentsInChildren(true))
			{
				if (repairKit.CanRepair(repairableComponent.Item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600ED7F RID: 60799 RVA: 0x005C61B4 File Offset: 0x005C43B4
		public void ItemRemovedHandler(GEventArgs3 eventArgs)
		{
			if (eventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			this.UpdateTraderLabels();
			RepairKitsItemClass repairKitsItemClass = eventArgs.Item as RepairKitsItemClass;
			if (repairKitsItemClass == null)
			{
				return;
			}
			this.method_2(repairKitsItemClass);
			this.UpdateRepairKitLabels();
		}

		// Token: 0x0600ED80 RID: 60800 RVA: 0x005C61F0 File Offset: 0x005C43F0
		public void method_2(RepairKitsItemClass repairKit)
		{
			if (repairKit == this.repairKitsItemClass)
			{
				this.repairKitsItemClass = null;
			}
			foreach (GClass904 gclass in this.ginterface37_0.RepairKitsCollections)
			{
				gclass.RemoveRepairKit(repairKit);
			}
		}

		// Token: 0x0600ED81 RID: 60801 RVA: 0x005C6258 File Offset: 0x005C4458
		public void method_3(GEventArgs18 eventArgs)
		{
			RepairKitsItemClass repairKitsItemClass = eventArgs.Item as RepairKitsItemClass;
			if (repairKitsItemClass == null)
			{
				return;
			}
			if (eventArgs.Item.PinLockState == EItemPinLockState.Locked)
			{
				this.method_2(repairKitsItemClass);
			}
			else
			{
				this.method_0(repairKitsItemClass);
			}
			this.UpdateRepairKitLabels();
			this.UpdateRepairers();
		}

		// Token: 0x0600ED82 RID: 60802 RVA: 0x005C62A0 File Offset: 0x005C44A0
		public void UpdateRepairers()
		{
			List<string> values = this.ginterface37_0.Repairers.Select(new Func<IRepairer, string>(RepairerParametersPanel.Class2895.class2895_0.method_1)).ToList<string>();
			this._tradersDropDown.Show(values, null);
			this._tradersDropDown.UpdateValue(this.method_5(this.CurrentRepairer), true, null, null);
			this._conditionSlider.Show(this.ginterface37_0);
		}

		// Token: 0x0600ED83 RID: 60803 RVA: 0x005C632C File Offset: 0x005C452C
		public void method_4()
		{
			double chance;
			if (!this.ginterface37_0.TryGetEnhancementChance(this.RepairAmount, out chance))
			{
				this._enhancementChance.text = "";
				return;
			}
			this._enhancementChance.text = string.Format("<color=#c5c3b4>{0}</color> {1}", this.method_11(chance), "Repair/EnhancementChance".Localized(null));
		}

		// Token: 0x0600ED84 RID: 60804 RVA: 0x005C6388 File Offset: 0x005C4588
		public void UpdateBuffState()
		{
			ValueTuple<bool, bool> buffState = this.ginterface37_0.GetBuffState();
			bool item = buffState.Item1;
			bool item2 = buffState.Item2;
			this._repairWarningStatusPanel.ShowCommonBuffInfo(item);
			this._repairWarningStatusPanel.ShowRareBuffInfo(item2);
		}

		// Token: 0x0600ED85 RID: 60805 RVA: 0x005C63C8 File Offset: 0x005C45C8
		public int method_5(IRepairer repairer)
		{
			int num = 0;
			using (IEnumerator<IRepairer> enumerator = this.ginterface37_0.Repairers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == repairer)
					{
						return num;
					}
					num++;
				}
			}
			return -1;
		}

		// Token: 0x0600ED86 RID: 60806 RVA: 0x005C6428 File Offset: 0x005C4628
		public void method_6(float sliderValue, bool setMaxValue)
		{
			Vector2 degradationValues = this.ginterface37_0.GetDegradationValues(sliderValue);
			float max = this.ginterface37_0.MaxDurability();
			degradationValues.x = Mathf.Clamp(degradationValues.x, 0f, max);
			degradationValues.y = Mathf.Clamp(degradationValues.y, 0f, max);
			this._repairWarningStatusPanel.UpdateDegradationPrediction(degradationValues);
			this._conditionSlider.UpdateDegradationPrediction(degradationValues, setMaxValue);
		}

		// Token: 0x0600ED87 RID: 60807 RVA: 0x005C6498 File Offset: 0x005C4698
		public static string smethod_0(Vector2 repairDegradation, bool isRepairKit)
		{
			float num = (repairDegradation.x + repairDegradation.y) / 2f;
			if (repairDegradation.y - repairDegradation.x > 0.5f)
			{
				return "Unpredictable";
			}
			if (num < 0.05f)
			{
				return "Very good";
			}
			if (num < 0.11f)
			{
				return "Good";
			}
			if (num < 0.19f)
			{
				return "Average";
			}
			if (num < 0.32f)
			{
				return "Bad";
			}
			if (num < 0.55f)
			{
				return "Very bad";
			}
			if (num >= 0.85f)
			{
				return "Unpredictable";
			}
			return "Terrible";
		}

		// Token: 0x0600ED88 RID: 60808 RVA: 0x005C652C File Offset: 0x005C472C
		public void method_7(int index)
		{
			this.ginterface37_0.CurrentRepairer = this.ginterface37_0.Repairers.ElementAt(index);
			this.method_4();
			double priceRate = this.ginterface37_0.GetPriceRate();
			this.compositeDisposableClass.Dispose();
			this.CurrentRepairer.GetAndAssignAvatar(this._avatar, this.compositeDisposableClass.CancellationToken).HandleExceptions();
			this._repairerStanding.text = this.CurrentRepairer.Standing.ToString("N2");
			this._repairSpeed.text = string.Format("<color=#c5c3b4>{0}</color> {1}", "Instant".Localized(null), "repair speed".Localized(null));
			this._repairTime.text = "0";
			this._repairWarningStatusPanel.SetCriticalCondition(ERepairStatusWarning.ExceptionRepairItem, !this.ginterface37_0.CanRepair(this.CurrentRepairer, this.CurrentRepairer.Targets), true);
			float num = this.RepairAmount;
			if (Mathf.Approximately(num, Mathf.Epsilon))
			{
				num = float.MaxValue;
			}
			IRepairer currentRepairer = this.CurrentRepairer;
			if (currentRepairer is GClass904)
			{
				this._repairability.text = string.Format("<color=#c5c3b4>{0}</color> {1}", ("repairability/" + this.ginterface37_0.RepairabilityText(true)).Localized(null), "repairability".Localized(null));
				this.method_6(num, true);
				this.UpdateRepairKitLabels();
				this._repairPriceRate.text = this.method_12(priceRate);
				this._repairQuality.text = string.Format("<color=#c5c3b4>{0}</color> {1}", ("rQuality" + this.method_13(this.ginterface37_0.GetRepairQualityForDisplay())).Localized(null), "repair quality".Localized(null));
				this._rankPanel.HideGameObject();
				this._repairerStandingGameObject.gameObject.SetActive(false);
				this._cashInStashIcon.sprite = this._repairPointsInStashSprite;
				this._sumToPayIcon.sprite = this._repairPointsToPaySprite;
				this._cashInStashLabel.LocalizationKey = "REPAIR POINTS IN STASH: ";
				this._sumToPayLabel.LocalizationKey = "REPAIR POINTS TO PAY: ";
				return;
			}
			if (!(currentRepairer is TraderClass))
			{
				return;
			}
			this._repairability.text = string.Format("<color=#c5c3b4>{0}</color> {1}", ("repairability/" + RepairerParametersPanel.smethod_0(this.ginterface37_0.GetDegradationValues(this._conditionSlider.Value), false)).Localized(null), "repairability".Localized(null));
			this.method_6(num, true);
			this.UpdateTraderLabels();
			this._repairPriceRate.text = this.method_12(priceRate);
			this._repairQuality.text = string.Format("<color=#c5c3b4>{0}</color> {1}", ("rQuality" + this.method_13(this.ginterface37_0.GetRepairQuality())).Localized(null), "repair quality".Localized(null));
			this._enhancementChance.text = string.Empty;
			this._rankPanel.Show(this.CurrentRepairer.LoyaltyLevel, this.CurrentRepairer.MaxLoyaltyLevel);
			this._repairerStandingGameObject.gameObject.SetActive(true);
			this._cashInStashIcon.sprite = this.sprite_0;
			this._sumToPayIcon.sprite = this.sprite_0;
			this._cashInStashLabel.LocalizationKey = "CASH IN STASH: ";
			this._sumToPayLabel.LocalizationKey = "TOTAL SUM TO PAY: ";
		}

		// Token: 0x0600ED89 RID: 60809 RVA: 0x005C6880 File Offset: 0x005C4A80
		public void UpdateRepairKitLabels()
		{
			GClass904 gclass = this.CurrentRepairer as GClass904;
			if (gclass == null)
			{
				return;
			}
			this._repairDp.text = string.Concat(new string[]
			{
				Math.Round((double)this.Single_0, 1).ToString(),
				" + ",
				Math.Round((double)this.RepairAmount, 1).ToString(),
				" ≈ ",
				(Math.Round((double)this.Single_0, 1) + Math.Round((double)this.RepairAmount, 1)).ToString()
			});
			float repairPoints = gclass.GetRepairPoints();
			this._cashInStash.text = repairPoints.ToString();
			this.method_8(gclass.SelectMinRepairKit(this.repairKitsItemClass));
			double repairPrice = this.ginterface37_0.GetRepairPrice(this._conditionSlider.Value, gclass);
			bool flag = repairPrice > (double)repairPoints;
			bool flag2 = !this._conditionSlider.Value.Positive();
			bool flag3 = this.ginterface37_0.IsNoCorrespondingArea();
			bool isVisible = this.ginterface37_0.IsEligibleForBuff();
			bool hasError = this.ginterface37_0.BrokenItemError();
			this._repairWarningStatusPanel.SetCriticalCondition(ERepairStatusWarning.NotEnoughRepairPoints, flag, false);
			this._repairWarningStatusPanel.SetCriticalCondition(ERepairStatusWarning.NothingToRepair, flag2, false);
			this._repairWarningStatusPanel.SetCriticalCondition(ERepairStatusWarning.NotEnoughMoney, false, true);
			this._repairWarningStatusPanel.SetCriticalCondition(ERepairStatusWarning.BrokenItem, hasError, true);
			this._repairWarningStatusPanel.SetCriticalCondition(ERepairStatusWarning.NoCorrespondingArea, flag3, true);
			if (!flag && !flag2 && !flag3)
			{
				this._repairWarningStatusPanel.ShowDurabilityWarning(this.ginterface37_0.GetRepairQuality());
				this._repairWarningStatusPanel.ShowBuffPossibilityInfo(isVisible);
			}
			else
			{
				this._repairWarningStatusPanel.ShowDurabilityWarning(-1f);
				this._repairWarningStatusPanel.ShowBuffPossibilityInfo(false);
			}
			this._sumToPay.text = Math.Round(repairPrice, 2).ToString(CultureInfo.InvariantCulture);
			this._sumToPay.color = (flag ? this._criticalColor : this._defaultColor);
		}

		// Token: 0x0600ED8A RID: 60810 RVA: 0x005C6A74 File Offset: 0x005C4C74
		public void UpdateTraderLabels()
		{
			if (!(this.CurrentRepairer is TraderClass))
			{
				return;
			}
			this._repairDp.text = string.Concat(new string[]
			{
				Math.Round((double)this.Single_0, 1).ToString(),
				" + ",
				Math.Round((double)this.RepairAmount, 1).ToString(),
				" ≈ ",
				(Math.Round((double)this.Single_0, 1) + Math.Round((double)this.RepairAmount, 1)).ToString()
			});
			Dictionary<ECurrencyType, int> moneySums = GClass3373.GetMoneySums(this.IEnumerable_0);
			this._cashInStash.text = moneySums[ECurrencyType.RUB].ToString();
			this.method_9();
			int currencyPrice = this.ginterface37_0.GetCurrencyPrice(this._conditionSlider.Value);
			bool flag = currencyPrice > moneySums[ECurrencyType.RUB];
			bool flag2 = !this._conditionSlider.Value.Positive();
			bool hasError = this.ginterface37_0.BrokenItemError();
			this._repairWarningStatusPanel.SetCriticalCondition(ERepairStatusWarning.NotEnoughMoney, flag, false);
			this._repairWarningStatusPanel.SetCriticalCondition(ERepairStatusWarning.NothingToRepair, flag2, false);
			this._repairWarningStatusPanel.SetCriticalCondition(ERepairStatusWarning.NoCorrespondingArea, false, true);
			this._repairWarningStatusPanel.SetCriticalCondition(ERepairStatusWarning.NotEnoughRepairPoints, false, true);
			this._repairWarningStatusPanel.SetCriticalCondition(ERepairStatusWarning.BrokenItem, hasError, true);
			this._repairWarningStatusPanel.ShowDurabilityWarning((flag || flag2) ? -1f : this.ginterface37_0.GetRepairQuality());
			this._repairWarningStatusPanel.ShowBuffPossibilityInfo(false);
			this._sumToPay.text = currencyPrice.ToString();
			this._sumToPay.color = (flag ? this._criticalColor : this._defaultColor);
		}

		// Token: 0x0600ED8B RID: 60811 RVA: 0x005C6C24 File Offset: 0x005C4E24
		public void method_8(RepairKitsItemClass repairKit)
		{
			if (repairKit == null)
			{
				this.method_9();
				return;
			}
			float resource = repairKit.Resource;
			int maxRepairResource = repairKit.MaxRepairResource;
			double num = (double)(resource / (float)maxRepairResource);
			string text = "#ffffff";
			double num2 = (num > 0.5) ? Math.Floor((double)resource) : Math.Ceiling((double)resource);
			this._repairKitChargeText.SetText(string.Format("<color={0}>{1}</color><color={2}>/{3}</color>", new object[]
			{
				text,
				num2,
				text,
				maxRepairResource
			}), true);
		}

		// Token: 0x0600ED8C RID: 60812 RVA: 0x00217312 File Offset: 0x00215512
		public void method_9()
		{
			this._repairKitChargeText.SetText("", true);
		}

		// Token: 0x0600ED8D RID: 60813 RVA: 0x00217325 File Offset: 0x00215525
		public void UpdateConditionSlider()
		{
			this._conditionSlider.SetSliderValues(true);
		}

		// Token: 0x0600ED8E RID: 60814 RVA: 0x00217333 File Offset: 0x00215533
		public int method_10(IRepairer repairer, Item item, float count)
		{
			return (int)Math.Floor(((double)item.RepairCost + (double)item.RepairCost * repairer.GetRepairPriceCoefficient(item) / 100.0) * (double)count * (double)repairer.CurrencyCoefficient);
		}

		// Token: 0x0600ED8F RID: 60815 RVA: 0x005C6CA8 File Offset: 0x005C4EA8
		public string method_11(double chance)
		{
			string text = "enhancementChance/";
			if (chance < 0.25)
			{
				text += "very low";
			}
			else if (chance < 0.5)
			{
				text += "low";
			}
			else if (chance < 0.75)
			{
				text += "average";
			}
			else
			{
				text += "high";
			}
			return text.Localized(null);
		}

		// Token: 0x0600ED90 RID: 60816 RVA: 0x005C6D1C File Offset: 0x005C4F1C
		public string method_12(double priceRate)
		{
			if (priceRate >= 100.0)
			{
				return "very bad".Localized(null);
			}
			if (80.0 <= priceRate && priceRate < 100.0)
			{
				return "bad".Localized(null);
			}
			if (50.0 <= priceRate && priceRate < 80.0)
			{
				return "fine".Localized(null);
			}
			if (30.0 <= priceRate && priceRate < 50.0)
			{
				return "good".Localized(null);
			}
			if (priceRate < 30.0)
			{
				return "very good".Localized(null);
			}
			return "unknown".Localized(null);
		}

		// Token: 0x0600ED91 RID: 60817 RVA: 0x005C6DD0 File Offset: 0x005C4FD0
		public string method_13(float quality)
		{
			if (quality >= 1.1f)
			{
				return "Terrible";
			}
			if (0.9f <= quality && quality < 1.1f)
			{
				return "Subpar";
			}
			if (0.8f <= quality && quality < 0.9f)
			{
				return "Average";
			}
			if (0.7f <= quality && quality < 0.8f)
			{
				return "Fine";
			}
			if (quality > 0.7f)
			{
				return "Unknown".Localized(null);
			}
			return "Excellent";
		}

		// Token: 0x0600ED93 RID: 60819 RVA: 0x00217385 File Offset: 0x00215585
		[CompilerGenerated]
		public void method_14(float arg)
		{
			this.UpdateTraderLabels();
			this.UpdateRepairKitLabels();
			this.method_4();
		}

		// Token: 0x0400B46E RID: 46190
		[SerializeField]
		private DropDownBox _tradersDropDown;

		// Token: 0x0400B46F RID: 46191
		[SerializeField]
		private RankPanel _rankPanel;

		// Token: 0x0400B470 RID: 46192
		[SerializeField]
		private Image _avatar;

		// Token: 0x0400B471 RID: 46193
		[SerializeField]
		private GameObject _repairerStandingGameObject;

		// Token: 0x0400B472 RID: 46194
		[SerializeField]
		private TextMeshProUGUI _repairPriceRate;

		// Token: 0x0400B473 RID: 46195
		[SerializeField]
		private TextMeshProUGUI _repairerStanding;

		// Token: 0x0400B474 RID: 46196
		[SerializeField]
		private TextMeshProUGUI _repairSpeed;

		// Token: 0x0400B475 RID: 46197
		[SerializeField]
		private TextMeshProUGUI _repairQuality;

		// Token: 0x0400B476 RID: 46198
		[SerializeField]
		private TextMeshProUGUI _repairability;

		// Token: 0x0400B477 RID: 46199
		[SerializeField]
		private TextMeshProUGUI _enhancementChance;

		// Token: 0x0400B478 RID: 46200
		[SerializeField]
		private RepairWarningStatusPanel _repairWarningStatusPanel;

		// Token: 0x0400B479 RID: 46201
		[SerializeField]
		private ConditionCharacteristicsSlider _conditionSlider;

		// Token: 0x0400B47A RID: 46202
		[SerializeField]
		private TextMeshProUGUI _repairTime;

		// Token: 0x0400B47B RID: 46203
		[SerializeField]
		private TextMeshProUGUI _repairDp;

		// Token: 0x0400B47C RID: 46204
		[SerializeField]
		private LocalizedText _cashInStashLabel;

		// Token: 0x0400B47D RID: 46205
		[SerializeField]
		private TextMeshProUGUI _cashInStash;

		// Token: 0x0400B47E RID: 46206
		[SerializeField]
		private Image _cashInStashIcon;

		// Token: 0x0400B47F RID: 46207
		[SerializeField]
		private Sprite _repairPointsInStashSprite;

		// Token: 0x0400B480 RID: 46208
		[SerializeField]
		private LocalizedText _sumToPayLabel;

		// Token: 0x0400B481 RID: 46209
		[SerializeField]
		private TextMeshProUGUI _sumToPay;

		// Token: 0x0400B482 RID: 46210
		[SerializeField]
		private Image _sumToPayIcon;

		// Token: 0x0400B483 RID: 46211
		[SerializeField]
		private Sprite _repairPointsToPaySprite;

		// Token: 0x0400B484 RID: 46212
		[SerializeField]
		private TextMeshProUGUI _repairKitChargeText;

		// Token: 0x0400B485 RID: 46213
		[SerializeField]
		private Color _criticalColor;

		// Token: 0x0400B486 RID: 46214
		[SerializeField]
		private Color _defaultColor;

		// Token: 0x0400B487 RID: 46215
		private const string string_0 = "<color=#c5c3b4>{0}</color> {1}";

		// Token: 0x0400B488 RID: 46216
		private RepairControllerClass repairControllerClass;

		// Token: 0x0400B489 RID: 46217
		private GInterface37 ginterface37_0;

		// Token: 0x0400B48A RID: 46218
		private Inventory inventory_0;

		// Token: 0x0400B48B RID: 46219
		private Sprite sprite_0;

		// Token: 0x0400B48C RID: 46220
		private RepairKitsItemClass repairKitsItemClass;

		// Token: 0x0400B48D RID: 46221
		private RepairKitsItemClass repairKitsItemClass_1;

		// Token: 0x0400B48E RID: 46222
		private CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x0400B48F RID: 46223
		private float float_0 = -1f;

		// Token: 0x0400B490 RID: 46224
		private Item item_0;

		// Token: 0x020034C3 RID: 13507
		[CompilerGenerated]
		[Serializable]
		public class Class2895
		{
			// Token: 0x06014C9B RID: 85147 RVA: 0x00259ACE File Offset: 0x00257CCE
			public string method_0(IRepairer trader)
			{
				return trader.LocalizedName;
			}

			// Token: 0x06014C9C RID: 85148 RVA: 0x00259AD6 File Offset: 0x00257CD6
			public string method_1(IRepairer trader)
			{
				return trader.LocalizedName;
			}

			// Token: 0x0401179B RID: 71579
			public static readonly RepairerParametersPanel.Class2895 class2895_0 = new RepairerParametersPanel.Class2895();

			// Token: 0x0401179C RID: 71580
			public static Func<IRepairer, string> func_0;

			// Token: 0x0401179D RID: 71581
			public static Func<IRepairer, string> func_1;
		}

		// Token: 0x020034C4 RID: 13508
		[CompilerGenerated]
		public class Class2896
		{
			// Token: 0x06014C9E RID: 85150 RVA: 0x006FC6E8 File Offset: 0x006FA8E8
			public void method_0()
			{
				this.itemOwner.AddItemEvent -= this.repairerParametersPanel_0.ItemAddedHandler;
				this.itemOwner.RemoveItemEvent -= this.repairerParametersPanel_0.ItemRemovedHandler;
				this.itemOwner.RefreshItemEvent -= this.repairerParametersPanel_0.method_3;
				this.repairerParametersPanel_0.repairControllerClass.OnSuccessfulRepairChangedEvent -= this.repairerParametersPanel_0.UpdateRepairKitLabels;
				this.repairerParametersPanel_0.repairControllerClass.OnSuccessfulRepairChangedEvent -= this.repairerParametersPanel_0.UpdateBuffState;
			}

			// Token: 0x0401179E RID: 71582
			public IItemOwner itemOwner;

			// Token: 0x0401179F RID: 71583
			public RepairerParametersPanel repairerParametersPanel_0;
		}
	}
}
