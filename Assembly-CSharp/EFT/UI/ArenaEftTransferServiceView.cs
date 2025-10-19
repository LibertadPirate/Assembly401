using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using JsonType;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001D7A RID: 7546
	public class ArenaEftTransferServiceView : ServiceView, GClass3455.ISelectionContext
	{
		// Token: 0x170027D2 RID: 10194
		// (get) Token: 0x0600E6EE RID: 59118 RVA: 0x00211BC5 File Offset: 0x0020FDC5
		public Profile.GClass2209 GClass2209_0
		{
			get
			{
				return this.profile_0.TransferLimitData;
			}
		}

		// Token: 0x170027D3 RID: 10195
		// (get) Token: 0x0600E6EF RID: 59119 RVA: 0x00211BD2 File Offset: 0x0020FDD2
		public int Int32_0
		{
			get
			{
				return this.profile_0.Skills.Charisma.Level;
			}
		}

		// Token: 0x170027D4 RID: 10196
		// (get) Token: 0x0600E6F0 RID: 59120 RVA: 0x00211BE9 File Offset: 0x0020FDE9
		public GClass1795 GClass1795_0
		{
			get
			{
				return Singleton<BackendConfigSettingsClass>.Instance.ArenaEftTransferSettings;
			}
		}

		// Token: 0x170027D5 RID: 10197
		// (get) Token: 0x0600E6F1 RID: 59121 RVA: 0x00211BF5 File Offset: 0x0020FDF5
		public decimal Decimal_0
		{
			get
			{
				return 1m - this.Decimal_1 - this.Decimal_2;
			}
		}

		// Token: 0x170027D6 RID: 10198
		// (get) Token: 0x0600E6F2 RID: 59122 RVA: 0x00211C12 File Offset: 0x0020FE12
		public decimal Decimal_1
		{
			get
			{
				return this.Int32_0 * this.method_5(this.GClass1795_0.CharismaTaxMultiplier);
			}
		}

		// Token: 0x170027D7 RID: 10199
		// (get) Token: 0x0600E6F3 RID: 59123 RVA: 0x00211C35 File Offset: 0x0020FE35
		public decimal Decimal_2
		{
			get
			{
				return (decimal)Math.Min(this.traderClass.Standing, 6.0) * this.method_5(this.GClass1795_0.ArenaManagerReputationTaxMultiplier);
			}
		}

		// Token: 0x170027D8 RID: 10200
		// (get) Token: 0x0600E6F4 RID: 59124 RVA: 0x005AE5C8 File Offset: 0x005AC7C8
		public int Int32_1
		{
			get
			{
				return this.stashItemClass.GetAllItems().Where(new Func<Item, bool>(this.method_29)).Sum(new Func<Item, int>(ArenaEftTransferServiceView.Class2755.class2755_0.method_0));
			}
		}

		// Token: 0x170027D9 RID: 10201
		// (get) Token: 0x0600E6F5 RID: 59125 RVA: 0x00211C6B File Offset: 0x0020FE6B
		public int Int32_2
		{
			get
			{
				return this.GClass1795_0.TransferCountdownTimeSeconds;
			}
		}

		// Token: 0x140003B9 RID: 953
		// (add) Token: 0x0600E6F6 RID: 59126 RVA: 0x005AE618 File Offset: 0x005AC818
		// (remove) Token: 0x0600E6F7 RID: 59127 RVA: 0x005AE650 File Offset: 0x005AC850
		public event Action<Item, bool> OnItemSelected
		{
			[CompilerGenerated]
			add
			{
				Action<Item, bool> action = this.action_0;
				Action<Item, bool> action2;
				do
				{
					action2 = action;
					Action<Item, bool> value2 = (Action<Item, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Item, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Item, bool> action = this.action_0;
				Action<Item, bool> action2;
				do
				{
					action2 = action;
					Action<Item, bool> value2 = (Action<Item, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Item, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140003BA RID: 954
		// (add) Token: 0x0600E6F8 RID: 59128 RVA: 0x005AE688 File Offset: 0x005AC888
		// (remove) Token: 0x0600E6F9 RID: 59129 RVA: 0x005AE6C0 File Offset: 0x005AC8C0
		public event Action Event_0
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170027DA RID: 10202
		// (get) Token: 0x0600E6FA RID: 59130 RVA: 0x00211C78 File Offset: 0x0020FE78
		// (set) Token: 0x0600E6FB RID: 59131 RVA: 0x00211C80 File Offset: 0x0020FE80
		public bool Boolean_0
		{
			get
			{
				return this.bool_2;
			}
			set
			{
				this.bool_2 = value;
				Action action = this.action_1;
				if (action == null)
				{
					return;
				}
				action();
			}
		}

		// Token: 0x170027DB RID: 10203
		// (get) Token: 0x0600E6FC RID: 59132 RVA: 0x00211C99 File Offset: 0x0020FE99
		// (set) Token: 0x0600E6FD RID: 59133 RVA: 0x005AE6F8 File Offset: 0x005AC8F8
		public bool Boolean_1
		{
			get
			{
				return this.bool_6;
			}
			set
			{
				if (value)
				{
					this.dateTime_2 = DateTime.UtcNow.AddSeconds((double)this.Int32_2);
				}
				this.bool_6 = value;
			}
		}

		// Token: 0x0600E6FE RID: 59134 RVA: 0x005AE72C File Offset: 0x005AC92C
		public void Awake()
		{
			this.compoundTooltip_0 = ItemUiContext.Instance.CompoundTooltip;
			HoverTrigger orAddComponent = this._taxTooltipTriggerZone.GetOrAddComponent<HoverTrigger>();
			orAddComponent.OnHoverStart += this.method_30;
			orAddComponent.OnHoverEnd += this.method_31;
			this._dealButton.OnClick.AddListener(new UnityAction(this.method_3));
			this._cancelButton.OnClick.AddListener(new UnityAction(this.method_2));
		}

		// Token: 0x0600E6FF RID: 59135 RVA: 0x00211CA1 File Offset: 0x0020FEA1
		public void method_0(Item item, ItemAddress address)
		{
			if (this.Boolean_1)
			{
				this.method_2();
			}
			this.method_1(item, address);
			this.method_11();
			this.method_12();
		}

		// Token: 0x0600E700 RID: 59136 RVA: 0x005AE7B0 File Offset: 0x005AC9B0
		public void Update()
		{
			if (Input.GetKeyDown(KeyCode.Space) && !ItemUiContext.Instance.MessageWindowActive)
			{
				if (this._dealButton.Interactable && !this._cancelButton.Interactable)
				{
					this.method_3();
					return;
				}
				if (this._cancelButton.Interactable)
				{
					this.method_2();
				}
			}
		}

		// Token: 0x0600E701 RID: 59137 RVA: 0x005AE808 File Offset: 0x005ACA08
		public void LateUpdate()
		{
			if (this.bool_4)
			{
				this.bool_4 = false;
				this.method_16();
			}
			if (this.Boolean_1)
			{
				DateTime utcNow = EFTDateTimeClass.UtcNow;
				TimeSpan timeLeft = this.dateTime_2 - utcNow;
				bool flag = timeLeft.Ticks <= 0L;
				TMP_Text[] itemsSendTimerTexts = this._itemsSendTimerTexts;
				for (int i = 0; i < itemsSendTimerTexts.Length; i++)
				{
					itemsSendTimerTexts[i].SetMonospaceText(flag ? TimeSpan.Zero.EftArenaTransferFormat() : timeLeft.EftArenaTransferFormat(), true);
				}
				if (flag)
				{
					this.method_14().ContinueWith<bool>(new Func<Task<IResult>, bool>(this.method_32), TaskScheduler.FromCurrentSynchronizationContext()).HandleExceptions();
					this.method_2();
					this.method_12();
				}
			}
		}

		// Token: 0x0600E702 RID: 59138 RVA: 0x005AE8C8 File Offset: 0x005ACAC8
		public override void Show(TraderClass trader, Profile profile, InventoryController controller, HealthControllerClass healthController, QuestBookClass quests, GClass1638 achievements, ItemUiContext context, ISession session)
		{
			base.ShowGameObject();
			this.hashSet_0 = new HashSet<Item>();
			this.traderClass = trader;
			this.profile_0 = profile;
			this.iSession = session;
			try
			{
				bool flag;
				this.bool_0 = (this.iSession.PurchasedGames.TryGetValue(EGame.Arena, out flag) && flag);
				this.bool_1 = this.iSession.IsGameSynced;
			}
			catch (NullReferenceException)
			{
				Debug.LogError("No purchase info received. Unlocking arena item transfer, us it at your own risk!");
				this.bool_0 = true;
			}
			GClass3461 gclass = new GClass3461(EItemViewType.Inventory, this);
			this.stashItemClass = controller.Inventory.Stash;
			this._stashView.Show(this.stashItemClass.Grid, gclass.CreatePlayerSideChild(this.stashItemClass, false), controller, ItemUiContext.Instance, null, false);
			this.UI.AddDisposable<GridView>(this._stashView);
			StashItemClass stashItemClass = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(null);
			this.traderControllerClass = new TraderControllerClass(stashItemClass, "fakeProfileId", "fakeItemControllerArenaEftTransfer", true, EOwnerType.Profile);
			this.gclass3116_0 = new GClass3116("transferGrid", 19, 11, true, false, Array.Empty<ItemFilter>(), stashItemClass, true);
			stashItemClass.Grids = new StashGridClass[]
			{
				this.gclass3116_0
			};
			this._transferView.Show(this.gclass3116_0, gclass, controller, ItemUiContext.Instance, null, false);
			this.UI.AddDisposable<ArenaEftItemTransferGridView>(this._transferView);
			this._dealButton.Interactable = false;
			this._cancelButton.Interactable = false;
			this._cancelButton.gameObject.SetActive(false);
			this.dictionary_0 = new Dictionary<Item, int>();
			this.bool_5 = false;
			this.int_2 = 0;
			this._transferView.OnItemSelected += new Action<Item, GClass3393>(this.method_0);
			this.UI.AddDisposable(new Action(this.method_33));
			this.Event_0 += this.method_12;
			this.UI.AddDisposable(new Action(this.method_34));
			this.method_9();
			this.method_11();
			this.method_12();
			this.method_16();
		}

		// Token: 0x0600E703 RID: 59139 RVA: 0x005AEAE0 File Offset: 0x005ACCE0
		public void method_1(Item item, ItemAddress to = null)
		{
			ItemUiContext.Instance.CloseAllWindows();
			GStruct154<GClass3415> gstruct = this.gclass3116_0.AddAnywhere(item, EErrorHandlingType.Ignore);
			if (gstruct.Failed)
			{
				Debug.LogError(gstruct.Error);
				return;
			}
			this.hashSet_0.Add(item);
			this.dictionary_0.Add(item, this.method_6(item));
			Action<Item, bool> action = this.action_0;
			if (action != null)
			{
				action(item, true);
			}
			if (this.method_8(item))
			{
				this.int_1 += item.StackObjectsCount;
				this.method_9();
			}
			if (to == null)
			{
				to = this.gclass3116_0.FindLocationForItem(item);
			}
			this.traderControllerClass.RaiseAddEvent(new GEventArgs2(item, to, CommandStatus.Begin, this.traderControllerClass));
			this.traderControllerClass.RaiseAddEvent(new GEventArgs2(item, to, CommandStatus.Succeed, this.traderControllerClass));
		}

		// Token: 0x0600E704 RID: 59140 RVA: 0x00211CC5 File Offset: 0x0020FEC5
		public override bool CheckAvailable(TraderClass trader)
		{
			return true;
		}

		// Token: 0x0600E705 RID: 59141 RVA: 0x00211CC8 File Offset: 0x0020FEC8
		public bool IsActive(ItemContextAbstractClass context, out string tooltip)
		{
			if (this.traderClass.Info.CanTransferItem(context.Item.Template))
			{
				tooltip = null;
				return true;
			}
			tooltip = "UI/Trader/TransferLocked";
			return false;
		}

		// Token: 0x0600E706 RID: 59142 RVA: 0x00211CF4 File Offset: 0x0020FEF4
		public bool IsSelected(Item item)
		{
			return this.method_4(item);
		}

		// Token: 0x0600E707 RID: 59143 RVA: 0x005AEBB8 File Offset: 0x005ACDB8
		public void method_2()
		{
			if (!this.Boolean_1)
			{
				Debug.LogError("Buttons logic messed up! Deal countdown was already stopped!");
			}
			this.Boolean_1 = false;
			this._dealButton.Interactable = true;
			this._cancelButton.Interactable = false;
			this._cancelButton.gameObject.SetActive(false);
		}

		// Token: 0x0600E708 RID: 59144 RVA: 0x005AEC08 File Offset: 0x005ACE08
		public void method_3()
		{
			if (this.Boolean_1)
			{
				Debug.LogError("Buttons logic messed up! Deal countdown was already started!");
			}
			this.Boolean_1 = true;
			this._dealButton.Interactable = false;
			this._cancelButton.Interactable = true;
			this._cancelButton.gameObject.SetActive(true);
		}

		// Token: 0x0600E709 RID: 59145 RVA: 0x00211CFD File Offset: 0x0020FEFD
		public bool method_4(Item item)
		{
			return this.hashSet_0.Contains(item);
		}

		// Token: 0x0600E70A RID: 59146 RVA: 0x00211D0B File Offset: 0x0020FF0B
		public decimal method_5(float multiplier)
		{
			return Math.Round((decimal)multiplier, 5);
		}

		// Token: 0x0600E70B RID: 59147 RVA: 0x005AEC58 File Offset: 0x005ACE58
		public int method_6(Item item)
		{
			ECurrencyType ecurrencyType;
			if (GClass3130.TryGetCurrencyType(new MongoID?(item.TemplateId), out ecurrencyType) && ecurrencyType == ECurrencyType.RUB)
			{
				return (int)Math.Ceiling(item.StackObjectsCount * this.method_5(this.GClass1795_0.RubTaxMultiplier));
			}
			return (int)Math.Ceiling((int)Singleton<HandbookClass>.Instance.GetBasePrice(item.TemplateId) * item.StackObjectsCount * this.method_5(this.GClass1795_0.CreditPriceTaxMultiplier));
		}

		// Token: 0x0600E70C RID: 59148 RVA: 0x00211D19 File Offset: 0x0020FF19
		public int method_7()
		{
			return (int)Math.Ceiling(this.dictionary_0.Values.Sum() * this.Decimal_0);
		}

		// Token: 0x0600E70D RID: 59149 RVA: 0x005AECE8 File Offset: 0x005ACEE8
		public void ToggleSelection(GClass3455 context)
		{
			Item item = context.Item;
			bool flag = this.method_4(item);
			if (this.Boolean_0)
			{
				return;
			}
			if (flag)
			{
				GStruct154<GClass3413> gstruct = this.gclass3116_0.Remove(item, false);
				if (gstruct.Failed)
				{
					Debug.LogError(gstruct.Error);
					return;
				}
				this.hashSet_0.Remove(item);
				if (!this.dictionary_0.Remove(item))
				{
					Debug.LogError("Unable to delete tax info for item with id " + item.Id);
				}
				Action<Item, bool> action = this.action_0;
				if (action != null)
				{
					action(item, false);
				}
				if (this.method_8(item))
				{
					this.int_1 -= item.StackObjectsCount;
					this.method_9();
				}
				GClass3393 from = this.gclass3116_0.CreateItemAddress(new LocationInGrid());
				this.traderControllerClass.RaiseRemoveEvent(new GEventArgs3(item, from, CommandStatus.Begin, this.traderControllerClass));
				this.traderControllerClass.RaiseRemoveEvent(new GEventArgs3(item, from, CommandStatus.Succeed, this.traderControllerClass));
			}
			else
			{
				GStruct154<GClass3415> gstruct2 = this.gclass3116_0.AddAnywhere(item, EErrorHandlingType.Ignore);
				if (gstruct2.Failed)
				{
					Debug.LogError(gstruct2.Error);
					return;
				}
				this.hashSet_0.Add(item);
				this.dictionary_0.Add(item, this.method_6(item));
				Action<Item, bool> action2 = this.action_0;
				if (action2 != null)
				{
					action2(item, true);
				}
				if (this.method_8(item))
				{
					this.int_1 += item.StackObjectsCount;
					this.method_9();
				}
				GClass3393 to = this.gclass3116_0.FindLocationForItem(item);
				this.traderControllerClass.RaiseAddEvent(new GEventArgs2(item, to, CommandStatus.Begin, this.traderControllerClass));
				this.traderControllerClass.RaiseAddEvent(new GEventArgs2(item, to, CommandStatus.Succeed, this.traderControllerClass));
			}
			if (this.Boolean_1)
			{
				this.method_2();
			}
			this.method_11();
			this.method_12();
		}

		// Token: 0x0600E70E RID: 59150 RVA: 0x005AEEBC File Offset: 0x005AD0BC
		public bool method_8(Item item)
		{
			ECurrencyType ecurrencyType;
			return GClass3130.TryGetCurrencyType(new MongoID?(item.TemplateId), out ecurrencyType) && ecurrencyType == ECurrencyType.RUB;
		}

		// Token: 0x0600E70F RID: 59151 RVA: 0x005AEEE4 File Offset: 0x005AD0E4
		public void method_9()
		{
			int num = this.GClass2209_0.totalLimit - this.GClass2209_0.remainingLimit + this.int_1;
			this.bool_3 = (num > this.GClass2209_0.totalLimit);
			this.method_10(num);
		}

		// Token: 0x0600E710 RID: 59152 RVA: 0x005AEF2C File Offset: 0x005AD12C
		public void method_10(int moneyToTransfer)
		{
			Color color = this.bool_3 ? this._overflowTransferedColor : this._defaultTransferedColor;
			this._transferredToArenaMaxValue.text = string.Concat(new string[]
			{
				"<color=#",
				ColorUtility.ToHtmlStringRGB(color),
				">",
				TraderDealScreen.FormatPrice(moneyToTransfer),
				"</color> / ",
				TraderDealScreen.FormatPrice(this.GClass2209_0.totalLimit)
			});
		}

		// Token: 0x0600E711 RID: 59153 RVA: 0x005AEFA4 File Offset: 0x005AD1A4
		public void method_11()
		{
			bool active = !this.hashSet_0.IsNullOrEmpty<Item>();
			foreach (TMP_Text tmp_Text in this._transferTaxTexts)
			{
				tmp_Text.gameObject.SetActive(active);
				tmp_Text.text = GClass3130.GetCurrencyChar(ECurrencyType.RUB) + " " + TraderDealScreen.FormatPrice(this.method_7());
			}
		}

		// Token: 0x0600E712 RID: 59154 RVA: 0x005AF004 File Offset: 0x005AD204
		public void method_12()
		{
			if (this.bool_5)
			{
				TimeSpan timeSpan = TimeSpan.FromTicks(this.dateTime_1.Ticks - EFTDateTimeClass.UtcNow.Ticks);
				this._dealButtonDisabledText.text = string.Format("EFT/UI/Trading/ArenaEftTransfer/NoArenaSyncButtonText".Localized(null), timeSpan.RoundedSeconds());
				this._dealButton.Interactable = false;
				return;
			}
			int num = this.method_7();
			bool flag = this.Int32_1 >= num;
			this.list_0.Clear();
			string text = "";
			if (!flag)
			{
				text = text + "EFT/UI/Trading/ArenaEftTransfer/CommissionTooltip/NotEnoughMoneyForTax".Localized(null) + "\n";
			}
			if (this.bool_3)
			{
				text = text + "EFT/UI/Trading/ArenaEftTransfer/CommissionTooltip/LimitExhausted".Localized(null) + "\n";
			}
			if (!this.bool_0)
			{
				text = text + "EFT/UI/Trading/ArenaEftTransfer/CommissionTooltip/ArenaNotPurchased".Localized(null) + "\n";
			}
			if (text != "")
			{
				this.list_0.Add(new GClass3841("EFT/UI/Trading/ArenaEftTransfer/CommissionTooltip/ServiceUnavaliable".Localized(null) + "\n", text));
			}
			this.list_0.Add(new GClass3841("EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/Header".Localized(null), this.method_28()));
			this._dealButton.Interactable = (!this.hashSet_0.IsNullOrEmpty<Item>() && this.Int32_1 >= num && flag && !this.bool_3 && this.bool_0 && this.bool_1 && !this.Boolean_0);
			this._dealButtonDisabledText.text = (this.bool_0 ? "EFT/UI/Trading/ArenaEftTransfer/TransferToArena".Localized(null) : "EFT/UI/Trading/ArenaEftTransfer/ArenaNotPurchased".Localized(null));
			if (!this.bool_1)
			{
				this._dealButtonDisabledText.text = "EFT/UI/Trading/ArenaEftTransfer/CannotTransferToArena".Localized(null);
			}
		}

		// Token: 0x0600E713 RID: 59155 RVA: 0x005AF1D8 File Offset: 0x005AD3D8
		public void method_13()
		{
			foreach (Item item in this.hashSet_0)
			{
				Action<Item, bool> action = this.action_0;
				if (action != null)
				{
					action(item, false);
				}
				GClass3393 from = this.gclass3116_0.CreateItemAddress(new LocationInGrid());
				this.traderControllerClass.RaiseRemoveEvent(new GEventArgs3(item, from, CommandStatus.Begin, this.traderControllerClass));
				this.traderControllerClass.RaiseRemoveEvent(new GEventArgs3(item, from, CommandStatus.Succeed, this.traderControllerClass));
			}
			this.gclass3116_0.RemoveAll();
			this.dictionary_0.Clear();
			this.hashSet_0.Clear();
			this.int_1 = 0;
		}

		// Token: 0x0600E714 RID: 59156 RVA: 0x005AF2A4 File Offset: 0x005AD4A4
		public Task<IResult> method_14()
		{
			ArenaEftTransferServiceView.Struct997 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
			@struct.arenaEftTransferServiceView_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ArenaEftTransferServiceView.Struct997>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E715 RID: 59157 RVA: 0x00211D45 File Offset: 0x0020FF45
		public void method_15()
		{
			this.dateTime_0 = EFTDateTimeClass.UniversalDateTimeFromUnixTime((double)this.GClass2209_0.nextResetTime);
		}

		// Token: 0x0600E716 RID: 59158 RVA: 0x00211D5E File Offset: 0x0020FF5E
		public void method_16()
		{
			this.method_19();
			this.cancellationTokenSource_0 = new CancellationTokenSource();
			this.method_17(this.cancellationTokenSource_0.Token).HandleExceptions();
		}

		// Token: 0x0600E717 RID: 59159 RVA: 0x005AF2E8 File Offset: 0x005AD4E8
		public Task method_17(CancellationToken token)
		{
			ArenaEftTransferServiceView.Struct999 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.arenaEftTransferServiceView_0 = this;
			@struct.token = token;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ArenaEftTransferServiceView.Struct999>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E718 RID: 59160 RVA: 0x00211D87 File Offset: 0x0020FF87
		public void method_18(TimeSpan timeSpan)
		{
			this._updateTimer.SetMonospaceText(timeSpan.DailyQuestFormat(), true);
		}

		// Token: 0x0600E719 RID: 59161 RVA: 0x00211D9B File Offset: 0x0020FF9B
		public void method_19()
		{
			if (this.cancellationTokenSource_0 == null)
			{
				return;
			}
			CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource_0;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
			}
			CancellationTokenSource cancellationTokenSource2 = this.cancellationTokenSource_0;
			if (cancellationTokenSource2 != null)
			{
				cancellationTokenSource2.Dispose();
			}
			this.cancellationTokenSource_0 = null;
		}

		// Token: 0x0600E71A RID: 59162 RVA: 0x005AF334 File Offset: 0x005AD534
		public void method_20()
		{
			this.GClass2209_0.nextResetTime += this.GClass2209_0.resetInterval;
			this.GClass2209_0.remainingLimit = this.GClass2209_0.totalLimit;
			this.bool_4 = true;
			this.method_9();
			this.method_12();
		}

		// Token: 0x0600E71B RID: 59163 RVA: 0x005AF388 File Offset: 0x005AD588
		public DateTime method_21()
		{
			this.int_2++;
			int num = this.int_2;
			if (num == 1)
			{
				return EFTDateTimeClass.UtcNow + new TimeSpan(0, 0, 3);
			}
			if (num != 2)
			{
				return EFTDateTimeClass.UtcNow + new TimeSpan(0, 0, 10);
			}
			return EFTDateTimeClass.UtcNow + new TimeSpan(0, 0, 5);
		}

		// Token: 0x0600E71C RID: 59164 RVA: 0x00211DCF File Offset: 0x0020FFCF
		public void method_22()
		{
			if (this.cancellationTokenSource_1 == null)
			{
				return;
			}
			CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource_1;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
			}
			CancellationTokenSource cancellationTokenSource2 = this.cancellationTokenSource_1;
			if (cancellationTokenSource2 != null)
			{
				cancellationTokenSource2.Dispose();
			}
			this.cancellationTokenSource_1 = null;
			this.bool_5 = false;
		}

		// Token: 0x0600E71D RID: 59165 RVA: 0x00211E0A File Offset: 0x0021000A
		public void method_23()
		{
			this.method_22();
			this.cancellationTokenSource_1 = new CancellationTokenSource();
			this.bool_5 = true;
			this.method_24(this.cancellationTokenSource_1.Token).HandleExceptions();
		}

		// Token: 0x0600E71E RID: 59166 RVA: 0x005AF3EC File Offset: 0x005AD5EC
		public Task method_24(CancellationToken token)
		{
			ArenaEftTransferServiceView.Struct998 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.arenaEftTransferServiceView_0 = this;
			@struct.token = token;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ArenaEftTransferServiceView.Struct998>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E71F RID: 59167 RVA: 0x005AF438 File Offset: 0x005AD638
		public int method_25(IEnumerable<Item> itemsCollection)
		{
			int num = 0;
			foreach (Item item in itemsCollection)
			{
				num += this.method_6(item);
			}
			return num;
		}

		// Token: 0x0600E720 RID: 59168 RVA: 0x00211E3A File Offset: 0x0021003A
		public int method_26()
		{
			return this.method_25(this.hashSet_0.Where(new Func<Item, bool>(this.method_35)));
		}

		// Token: 0x0600E721 RID: 59169 RVA: 0x00211E59 File Offset: 0x00210059
		public int method_27()
		{
			return this.method_25(this.hashSet_0.Where(new Func<Item, bool>(this.method_36)));
		}

		// Token: 0x0600E722 RID: 59170 RVA: 0x005AF488 File Offset: 0x005AD688
		public string method_28()
		{
			int num = this.method_26();
			int amount = (int)Math.Ceiling(num * this.Decimal_0);
			int num2 = this.method_27();
			int amount2 = (int)Math.Ceiling(num2 * this.Decimal_0);
			string text = ColorUtility.ToHtmlStringRGB(this._commissionTooltipRublesColor);
			string text2 = "EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/MoneyTransfer".Localized(null) + ": ";
			bool flag = this.Decimal_0 < 1m;
			float num3 = (float)this.Decimal_1 * 100f;
			float num4 = (float)this.Decimal_2 * 100f;
			if (flag)
			{
				text2 += "\n<s>";
			}
			text2 += TraderDealScreen.FormatPrice(num).ToString();
			if (flag)
			{
				text2 = string.Concat(new string[]
				{
					text2,
					"</s> <color=#",
					text,
					">",
					TraderDealScreen.FormatPrice(amount),
					"</color> ("
				});
				if (num3 > 0f)
				{
					text2 += string.Format("<color=#{0}>{1}</color>% ", text, num3);
					text2 += "EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/CharismaBonus".Localized(null);
				}
				if (num4 > 0f)
				{
					if (num3 > 0f)
					{
						text2 += " + ";
					}
					text2 += string.Format("<color=#{0}>{1}</color>% ", text, num4);
					text2 += "EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/StandingBonus".Localized(null);
				}
				text2 += ")\n";
			}
			text2 = text2 + "EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/ItemTransfer".Localized(null) + ": ";
			if (flag)
			{
				text2 += "\n<s>";
			}
			text2 += TraderDealScreen.FormatPrice(num2).ToString();
			if (flag)
			{
				text2 = string.Concat(new string[]
				{
					text2,
					"</s> <color=#",
					text,
					">",
					TraderDealScreen.FormatPrice(amount2),
					"</color> ("
				});
				if (num3 > 0f)
				{
					text2 += string.Format("<color=#{0}>{1}</color>% ", text, num3);
					text2 += "EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/CharismaBonus".Localized(null);
				}
				if (num4 > 0f)
				{
					if (num3 > 0f)
					{
						text2 += " + ";
					}
					text2 += string.Format("<color=#{0}>{1}</color>% ", text, num4);
					text2 += "EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/StandingBonus".Localized(null);
				}
				text2 += ")\n";
			}
			return text2;
		}

		// Token: 0x0600E723 RID: 59171 RVA: 0x005AF74C File Offset: 0x005AD94C
		public override void Close()
		{
			this._dealButton.Interactable = false;
			this._cancelButton.gameObject.SetActive(false);
			if (this.Boolean_1)
			{
				this.method_14().ContinueWith<bool>(new Func<Task<IResult>, bool>(this.method_37), TaskScheduler.FromCurrentSynchronizationContext()).HandleExceptions();
			}
			else
			{
				this.method_13();
			}
			this.iSession.FlushOperationQueue();
			this.Boolean_1 = false;
			this.bool_5 = false;
			this.int_2 = 0;
			base.Close();
		}

		// Token: 0x0600E725 RID: 59173 RVA: 0x00211EAD File Offset: 0x002100AD
		[CompilerGenerated]
		public bool method_29(Item item)
		{
			return item.TemplateId == GClass3130.ROUBLE_ID && !this.hashSet_0.Contains(item);
		}

		// Token: 0x0600E726 RID: 59174 RVA: 0x00211ED2 File Offset: 0x002100D2
		[CompilerGenerated]
		public void method_30(PointerEventData arg)
		{
			if (this.list_0 != null)
			{
				this.compoundTooltip_0.Show(this.list_0, 0.4f);
			}
		}

		// Token: 0x0600E727 RID: 59175 RVA: 0x00211EF2 File Offset: 0x002100F2
		[CompilerGenerated]
		public void method_31(PointerEventData arg)
		{
			if (this.compoundTooltip_0 != null)
			{
				this.compoundTooltip_0.Close();
			}
		}

		// Token: 0x0600E728 RID: 59176 RVA: 0x005AF7D0 File Offset: 0x005AD9D0
		[CompilerGenerated]
		public bool method_32(Task<IResult> _)
		{
			this.Boolean_0 = false;
			return false;
		}

		// Token: 0x0600E729 RID: 59177 RVA: 0x00211F0D File Offset: 0x0021010D
		[CompilerGenerated]
		public void method_33()
		{
			this._transferView.OnItemSelected -= new Action<Item, GClass3393>(this.method_0);
		}

		// Token: 0x0600E72A RID: 59178 RVA: 0x00211F26 File Offset: 0x00210126
		[CompilerGenerated]
		public void method_34()
		{
			this.Event_0 -= this.method_12;
		}

		// Token: 0x0600E72B RID: 59179 RVA: 0x00211F3A File Offset: 0x0021013A
		[CompilerGenerated]
		public bool method_35(Item x)
		{
			return this.method_8(x);
		}

		// Token: 0x0600E72C RID: 59180 RVA: 0x00211F43 File Offset: 0x00210143
		[CompilerGenerated]
		public bool method_36(Item x)
		{
			return !this.method_8(x);
		}

		// Token: 0x0600E72D RID: 59181 RVA: 0x005AF7E8 File Offset: 0x005AD9E8
		[CompilerGenerated]
		public bool method_37(Task<IResult> _)
		{
			this.Boolean_0 = false;
			return false;
		}

		// Token: 0x0400AED3 RID: 44755
		private const int int_0 = 5;

		// Token: 0x0400AED4 RID: 44756
		public const string TAX_TOOLTIP_HEADER_LOCALIZATION_KEY = "EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/Header";

		// Token: 0x0400AED5 RID: 44757
		public const string MONEY_TRANSFER_TOOLTIP_LOCALIZATION_KEY = "EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/MoneyTransfer";

		// Token: 0x0400AED6 RID: 44758
		public const string CHARISMA_BONUS_LOCALIZATION_KEY = "EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/CharismaBonus";

		// Token: 0x0400AED7 RID: 44759
		public const string STANDING_BONUS_LOCALIZATION_KEY = "EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/StandingBonus";

		// Token: 0x0400AED8 RID: 44760
		public const string ITEM_TRANSFER_TOOLTIP_LOCALIZATION_KEY = "EFT/UI/Trading/ArenaEftTransfer/СommissionTooltip/ItemTransfer";

		// Token: 0x0400AED9 RID: 44761
		public const string TRANSFER_UNAVAILABLE_HEADER_LOCALIZATION_KEY = "EFT/UI/Trading/ArenaEftTransfer/CommissionTooltip/ServiceUnavaliable";

		// Token: 0x0400AEDA RID: 44762
		public const string NOT_ENOUGH_MONEY_FOR_TAX_TOOLTIP_LOCALIZATION_KEY = "EFT/UI/Trading/ArenaEftTransfer/CommissionTooltip/NotEnoughMoneyForTax";

		// Token: 0x0400AEDB RID: 44763
		public const string LIMIT_EXHAUSTED_TOOLTIP_LOCALIZATION_KEY = "EFT/UI/Trading/ArenaEftTransfer/CommissionTooltip/LimitExhausted";

		// Token: 0x0400AEDC RID: 44764
		public const string ARENA_NOT_PURCHASED_LOCALIZATION_KEY = "EFT/UI/Trading/ArenaEftTransfer/CommissionTooltip/ArenaNotPurchased";

		// Token: 0x0400AEDD RID: 44765
		[CompilerGenerated]
		private Action<Item, bool> action_0;

		// Token: 0x0400AEDE RID: 44766
		[CompilerGenerated]
		private Action action_1;

		// Token: 0x0400AEDF RID: 44767
		[SerializeField]
		private GridView _stashView;

		// Token: 0x0400AEE0 RID: 44768
		[SerializeField]
		private ArenaEftItemTransferGridView _transferView;

		// Token: 0x0400AEE1 RID: 44769
		[SerializeField]
		private DefaultUIButton _dealButton;

		// Token: 0x0400AEE2 RID: 44770
		[SerializeField]
		private DefaultUIButton _cancelButton;

		// Token: 0x0400AEE3 RID: 44771
		[SerializeField]
		private TMP_Text[] _itemsSendTimerTexts;

		// Token: 0x0400AEE4 RID: 44772
		[SerializeField]
		private TMP_Text[] _transferTaxTexts;

		// Token: 0x0400AEE5 RID: 44773
		[SerializeField]
		private TextMeshProUGUI _dealButtonDisabledText;

		// Token: 0x0400AEE6 RID: 44774
		[SerializeField]
		private TextMeshProUGUI _updateTimer;

		// Token: 0x0400AEE7 RID: 44775
		[SerializeField]
		private Color _defaultTransferedColor = Color.grey;

		// Token: 0x0400AEE8 RID: 44776
		[SerializeField]
		private Color _overflowTransferedColor = Color.red;

		// Token: 0x0400AEE9 RID: 44777
		[SerializeField]
		private TextMeshProUGUI _transferredToArenaMaxValue;

		// Token: 0x0400AEEA RID: 44778
		[SerializeField]
		private Color _commissionTooltipRublesColor = Color.yellow;

		// Token: 0x0400AEEB RID: 44779
		[SerializeField]
		private GameObject _taxTooltipTriggerZone;

		// Token: 0x0400AEEC RID: 44780
		private GClass3116 gclass3116_0;

		// Token: 0x0400AEED RID: 44781
		private TraderControllerClass traderControllerClass;

		// Token: 0x0400AEEE RID: 44782
		private TraderClass traderClass;

		// Token: 0x0400AEEF RID: 44783
		private Profile profile_0;

		// Token: 0x0400AEF0 RID: 44784
		private StashItemClass stashItemClass;

		// Token: 0x0400AEF1 RID: 44785
		private ISession iSession;

		// Token: 0x0400AEF2 RID: 44786
		private bool bool_0;

		// Token: 0x0400AEF3 RID: 44787
		private bool bool_1;

		// Token: 0x0400AEF4 RID: 44788
		private bool bool_2;

		// Token: 0x0400AEF5 RID: 44789
		private List<GClass3841> list_0 = new List<GClass3841>(2);

		// Token: 0x0400AEF6 RID: 44790
		private CompoundTooltip compoundTooltip_0;

		// Token: 0x0400AEF7 RID: 44791
		private int int_1;

		// Token: 0x0400AEF8 RID: 44792
		private bool bool_3;

		// Token: 0x0400AEF9 RID: 44793
		private bool bool_4;

		// Token: 0x0400AEFA RID: 44794
		private DateTime dateTime_0;

		// Token: 0x0400AEFB RID: 44795
		private CancellationTokenSource cancellationTokenSource_0;

		// Token: 0x0400AEFC RID: 44796
		private bool bool_5;

		// Token: 0x0400AEFD RID: 44797
		private CancellationTokenSource cancellationTokenSource_1;

		// Token: 0x0400AEFE RID: 44798
		private DateTime dateTime_1;

		// Token: 0x0400AEFF RID: 44799
		private int int_2;

		// Token: 0x0400AF00 RID: 44800
		private HashSet<Item> hashSet_0;

		// Token: 0x0400AF01 RID: 44801
		private Dictionary<Item, int> dictionary_0;

		// Token: 0x0400AF02 RID: 44802
		private DateTime dateTime_2;

		// Token: 0x0400AF03 RID: 44803
		private bool bool_6;

		// Token: 0x020033C4 RID: 13252
		[CompilerGenerated]
		[Serializable]
		public class Class2755
		{
			// Token: 0x0601495C RID: 84316 RVA: 0x002577E6 File Offset: 0x002559E6
			public int method_0(Item item)
			{
				return item.StackObjectsCount;
			}

			// Token: 0x0601495D RID: 84317 RVA: 0x002577EE File Offset: 0x002559EE
			public GClass2334 method_1(Item item)
			{
				return new GClass2334(item);
			}

			// Token: 0x040113FF RID: 70655
			public static readonly ArenaEftTransferServiceView.Class2755 class2755_0 = new ArenaEftTransferServiceView.Class2755();

			// Token: 0x04011400 RID: 70656
			public static Func<Item, int> func_0;

			// Token: 0x04011401 RID: 70657
			public static Func<Item, GClass2334> func_1;
		}
	}
}
