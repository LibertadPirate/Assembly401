using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.WeaponModding;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001E3C RID: 7740
	public class RepairWindow : Window<GClass3829>
	{
		// Token: 0x1700289D RID: 10397
		// (get) Token: 0x0600EDA3 RID: 60835 RVA: 0x002174AA File Offset: 0x002156AA
		public bool Boolean_0
		{
			get
			{
				return this.traderControllerClass.Examined(this.item_0);
			}
		}

		// Token: 0x0600EDA4 RID: 60836 RVA: 0x002174BD File Offset: 0x002156BD
		public override void Awake()
		{
			base.Awake();
			this._repairButton.OnClick.AddListener(new UnityAction(this.method_6));
		}

		// Token: 0x0600EDA5 RID: 60837 RVA: 0x005C7114 File Offset: 0x005C5314
		public GClass3829 Show(RepairControllerClass repairController, ItemContextAbstractClass itemContext, Inventory inventory, MessageWindow messageWindow, TraderControllerClass itemController, SkillManager skills, WeaponPreviewPool weaponPreviewPool)
		{
			RepairWindow.Class2898 @class = new RepairWindow.Class2898();
			@class.repairWindow_0 = this;
			@class.itemContext = itemContext;
			base.Show();
			base.CorrectPosition(default(MarginsStruct));
			GClass3462 gclass = @class.itemContext as GClass3462;
			this.repairKitsItemClass = ((gclass == null || gclass.RepairKit == null || !gclass.RepairKit.Resource.Positive()) ? null : gclass.RepairKit);
			this.repairControllerClass = repairController;
			this.itemContextAbstractClass = @class.itemContext;
			this.item_0 = @class.itemContext.Item;
			this.item_0.UpdateAttributes();
			this.entityNodeClass = Singleton<HandbookClass>.Instance.StructuredItems[this.item_0.TemplateId];
			this.messageWindow_0 = messageWindow;
			this.UI.SubscribeEvent<ERepairStatusWarning?>(this._repairWarningStatusPanel.OnRepairStatusChanged, new Action<ERepairStatusWarning?>(this.method_3));
			this.ginterface37_0 = this.method_2(this.itemContextAbstractClass.Item, repairController);
			this._repairerParameters.Show(this.ginterface37_0, this.repairControllerClass, this.item_0, inventory, this.repairKitsItemClass);
			this.weaponPreviewPool_0 = weaponPreviewPool;
			this.weaponPreview_0 = this.weaponPreviewPool_0.GetWeaponPreview();
			this._cameraImage.InitCamera(this.weaponPreview_0.WeaponPreviewCamera);
			this._itemLabels.Show(this.weaponPreview_0, true);
			this.traderControllerClass = itemController;
			this.weaponPreview_0.SetupItemPreview(this.item_0, new Action(@class.method_0), new Action(@class.method_1), null, true, null, true);
			this.weaponPreview_0.ResetRotator(-1.5f);
			Weapon weapon = this.item_0 as Weapon;
			this._masteringLabel.gameObject.SetActive(weapon != null);
			if (weapon != null)
			{
				RepairWindow.Class2899 class2 = new RepairWindow.Class2899();
				class2.class2898_0 = @class;
				class2.mastered = skills.GetMastering(weapon.TemplateId);
				GClass3378 gclass2 = new GClass3378(EItemAttributeId.Mastering);
				string format = "WEAPON MASTERING (0{0})";
				MasterSkillClass mastered = class2.mastered;
				gclass2.Name = string.Format(format, (mastered != null) ? (mastered.Level + 1) : 1);
				GClass3378 gclass3 = gclass2;
				if (class2.mastered != null)
				{
					gclass3.Base = new Func<float>(class2.method_0);
				}
				TMP_Text masteringLabel = this._masteringLabel;
				string format2 = "0{0}";
				MasterSkillClass mastered2 = class2.mastered;
				masteringLabel.text = string.Format(format2, (mastered2 != null) ? (mastered2.Level + 1) : 1);
			}
			@class.itemOwner = this.item_0.Parent.GetOwner();
			@class.itemOwner.RemoveItemEvent += this.ItemRemovedHandler;
			@class.itemContext.OnCloseDependentWindow += this.Close;
			this.UI.AddDisposable(new Action(@class.method_2));
			this.method_4();
			return base.WindowContext;
		}

		// Token: 0x0600EDA6 RID: 60838 RVA: 0x002174E1 File Offset: 0x002156E1
		public GInterface37 method_2(Item item, RepairControllerClass repairController)
		{
			if (item.GetItemComponent<ArmorHolderComponent>() != null)
			{
				return new GClass906(item, repairController);
			}
			return new GClass905(item, repairController);
		}

		// Token: 0x0600EDA7 RID: 60839 RVA: 0x005C7400 File Offset: 0x005C5600
		public void method_3(ERepairStatusWarning? status)
		{
			InteractableElement repairButton = this._repairButton;
			bool interactable;
			if (status != null)
			{
				ERepairStatusWarning? erepairStatusWarning = status;
				interactable = (erepairStatusWarning.GetValueOrDefault() == ERepairStatusWarning.BrokenItem & erepairStatusWarning != null);
			}
			else
			{
				interactable = true;
			}
			repairButton.Interactable = interactable;
			if (status != null)
			{
				this._repairButton.SetDisabledTooltip(status.Value.ToString(), false);
			}
		}

		// Token: 0x0600EDA8 RID: 60840 RVA: 0x005C7464 File Offset: 0x005C5664
		public void method_4()
		{
			string text = string.Join(" > ", this.entityNodeClass.Category.Select(new Func<string, string>(RepairWindow.Class2897.class2897_0.method_0)).ToArray<string>());
			this._itemLabels.method_0("REPAIR: ".Localized(null) + (this.Boolean_0 ? this.item_0.Name.Localized(null) : "Unknown item".Localized(null)));
			this._itemLabels.method_1(this.Boolean_0 ? text : "?", false);
			this._itemLabels.method_3(this.item_0.GetTruncatedWeightString() + " kg".Localized(null));
		}

		// Token: 0x0600EDA9 RID: 60841 RVA: 0x005C7534 File Offset: 0x005C5734
		public Task method_5()
		{
			RepairWindow.Struct1060 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.repairWindow_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<RepairWindow.Struct1060>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EDAA RID: 60842 RVA: 0x002174FA File Offset: 0x002156FA
		public void ItemRemovedHandler(GEventArgs3 eventArgs)
		{
			if (eventArgs.Status == CommandStatus.Succeed && eventArgs.Item == this.item_0)
			{
				this.Close();
			}
		}

		// Token: 0x0600EDAB RID: 60843 RVA: 0x005C7578 File Offset: 0x005C5778
		public override void Close()
		{
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuInspectorWindowClose);
			if (this.messageWindow_0.isActiveAndEnabled)
			{
				this.messageWindow_0.Decline();
			}
			if (this.weaponPreview_0 != null)
			{
				this.weaponPreview_0.Hide();
				this.weaponPreviewPool_0.ReturnToPool(this.weaponPreview_0);
			}
			this._repairerParameters.Close();
			this._cameraImage.InitCamera(null);
			GClass3746.SetCursor(ECursorType.Idle);
			base.Close();
		}

		// Token: 0x0600EDAD RID: 60845 RVA: 0x00217521 File Offset: 0x00215721
		[CompilerGenerated]
		public void method_6()
		{
			this.method_5().HandleExceptions();
		}

		// Token: 0x0400B4A8 RID: 46248
		[SerializeField]
		private TextMeshProUGUI _masteringLabel;

		// Token: 0x0400B4A9 RID: 46249
		[SerializeField]
		private RepairerParametersPanel _repairerParameters;

		// Token: 0x0400B4AA RID: 46250
		[SerializeField]
		private RepairWarningStatusPanel _repairWarningStatusPanel;

		// Token: 0x0400B4AB RID: 46251
		[SerializeField]
		private ItemInfoWindowLabels _itemLabels;

		// Token: 0x0400B4AC RID: 46252
		[SerializeField]
		private CameraImage _cameraImage;

		// Token: 0x0400B4AD RID: 46253
		[SerializeField]
		private DefaultUIButton _repairButton;

		// Token: 0x0400B4AE RID: 46254
		[SerializeField]
		private GameObject _repairProcess;

		// Token: 0x0400B4AF RID: 46255
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400B4B0 RID: 46256
		private WeaponPreview weaponPreview_0;

		// Token: 0x0400B4B1 RID: 46257
		private Item item_0;

		// Token: 0x0400B4B2 RID: 46258
		private GInterface37 ginterface37_0;

		// Token: 0x0400B4B3 RID: 46259
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400B4B4 RID: 46260
		private TraderControllerClass traderControllerClass;

		// Token: 0x0400B4B5 RID: 46261
		private EntityNodeClass entityNodeClass;

		// Token: 0x0400B4B6 RID: 46262
		private WeaponPreviewPool weaponPreviewPool_0;

		// Token: 0x0400B4B7 RID: 46263
		private MessageWindow messageWindow_0;

		// Token: 0x0400B4B8 RID: 46264
		private bool bool_0;

		// Token: 0x0400B4B9 RID: 46265
		private RepairControllerClass repairControllerClass;

		// Token: 0x0400B4BA RID: 46266
		private RepairKitsItemClass repairKitsItemClass;

		// Token: 0x020034C5 RID: 13509
		[CompilerGenerated]
		[Serializable]
		public class Class2897
		{
			// Token: 0x06014CA1 RID: 85153 RVA: 0x00259AFA File Offset: 0x00257CFA
			public string method_0(string x)
			{
				return x.Localized(null);
			}

			// Token: 0x040117A0 RID: 71584
			public static readonly RepairWindow.Class2897 class2897_0 = new RepairWindow.Class2897();

			// Token: 0x040117A1 RID: 71585
			public static Func<string, string> func_0;
		}

		// Token: 0x020034C6 RID: 13510
		[CompilerGenerated]
		public class Class2898
		{
			// Token: 0x06014CA3 RID: 85155 RVA: 0x00259B0B File Offset: 0x00257D0B
			public void method_0()
			{
				this.repairWindow_0._loader.SetActive(true);
			}

			// Token: 0x06014CA4 RID: 85156 RVA: 0x00259B1E File Offset: 0x00257D1E
			public void method_1()
			{
				this.repairWindow_0._loader.SetActive(false);
			}

			// Token: 0x06014CA5 RID: 85157 RVA: 0x00259B31 File Offset: 0x00257D31
			public void method_2()
			{
				this.itemOwner.RemoveItemEvent -= this.repairWindow_0.ItemRemovedHandler;
				this.itemContext.OnCloseDependentWindow -= this.repairWindow_0.Close;
			}

			// Token: 0x040117A2 RID: 71586
			public RepairWindow repairWindow_0;

			// Token: 0x040117A3 RID: 71587
			public IItemOwner itemOwner;

			// Token: 0x040117A4 RID: 71588
			public ItemContextAbstractClass itemContext;
		}

		// Token: 0x020034C7 RID: 13511
		[CompilerGenerated]
		public class Class2899
		{
			// Token: 0x06014CA7 RID: 85159 RVA: 0x00259B74 File Offset: 0x00257D74
			public float method_0()
			{
				return (float)(this.class2898_0.repairWindow_0.Boolean_0 ? ((int)(this.mastered.LevelProgress * (float)this.mastered.LevelingThreshold)) : 0);
			}

			// Token: 0x040117A5 RID: 71589
			public MasterSkillClass mastered;

			// Token: 0x040117A6 RID: 71590
			public RepairWindow.Class2898 class2898_0;
		}
	}
}
