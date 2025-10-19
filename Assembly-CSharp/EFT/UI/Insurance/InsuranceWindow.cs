using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI.WeaponModding;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Insurance
{
	// Token: 0x020020B8 RID: 8376
	public class InsuranceWindow : Window<GClass3829>, IOnItemAdded, GInterface179, IOnItemRemoved
	{
		// Token: 0x17002B4A RID: 11082
		// (get) Token: 0x060105B9 RID: 67001 RVA: 0x00627740 File Offset: 0x00625940
		public List<ItemClass> List_0
		{
			get
			{
				ItemClass itemClass = ItemClass.FindOrCreate(this.item_0);
				return this.insuranceCompanyClass.GetItemChildren(itemClass).Flatten(new Func<ItemClass, IEnumerable<ItemClass>>(this.insuranceCompanyClass.GetItemChildren)).Concat(new ItemClass[]
				{
					itemClass
				}).Where(new Func<ItemClass, bool>(this.method_8)).ToList<ItemClass>();
			}
		}

		// Token: 0x17002B4B RID: 11083
		// (get) Token: 0x060105BA RID: 67002 RVA: 0x0022A07E File Offset: 0x0022827E
		public bool Boolean_0
		{
			get
			{
				return this.insuranceCompanyClass.Examined(this.item_0);
			}
		}

		// Token: 0x17002B4C RID: 11084
		// (get) Token: 0x060105BB RID: 67003 RVA: 0x006277A0 File Offset: 0x006259A0
		public InsuranceCompanyClass.GStruct452 GStruct452_0
		{
			get
			{
				List<ItemClass> list_ = this.List_0;
				int num = list_.Select(new Func<ItemClass, GClass3948>(this.method_9)).Where(new Func<GClass3948, bool>(InsuranceWindow.Class3479.class3479_0.method_0)).Sum(new Func<GClass3948, int>(InsuranceWindow.Class3479.class3479_0.method_1));
				InsuranceCompanyClass.EInsuranceError? error = null;
				if (num <= 0)
				{
					error = new InsuranceCompanyClass.EInsuranceError?(list_.Any<ItemClass>() ? InsuranceCompanyClass.EInsuranceError.InvalidItem : InsuranceCompanyClass.EInsuranceError.NothingToInsure);
				}
				return new InsuranceCompanyClass.GStruct452(num, error);
			}
		}

		// Token: 0x060105BC RID: 67004 RVA: 0x0022A091 File Offset: 0x00228291
		public override void Awake()
		{
			base.Awake();
			this._insureButton.OnClick.AddListener(new UnityAction(this.method_6));
		}

		// Token: 0x060105BD RID: 67005 RVA: 0x00627834 File Offset: 0x00625A34
		public GClass3829 Show(ItemContextAbstractClass itemContext, Inventory inventory, InsuranceCompanyClass insuranceCompany, MessageWindow messageWindow, [CanBeNull] SkillManager skills, WeaponPreviewPool weaponPreviewPool)
		{
			InsuranceWindow.Class3480 @class = new InsuranceWindow.Class3480();
			@class.insuranceWindow_0 = this;
			@class.itemContext = itemContext;
			base.Show();
			base.CorrectPosition(default(MarginsStruct));
			this.item_0 = @class.itemContext.Item;
			this.item_0.UpdateAttributes();
			this.insuranceCompanyClass = insuranceCompany;
			this.entityNodeClass = Singleton<HandbookClass>.Instance.StructuredItems[this.item_0.TemplateId];
			this._insurerParameters.Show(inventory, this.insuranceCompanyClass, new Action(this.method_3), skills);
			this.weaponPreviewPool_0 = weaponPreviewPool;
			this.weaponPreview_0 = this.weaponPreviewPool_0.GetWeaponPreview();
			this.messageWindow_0 = messageWindow;
			this._cameraImage.InitCamera(this.weaponPreview_0.WeaponPreviewCamera);
			this._itemLabels.Show(this.weaponPreview_0, true);
			this.iitemOwner_0 = this.item_0.Parent.GetOwner();
			this.iitemOwner_0.RegisterView(this);
			this.weaponPreview_0.SetupItemPreview(this.item_0, new Action(@class.method_0), new Action(@class.method_1), null, true, null, true);
			this.weaponPreview_0.ResetRotator(-1.5f);
			Weapon weapon = this.item_0 as Weapon;
			this._masteringLabel.gameObject.SetActive(weapon != null);
			if (skills != null && weapon != null)
			{
				InsuranceWindow.Class3481 class2 = new InsuranceWindow.Class3481();
				class2.class3480_0 = @class;
				class2.mastered = skills.GetMastering(weapon.TemplateId);
				GClass3378 gclass = new GClass3378(EItemAttributeId.Mastering);
				string format = "WEAPON MASTERING (0{0})";
				MasterSkillClass mastered = class2.mastered;
				gclass.Name = string.Format(format, (mastered != null) ? (mastered.Level + 1) : 1);
				GClass3378 gclass2 = gclass;
				if (class2.mastered != null)
				{
					gclass2.Base = new Func<float>(class2.method_0);
				}
				TMP_Text masteringLabel = this._masteringLabel;
				string format2 = "0{0}";
				MasterSkillClass mastered2 = class2.mastered;
				masteringLabel.text = string.Format(format2, (mastered2 != null) ? (mastered2.Level + 1) : 1);
			}
			this.method_4(new InsuranceCompanyClass.GStruct452(-1, new InsuranceCompanyClass.EInsuranceError?(InsuranceCompanyClass.EInsuranceError.NothingToInsure)));
			this.method_3();
			this.method_5();
			this.iitemOwner_0.RefreshItemEvent += new Action<GEventArgs18>(this.method_2);
			this.iitemOwner_0.AddItemEvent += new Action<GEventArgs2>(this.method_2);
			this.iitemOwner_0.RemoveItemEvent += new Action<GEventArgs3>(this.method_2);
			@class.itemContext.OnCloseDependentWindow += this.Close;
			this.UI.AddDisposable(new Action(@class.method_2));
			return base.WindowContext;
		}

		// Token: 0x060105BE RID: 67006 RVA: 0x0022A0B5 File Offset: 0x002282B5
		public void method_2(EventArgs _)
		{
			this.method_3();
		}

		// Token: 0x060105BF RID: 67007 RVA: 0x0022A0BD File Offset: 0x002282BD
		public void method_3()
		{
			this.insuranceCompanyClass.GetInsurePriceAsync(this.List_0, new Action<ItemClass[]>(this.method_10));
		}

		// Token: 0x060105C0 RID: 67008 RVA: 0x00627AF0 File Offset: 0x00625CF0
		public void method_4(InsuranceCompanyClass.GStruct452 priceData)
		{
			if (!(this == null) && !(base.gameObject == null) && base.gameObject.activeSelf)
			{
				this._insurerParameters.UpdateLabels(priceData.Price, true, true);
				this._insurerParameters.UpdateInsureButtonStatus(priceData.Error);
				return;
			}
		}

		// Token: 0x060105C1 RID: 67009 RVA: 0x00627B48 File Offset: 0x00625D48
		public void method_5()
		{
			string separator = " > ";
			EntityNodeClass entityNodeClass = this.entityNodeClass;
			string[] value;
			if (entityNodeClass != null)
			{
				if ((value = entityNodeClass.Category.Select(new Func<string, string>(InsuranceWindow.Class3479.class3479_0.method_2)).ToArray<string>()) != null)
				{
					goto IL_4A;
				}
			}
			value = new string[0];
			IL_4A:
			string text = string.Join(separator, value);
			this._itemLabels.method_0("INSURE: ".Localized(null) + (this.Boolean_0 ? this.item_0.Name.Localized(null) : "Unknown item".Localized(null)));
			this._itemLabels.method_1(this.Boolean_0 ? text : "?", false);
			this._itemLabels.method_3(this.item_0.GetTruncatedWeightString() + " kg".Localized(null));
		}

		// Token: 0x060105C2 RID: 67010 RVA: 0x00627C28 File Offset: 0x00625E28
		public void method_6()
		{
			List<ItemClass> list_ = this.List_0;
			if (!list_.Any<ItemClass>())
			{
				return;
			}
			if (this.GStruct452_0.Price <= this.insuranceCompanyClass.SelectedInsurer.Settings.Insurance.MinPayment)
			{
				NotificationManagerClass.DisplayWarningNotification("Price of all items to insure must be more than minimum payment".Localized(null), ENotificationDurationType.Default);
				return;
			}
			if (this.bool_0)
			{
				return;
			}
			this.bool_0 = true;
			this.insuranceCompanyClass.InsureItems(list_, new Callback(this.method_11));
		}

		// Token: 0x060105C3 RID: 67011 RVA: 0x00627CA8 File Offset: 0x00625EA8
		public void OnItemAdded(GEventArgs2 eventArgs)
		{
			GClass3391 gclass = eventArgs.To as GClass3391;
			if (eventArgs.Status == CommandStatus.Succeed && gclass != null)
			{
				InsuranceCompanyClass.GStruct452 gstruct452_ = this.GStruct452_0;
				this._insurerParameters.UpdateLabels(gstruct452_.Price, false, false);
				this._insurerParameters.UpdateInsureButtonStatus(gstruct452_.Error);
				this.method_7(eventArgs.Item);
				return;
			}
		}

		// Token: 0x060105C4 RID: 67012 RVA: 0x00627D08 File Offset: 0x00625F08
		public void OnItemRemoved(GEventArgs3 eventArgs)
		{
			GClass3391 gclass = eventArgs.From as GClass3391;
			if (eventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			InsuranceCompanyClass.GStruct452 gstruct452_ = this.GStruct452_0;
			this._insurerParameters.UpdateLabels(gstruct452_.Price, false, false);
			this._insurerParameters.UpdateInsureButtonStatus(gstruct452_.Error);
			this.method_7(eventArgs.Item);
			if (gclass != null)
			{
				this.method_7(gclass.Slot.ParentItem);
			}
		}

		// Token: 0x060105C5 RID: 67013 RVA: 0x00627D78 File Offset: 0x00625F78
		public void method_7(Item item)
		{
			if (item == this.item_0)
			{
				this.Close();
				return;
			}
			using (List<Item>.Enumerator enumerator = this.insuranceCompanyClass.GetItemChildren(this.item_0).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == item)
					{
						this.Close();
					}
				}
			}
		}

		// Token: 0x060105C6 RID: 67014 RVA: 0x00627DE8 File Offset: 0x00625FE8
		public override void Close()
		{
			if (!this.Open)
			{
				return;
			}
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuInspectorWindowClose);
			base.Close();
			IItemOwner itemOwner = this.iitemOwner_0;
			if (itemOwner != null)
			{
				itemOwner.UnregisterView(this);
			}
			if (this.messageWindow_0.isActiveAndEnabled)
			{
				this.messageWindow_0.Decline();
			}
			if (this.weaponPreview_0 != null)
			{
				this.weaponPreview_0.Hide();
				this.weaponPreviewPool_0.ReturnToPool(this.weaponPreview_0);
			}
			this._insurerParameters.Close();
			this._cameraImage.InitCamera(null);
			GClass3746.SetCursor(ECursorType.Idle);
		}

		// Token: 0x060105C8 RID: 67016 RVA: 0x0022A0E4 File Offset: 0x002282E4
		[CompilerGenerated]
		public bool method_8(ItemClass x)
		{
			return this.insuranceCompanyClass.ItemTypeAvailableForInsurance(x) && !this.insuranceCompanyClass.InsuredItems.Contains(x);
		}

		// Token: 0x060105C9 RID: 67017 RVA: 0x0022A10A File Offset: 0x0022830A
		[CompilerGenerated]
		public GClass3948 method_9(ItemClass x)
		{
			return this.insuranceCompanyClass.InsureSummary[this.insuranceCompanyClass.SelectedInsurerId][x];
		}

		// Token: 0x060105CA RID: 67018 RVA: 0x0022A12D File Offset: 0x0022832D
		[CompilerGenerated]
		public void method_10(ItemClass[] arg)
		{
			this.method_4(this.GStruct452_0);
		}

		// Token: 0x060105CB RID: 67019 RVA: 0x0022A13B File Offset: 0x0022833B
		[CompilerGenerated]
		public void method_11(IResult result)
		{
			if (result.Succeed)
			{
				GClass3752.RequestGlobalRedraw();
				this.Close();
			}
			this.bool_0 = false;
		}

		// Token: 0x0400C991 RID: 51601
		[SerializeField]
		private TextMeshProUGUI _masteringLabel;

		// Token: 0x0400C992 RID: 51602
		[SerializeField]
		private InsurerParametersPanel _insurerParameters;

		// Token: 0x0400C993 RID: 51603
		[SerializeField]
		private ItemInfoWindowLabels _itemLabels;

		// Token: 0x0400C994 RID: 51604
		[SerializeField]
		private CameraImage _cameraImage;

		// Token: 0x0400C995 RID: 51605
		[SerializeField]
		private DefaultUIButton _insureButton;

		// Token: 0x0400C996 RID: 51606
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400C997 RID: 51607
		private WeaponPreview weaponPreview_0;

		// Token: 0x0400C998 RID: 51608
		private Item item_0;

		// Token: 0x0400C999 RID: 51609
		private bool bool_0;

		// Token: 0x0400C99A RID: 51610
		private IItemOwner iitemOwner_0;

		// Token: 0x0400C99B RID: 51611
		private EntityNodeClass entityNodeClass;

		// Token: 0x0400C99C RID: 51612
		private WeaponPreviewPool weaponPreviewPool_0;

		// Token: 0x0400C99D RID: 51613
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400C99E RID: 51614
		private MessageWindow messageWindow_0;

		// Token: 0x0200381C RID: 14364
		[CompilerGenerated]
		[Serializable]
		public class Class3479
		{
			// Token: 0x060156E4 RID: 87780 RVA: 0x0026130A File Offset: 0x0025F50A
			public bool method_0(GClass3948 x)
			{
				return x.Loaded;
			}

			// Token: 0x060156E5 RID: 87781 RVA: 0x00261312 File Offset: 0x0025F512
			public int method_1(GClass3948 x)
			{
				return x.Amount;
			}

			// Token: 0x060156E6 RID: 87782 RVA: 0x0026131A File Offset: 0x0025F51A
			public string method_2(string x)
			{
				return x.Localized(null);
			}

			// Token: 0x040122CD RID: 74445
			public static readonly InsuranceWindow.Class3479 class3479_0 = new InsuranceWindow.Class3479();

			// Token: 0x040122CE RID: 74446
			public static Func<GClass3948, bool> func_0;

			// Token: 0x040122CF RID: 74447
			public static Func<GClass3948, int> func_1;

			// Token: 0x040122D0 RID: 74448
			public static Func<string, string> func_2;
		}

		// Token: 0x0200381D RID: 14365
		[CompilerGenerated]
		public class Class3480
		{
			// Token: 0x060156E8 RID: 87784 RVA: 0x0026132B File Offset: 0x0025F52B
			public void method_0()
			{
				this.insuranceWindow_0._loader.SetActive(true);
			}

			// Token: 0x060156E9 RID: 87785 RVA: 0x0026133E File Offset: 0x0025F53E
			public void method_1()
			{
				this.insuranceWindow_0._loader.SetActive(false);
			}

			// Token: 0x060156EA RID: 87786 RVA: 0x007157CC File Offset: 0x007139CC
			public void method_2()
			{
				this.insuranceWindow_0.iitemOwner_0.RefreshItemEvent -= new Action<GEventArgs18>(this.insuranceWindow_0.method_2);
				this.insuranceWindow_0.iitemOwner_0.AddItemEvent -= new Action<GEventArgs2>(this.insuranceWindow_0.method_2);
				this.insuranceWindow_0.iitemOwner_0.RemoveItemEvent -= new Action<GEventArgs3>(this.insuranceWindow_0.method_2);
				this.itemContext.OnCloseDependentWindow -= this.insuranceWindow_0.Close;
			}

			// Token: 0x040122D1 RID: 74449
			public InsuranceWindow insuranceWindow_0;

			// Token: 0x040122D2 RID: 74450
			public ItemContextAbstractClass itemContext;
		}

		// Token: 0x0200381E RID: 14366
		[CompilerGenerated]
		public class Class3481
		{
			// Token: 0x060156EC RID: 87788 RVA: 0x00261359 File Offset: 0x0025F559
			public float method_0()
			{
				return (float)(this.class3480_0.insuranceWindow_0.Boolean_0 ? ((int)(this.mastered.LevelProgress * (float)this.mastered.LevelingThreshold)) : 0);
			}

			// Token: 0x040122D3 RID: 74451
			public MasterSkillClass mastered;

			// Token: 0x040122D4 RID: 74452
			public InsuranceWindow.Class3480 class3480_0;
		}
	}
}
