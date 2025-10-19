using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EFT.InputSystem;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200200D RID: 8205
	public abstract class QuickSlotView : UIInputNode, global::IContainer
	{
		// Token: 0x17002A46 RID: 10822
		// (get) Token: 0x0600FE55 RID: 65109 RVA: 0x0022414B File Offset: 0x0022234B
		// (set) Token: 0x0600FE56 RID: 65110 RVA: 0x00224153 File Offset: 0x00222353
		public EBoundItem BoundIndex { get; set; }

		// Token: 0x0600FE57 RID: 65111 RVA: 0x0022415C File Offset: 0x0022235C
		public virtual void SetBoundIndex(EBoundItem boundIndex)
		{
			this.BoundIndex = boundIndex;
		}

		// Token: 0x0600FE58 RID: 65112 RVA: 0x00606DE4 File Offset: 0x00604FE4
		public virtual void SetItem(Item item, InventoryController controller, ItemUiContext itemUiContext)
		{
			this.Item = item;
			this.ItemView = QuickSlotItemView.Create(item, this.BoundIndex, controller, itemUiContext);
			this.ItemView.Container = this;
			RectTransform rectTransform = (RectTransform)this.ItemView.transform;
			rectTransform.SetParent(this.InstallPlace.transform);
			rectTransform.localPosition = Vector3.zero;
			rectTransform.localScale = Vector3.one;
			rectTransform.sizeDelta = Vector2.zero;
			rectTransform.anchoredPosition = Vector2.zero;
			this.SetIconScale();
			Weapon weapon = this.Item as Weapon;
			if (weapon != null)
			{
				weapon.MalfState.OnStateChanged += this.method_0;
				this.method_0();
			}
		}

		// Token: 0x0600FE59 RID: 65113 RVA: 0x00224165 File Offset: 0x00222365
		public void RefreshSelection(Item itemInHands)
		{
			this.SwitchVisualSelection(itemInHands == this.Item);
		}

		// Token: 0x0600FE5A RID: 65114 RVA: 0x00224176 File Offset: 0x00222376
		public virtual void Hide()
		{
			this.RemoveItemView();
			this.InventoryController = null;
			this.ItemUiContext = null;
			this.Item = null;
			if (this != null)
			{
				base.gameObject.SetActive(false);
			}
		}

		// Token: 0x0600FE5B RID: 65115 RVA: 0x002241A8 File Offset: 0x002223A8
		public virtual void SetIconScale()
		{
			this.ItemView.IconScale = new Vector2?(((RectTransform)base.transform).sizeDelta);
		}

		// Token: 0x0600FE5C RID: 65116 RVA: 0x00606E98 File Offset: 0x00605098
		public void RemoveItemView()
		{
			Weapon weapon = this.Item as Weapon;
			if (weapon != null)
			{
				weapon.MalfState.OnStateChanged -= this.method_0;
				this.method_1();
			}
			if (this.ItemView != null)
			{
				this.ItemView.Kill();
				this.ItemView = null;
			}
			this.Caption.text = string.Empty;
		}

		// Token: 0x0600FE5D RID: 65117 RVA: 0x002241CA File Offset: 0x002223CA
		public void Awake()
		{
			this.bool_0 = this.InstallPlace.enabled;
		}

		// Token: 0x0600FE5E RID: 65118 RVA: 0x002241DD File Offset: 0x002223DD
		public virtual void OnDestroy()
		{
			this.RemoveItemView();
		}

		// Token: 0x0600FE5F RID: 65119 RVA: 0x002241E5 File Offset: 0x002223E5
		public void ShowInfoPanel([CanBeNull] Item item)
		{
			if (item == null)
			{
				this.RemoveItemView();
				return;
			}
			this.Caption.gameObject.SetActive(true);
			this.Caption.text = item.ShortName.Localized(null);
		}

		// Token: 0x0600FE60 RID: 65120 RVA: 0x00606F04 File Offset: 0x00605104
		public void HighlightItemViewPosition(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext, bool preview)
		{
			GStruct153 gstruct;
			bool flag = this.CanAccept(itemContext, targetItemContext, out gstruct);
			if (preview && !flag)
			{
				return;
			}
			Color color = flag ? new Color(0f, 0.4f, 0f) : Color.red;
			this.Border.color = color;
		}

		// Token: 0x0600FE61 RID: 65121 RVA: 0x00224219 File Offset: 0x00222419
		public void DisableHighlight()
		{
			this.Border.color = Color.white;
		}

		// Token: 0x0600FE62 RID: 65122 RVA: 0x00606F50 File Offset: 0x00605150
		public void SwitchVisualSelection(bool selected)
		{
			if (this.Background == null)
			{
				return;
			}
			this.Background.color = (selected ? Color.white : new Color(0f, 0f, 0f, 0.6f));
			this.Caption.color = (selected ? Color.black : Color.white);
			this.Caption.fontStyle = FontStyles.Normal;
		}

		// Token: 0x0600FE63 RID: 65123 RVA: 0x0022422B File Offset: 0x0022242B
		public Vector2 ShowArrow(bool show)
		{
			if (this._arrow == null)
			{
				return Vector2.zero;
			}
			this._arrow.gameObject.SetActive(show);
			return ((RectTransform)base.transform).anchoredPosition;
		}

		// Token: 0x0600FE64 RID: 65124 RVA: 0x00606FC0 File Offset: 0x006051C0
		public void ShowQuickdrawGlow(bool show, float duration)
		{
			if (!show)
			{
				this.InstallPlace.DOKill(true);
				return;
			}
			Weapon weapon = this.Item as Weapon;
			if (weapon != null)
			{
				GInterface415 inventoryController = this.InventoryController;
				if (inventoryController != null && inventoryController.HasKnownMalfunction(weapon))
				{
					return;
				}
			}
			int loops = Mathf.CeilToInt(duration / 0.175f);
			this.InstallPlace.color = new Color32(84, 193, byte.MaxValue, 0);
			TweenerCore<Color, Color, ColorOptions> tweenerCore = this.InstallPlace.DOFade(0.3f, 0.175f).SetLoops(loops, LoopType.Yoyo);
			tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, new TweenCallback(this.method_0));
		}

		// Token: 0x0600FE65 RID: 65125 RVA: 0x00224262 File Offset: 0x00222462
		public void DragStarted()
		{
		}

		// Token: 0x0600FE66 RID: 65126 RVA: 0x00224264 File Offset: 0x00222464
		public void DragCancelled()
		{
		}

		// Token: 0x0600FE67 RID: 65127 RVA: 0x00224266 File Offset: 0x00222466
		public virtual Task AcceptItem(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext)
		{
			return Task.CompletedTask;
		}

		// Token: 0x0600FE68 RID: 65128
		public abstract bool CanDrag(ItemContextAbstractClass itemContext);

		// Token: 0x0600FE69 RID: 65129
		public abstract bool CanAccept(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext, out GStruct153 operation);

		// Token: 0x0600FE6A RID: 65130 RVA: 0x0022426D File Offset: 0x0022246D
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600FE6B RID: 65131 RVA: 0x0022426F File Offset: 0x0022246F
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.Ignore;
		}

		// Token: 0x0600FE6C RID: 65132 RVA: 0x00607070 File Offset: 0x00605270
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (this.Item == null)
			{
				return InputNode.ETranslateResult.Ignore;
			}
			EBoundItem eboundItem;
			if (!this.bool_1 && GClass3744.SlotBySelectCommandDictionary.TryGetValue(command, out eboundItem) && eboundItem == this.BoundIndex)
			{
				this.bool_1 = true;
				return InputNode.ETranslateResult.Ignore;
			}
			EBoundItem eboundItem2;
			if (GClass3744.SlotByConfirmCommandDictionary.TryGetValue(command, out eboundItem2) && eboundItem2 == this.BoundIndex)
			{
				this.bool_1 = false;
				return InputNode.ETranslateResult.Ignore;
			}
			bool flag;
			if (!this.bool_1 || !GClass3744.TryGetSelectDirection(command, out flag))
			{
				return InputNode.ETranslateResult.Ignore;
			}
			Func<EBoundItem, Item, bool> tryShowSelectorCommand = this.TryShowSelectorCommand;
			if (tryShowSelectorCommand == null || !tryShowSelectorCommand(this.BoundIndex, this.Item))
			{
				return InputNode.ETranslateResult.Ignore;
			}
			return InputNode.ETranslateResult.BlockAll;
		}

		// Token: 0x0600FE6D RID: 65133 RVA: 0x00607108 File Offset: 0x00605308
		public void method_0()
		{
			Weapon weapon = this.Item as Weapon;
			if (weapon != null)
			{
				GInterface415 inventoryController = this.InventoryController;
				if (inventoryController != null && inventoryController.HasKnownMalfunction(weapon))
				{
					this.Border.color = Color.red;
					this.InstallPlace.color = new Color32(181, 0, 0, 92);
					this.InstallPlace.enabled = true;
					goto IL_64;
				}
			}
			this.method_1();
			IL_64:
			if (this.ItemView != null)
			{
				this.ItemView.UpdateInfo();
			}
		}

		// Token: 0x0600FE6E RID: 65134 RVA: 0x00224272 File Offset: 0x00222472
		public void method_1()
		{
			this.Border.color = Color.white;
			this.InstallPlace.color = new Color32(0, 0, 0, 52);
			this.InstallPlace.enabled = this.bool_0;
		}

		// Token: 0x0600FE6F RID: 65135 RVA: 0x002242AF File Offset: 0x002224AF
		public QuickSlotView()
		{
		}

		// Token: 0x0400C354 RID: 50004
		public Func<EBoundItem, Item, bool> TryShowSelectorCommand;

		// Token: 0x0400C355 RID: 50005
		[SerializeField]
		protected Image InstallPlace;

		// Token: 0x0400C356 RID: 50006
		[SerializeField]
		protected CustomTextMeshProUGUI HotKey;

		// Token: 0x0400C357 RID: 50007
		[SerializeField]
		protected CustomTextMeshProUGUI Caption;

		// Token: 0x0400C358 RID: 50008
		[SerializeField]
		protected Image Border;

		// Token: 0x0400C359 RID: 50009
		[SerializeField]
		protected Image Background;

		// Token: 0x0400C35A RID: 50010
		[SerializeField]
		private Image _arrow;

		// Token: 0x0400C35B RID: 50011
		protected InventoryController InventoryController;

		// Token: 0x0400C35C RID: 50012
		protected ItemUiContext ItemUiContext;

		// Token: 0x0400C35D RID: 50013
		protected ItemView ItemView;

		// Token: 0x0400C35E RID: 50014
		protected Item Item;

		// Token: 0x0400C35F RID: 50015
		[CompilerGenerated]
		private EBoundItem eboundItem_0;

		// Token: 0x0400C360 RID: 50016
		private bool bool_0;

		// Token: 0x0400C361 RID: 50017
		private bool bool_1;
	}
}
