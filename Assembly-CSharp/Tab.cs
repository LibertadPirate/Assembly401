using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.UI;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x0200081D RID: 2077
public class Tab : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	// Token: 0x140000E2 RID: 226
	// (add) Token: 0x060043AD RID: 17325 RVA: 0x0037A0D4 File Offset: 0x003782D4
	// (remove) Token: 0x060043AE RID: 17326 RVA: 0x0037A10C File Offset: 0x0037830C
	public event Action<Tab, bool> OnSelectionChanged
	{
		[CompilerGenerated]
		add
		{
			Action<Tab, bool> action = this.action_0;
			Action<Tab, bool> action2;
			do
			{
				action2 = action;
				Action<Tab, bool> value2 = (Action<Tab, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Tab, bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Tab, bool> action = this.action_0;
			Action<Tab, bool> action2;
			do
			{
				action2 = action;
				Action<Tab, bool> value2 = (Action<Tab, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Tab, bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000A6A RID: 2666
	// (get) Token: 0x060043AF RID: 17327 RVA: 0x001A4A3C File Offset: 0x001A2C3C
	public virtual bool CanHandlePointerClick
	{
		get
		{
			return !this.bool_0 && this.Interactable;
		}
	}

	// Token: 0x060043B0 RID: 17328 RVA: 0x001A4A4E File Offset: 0x001A2C4E
	public void Awake()
	{
		this.OnAwake();
	}

	// Token: 0x060043B1 RID: 17329 RVA: 0x001A4A56 File Offset: 0x001A2C56
	public virtual void OnAwake()
	{
		if (this._targetImage != null)
		{
			this._normalSprite = this._targetImage.sprite;
		}
		this.LocalizedText = base.GetComponent<LocalizedText>();
	}

	// Token: 0x060043B2 RID: 17330 RVA: 0x001A4A83 File Offset: 0x001A2C83
	public virtual void Init(GInterface486 controller)
	{
		this.Controller = controller;
	}

	// Token: 0x060043B3 RID: 17331 RVA: 0x001A4A8C File Offset: 0x001A2C8C
	public void OnPointerClick([NotNull] PointerEventData eventData)
	{
		if (!this.CanHandlePointerClick)
		{
			return;
		}
		this.HandlePointerClick(this.bool_0 || this._uiSelected);
	}

	// Token: 0x060043B4 RID: 17332 RVA: 0x001A4AAE File Offset: 0x001A2CAE
	public virtual void HandlePointerClick(bool isSelectedNow)
	{
		Action<Tab, bool> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(this, !isSelectedNow);
	}

	// Token: 0x060043B5 RID: 17333 RVA: 0x001A4AC5 File Offset: 0x001A2CC5
	public virtual void Select(bool sendCallback = true, bool uiOnly = false)
	{
		this.UpdateVisual(true, uiOnly);
		if (sendCallback)
		{
			GInterface486 controller = this.Controller;
			if (controller == null)
			{
				return;
			}
			controller.Show();
		}
	}

	// Token: 0x060043B6 RID: 17334 RVA: 0x0037A144 File Offset: 0x00378344
	public virtual Task<bool> Deselect()
	{
		Tab.Struct141 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.tab_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Tab.Struct141>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060043B7 RID: 17335 RVA: 0x001A4AE2 File Offset: 0x001A2CE2
	public virtual void UpdateVisual(bool selected, bool uiOnly = false)
	{
		if (!uiOnly)
		{
			this.bool_0 = selected;
		}
		this._uiSelected = selected;
		this.method_0();
	}

	// Token: 0x060043B8 RID: 17336 RVA: 0x0037A188 File Offset: 0x00378388
	public virtual void vmethod_0(bool active)
	{
		if (this._targetImage != null)
		{
			this._targetImage.ChangeImageAlpha(active ? 1f : 0.15f);
		}
		this.Interactable = active;
		if (this._canvasGroup != null)
		{
			this._canvasGroup.SetUnlockStatus(active, true);
		}
	}

	// Token: 0x060043B9 RID: 17337 RVA: 0x0037A1E0 File Offset: 0x003783E0
	public void method_0()
	{
		this._normalVersion.gameObject.SetActive(!this.bool_0 && !this._uiSelected);
		this._selectedVersion.gameObject.SetActive(this.bool_0 || this._uiSelected);
	}

	// Token: 0x060043BA RID: 17338 RVA: 0x001A4AFB File Offset: 0x001A2CFB
	public virtual void OnPointerEnter([NotNull] PointerEventData eventData)
	{
		this.Hover(true);
	}

	// Token: 0x060043BB RID: 17339 RVA: 0x001A4B04 File Offset: 0x001A2D04
	public virtual void OnPointerExit([NotNull] PointerEventData eventData)
	{
		this.Hover(false);
	}

	// Token: 0x060043BC RID: 17340 RVA: 0x0037A234 File Offset: 0x00378434
	public virtual void Hover(bool isHovered)
	{
		if (!this.Interactable)
		{
			return;
		}
		if (this._targetImage != null)
		{
			this._targetImage.sprite = (isHovered ? this._hoverSprite : this._normalSprite);
		}
		if (this._hoverGraphic != null)
		{
			this._hoverGraphic.SetActive(isHovered);
		}
		if (this._idleGraphic != null)
		{
			this._idleGraphic.SetActive(!isHovered);
		}
	}

	// Token: 0x0400379F RID: 14239
	[CompilerGenerated]
	private Action<Tab, bool> action_0;

	// Token: 0x040037A0 RID: 14240
	[SerializeField]
	protected GameObject _normalVersion;

	// Token: 0x040037A1 RID: 14241
	[SerializeField]
	protected GameObject _selectedVersion;

	// Token: 0x040037A2 RID: 14242
	[SerializeField]
	protected CanvasGroup _canvasGroup;

	// Token: 0x040037A3 RID: 14243
	[SerializeField]
	protected Image _targetImage;

	// Token: 0x040037A4 RID: 14244
	[SerializeField]
	protected Sprite _hoverSprite;

	// Token: 0x040037A5 RID: 14245
	[SerializeField]
	protected GameObject _hoverGraphic;

	// Token: 0x040037A6 RID: 14246
	[SerializeField]
	protected GameObject _idleGraphic;

	// Token: 0x040037A7 RID: 14247
	public LocalizedText LocalizedText;

	// Token: 0x040037A8 RID: 14248
	public bool Interactable = true;

	// Token: 0x040037A9 RID: 14249
	protected Sprite _normalSprite;

	// Token: 0x040037AA RID: 14250
	private bool bool_0;

	// Token: 0x040037AB RID: 14251
	protected bool _uiSelected;

	// Token: 0x040037AC RID: 14252
	protected GInterface486 Controller;
}
