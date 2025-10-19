using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001E80 RID: 7808
	public class ScavengerInventoryScreen : EftScreen<ScavengerInventoryScreen.GClass3887, ScavengerInventoryScreen>
	{
		// Token: 0x0600F0E6 RID: 61670 RVA: 0x005D4A2C File Offset: 0x005D2C2C
		[UsedImplicitly]
		public void Awake()
		{
			this._backButton.OnClick.AddListener(new UnityAction(this.method_7));
			this._nextButton.OnClick.AddListener(new UnityAction(this.method_8));
			this._sellAllButton.OnClick.AddListener(new UnityAction(this.method_9));
		}

		// Token: 0x0600F0E7 RID: 61671 RVA: 0x00219AC3 File Offset: 0x00217CC3
		public override void Show(ScavengerInventoryScreen.GClass3887 controller)
		{
			this.Show(controller.MainController, controller.ScavController, controller.HealthController, controller.PlayerStash, controller.Session, controller.UiContext);
		}

		// Token: 0x0600F0E8 RID: 61672 RVA: 0x005D4A90 File Offset: 0x005D2C90
		public void Show(GClass3388 mainController, GClass3388 scavController, IHealthController healthController, StashItemClass playerStash, ISession session, ItemUiContext uiContext)
		{
			this.UI.Dispose();
			this.gclass3387_0 = mainController;
			this.gclass3387_1 = scavController;
			this.iSession = session;
			this.gclass3387_1.RemoveItemEvent += this.method_5;
			this.UI.AddDisposable(new Action(this.method_10));
			uiContext.Configure(this.gclass3387_0, session.Profile, session, session.InsuranceCompany, null, healthController, new CompoundItem[]
			{
				playerStash
			}, EItemUiContextType.ScavengerInventoryScreen, ECursorResult.ShowCursor, null, this.gclass3387_0.Inventory.Equipment, null);
			this.UI.AddDisposable<ItemsPanel>(this._itemsPanel);
			this._backButton.gameObject.SetActive(!this.ScreenController.Root);
			this.ShowGameObject(false);
			this._loadingPanel.SetActive(false);
			this._loadingSpinner.SetActive(false);
			this._scavCaption.text = "SCAV".Localized(null);
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.BackpackOpen);
			this._itemsPanel.Show(new GClass3453(playerStash, EItemViewType.ScavInventory), playerStash, session, this.gclass3387_1, healthController, session.Profile, session.InsuranceCompany, null, ItemsPanel.EItemsTab.Gear, true, this.gclass3387_0.Inventory.SortingTable, SimpleStashPanel.EStashSearchAvailability.All, false, null).HandleExceptions();
			this.bool_1 = false;
			this.method_6();
		}

		// Token: 0x0600F0E9 RID: 61673 RVA: 0x005D4BF0 File Offset: 0x005D2DF0
		public bool method_3(out IEnumerable<Item> items)
		{
			InventoryEquipment equipment = this.gclass3387_1.Inventory.Equipment;
			items = equipment.GetFirstLevelItems().Where(new Func<Item, bool>(ScavengerInventoryScreen.Class3000.class3000_0.method_0));
			return items.Any<Item>();
		}

		// Token: 0x0600F0EA RID: 61674 RVA: 0x005D4C44 File Offset: 0x005D2E44
		public Task method_4()
		{
			ScavengerInventoryScreen.Struct1108 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.scavengerInventoryScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ScavengerInventoryScreen.Struct1108>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F0EB RID: 61675 RVA: 0x00219AEF File Offset: 0x00217CEF
		public void method_5(GEventArgs3 args)
		{
			if (args.Status == CommandStatus.Succeed)
			{
				this.method_6();
			}
		}

		// Token: 0x0600F0EC RID: 61676 RVA: 0x005D4C88 File Offset: 0x005D2E88
		public void method_6()
		{
			IEnumerable<Item> enumerable;
			this._sellAllButton.Interactable = this.method_3(out enumerable);
		}

		// Token: 0x0600F0ED RID: 61677 RVA: 0x00219B00 File Offset: 0x00217D00
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (!this.ScreenController.Root && (command.IsCommand(ECommand.Escape) || command.IsCommand(ECommand.ToggleInventory)))
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
				this.ScreenController.CloseScreen();
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600F0EE RID: 61678 RVA: 0x00219B40 File Offset: 0x00217D40
		public override void Close()
		{
			this._loadingPanel.SetActive(false);
			base.Close();
		}

		// Token: 0x0600F0F0 RID: 61680 RVA: 0x00219B5C File Offset: 0x00217D5C
		[CompilerGenerated]
		public void method_7()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600F0F1 RID: 61681 RVA: 0x00219B69 File Offset: 0x00217D69
		[CompilerGenerated]
		public void method_8()
		{
			this.ScreenController.ShowNextScreen();
		}

		// Token: 0x0600F0F2 RID: 61682 RVA: 0x00219B76 File Offset: 0x00217D76
		[CompilerGenerated]
		public void method_9()
		{
			this.method_4().HandleExceptions();
		}

		// Token: 0x0600F0F3 RID: 61683 RVA: 0x00219B83 File Offset: 0x00217D83
		[CompilerGenerated]
		public void method_10()
		{
			this.gclass3387_1.RemoveItemEvent -= this.method_5;
		}

		// Token: 0x0400B7B0 RID: 47024
		[SerializeField]
		private ItemsPanel _itemsPanel;

		// Token: 0x0400B7B1 RID: 47025
		[SerializeField]
		private SimpleStashPanel _simpleStashPanel;

		// Token: 0x0400B7B2 RID: 47026
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400B7B3 RID: 47027
		[SerializeField]
		private DefaultUIButton _nextButton;

		// Token: 0x0400B7B4 RID: 47028
		[SerializeField]
		private DefaultUIButton _sellAllButton;

		// Token: 0x0400B7B5 RID: 47029
		[SerializeField]
		private TextMeshProUGUI _scavCaption;

		// Token: 0x0400B7B6 RID: 47030
		[SerializeField]
		private TagBank _scavPhrases;

		// Token: 0x0400B7B7 RID: 47031
		[SerializeField]
		private GameObject _loadingPanel;

		// Token: 0x0400B7B8 RID: 47032
		[SerializeField]
		private GameObject _loadingSpinner;

		// Token: 0x0400B7B9 RID: 47033
		private GClass3387 gclass3387_0;

		// Token: 0x0400B7BA RID: 47034
		private GClass3387 gclass3387_1;

		// Token: 0x0400B7BB RID: 47035
		private ISession iSession;

		// Token: 0x0400B7BC RID: 47036
		private bool bool_1;

		// Token: 0x0200356B RID: 13675
		public class GClass3887 : CurrentScreenSingletonClass.GClass3861<ScavengerInventoryScreen.GClass3887, ScavengerInventoryScreen>
		{
			// Token: 0x17003459 RID: 13401
			// (get) Token: 0x06014EAE RID: 85678 RVA: 0x0025B1A2 File Offset: 0x002593A2
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.ScavInventory;
				}
			}

			// Token: 0x140004AB RID: 1195
			// (add) Token: 0x06014EAF RID: 85679 RVA: 0x00701ED4 File Offset: 0x007000D4
			// (remove) Token: 0x06014EB0 RID: 85680 RVA: 0x00701F0C File Offset: 0x0070010C
			public event Action OnShowNextScreen
			{
				[CompilerGenerated]
				add
				{
					Action action = this.action_2;
					Action action2;
					do
					{
						action2 = action;
						Action value2 = (Action)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action action = this.action_2;
					Action action2;
					do
					{
						action2 = action;
						Action value2 = (Action)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x1700345A RID: 13402
			// (get) Token: 0x06014EB1 RID: 85681 RVA: 0x0025B1A6 File Offset: 0x002593A6
			public override bool MainEnvironment
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700345B RID: 13403
			// (get) Token: 0x06014EB2 RID: 85682 RVA: 0x0025B1A9 File Offset: 0x002593A9
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700345C RID: 13404
			// (get) Token: 0x06014EB3 RID: 85683 RVA: 0x0025B1AC File Offset: 0x002593AC
			public bool HasItems
			{
				get
				{
					return this.ScavController.Inventory.AllRealPlayerItems.Any<Item>();
				}
			}

			// Token: 0x1700345D RID: 13405
			// (get) Token: 0x06014EB4 RID: 85684 RVA: 0x0025B1C3 File Offset: 0x002593C3
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x06014EB5 RID: 85685 RVA: 0x0025B1C6 File Offset: 0x002593C6
			public GClass3887(GClass3388 mainController, GClass3388 scavController, IHealthController healthController, StashItemClass playerStash, ISession session)
			{
				this.MainController = mainController;
				this.ScavController = scavController;
				this.HealthController = healthController;
				this.PlayerStash = playerStash;
				this.Session = session;
				this.UiContext = ItemUiContext.Instance;
			}

			// Token: 0x06014EB6 RID: 85686 RVA: 0x0025B1FE File Offset: 0x002593FE
			public void ShowNextScreen()
			{
				Action action = this.action_2;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x06014EB7 RID: 85687 RVA: 0x00701F44 File Offset: 0x00700144
			public override Task<bool> CloseScreenInterruption(bool moveForward)
			{
				ScavengerInventoryScreen.GClass3887.Struct1107 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
				@struct.gclass3887_0 = this;
				@struct.moveForward = moveForward;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<ScavengerInventoryScreen.GClass3887.Struct1107>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06014EB8 RID: 85688 RVA: 0x0025B210 File Offset: 0x00259410
			[CompilerGenerated]
			[DebuggerHidden]
			public Task<bool> method_11(bool moveForward)
			{
				return base.CloseScreenInterruption(moveForward);
			}

			// Token: 0x040119D9 RID: 72153
			[CompilerGenerated]
			private Action action_2;

			// Token: 0x040119DA RID: 72154
			public readonly GClass3388 MainController;

			// Token: 0x040119DB RID: 72155
			public readonly GClass3388 ScavController;

			// Token: 0x040119DC RID: 72156
			public readonly IHealthController HealthController;

			// Token: 0x040119DD RID: 72157
			public readonly StashItemClass PlayerStash;

			// Token: 0x040119DE RID: 72158
			public readonly ISession Session;

			// Token: 0x040119DF RID: 72159
			public readonly ItemUiContext UiContext;

			// Token: 0x02003AD0 RID: 15056
			[CompilerGenerated]
			public class Class2999
			{
				// Token: 0x060161E4 RID: 90596 RVA: 0x00269CB6 File Offset: 0x00267EB6
				public void method_0()
				{
					this.taskSource.SetResult(true);
				}

				// Token: 0x060161E5 RID: 90597 RVA: 0x00269CC4 File Offset: 0x00267EC4
				public void method_1()
				{
					this.taskSource.SetResult(false);
				}

				// Token: 0x04012C86 RID: 76934
				public TaskCompletionSource<bool> taskSource;
			}
		}

		// Token: 0x0200356C RID: 13676
		[CompilerGenerated]
		[Serializable]
		public class Class3000
		{
			// Token: 0x06014EBB RID: 85691 RVA: 0x0025B22D File Offset: 0x0025942D
			public bool method_0(Item item)
			{
				return !item.Parent.IsSpecialSlotAddress();
			}

			// Token: 0x06014EBC RID: 85692 RVA: 0x0025B23D File Offset: 0x0025943D
			public bool method_1(TraderClass x)
			{
				return x.Settings.BuyerUp;
			}

			// Token: 0x06014EBD RID: 85693 RVA: 0x0025B24A File Offset: 0x0025944A
			public void method_2()
			{
			}

			// Token: 0x06014EBE RID: 85694 RVA: 0x0025B24C File Offset: 0x0025944C
			public void method_3()
			{
			}

			// Token: 0x040119E0 RID: 72160
			public static readonly ScavengerInventoryScreen.Class3000 class3000_0 = new ScavengerInventoryScreen.Class3000();

			// Token: 0x040119E1 RID: 72161
			public static Func<Item, bool> func_0;

			// Token: 0x040119E2 RID: 72162
			public static Func<TraderClass, bool> func_1;

			// Token: 0x040119E3 RID: 72163
			public static Action action_0;

			// Token: 0x040119E4 RID: 72164
			public static Action action_1;
		}
	}
}
