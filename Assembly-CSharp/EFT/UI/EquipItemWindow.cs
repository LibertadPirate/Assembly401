using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F67 RID: 8039
	public class EquipItemWindow : Window<GClass3829>, GClass3455.ISelectionContext
	{
		// Token: 0x1400040E RID: 1038
		// (add) Token: 0x0600F7D6 RID: 63446 RVA: 0x005EE258 File Offset: 0x005EC458
		// (remove) Token: 0x0600F7D7 RID: 63447 RVA: 0x005EE290 File Offset: 0x005EC490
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

		// Token: 0x17002987 RID: 10631
		// (get) Token: 0x0600F7D8 RID: 63448 RVA: 0x0021F378 File Offset: 0x0021D578
		public override RectTransform RectTransform
		{
			get
			{
				return base.WindowTransform;
			}
		}

		// Token: 0x0600F7D9 RID: 63449 RVA: 0x005EE2C8 File Offset: 0x005EC4C8
		public override void Awake()
		{
			base.Awake();
			this._inputField.onValueChanged.AddListener(new UnityAction<string>(this.method_12));
			this._toggleViewButton.onClick.AddListener(new UnityAction(this.method_3));
			base.Caption.text = "EquipItemWindow/Caption".Localized(null);
		}

		// Token: 0x0600F7DA RID: 63450 RVA: 0x0021F380 File Offset: 0x0021D580
		public void Update()
		{
			if (!this.bool_0)
			{
				return;
			}
			this.method_7();
			this.bool_0 = false;
		}

		// Token: 0x0600F7DB RID: 63451 RVA: 0x005EE32C File Offset: 0x005EC52C
		public GClass3829 Show(Slot slot, InventoryController inventoryController, ISession session, SkillManager skills, Vector3 position)
		{
			GClass3829 result = base.Show();
			this.iSession = session;
			this.slot_0 = slot;
			this.skillManager_0 = skills;
			if (!Enum.TryParse<EquipmentSlot>(this.slot_0.ID, out this.equipmentSlot_0))
			{
				throw new Exception("Can't parse slot id " + slot.ID + " to enum EquipmentSlot");
			}
			this.bool_1 = PlayerPrefHelperClass.GetBoolForProfile("EquipWindowTextOnly", false);
			bool flag;
			if (flag = (this.equipmentSlot_0 == EquipmentSlot.Dogtag))
			{
				this.bool_1 = false;
			}
			this._toggleViewButton.gameObject.SetActive(!flag);
			this.method_2();
			this.itemUiContext_0 = ItemUiContext.Instance;
			this.inventoryController_0 = inventoryController;
			this.bool_0 = false;
			this._inputField.text = string.Empty;
			this.itemAddress_0 = slot.CreateItemAddress();
			this.method_7();
			base.WindowTransform.position = (position + this._windowOffset).Multiply(base.WindowTransform.lossyScale);
			base.CorrectPosition(default(MarginsStruct));
			this.inventoryController_0.RemoveItemEvent += this.method_5;
			this.inventoryController_0.AddItemEvent += this.method_6;
			this.UI.AddDisposable(new Action(this.method_13));
			return result;
		}

		// Token: 0x0600F7DC RID: 63452 RVA: 0x005EE480 File Offset: 0x005EC680
		public void method_2()
		{
			int num = this.bool_1 ? -1 : 1;
			this._viewTypeImage.transform.localScale = new Vector3((float)num, 1f, 1f);
		}

		// Token: 0x0600F7DD RID: 63453 RVA: 0x0021F398 File Offset: 0x0021D598
		public void method_3()
		{
			this.bool_1 = !this.bool_1;
			PlayerPrefHelperClass.SetBoolForProfile("EquipWindowTextOnly", this.bool_1);
			this.method_2();
			this.method_7();
		}

		// Token: 0x0600F7DE RID: 63454 RVA: 0x0021F3C5 File Offset: 0x0021D5C5
		public IEnumerable<Item> method_4()
		{
			return InteractionsHandlerClass.GetItemsForAddress(this.itemAddress_0, this.inventoryController_0).ToList<Item>();
		}

		// Token: 0x0600F7DF RID: 63455 RVA: 0x0021F3DD File Offset: 0x0021D5DD
		public void method_5(GEventArgs3 itemEventArgs)
		{
			if (itemEventArgs.Status == CommandStatus.Succeed)
			{
				this.bool_0 = true;
			}
		}

		// Token: 0x0600F7E0 RID: 63456 RVA: 0x0021F3EF File Offset: 0x0021D5EF
		public void method_6(GEventArgs2 itemEventArgs)
		{
			if (itemEventArgs.Status == CommandStatus.Succeed)
			{
				this.bool_0 = true;
			}
		}

		// Token: 0x0600F7E1 RID: 63457 RVA: 0x005EE4BC File Offset: 0x005EC6BC
		public void method_7()
		{
			EquipItemWindow.Struct1171 @struct;
			if (this.bool_1)
			{
				@struct = EquipItemWindow.struct1171_0;
			}
			else
			{
				EquipmentSlot equipmentSlot = this.equipmentSlot_0;
				@struct = ((equipmentSlot == EquipmentSlot.FirstPrimaryWeapon || equipmentSlot == EquipmentSlot.SecondPrimaryWeapon) ? EquipItemWindow.struct1171_2 : EquipItemWindow.struct1171_1);
			}
			List<Item> list = new List<Item>();
			EItemViewType viewType;
			if (this.equipmentSlot_0 == EquipmentSlot.Dogtag)
			{
				Item containedItem = this.slot_0.ContainedItem;
				foreach (GClass3674 gclass in Singleton<CustomizationSolverClass>.Instance.GetAvailableDogTags(this.inventoryController_0.Side))
				{
					Item itemClone = gclass.GetItemClone(this.inventoryController_0.Side);
					if (containedItem != null && itemClone.Id != containedItem.Id)
					{
						list.Add(itemClone);
					}
				}
				viewType = EItemViewType.Empty;
			}
			else
			{
				list = this.method_4().ToList<Item>();
				viewType = @struct.ViewType;
			}
			this._placeHolder.SetActive(!list.Any<Item>());
			this.gclass3457_0 = new GClass3457(viewType, this);
			this._gridLayoutGroup.cellSize = @struct.CellSize;
			this._gridLayoutGroup.spacing = @struct.Spacing;
			this._gridLayoutGroup.constraintCount = Mathf.Clamp(list.Count, @struct.MinColumnsCount, @struct.MaxColumnsCount);
			this.method_8(list);
		}

		// Token: 0x0600F7E2 RID: 63458 RVA: 0x005EE618 File Offset: 0x005EC818
		public void method_8(IEnumerable<Item> items)
		{
			GClass3822<Item, ItemView> gclass = this.gclass3822_0;
			if (gclass != null)
			{
				gclass.Clear();
			}
			this.gclass3822_0 = this.UI.AddDisposable<GClass3822<Item, ItemView>>(new GClass3822<Item, ItemView>(items, new Func<Item, ItemView>(this.method_14), this._viewsContainer, new Action<Item, ItemView>(this.method_15)));
			this.method_11();
		}

		// Token: 0x0600F7E3 RID: 63459 RVA: 0x005EE674 File Offset: 0x005EC874
		public Task method_9(MongoID itemId)
		{
			EquipItemWindow.Struct1172 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.equipItemWindow_0 = this;
			@struct.itemId = itemId;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EquipItemWindow.Struct1172>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F7E4 RID: 63460 RVA: 0x005EE6C0 File Offset: 0x005EC8C0
		public void method_10(Item item)
		{
			if (this.equipmentSlot_0 == EquipmentSlot.Dogtag)
			{
				this.method_9(item.Id).HandleExceptions();
			}
			else
			{
				GStruct154<IRaiseEvents> value = InteractionsHandlerClass.EquipItemInSlot(this.slot_0, item, this.inventoryController_0, true);
				if (value.Failed)
				{
					InventoryError inventoryError = value.Error as InventoryError;
					string message;
					if (inventoryError == null)
					{
						Error error = value.Error;
						message = ((error != null) ? error.ToString() : null);
					}
					else
					{
						message = inventoryError.Localized<InventoryError>();
					}
					NotificationManagerClass.DisplayWarningNotification(message, ENotificationDurationType.Default);
					return;
				}
				this.inventoryController_0.TryRunNetworkTransaction(value, null).HandleExceptions();
			}
			Singleton<GUISounds>.Instance.PlayItemSound(item.ItemSound, EInventorySoundType.use, false);
			this.Close();
		}

		// Token: 0x0600F7E5 RID: 63461 RVA: 0x005EE770 File Offset: 0x005EC970
		public void method_11()
		{
			if (string.IsNullOrEmpty(this.string_2))
			{
				foreach (KeyValuePair<Item, ItemView> keyValuePair in this.gclass3822_0)
				{
					Item item;
					ItemView itemView;
					keyValuePair.Deconstruct(out item, out itemView);
					itemView.gameObject.SetActive(true);
				}
				return;
			}
			foreach (KeyValuePair<Item, ItemView> keyValuePair in this.gclass3822_0)
			{
				Item item;
				ItemView itemView;
				keyValuePair.Deconstruct(out item, out itemView);
				Item item2 = item;
				Component component = itemView;
				bool active = Singleton<ItemFactoryClass>.Instance.BriefItemName(item2, item2.LocalizedName()).IndexOf(this.string_2, StringComparison.OrdinalIgnoreCase) >= 0;
				component.gameObject.SetActive(active);
			}
		}

		// Token: 0x0600F7E6 RID: 63462 RVA: 0x005EE854 File Offset: 0x005ECA54
		public bool IsActive(ItemContextAbstractClass context, out string tooltip)
		{
			tooltip = string.Empty;
			if (this.equipmentSlot_0 == EquipmentSlot.Dogtag)
			{
				return true;
			}
			GStruct154<IRaiseEvents> gstruct = InteractionsHandlerClass.EquipItemInSlot(this.slot_0, context.Item, this.inventoryController_0, true);
			if (gstruct.Succeeded)
			{
				return true;
			}
			InventoryError inventoryError = gstruct.Error as InventoryError;
			string text;
			if (inventoryError == null)
			{
				Error error = gstruct.Error;
				text = ((error != null) ? error.ToString() : null);
			}
			else
			{
				text = inventoryError.GetLocalizedDescription();
			}
			tooltip = text;
			return false;
		}

		// Token: 0x0600F7E7 RID: 63463 RVA: 0x0021F401 File Offset: 0x0021D601
		public bool IsSelected(Item item)
		{
			return false;
		}

		// Token: 0x0600F7E8 RID: 63464 RVA: 0x0021F404 File Offset: 0x0021D604
		public void ToggleSelection(GClass3455 context)
		{
			this.method_10(context.Item);
		}

		// Token: 0x0600F7EB RID: 63467 RVA: 0x0021F434 File Offset: 0x0021D634
		[CompilerGenerated]
		public void method_12(string arg)
		{
			this.string_2 = arg;
			this.method_11();
		}

		// Token: 0x0600F7EC RID: 63468 RVA: 0x005EE95C File Offset: 0x005ECB5C
		[CompilerGenerated]
		public void method_13()
		{
			GClass3457 gclass = this.gclass3457_0;
			if (gclass != null)
			{
				gclass.CloseDependentWindows();
			}
			this.inventoryController_0.RemoveItemEvent -= this.method_5;
			this.inventoryController_0.AddItemEvent -= this.method_6;
		}

		// Token: 0x0600F7ED RID: 63469 RVA: 0x0021F443 File Offset: 0x0021D643
		[CompilerGenerated]
		public ItemView method_14(Item item)
		{
			return this.itemUiContext_0.CreateSlotItemView(item, this.gclass3457_0, this.inventoryController_0, this.inventoryController_0, this.skillManager_0);
		}

		// Token: 0x0600F7EE RID: 63470 RVA: 0x0021F469 File Offset: 0x0021D669
		[CompilerGenerated]
		public void method_15(Item item, ItemView itemView)
		{
			itemView.IconScale = new Vector2?(this._gridLayoutGroup.cellSize);
		}

		// Token: 0x0400BDE1 RID: 48609
		[CompilerGenerated]
		private Action<Item, bool> action_0;

		// Token: 0x0400BDE2 RID: 48610
		private static readonly EquipItemWindow.Struct1171 struct1171_0 = new EquipItemWindow.Struct1171(new Vector2(500f, 28f), new Vector2(2f, 2f), 1, 1, EItemViewType.SearchMinimal);

		// Token: 0x0400BDE3 RID: 48611
		private static readonly EquipItemWindow.Struct1171 struct1171_1 = new EquipItemWindow.Struct1171(new Vector2(125f, 125f), new Vector2(8f, 8f), 6, 3, EItemViewType.Search);

		// Token: 0x0400BDE4 RID: 48612
		private static readonly EquipItemWindow.Struct1171 struct1171_2 = new EquipItemWindow.Struct1171(new Vector2(400f, 125f), new Vector2(8f, 8f), 2, 1, EItemViewType.Search);

		// Token: 0x0400BDE5 RID: 48613
		private const string string_0 = "EquipItemWindow/Caption";

		// Token: 0x0400BDE6 RID: 48614
		private const string string_1 = "EquipWindowTextOnly";

		// Token: 0x0400BDE7 RID: 48615
		[SerializeField]
		private TMP_InputField _inputField;

		// Token: 0x0400BDE8 RID: 48616
		[SerializeField]
		private Button _toggleViewButton;

		// Token: 0x0400BDE9 RID: 48617
		[SerializeField]
		private Image _viewTypeImage;

		// Token: 0x0400BDEA RID: 48618
		[SerializeField]
		private RectTransform _viewsContainer;

		// Token: 0x0400BDEB RID: 48619
		[SerializeField]
		private GridLayoutGroup _gridLayoutGroup;

		// Token: 0x0400BDEC RID: 48620
		[SerializeField]
		private GameObject _placeHolder;

		// Token: 0x0400BDED RID: 48621
		[SerializeField]
		private Vector3 _windowOffset = new Vector3(0f, 0f, 0f);

		// Token: 0x0400BDEE RID: 48622
		private GClass3457 gclass3457_0;

		// Token: 0x0400BDEF RID: 48623
		private InventoryController inventoryController_0;

		// Token: 0x0400BDF0 RID: 48624
		private GClass3822<Item, ItemView> gclass3822_0;

		// Token: 0x0400BDF1 RID: 48625
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400BDF2 RID: 48626
		private ItemAddress itemAddress_0;

		// Token: 0x0400BDF3 RID: 48627
		private EquipmentSlot equipmentSlot_0;

		// Token: 0x0400BDF4 RID: 48628
		private SkillManager skillManager_0;

		// Token: 0x0400BDF5 RID: 48629
		private bool bool_0;

		// Token: 0x0400BDF6 RID: 48630
		private string string_2;

		// Token: 0x0400BDF7 RID: 48631
		private Slot slot_0;

		// Token: 0x0400BDF8 RID: 48632
		private EquipmentSlot equipmentSlot_1;

		// Token: 0x0400BDF9 RID: 48633
		private bool bool_1;

		// Token: 0x0400BDFA RID: 48634
		private ISession iSession;

		// Token: 0x0200366E RID: 13934
		public readonly struct Struct1171
		{
			// Token: 0x06015145 RID: 86341 RVA: 0x0025D083 File Offset: 0x0025B283
			public Struct1171(Vector2 cellSize, Vector2 spacing, int maxColumnsCount, int minColumnsCount, EItemViewType viewType)
			{
				this.CellSize = cellSize;
				this.MaxColumnsCount = maxColumnsCount;
				this.MinColumnsCount = minColumnsCount;
				this.ViewType = viewType;
				this.Spacing = spacing;
			}

			// Token: 0x04011D52 RID: 73042
			public readonly Vector2 CellSize;

			// Token: 0x04011D53 RID: 73043
			public readonly Vector2 Spacing;

			// Token: 0x04011D54 RID: 73044
			public readonly int MaxColumnsCount;

			// Token: 0x04011D55 RID: 73045
			public readonly int MinColumnsCount;

			// Token: 0x04011D56 RID: 73046
			public readonly EItemViewType ViewType;
		}
	}
}
