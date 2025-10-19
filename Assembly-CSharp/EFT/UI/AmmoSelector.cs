using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D73 RID: 7539
	public class AmmoSelector : UIInputNode
	{
		// Token: 0x170027CB RID: 10187
		// (get) Token: 0x0600E6A7 RID: 59047 RVA: 0x002118CD File Offset: 0x0020FACD
		public bool IsShown
		{
			get
			{
				return this.taskCompletionSource_0 != null;
			}
		}

		// Token: 0x170027CC RID: 10188
		// (get) Token: 0x0600E6A8 RID: 59048 RVA: 0x002118D8 File Offset: 0x0020FAD8
		// (set) Token: 0x0600E6A9 RID: 59049 RVA: 0x002118E0 File Offset: 0x0020FAE0
		public int Int32_0
		{
			get
			{
				return this.int_0;
			}
			set
			{
				if (value == this.int_0)
				{
					return;
				}
				this.method_1(this.int_0, value);
				this.int_0 = value;
			}
		}

		// Token: 0x0600E6AA RID: 59050 RVA: 0x005AD618 File Offset: 0x005AB818
		public Task<Item> ShowAcceptableMags(IEnumerable<Item> foundMags, InventoryController inventoryController, Vector2 screenPosition, InsuranceCompanyClass insurance)
		{
			this.ShowGameObject(false);
			base.transform.position = screenPosition + this._arrowOffset;
			foreach (Item item in foundMags)
			{
				GridItemView view = GridItemView.Create(item, new GClass3450(), ItemRotation.Horizontal, inventoryController, inventoryController, null, null, null, insurance, null);
				this.method_5(view, item);
			}
			this._cancelView.gameObject.SetActive(true);
			this._cancelView.transform.SetAsLastSibling();
			this.int_0 = 0;
			this.method_1(this.int_0, 0);
			this.method_0(null);
			this.taskCompletionSource_0 = new TaskCompletionSource<Item>();
			return this.taskCompletionSource_0.Task;
		}

		// Token: 0x0600E6AB RID: 59051 RVA: 0x00211900 File Offset: 0x0020FB00
		[CanBeNull]
		public Item GetSelectedMagazine()
		{
			if (this.int_0 >= this.list_2.Count)
			{
				return null;
			}
			return this.list_2[this.int_0];
		}

		// Token: 0x0600E6AC RID: 59052 RVA: 0x005AD6EC File Offset: 0x005AB8EC
		public override void Close()
		{
			this.method_2(this.list_1.Count, false);
			for (int i = this.list_1.Count - 1; i >= 0; i--)
			{
				this.method_2(i, false);
				this.method_6(i);
			}
			this._cancelView.gameObject.SetActive(false);
			base.Close();
			this.method_0(null);
		}

		// Token: 0x0600E6AD RID: 59053 RVA: 0x00211928 File Offset: 0x0020FB28
		public static bool TryFindAmmoForWeapon(InventoryController controller, Weapon weapon, out IEnumerable<Item> result)
		{
			result = AmmoSelector.smethod_0(controller, weapon);
			return !result.IsNullOrEmpty<Item>();
		}

		// Token: 0x0600E6AE RID: 59054 RVA: 0x0021193D File Offset: 0x0020FB3D
		public void method_0(Item result)
		{
			TaskCompletionSource<Item> taskCompletionSource = this.taskCompletionSource_0;
			if (taskCompletionSource != null)
			{
				taskCompletionSource.SetResult(result);
			}
			this.taskCompletionSource_0 = null;
		}

		// Token: 0x0600E6AF RID: 59055 RVA: 0x005AD750 File Offset: 0x005AB950
		public static IEnumerable<Item> smethod_0(InventoryController controller, Weapon weapon)
		{
			AmmoSelector.Class2749 @class = new AmmoSelector.Class2749();
			@class.weapon = weapon;
			@class.controller = controller;
			@class.currentMagazine = @class.weapon.GetCurrentMagazine();
			if (@class.weapon.IsUnderBarrelDeviceActive)
			{
				return @class.method_5();
			}
			if (@class.weapon.ReloadMode == Weapon.EReloadMode.ExternalMagazine)
			{
				return @class.method_0();
			}
			if (@class.weapon.ReloadMode == Weapon.EReloadMode.OnlyBarrel)
			{
				return @class.method_1();
			}
			if (@class.weapon.ReloadMode == Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport)
			{
				if (@class.currentMagazine != null)
				{
					return @class.method_0().Union(@class.method_1());
				}
				return @class.method_0();
			}
			else
			{
				if (@class.weapon.ReloadMode != Weapon.EReloadMode.InternalMagazine)
				{
					return null;
				}
				if (@class.currentMagazine == null)
				{
					return @class.method_0();
				}
				if (@class.currentMagazine.Count >= @class.currentMagazine.MaxCount)
				{
					return null;
				}
				if (!(@class.weapon is RevolverItemClass))
				{
					return @class.method_1();
				}
				return @class.method_3();
			}
		}

		// Token: 0x0600E6B0 RID: 59056 RVA: 0x005AD844 File Offset: 0x005ABA44
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.NextMagazine))
			{
				this.method_4();
				return InputNode.ETranslateResult.Block;
			}
			if (command.IsCommand(ECommand.PreviousMagazine))
			{
				this.method_3();
				return InputNode.ETranslateResult.Block;
			}
			if (command.IsCommand(ECommand.ReloadWeapon))
			{
				this.method_0(this.GetSelectedMagazine());
				this.Close();
				return InputNode.ETranslateResult.Block;
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600E6B1 RID: 59057 RVA: 0x00211958 File Offset: 0x0020FB58
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600E6B2 RID: 59058 RVA: 0x0021195A File Offset: 0x0020FB5A
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.Ignore;
		}

		// Token: 0x0600E6B3 RID: 59059 RVA: 0x0021195D File Offset: 0x0020FB5D
		public void method_1(int prevSelectionIndex, int currentSelectionIndex)
		{
			this.method_2(prevSelectionIndex, false);
			this.method_2(currentSelectionIndex, true);
		}

		// Token: 0x0600E6B4 RID: 59060 RVA: 0x005AD894 File Offset: 0x005ABA94
		public void method_2(int index, bool isSelected)
		{
			if (index < this.list_1.Count)
			{
				this.list_1[index].Highlight(isSelected);
				return;
			}
			if (index == this.list_1.Count)
			{
				this._cancelBackground.color = (isSelected ? this._selectedCancelColor : this._normalCancelColor);
			}
		}

		// Token: 0x0600E6B5 RID: 59061 RVA: 0x005AD8EC File Offset: 0x005ABAEC
		public void method_3()
		{
			int num = this.list_1.Count + 1;
			this.Int32_0 = (this.Int32_0 + 1) % num;
		}

		// Token: 0x0600E6B6 RID: 59062 RVA: 0x005AD918 File Offset: 0x005ABB18
		public void method_4()
		{
			int num = this.list_1.Count + 1;
			this.Int32_0 = (this.Int32_0 - 1 + num) % num;
		}

		// Token: 0x0600E6B7 RID: 59063 RVA: 0x005AD948 File Offset: 0x005ABB48
		public void method_5(GridItemView view, Item magazine)
		{
			LayoutElement layoutElement = view.gameObject.AddComponent<LayoutElement>();
			Vector2 sizeDelta = ((RectTransform)view.transform).sizeDelta;
			layoutElement.preferredWidth = sizeDelta.x;
			layoutElement.preferredHeight = sizeDelta.y;
			view.transform.SetParent(base.transform, false);
			view.transform.localScale = Vector3.one;
			this.list_1.Add(view);
			this.list_2.Add(magazine);
		}

		// Token: 0x0600E6B8 RID: 59064 RVA: 0x005AD9C4 File Offset: 0x005ABBC4
		public void method_6(int index)
		{
			GridItemView gridItemView = this.list_1[index];
			gridItemView.transform.SetParent(null);
			UnityEngine.Object.Destroy(gridItemView.gameObject.GetComponent<LayoutElement>());
			gridItemView.Kill();
			this.list_1.RemoveAt(index);
			this.list_2.RemoveAt(index);
		}

		// Token: 0x0400AEA9 RID: 44713
		[SerializeField]
		private LayoutElement _cancelView;

		// Token: 0x0400AEAA RID: 44714
		[SerializeField]
		private Image _cancelBackground;

		// Token: 0x0400AEAB RID: 44715
		[SerializeField]
		private Vector2 _arrowOffset = new Vector2(-37f, 47f);

		// Token: 0x0400AEAC RID: 44716
		[SerializeField]
		private Color _normalCancelColor;

		// Token: 0x0400AEAD RID: 44717
		[SerializeField]
		private Color _selectedCancelColor;

		// Token: 0x0400AEAE RID: 44718
		private readonly List<GridItemView> list_1 = new List<GridItemView>();

		// Token: 0x0400AEAF RID: 44719
		private readonly List<Item> list_2 = new List<Item>();

		// Token: 0x0400AEB0 RID: 44720
		private int int_0;

		// Token: 0x0400AEB1 RID: 44721
		private TaskCompletionSource<Item> taskCompletionSource_0;

		// Token: 0x020033BD RID: 13245
		[CompilerGenerated]
		public class Class2749
		{
			// Token: 0x06014944 RID: 84292 RVA: 0x006F3300 File Offset: 0x006F1500
			public IEnumerable<Item> method_0()
			{
				AmmoSelector.Class2750 @class = new AmmoSelector.Class2750();
				@class.class2749_0 = this;
				@class.magazineSlot = this.weapon.GetMagazineSlot();
				return this.controller.GetReachableItemsOfType<MagazineItemClass>(null).Where(new Func<MagazineItemClass, bool>(@class.method_0));
			}

			// Token: 0x06014945 RID: 84293 RVA: 0x002576D5 File Offset: 0x002558D5
			public IEnumerable<Item> method_1()
			{
				return this.method_6().Where(new Func<AmmoItemClass, bool>(this.method_2));
			}

			// Token: 0x06014946 RID: 84294 RVA: 0x006F3348 File Offset: 0x006F1548
			public bool method_2(AmmoItemClass ammo)
			{
				return this.weapon.Chambers[0].CanAccept(ammo) && ammo.CheckAction(null).Succeeded;
			}

			// Token: 0x06014947 RID: 84295 RVA: 0x002576EE File Offset: 0x002558EE
			public IEnumerable<Item> method_3()
			{
				return this.method_6().Where(new Func<AmmoItemClass, bool>(this.method_4));
			}

			// Token: 0x06014948 RID: 84296 RVA: 0x006F337C File Offset: 0x006F157C
			public bool method_4(AmmoItemClass ammo)
			{
				return this.currentMagazine.CheckCompatibility(ammo) && ammo.CheckAction(null).Succeeded;
			}

			// Token: 0x06014949 RID: 84297 RVA: 0x006F33A8 File Offset: 0x006F15A8
			public IEnumerable<Item> method_5()
			{
				AmmoSelector.Class2751 @class = new AmmoSelector.Class2751();
				@class.ubWeapon = this.weapon.GetUnderbarrelWeapon();
				if (@class.ubWeapon != null)
				{
					return this.method_6().Where(new Func<AmmoItemClass, bool>(@class.method_0));
				}
				return null;
			}

			// Token: 0x0601494A RID: 84298 RVA: 0x00257707 File Offset: 0x00255907
			public IEnumerable<AmmoItemClass> method_6()
			{
				return this.controller.GetReachableItemsOfType<AmmoItemClass>(null).Where(new Func<AmmoItemClass, bool>(this.method_7));
			}

			// Token: 0x0601494B RID: 84299 RVA: 0x00257726 File Offset: 0x00255926
			public bool method_7(AmmoItemClass x)
			{
				return x.StackObjectsCount > 0 && this.controller.Examined(x);
			}

			// Token: 0x040113F1 RID: 70641
			public Weapon weapon;

			// Token: 0x040113F2 RID: 70642
			public InventoryController controller;

			// Token: 0x040113F3 RID: 70643
			public MagazineItemClass currentMagazine;
		}

		// Token: 0x020033BE RID: 13246
		[CompilerGenerated]
		public class Class2750
		{
			// Token: 0x0601494D RID: 84301 RVA: 0x006F33F0 File Offset: 0x006F15F0
			public bool method_0(MagazineItemClass mag)
			{
				return mag.Count > 0 && InteractionsHandlerClass.CheckMoveIgnoringTargetItem(mag, this.magazineSlot, this.class2749_0.controller).Succeeded && mag.CheckAction(null).Succeeded;
			}

			// Token: 0x040113F4 RID: 70644
			public Slot magazineSlot;

			// Token: 0x040113F5 RID: 70645
			public AmmoSelector.Class2749 class2749_0;
		}

		// Token: 0x020033BF RID: 13247
		[CompilerGenerated]
		public class Class2751
		{
			// Token: 0x0601494F RID: 84303 RVA: 0x0025774F File Offset: 0x0025594F
			public bool method_0(AmmoItemClass ammo)
			{
				return this.ubWeapon.Chamber.CanAccept(ammo);
			}

			// Token: 0x040113F6 RID: 70646
			public LauncherItemClass ubWeapon;
		}
	}
}
