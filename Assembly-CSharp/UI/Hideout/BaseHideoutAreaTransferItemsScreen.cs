using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DG.Tweening;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UI.Hideout
{
	// Token: 0x020009D5 RID: 2517
	public abstract class BaseHideoutAreaTransferItemsScreen<TController, TScreen> : EftScreen<TController, TScreen> where TController : BaseHideoutAreaTransferItemsScreen<TController, TScreen>.GClass3901 where TScreen : BaseHideoutAreaTransferItemsScreen<TController, TScreen>
	{
		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x0600525E RID: 21086 RVA: 0x001AEEAB File Offset: 0x001AD0AB
		public virtual bool SetAsLastSiblingTabGroup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600525F RID: 21087 RVA: 0x003D471C File Offset: 0x003D291C
		public virtual void Awake()
		{
			this._closeButton.OnClick.AddListener(new UnityAction(this.method_5));
			if (this._uiHiddenToggle != null)
			{
				this._uiHiddenToggle.onValueChanged.AddListener(new UnityAction<bool>(this.method_3));
			}
		}

		// Token: 0x06005260 RID: 21088 RVA: 0x003D4770 File Offset: 0x003D2970
		public void method_3(bool hide)
		{
			this._areaStashCanvasGroup.interactable = !hide;
			this._inventoryCanvasGroup.interactable = !hide;
			this._handoverItemsWindowCanvasGroup.interactable = !hide;
			this._areaStashCanvasGroup.blocksRaycasts = !hide;
			this._inventoryCanvasGroup.blocksRaycasts = !hide;
			this._handoverItemsWindowCanvasGroup.blocksRaycasts = !hide;
			this._areaStashCanvasGroup.DOFade((float)(hide ? 0 : 1), 1f);
			this._inventoryCanvasGroup.DOFade((float)(hide ? 0 : 1), 1f);
			this._handoverItemsWindowCanvasGroup.DOFade((float)(hide ? 0 : 1), 1f);
		}

		// Token: 0x06005261 RID: 21089 RVA: 0x003D4824 File Offset: 0x003D2A24
		public void Show(CompoundItem stashToShow, int selectedTabIndex = 0)
		{
			this.ShowGameObject(false);
			this._stashPanel.Show(this._playerStash, this._inventoryController, this._inventoryItemContext, false, this.ScreenController.ShowSortingTable ? this._inventoryController.Inventory.SortingTable : null, SimpleStashPanel.EStashSearchAvailability.Unavailable, null, ItemsPanel.EItemsTab.Gear);
			this.UI.AddDisposable<SimpleStashPanel>(this._stashPanel);
			this.method_4();
			this.UpdateAreaStashView(this._mainAreaData, stashToShow);
			this.UpdateTabGroup(selectedTabIndex);
			if (this._uiHiddenToggle != null)
			{
				this._uiHiddenToggle.isOn = false;
			}
		}

		// Token: 0x06005262 RID: 21090 RVA: 0x003D48C4 File Offset: 0x003D2AC4
		public void method_4()
		{
			List<AreaData> list = new List<AreaData>();
			AreaData areaData = this._mainAreaData.ParentAreaData ?? this._mainAreaData;
			list.Add(areaData);
			list.AddRange(areaData.ChildAreasData);
			this._linkedAreaDatas = list;
		}

		// Token: 0x06005263 RID: 21091 RVA: 0x001AEEAE File Offset: 0x001AD0AE
		public void CreateTabGroupAndShow(Tab selectedTab)
		{
			this._tabGroup = new GClass3808(this._tabs, selectedTab, this.SetAsLastSiblingTabGroup);
			this._tabGroup.Show(selectedTab, false);
			this.UI.AddDisposable(new Action(this.method_6));
		}

		// Token: 0x06005264 RID: 21092 RVA: 0x001AEEEC File Offset: 0x001AD0EC
		public virtual void UpdateTabGroup(int selectedTabIndex)
		{
			this.CreateTabGroupAndShow(this._tabs[selectedTabIndex]);
		}

		// Token: 0x06005265 RID: 21093 RVA: 0x001AEEFC File Offset: 0x001AD0FC
		public virtual void UpdateAreaStashView(AreaData areaData, CompoundItem stash)
		{
		}

		// Token: 0x06005266 RID: 21094 RVA: 0x001AEEFE File Offset: 0x001AD0FE
		public BaseHideoutAreaTransferItemsScreen()
		{
		}

		// Token: 0x06005267 RID: 21095 RVA: 0x001AEF11 File Offset: 0x001AD111
		[CompilerGenerated]
		public void method_5()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x06005268 RID: 21096 RVA: 0x001AEF23 File Offset: 0x001AD123
		[CompilerGenerated]
		public void method_6()
		{
			this._tabGroup.Close();
		}

		// Token: 0x040048D0 RID: 18640
		protected InventoryController _inventoryController;

		// Token: 0x040048D1 RID: 18641
		protected CompoundItem _playerStash;

		// Token: 0x040048D2 RID: 18642
		protected CompoundItem _areaStash;

		// Token: 0x040048D3 RID: 18643
		protected AreaData _mainAreaData;

		// Token: 0x040048D4 RID: 18644
		protected AreaData _selectedAreaData;

		// Token: 0x040048D5 RID: 18645
		protected ItemUiContext _itemUiContext;

		// Token: 0x040048D6 RID: 18646
		protected ItemContextAbstractClass _inventoryItemContext;

		// Token: 0x040048D7 RID: 18647
		protected ISession _backEndSession;

		// Token: 0x040048D8 RID: 18648
		[SerializeField]
		protected Toggle _uiHiddenToggle;

		// Token: 0x040048D9 RID: 18649
		[SerializeField]
		protected Tab[] _tabs;

		// Token: 0x040048DA RID: 18650
		[SerializeField]
		protected Transform _tabsRoot;

		// Token: 0x040048DB RID: 18651
		[SerializeField]
		protected CanvasGroup _areaStashCanvasGroup;

		// Token: 0x040048DC RID: 18652
		[SerializeField]
		protected CanvasGroup _inventoryCanvasGroup;

		// Token: 0x040048DD RID: 18653
		[SerializeField]
		protected CanvasGroup _handoverItemsWindowCanvasGroup;

		// Token: 0x040048DE RID: 18654
		[SerializeField]
		protected SimpleStashPanel _stashPanel;

		// Token: 0x040048DF RID: 18655
		[SerializeField]
		protected DefaultUIButton _closeButton;

		// Token: 0x040048E0 RID: 18656
		protected GClass3808 _tabGroup;

		// Token: 0x040048E1 RID: 18657
		protected List<AreaData> _linkedAreaDatas = new List<AreaData>();

		// Token: 0x02002623 RID: 9763
		public class TransferScreenSwitcherTabController : GClass3799
		{
			// Token: 0x060118C0 RID: 71872 RVA: 0x00236917 File Offset: 0x00234B17
			public TransferScreenSwitcherTabController(AreaData areaData, CompoundItem stash, BaseHideoutAreaTransferItemsScreen<TController, TScreen> screen)
			{
				this.BaseHideoutAreaTransferItemsScreen_0 = screen;
				this.AreaData_0 = areaData;
				this.CompoundItem_0 = stash;
			}

			// Token: 0x060118C1 RID: 71873 RVA: 0x00236934 File Offset: 0x00234B34
			public override void Show()
			{
				this.AreaData_0.SetSelectedStatus(true);
				this.BaseHideoutAreaTransferItemsScreen_0.UpdateAreaStashView(this.AreaData_0, this.CompoundItem_0);
			}

			// Token: 0x0400DF85 RID: 57221
			[NonSerialized]
			public BaseHideoutAreaTransferItemsScreen<TController, TScreen> BaseHideoutAreaTransferItemsScreen_0;

			// Token: 0x0400DF86 RID: 57222
			[NonSerialized]
			public AreaData AreaData_0;

			// Token: 0x0400DF87 RID: 57223
			[NonSerialized]
			public CompoundItem CompoundItem_0;
		}

		// Token: 0x02002624 RID: 9764
		public abstract class GClass3901 : GClass3900<T, U>
		{
			// Token: 0x17002DE5 RID: 11749
			// (get) Token: 0x060118C2 RID: 71874 RVA: 0x00236959 File Offset: 0x00234B59
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.HideoutAreaItemsTransfer;
				}
			}

			// Token: 0x17002DE6 RID: 11750
			// (get) Token: 0x060118C3 RID: 71875 RVA: 0x0023695D File Offset: 0x00234B5D
			public override EStateSwitcher EnvironmentOverlay
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x17002DE7 RID: 11751
			// (get) Token: 0x060118C4 RID: 71876 RVA: 0x00236960 File Offset: 0x00234B60
			// (set) Token: 0x060118C5 RID: 71877 RVA: 0x00236968 File Offset: 0x00234B68
			public AreaData AreaData { get; set; }

			// Token: 0x17002DE8 RID: 11752
			// (get) Token: 0x060118C6 RID: 71878 RVA: 0x00236971 File Offset: 0x00234B71
			public virtual bool ShowSortingTable
			{
				get
				{
					return false;
				}
			}

			// Token: 0x060118C7 RID: 71879 RVA: 0x00236974 File Offset: 0x00234B74
			public GClass3901(AreaData areaData, InventoryController inventoryController, ISession session)
			{
				this.AreaData = areaData;
				this.InventoryController = inventoryController;
				this.Session = session;
			}

			// Token: 0x060118C8 RID: 71880 RVA: 0x00667A18 File Offset: 0x00665C18
			public override Task<bool> CloseScreenInterruption(bool moveForward)
			{
				BaseHideoutAreaTransferItemsScreen<T, U>.GClass3901.Struct186 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
				@struct.gclass3901_0 = this;
				@struct.moveForward = moveForward;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<BaseHideoutAreaTransferItemsScreen<T, U>.GClass3901.Struct186>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x060118C9 RID: 71881 RVA: 0x00236991 File Offset: 0x00234B91
			[CompilerGenerated]
			[DebuggerHidden]
			public Task<bool> method_11(bool moveForward)
			{
				return base.CloseScreenInterruption(moveForward);
			}

			// Token: 0x0400DF88 RID: 57224
			[CompilerGenerated]
			[NonSerialized]
			public AreaData AreaData_0;

			// Token: 0x0400DF89 RID: 57225
			public readonly InventoryController InventoryController;

			// Token: 0x0400DF8A RID: 57226
			public readonly ISession Session;
		}
	}
}
