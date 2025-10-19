using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002011 RID: 8209
	public class SlotViewHeader : ButtonFeedback
	{
		// Token: 0x1400043E RID: 1086
		// (add) Token: 0x0600FEB1 RID: 65201 RVA: 0x00608714 File Offset: 0x00606914
		// (remove) Token: 0x0600FEB2 RID: 65202 RVA: 0x0060874C File Offset: 0x0060694C
		public event Action<bool> OnSelected
		{
			[CompilerGenerated]
			add
			{
				Action<bool> action = this.action_0;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool> action = this.action_0;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002A49 RID: 10825
		// (get) Token: 0x0600FEB3 RID: 65203 RVA: 0x0022464D File Offset: 0x0022284D
		// (set) Token: 0x0600FEB4 RID: 65204 RVA: 0x00224658 File Offset: 0x00222858
		public override bool Interactable
		{
			get
			{
				return !this._unavailable;
			}
			set
			{
				this._unavailable = !value;
			}
		}

		// Token: 0x0600FEB5 RID: 65205 RVA: 0x00608784 File Offset: 0x00606984
		public void Show(Slot slot, bool canBeSelected)
		{
			if (this._headerText != null)
			{
				this._headerText.text = slot.ID.Localized(null).ToUpper();
			}
			this.Interactable = canBeSelected;
			this.method_1(false);
			this._arrow.gameObject.SetActive(this.Interactable);
		}

		// Token: 0x0600FEB6 RID: 65206 RVA: 0x006087E0 File Offset: 0x006069E0
		public void SetSelected(bool selected, bool sendCallback = true)
		{
			this.bool_0 = selected;
			this._arrow.transform.localScale = (selected ? (-Vector3.one) : Vector3.one);
			this.method_1(this.bool_0);
			if (sendCallback)
			{
				Action<bool> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(selected);
			}
		}

		// Token: 0x0600FEB7 RID: 65207 RVA: 0x00608838 File Offset: 0x00606A38
		public void method_1(bool selected)
		{
			this._headerText.color = (selected ? this._selectedColor : this._idleColor);
			this._arrow.sprite = (selected ? this._arrowSelected : this._arrowIdle);
			this._backgroundSelected.SetActive(selected);
			this._backgroundIdle.SetActive(!selected);
		}

		// Token: 0x0600FEB8 RID: 65208 RVA: 0x00224664 File Offset: 0x00222864
		public override void PointerEnterHandler()
		{
			base.PointerEnterHandler();
			if (!this.Interactable)
			{
				return;
			}
			this.method_1(true);
		}

		// Token: 0x0600FEB9 RID: 65209 RVA: 0x0022467C File Offset: 0x0022287C
		public override void PointerExitHandler()
		{
			base.PointerExitHandler();
			if (!this.Interactable)
			{
				return;
			}
			this.method_1(this.bool_0);
		}

		// Token: 0x0600FEBA RID: 65210 RVA: 0x00224699 File Offset: 0x00222899
		public override void OnPointerClick(PointerEventData eventData)
		{
			base.OnPointerClick(eventData);
			if (!this.Interactable)
			{
				return;
			}
			this.SetSelected(!this.bool_0, true);
		}

		// Token: 0x0400C399 RID: 50073
		[CompilerGenerated]
		private Action<bool> action_0;

		// Token: 0x0400C39A RID: 50074
		[SerializeField]
		private Image _arrow;

		// Token: 0x0400C39B RID: 50075
		[SerializeField]
		private GameObject _backgroundSelected;

		// Token: 0x0400C39C RID: 50076
		[SerializeField]
		private GameObject _backgroundIdle;

		// Token: 0x0400C39D RID: 50077
		[SerializeField]
		private Sprite _arrowSelected;

		// Token: 0x0400C39E RID: 50078
		[SerializeField]
		private Sprite _arrowIdle;

		// Token: 0x0400C39F RID: 50079
		[SerializeField]
		private TextMeshProUGUI _headerText;

		// Token: 0x0400C3A0 RID: 50080
		[SerializeField]
		private Color _idleColor;

		// Token: 0x0400C3A1 RID: 50081
		[SerializeField]
		private Color _selectedColor;

		// Token: 0x0400C3A2 RID: 50082
		private bool bool_0;
	}
}
