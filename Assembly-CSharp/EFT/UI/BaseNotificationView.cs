using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EFT.Communications;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E65 RID: 7781
	public class BaseNotificationView : UIElement, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x140003E6 RID: 998
		// (add) Token: 0x0600EFEF RID: 61423 RVA: 0x005D18EC File Offset: 0x005CFAEC
		// (remove) Token: 0x0600EFF0 RID: 61424 RVA: 0x005D1924 File Offset: 0x005CFB24
		public event Action<NotificationAbstractClass, BaseNotificationView> OnHideComplete;

		// Token: 0x170028DF RID: 10463
		// (get) Token: 0x0600EFF1 RID: 61425 RVA: 0x00218E6C File Offset: 0x0021706C
		// (set) Token: 0x0600EFF2 RID: 61426 RVA: 0x00218E74 File Offset: 0x00217074
		public bool IsHiding { get; set; }

		// Token: 0x170028E0 RID: 10464
		// (get) Token: 0x0600EFF3 RID: 61427 RVA: 0x00218E7D File Offset: 0x0021707D
		public virtual bool ReturnToPool
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600EFF4 RID: 61428 RVA: 0x005D195C File Offset: 0x005CFB5C
		public void Init(NotificationAbstractClass notification)
		{
			this._notification = notification;
			this._icon.sprite = EFTHardSettings.Instance.StaticIcons.NotificationSprites[notification.Icon];
			this._text.color = (this._notification.TextColor ?? this._defaultTextColor);
			this._text.text = this._notification.Description;
			this._layout.DOKill(false);
			this._layout.preferredHeight = -1f;
			LayoutRebuilder.ForceRebuildLayoutImmediate(this._container);
			this._layout.preferredHeight = 0f;
			this._height = base.RectTransform.rect.height;
			this._background.color = (this._notification.BackgroundColor ?? this._defaultBackgroundColor);
			this._canvasGroup.interactable = true;
			float value = 1f;
			ENotificationDurationType duration = this._notification.Duration;
			if (duration != ENotificationDurationType.Long)
			{
				if (duration == ENotificationDurationType.Infinite)
				{
					this._animator.SetBool(BaseNotificationView._autoComplete, false);
				}
			}
			else
			{
				value = 0.5f;
			}
			this._animator.SetFloat(BaseNotificationView._speed, value);
			this.UI.Dispose();
			GClass2557 gclass = this._notification as GClass2557;
			if (gclass != null)
			{
				this.UI.AddDisposable(gclass.OnRemove.Subscribe(delegate
				{
					this.HideNotification(false);
				}));
			}
			this.StartAnimation();
		}

		// Token: 0x0600EFF5 RID: 61429 RVA: 0x00218E80 File Offset: 0x00217080
		[UsedImplicitly]
		public void OnAnimationDone()
		{
			this.StopAnimation();
		}

		// Token: 0x0600EFF6 RID: 61430 RVA: 0x00218E88 File Offset: 0x00217088
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			this.HideNotification(eventData.button == PointerEventData.InputButton.Left);
		}

		// Token: 0x0600EFF7 RID: 61431 RVA: 0x00218E99 File Offset: 0x00217099
		public bool HasSameNotification(NotificationAbstractClass other)
		{
			return this._notification.Equals(other);
		}

		// Token: 0x0600EFF8 RID: 61432 RVA: 0x00218EA7 File Offset: 0x002170A7
		[UsedImplicitly]
		public void OnDisable()
		{
			this._notification = null;
		}

		// Token: 0x0600EFF9 RID: 61433 RVA: 0x005D1AF4 File Offset: 0x005CFCF4
		public void StartAnimation()
		{
			this.IsHiding = false;
			this._animator.enabled = true;
			if (this._layout.preferredHeight < 0f)
			{
				this._layout.preferredHeight = 0f;
			}
			this._layout.DOKill(false);
			this._layout.DOPreferredSize(new Vector2(-1f, this._height), 0.3f, false);
		}

		// Token: 0x0600EFFA RID: 61434 RVA: 0x005D1B68 File Offset: 0x005CFD68
		public void StopAnimation()
		{
			this.IsHiding = true;
			this._canvasGroup.interactable = false;
			this._canvasGroup.blocksRaycasts = false;
			this._layout.DOKill(false);
			this._layout.DOPreferredSize(new Vector2(-1f, 0f), 0.3f, false).OnComplete(delegate
			{
				this._animator.enabled = false;
				Action<NotificationAbstractClass, BaseNotificationView> onHideComplete = this.OnHideComplete;
				if (onHideComplete == null)
				{
					return;
				}
				onHideComplete(this._notification, this);
			});
		}

		// Token: 0x0600EFFB RID: 61435 RVA: 0x005D1BD4 File Offset: 0x005CFDD4
		public void HideNotification(bool invokeCallback)
		{
			this.IsHiding = true;
			this._canvasGroup.interactable = false;
			this._canvasGroup.blocksRaycasts = false;
			GClass2557 gclass = this._notification as GClass2557;
			if (gclass != null)
			{
				this.UI.Dispose();
				if (invokeCallback)
				{
					gclass.OnClick();
				}
			}
			if (this._animator.enabled)
			{
				this._animator.SetTrigger(BaseNotificationView._forcedComplete);
				return;
			}
			this.StopAnimation();
		}

		// Token: 0x0400B6CC RID: 46796
		private const float ANIMATION_PREPARE_TIME = 0.3f;

		// Token: 0x0400B6CD RID: 46797
		private static readonly int _speed = Animator.StringToHash("Speed");

		// Token: 0x0400B6CE RID: 46798
		private static readonly int _autoComplete = Animator.StringToHash("AutoComplete");

		// Token: 0x0400B6CF RID: 46799
		private static readonly int _forcedComplete = Animator.StringToHash("ForcedComplete");

		// Token: 0x0400B6D0 RID: 46800
		[SerializeField]
		private Image _icon;

		// Token: 0x0400B6D1 RID: 46801
		[SerializeField]
		private TMP_Text _text;

		// Token: 0x0400B6D2 RID: 46802
		[SerializeField]
		private LayoutElement _layout;

		// Token: 0x0400B6D3 RID: 46803
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400B6D4 RID: 46804
		[SerializeField]
		private RectTransform _container;

		// Token: 0x0400B6D5 RID: 46805
		[SerializeField]
		private Image _background;

		// Token: 0x0400B6D6 RID: 46806
		[FormerlySerializedAs("_defaultColor")]
		[SerializeField]
		private Color _defaultTextColor;

		// Token: 0x0400B6D7 RID: 46807
		[SerializeField]
		private Color _defaultBackgroundColor = new Color32(0, 0, 0, 200);

		// Token: 0x0400B6D8 RID: 46808
		[SerializeField]
		private Animator _animator;

		// Token: 0x0400B6DB RID: 46811
		private NotificationAbstractClass _notification;

		// Token: 0x0400B6DC RID: 46812
		private float _height;
	}
}
