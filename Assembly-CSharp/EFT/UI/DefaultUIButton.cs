using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DAE RID: 7598
	[RequireComponent(typeof(TweenAnimatedButton))]
	public class DefaultUIButton : ButtonFeedback
	{
		// Token: 0x170027FA RID: 10234
		// (get) Token: 0x0600E89F RID: 59551 RVA: 0x002133EE File Offset: 0x002115EE
		public string HeaderText
		{
			get
			{
				return this._text;
			}
		}

		// Token: 0x170027FB RID: 10235
		// (get) Token: 0x0600E8A0 RID: 59552 RVA: 0x002133F6 File Offset: 0x002115F6
		public int HeaderSize
		{
			get
			{
				return this._fontSize;
			}
		}

		// Token: 0x170027FC RID: 10236
		// (get) Token: 0x0600E8A1 RID: 59553 RVA: 0x002133FE File Offset: 0x002115FE
		// (set) Token: 0x0600E8A2 RID: 59554 RVA: 0x00213406 File Offset: 0x00211606
		public override bool Interactable
		{
			get
			{
				return base.Interactable;
			}
			set
			{
				base.Interactable = value;
				this._button.Interactable = value;
			}
		}

		// Token: 0x0600E8A3 RID: 59555 RVA: 0x0021341B File Offset: 0x0021161B
		public void Awake()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			this.method_9();
			this._button.OnClick += this.method_11;
		}

		// Token: 0x0600E8A4 RID: 59556 RVA: 0x00213442 File Offset: 0x00211642
		public void OnEnable()
		{
			this.method_6();
			if (this.action_0 == null)
			{
				this.action_0 = LocaleManagerClass.LocaleManagerClass.AddLocaleUpdateListener(new Action(this.method_6));
			}
		}

		// Token: 0x0600E8A5 RID: 59557 RVA: 0x0021346E File Offset: 0x0021166E
		public void OnDisable()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
		}

		// Token: 0x0600E8A6 RID: 59558 RVA: 0x00213488 File Offset: 0x00211688
		public void SetRawText(string text, int fontSize)
		{
			this.method_1(text, fontSize, true);
		}

		// Token: 0x0600E8A7 RID: 59559 RVA: 0x00213493 File Offset: 0x00211693
		public void SetHeaderText(string text, int fontSize)
		{
			this.method_1(text, fontSize, string.IsNullOrEmpty(text));
		}

		// Token: 0x0600E8A8 RID: 59560 RVA: 0x002134A3 File Offset: 0x002116A3
		public void SetHeaderText(string text)
		{
			this.SetHeaderText(text, (int)this._headerLabel.fontSize);
		}

		// Token: 0x0600E8A9 RID: 59561 RVA: 0x002134B8 File Offset: 0x002116B8
		public void method_1(string text, int fontSize, bool rawText)
		{
			this._text = text;
			this._fontSize = fontSize;
			this._rawText = rawText;
			this.method_4();
			this.method_6();
		}

		// Token: 0x0600E8AA RID: 59562 RVA: 0x002134DB File Offset: 0x002116DB
		public void SetIcon(Sprite icon, Sprite iconIdle = null)
		{
			this._iconSprite = icon;
			this._iconIdleSprite = iconIdle;
			this.method_5();
		}

		// Token: 0x0600E8AB RID: 59563 RVA: 0x002134F1 File Offset: 0x002116F1
		public void method_2(string enabledTooltip, string disabledTooltip)
		{
			this._enabledTooltip = (enabledTooltip ?? string.Empty);
			this._disabledTooltip = (disabledTooltip ?? string.Empty);
			this.method_10(this);
		}

		// Token: 0x0600E8AC RID: 59564 RVA: 0x005B3730 File Offset: 0x005B1930
		public void method_3()
		{
			if (this._minWidth.Positive())
			{
				this._layoutElement = base.gameObject.GetOrAddComponent<LayoutElement>();
			}
			if (this._layoutElement == null)
			{
				return;
			}
			this._layoutElement.minWidth = this._minWidth;
			this.method_10(this._layoutElement);
			this.method_10(this);
		}

		// Token: 0x0600E8AD RID: 59565 RVA: 0x005B3790 File Offset: 0x005B1990
		public void method_4()
		{
			if (this._headerLabel != null)
			{
				this._headerLabel.fontSize = (float)this._fontSize;
				this.method_10(this._headerLabel);
			}
			if (this._sizeLabel != null)
			{
				this._sizeLabel.fontSize = (float)this._fontSize;
				this.method_10(this._sizeLabel);
			}
		}

		// Token: 0x0600E8AE RID: 59566 RVA: 0x005B37F8 File Offset: 0x005B19F8
		public void method_5()
		{
			if (this._iconContainer == null)
			{
				return;
			}
			if (this._iconImage != null)
			{
				this._iconImage.sprite = this._iconSprite;
			}
			this.method_10(this._iconImage);
			if (this._iconIdleImage != null)
			{
				this._iconIdleImage.sprite = this._iconIdleSprite;
			}
			this.method_10(this._iconIdleImage);
			this._iconContainer.SetActive(this._iconSprite != null || this._iconIdleSprite != null);
			this.method_7();
		}

		// Token: 0x0600E8AF RID: 59567 RVA: 0x005B3898 File Offset: 0x005B1A98
		public void method_6()
		{
			if (this._headerLabel == null)
			{
				return;
			}
			this._headerLabel.text = (this._rawText ? this._text : this._text.Localized(null)).ToUpper();
			this._headerLabel.SetAllDirty();
			this.method_10(this._headerLabel);
			this.method_7();
		}

		// Token: 0x0600E8B0 RID: 59568 RVA: 0x005B3900 File Offset: 0x005B1B00
		public void method_7()
		{
			if (this._sizeLabel == null)
			{
				return;
			}
			string text = (this._iconSprite != null || this._iconIdleSprite != null) ? "___" : string.Empty;
			this._sizeLabel.text = text + this._headerLabel.text + text;
			this._sizeLabel.SetAllDirty();
			this.method_10(this._sizeLabel);
		}

		// Token: 0x0600E8B1 RID: 59569 RVA: 0x0021351A File Offset: 0x0021171A
		public override void PointerEnterHandler()
		{
			base.PointerEnterHandler();
			UnityEvent onMouseOver = this.OnMouseOver;
			if (onMouseOver == null)
			{
				return;
			}
			onMouseOver.Invoke();
		}

		// Token: 0x0600E8B2 RID: 59570 RVA: 0x00213532 File Offset: 0x00211732
		public override void PointerExitHandler()
		{
			base.PointerExitHandler();
			UnityEvent onMouseOut = this.OnMouseOut;
			if (onMouseOut == null)
			{
				return;
			}
			onMouseOut.Invoke();
		}

		// Token: 0x0600E8B3 RID: 59571 RVA: 0x005B397C File Offset: 0x005B1B7C
		public void method_8()
		{
			if (!(this._headerLabel == null) && !(this._sizeLabel == null))
			{
				this._headerLabel.overflowMode = (this._useEllipsis ? TextOverflowModes.Ellipsis : TextOverflowModes.Masking);
				this.method_10(this._headerLabel);
				this._sizeLabel.overflowMode = this._headerLabel.overflowMode;
				this.method_10(this._sizeLabel);
				return;
			}
		}

		// Token: 0x0600E8B4 RID: 59572 RVA: 0x0021354A File Offset: 0x0021174A
		public void method_9()
		{
			this.method_5();
			this.method_4();
			this.method_6();
			this.method_8();
			this.method_3();
			this.method_2(this._enabledTooltip, this._disabledTooltip);
		}

		// Token: 0x0600E8B5 RID: 59573 RVA: 0x0021357C File Offset: 0x0021177C
		public void method_10(UnityEngine.Object unityObject)
		{
		}

		// Token: 0x0600E8B7 RID: 59575 RVA: 0x002135BA File Offset: 0x002117BA
		[CompilerGenerated]
		public void method_11()
		{
			UnityEvent onClick = this.OnClick;
			if (onClick == null)
			{
				return;
			}
			onClick.Invoke();
		}

		// Token: 0x0400B048 RID: 45128
		[SerializeField]
		private Sprite _iconSprite;

		// Token: 0x0400B049 RID: 45129
		[SerializeField]
		private Sprite _iconIdleSprite;

		// Token: 0x0400B04A RID: 45130
		[SerializeField]
		private string _text;

		// Token: 0x0400B04B RID: 45131
		[SerializeField]
		private int _fontSize = 24;

		// Token: 0x0400B04C RID: 45132
		[SerializeField]
		private float _minWidth = -1f;

		// Token: 0x0400B04D RID: 45133
		[SerializeField]
		private bool _useEllipsis;

		// Token: 0x0400B04E RID: 45134
		[SerializeField]
		private string _enabledTooltip;

		// Token: 0x0400B04F RID: 45135
		[SerializeField]
		private string _disabledTooltip;

		// Token: 0x0400B050 RID: 45136
		[SerializeField]
		private TextMeshProUGUI _headerLabel;

		// Token: 0x0400B051 RID: 45137
		[SerializeField]
		private TextMeshProUGUI _sizeLabel;

		// Token: 0x0400B052 RID: 45138
		[SerializeField]
		private Image _iconImage;

		// Token: 0x0400B053 RID: 45139
		[SerializeField]
		private Image _iconIdleImage;

		// Token: 0x0400B054 RID: 45140
		[SerializeField]
		private GameObject _iconContainer;

		// Token: 0x0400B055 RID: 45141
		[SerializeField]
		[HideInInspector]
		private TweenAnimatedButton _button;

		// Token: 0x0400B056 RID: 45142
		[SerializeField]
		[HideInInspector]
		private LayoutElement _layoutElement;

		// Token: 0x0400B057 RID: 45143
		[SerializeField]
		private bool _rawText;

		// Token: 0x0400B058 RID: 45144
		public readonly UnityEvent OnClick = new UnityEvent();

		// Token: 0x0400B059 RID: 45145
		public readonly UnityEvent OnMouseOver = new UnityEvent();

		// Token: 0x0400B05A RID: 45146
		public readonly UnityEvent OnMouseOut = new UnityEvent();

		// Token: 0x0400B05B RID: 45147
		private Action action_0;
	}
}
