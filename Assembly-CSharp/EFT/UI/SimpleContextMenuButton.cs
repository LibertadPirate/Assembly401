using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DE0 RID: 7648
	public class SimpleContextMenuButton : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x17002823 RID: 10275
		// (get) Token: 0x0600EA59 RID: 59993 RVA: 0x002148CC File Offset: 0x00212ACC
		public bool SingleInstance
		{
			get
			{
				return this._singleInstanceParent != null;
			}
		}

		// Token: 0x17002824 RID: 10276
		// (get) Token: 0x0600EA5A RID: 59994 RVA: 0x002148DA File Offset: 0x00212ADA
		public override Transform Transform
		{
			get
			{
				if (!this.SingleInstance)
				{
					return base.Transform;
				}
				return this._singleInstanceParent;
			}
		}

		// Token: 0x17002825 RID: 10277
		// (get) Token: 0x0600EA5B RID: 59995 RVA: 0x002148F1 File Offset: 0x00212AF1
		// (set) Token: 0x0600EA5C RID: 59996 RVA: 0x002148F9 File Offset: 0x00212AF9
		public bool Blocked
		{
			get
			{
				return this.bool_2;
			}
			set
			{
				this.bool_2 = value;
				this._backgroundImage.color = ((this.bool_2 || this.bool_3) ? this._selectedBackgroundColor : this._defaultBackgroundColor);
			}
		}

		// Token: 0x0600EA5D RID: 59997 RVA: 0x005B9538 File Offset: 0x005B7738
		public virtual void Show(string caption, string imageText, Sprite sprite, Action onClicked, Action onHover, bool subMenu = false, bool hideIcon = false)
		{
			this.bool_4 = true;
			this.action_0 = onClicked;
			this.action_1 = onHover;
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			this.bool_0 = (this.action_0 == null && this.action_1 == null);
			this.bool_2 = false;
			this.bool_3 = false;
			if (this._backgroundSprite != null)
			{
				this._backgroundImage.sprite = this._backgroundSprite;
			}
			this._backgroundImage.color = this._defaultBackgroundColor;
			this._canvasGroup.interactable = !this.bool_0;
			this._canvasGroup.blocksRaycasts = !this.bool_0;
			if (this._subMenuArrow != null)
			{
				this._subMenuArrow.enabled = subMenu;
			}
			base.ShowGameObject();
			if (this._singleInstanceParent != null)
			{
				this._singleInstanceParent.gameObject.SetActive(true);
			}
			this.UI.SubscribeEvent(this._button.onClick, new UnityAction(this.method_0));
		}

		// Token: 0x0600EA5E RID: 59998 RVA: 0x005B9650 File Offset: 0x005B7850
		public void SetButtonInteraction(IResult interactionState)
		{
			if (this.bool_0)
			{
				return;
			}
			bool succeed = interactionState.Succeed;
			string error = interactionState.Error;
			bool flag = !string.IsNullOrEmpty(error);
			this.bool_1 = (!succeed && flag && this.simpleTooltip_0 != null);
			this.string_0 = (flag ? error.Localized(null) : string.Empty);
			this._canvasGroup.SetUnlockStatus(succeed, false);
		}

		// Token: 0x0600EA5F RID: 59999 RVA: 0x005B96C0 File Offset: 0x005B78C0
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			if (!this.bool_4)
			{
				return;
			}
			this.bool_3 = true;
			if (!this.Blocked)
			{
				this._backgroundImage.color = this._selectedBackgroundColor;
			}
			if (this.bool_1)
			{
				this.simpleTooltip_0.Show(this.string_0, null, 0f, null);
			}
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600EA60 RID: 60000 RVA: 0x0021492B File Offset: 0x00212B2B
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			if (!this.bool_4)
			{
				return;
			}
			this.bool_3 = false;
			if (!this.Blocked)
			{
				this._backgroundImage.color = this._defaultBackgroundColor;
			}
			if (this.bool_1)
			{
				this.simpleTooltip_0.Close();
			}
		}

		// Token: 0x0600EA61 RID: 60001 RVA: 0x005B9738 File Offset: 0x005B7938
		public override void Close()
		{
			this.bool_4 = false;
			if (this.bool_1)
			{
				this.simpleTooltip_0.Close();
			}
			if (this._singleInstanceParent != null)
			{
				this._singleInstanceParent.gameObject.SetActive(false);
			}
			base.Close();
		}

		// Token: 0x0600EA63 RID: 60003 RVA: 0x00214971 File Offset: 0x00212B71
		[CompilerGenerated]
		public void method_0()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400B1D2 RID: 45522
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400B1D3 RID: 45523
		[SerializeField]
		private Button _button;

		// Token: 0x0400B1D4 RID: 45524
		[SerializeField]
		private Image _backgroundImage;

		// Token: 0x0400B1D5 RID: 45525
		[SerializeField]
		private Sprite _backgroundSprite;

		// Token: 0x0400B1D6 RID: 45526
		[SerializeField]
		private Color _defaultBackgroundColor;

		// Token: 0x0400B1D7 RID: 45527
		[SerializeField]
		private Color _selectedBackgroundColor;

		// Token: 0x0400B1D8 RID: 45528
		[SerializeField]
		private Image _subMenuArrow;

		// Token: 0x0400B1D9 RID: 45529
		[SerializeField]
		[CanBeNull]
		private RectTransform _singleInstanceParent;

		// Token: 0x0400B1DA RID: 45530
		private Action action_0;

		// Token: 0x0400B1DB RID: 45531
		private Action action_1;

		// Token: 0x0400B1DC RID: 45532
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400B1DD RID: 45533
		private bool bool_0;

		// Token: 0x0400B1DE RID: 45534
		private bool bool_1;

		// Token: 0x0400B1DF RID: 45535
		private string string_0;

		// Token: 0x0400B1E0 RID: 45536
		private bool bool_2;

		// Token: 0x0400B1E1 RID: 45537
		private bool bool_3;

		// Token: 0x0400B1E2 RID: 45538
		private bool bool_4;
	}
}
