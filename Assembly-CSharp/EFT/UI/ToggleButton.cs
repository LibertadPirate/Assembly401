using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F82 RID: 8066
	[UsedImplicitly]
	[ExecuteInEditMode]
	public class ToggleButton : UIElement, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
	{
		// Token: 0x17002996 RID: 10646
		// (get) Token: 0x0600F8A3 RID: 63651 RVA: 0x0021FCEE File Offset: 0x0021DEEE
		// (set) Token: 0x0600F8A4 RID: 63652 RVA: 0x0021FCF6 File Offset: 0x0021DEF6
		public bool IsOn
		{
			get
			{
				return this._isOn;
			}
			set
			{
				if (this._isOn == value)
				{
					return;
				}
				this._isOn = value;
				this.method_0(true);
			}
		}

		// Token: 0x17002997 RID: 10647
		// (get) Token: 0x0600F8A5 RID: 63653 RVA: 0x0021FD10 File Offset: 0x0021DF10
		// (set) Token: 0x0600F8A6 RID: 63654 RVA: 0x0021FD18 File Offset: 0x0021DF18
		public bool Interactable
		{
			get
			{
				return this.bool_0;
			}
			set
			{
				this.bool_0 = value;
				this.CanvasGroup_0.SetUnlockStatus(value, true);
			}
		}

		// Token: 0x17002998 RID: 10648
		// (get) Token: 0x0600F8A7 RID: 63655 RVA: 0x0021FD2E File Offset: 0x0021DF2E
		public CanvasGroup CanvasGroup_0
		{
			get
			{
				if (this.canvasGroup_0 != null)
				{
					return this.canvasGroup_0;
				}
				this.canvasGroup_0 = base.gameObject.GetOrAddComponent<CanvasGroup>();
				return this.canvasGroup_0;
			}
		}

		// Token: 0x0600F8A8 RID: 63656 RVA: 0x0021FD5C File Offset: 0x0021DF5C
		public void OnValidate()
		{
			this.method_0(false);
		}

		// Token: 0x0600F8A9 RID: 63657 RVA: 0x0021FD65 File Offset: 0x0021DF65
		public void OnEnable()
		{
			this.method_0(false);
		}

		// Token: 0x0600F8AA RID: 63658 RVA: 0x0021FD6E File Offset: 0x0021DF6E
		public void SetValueSilently(bool isOn)
		{
			this._isOn = isOn;
			this.method_0(false);
		}

		// Token: 0x0600F8AB RID: 63659 RVA: 0x005F115C File Offset: 0x005EF35C
		public void method_0(bool notify = false)
		{
			this._image.sprite = (this.IsOn ? this._offSprite : this._onSprite);
			this._labelOn.color = this._labelOn.color.SetAlpha((float)(this.IsOn ? 0 : 1));
			this._labelOff.color = this._labelOff.color.SetAlpha((float)(this.IsOn ? 1 : 0));
			this._labelOn.raycastTarget = !this.IsOn;
			this._labelOff.raycastTarget = this.IsOn;
			if (notify)
			{
				OnEventClass<bool> onToggle = this.OnToggle;
				if (onToggle == null)
				{
					return;
				}
				onToggle.Invoke(this._isOn);
			}
		}

		// Token: 0x0600F8AC RID: 63660 RVA: 0x0021FD7E File Offset: 0x0021DF7E
		public void OnPointerClick(PointerEventData eventData)
		{
			this.IsOn = !this.IsOn;
		}

		// Token: 0x0600F8AD RID: 63661 RVA: 0x0021FD8F File Offset: 0x0021DF8F
		public void OnPointerDown(PointerEventData eventData)
		{
		}

		// Token: 0x0600F8AE RID: 63662 RVA: 0x0021FD91 File Offset: 0x0021DF91
		public void OnPointerUp(PointerEventData eventData)
		{
		}

		// Token: 0x0400BE7F RID: 48767
		[SerializeField]
		private Image _image;

		// Token: 0x0400BE80 RID: 48768
		[SerializeField]
		private Sprite _onSprite;

		// Token: 0x0400BE81 RID: 48769
		[SerializeField]
		private Sprite _offSprite;

		// Token: 0x0400BE82 RID: 48770
		[SerializeField]
		private Graphic _labelOn;

		// Token: 0x0400BE83 RID: 48771
		[SerializeField]
		private Graphic _labelOff;

		// Token: 0x0400BE84 RID: 48772
		[SerializeField]
		private bool _isOn;

		// Token: 0x0400BE85 RID: 48773
		private CanvasGroup canvasGroup_0;

		// Token: 0x0400BE86 RID: 48774
		private bool bool_0;

		// Token: 0x0400BE87 RID: 48775
		[NonSerialized]
		public readonly OnEventClass<bool> OnToggle = new OnEventClass<bool>();
	}
}
