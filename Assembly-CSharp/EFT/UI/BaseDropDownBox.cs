using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F2A RID: 7978
	public abstract class BaseDropDownBox : InteractableElement, IPointerExitHandler, IEventSystemHandler, IPointerEnterHandler
	{
		// Token: 0x17002944 RID: 10564
		// (get) Token: 0x0600F5DF RID: 62943 RVA: 0x0021DA5A File Offset: 0x0021BC5A
		public GInterface152<int> OnValueChanged
		{
			get
			{
				return this.gclass1626_0;
			}
		}

		// Token: 0x17002945 RID: 10565
		// (get) Token: 0x0600F5E0 RID: 62944 RVA: 0x0021DA62 File Offset: 0x0021BC62
		public GInterface152<int> OnDropdownClosed
		{
			get
			{
				return this.gclass1626_1;
			}
		}

		// Token: 0x17002946 RID: 10566
		// (get) Token: 0x0600F5E1 RID: 62945 RVA: 0x0021DA6A File Offset: 0x0021BC6A
		// (set) Token: 0x0600F5E2 RID: 62946 RVA: 0x0021DA72 File Offset: 0x0021BC72
		public int CurrentIndex { get; set; }

		// Token: 0x17002947 RID: 10567
		// (get) Token: 0x0600F5E3 RID: 62947 RVA: 0x0021DA7B File Offset: 0x0021BC7B
		public bool CurrentState
		{
			get
			{
				return this.bool_0;
			}
		}

		// Token: 0x17002948 RID: 10568
		// (get) Token: 0x0600F5E4 RID: 62948 RVA: 0x0021DA83 File Offset: 0x0021BC83
		public RectTransform ElementsContainer
		{
			get
			{
				return this._elementsContainer;
			}
		}

		// Token: 0x17002949 RID: 10569
		// (get) Token: 0x0600F5E5 RID: 62949 RVA: 0x0021DA8B File Offset: 0x0021BC8B
		// (set) Token: 0x0600F5E6 RID: 62950 RVA: 0x0021DA93 File Offset: 0x0021BC93
		public override bool Interactable
		{
			get
			{
				return base.Interactable;
			}
			set
			{
				base.Interactable = value;
				this.HoverDropDownEventHandler(false);
				if (!value)
				{
					this.ToggleMenu(false);
				}
			}
		}

		// Token: 0x1700294A RID: 10570
		// (get) Token: 0x0600F5E7 RID: 62951 RVA: 0x0021DAAD File Offset: 0x0021BCAD
		public RectTransform OpenPanel
		{
			get
			{
				return this._openPanel;
			}
		}

		// Token: 0x0600F5E8 RID: 62952 RVA: 0x0021DAB5 File Offset: 0x0021BCB5
		[UsedImplicitly]
		public void Awake()
		{
			if (!this.bool_2)
			{
				this.Init();
			}
		}

		// Token: 0x0600F5E9 RID: 62953 RVA: 0x005E9CA0 File Offset: 0x005E7EA0
		public virtual void Init()
		{
			HoverTrigger hoverTrigger = this._openPanel.gameObject.AddComponent<HoverTrigger>();
			hoverTrigger.OnHoverStart += this.method_2;
			hoverTrigger.OnHoverEnd += this.method_3;
			this._openPanel.gameObject.SetActive(false);
			this.vector2_0 = this._openPanel.anchoredPosition;
			this.method_1();
			this.bool_2 = true;
		}

		// Token: 0x0600F5EA RID: 62954 RVA: 0x0021DAC5 File Offset: 0x0021BCC5
		public void Show(Func<IEnumerable<string>> values, Func<int, bool> validator = null)
		{
			BaseDropDownBox.Class3133 @class = new BaseDropDownBox.Class3133();
			@class.baseDropDownBox_0 = this;
			@class.values = values;
			@class.validator = validator;
			@class.method_0();
		}

		// Token: 0x0600F5EB RID: 62955 RVA: 0x005E9D10 File Offset: 0x005E7F10
		public virtual void Show(IEnumerable<string> values, Func<int, bool> validator = null)
		{
			this.UI.Dispose();
			if (!this.bool_2)
			{
				this.Init();
			}
			this.func_2 = validator;
			this.list_0.Clear();
			foreach (string label in values)
			{
				this.list_0.Add(new BaseDropDownBox.Struct1160
				{
					Label = label,
					Enabled = true
				});
			}
		}

		// Token: 0x0600F5EC RID: 62956 RVA: 0x005E9DA4 File Offset: 0x005E7FA4
		public void ToggleMenu(bool state)
		{
			if (!(this == null))
			{
				if (this.bool_0 != state)
				{
					this.bool_0 = state;
					this.SetPanelState(state);
					if (state && this.Interactable)
					{
						if (Singleton<GUISounds>.Instantiated)
						{
							Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuDropdown);
						}
						for (int i = 0; i < this.list_0.Count; i++)
						{
							BaseDropDownBox.Class3134 @class = new BaseDropDownBox.Class3134();
							@class.baseDropDownBox_0 = this;
							Button button = UnityEngine.Object.Instantiate<Button>(this._elementTemplate, this._elementsContainer, false);
							HoverTooltipArea component = button.GetComponent<HoverTooltipArea>();
							bool flag;
							if (this.list_0[i].Enabled)
							{
								Func<int, bool> func = this.func_2;
								flag = (func == null || func(i));
							}
							else
							{
								flag = false;
							}
							bool flag2 = flag;
							if (component != null)
							{
								component.SetUnlockStatus(flag2);
							}
							TextMeshProUGUI textMeshProUGUI = button.GetComponentsInChildren<TextMeshProUGUI>(true)[0];
							textMeshProUGUI.text = this.list_0[i].Label;
							CanvasGroup canvasGroup = textMeshProUGUI.gameObject.GetComponent<CanvasGroup>();
							if (!flag2 && canvasGroup == null)
							{
								canvasGroup = textMeshProUGUI.gameObject.AddComponent<CanvasGroup>();
							}
							if (canvasGroup != null)
							{
								canvasGroup.alpha = (flag2 ? 1f : 0.5f);
							}
							button.interactable = flag2;
							button.gameObject.SetActive(true);
							if (flag2)
							{
								@class.index = i;
								button.onClick.AddListener(new UnityAction(@class.method_0));
							}
						}
						return;
					}
					this._openPanel.anchoredPosition = this.vector2_0;
					this.method_1();
					OnEventClass<int> onEventClass = this.gclass1626_1;
					if (onEventClass == null)
					{
						return;
					}
					onEventClass.Invoke(this.CurrentIndex);
					return;
				}
			}
		}

		// Token: 0x0600F5ED RID: 62957 RVA: 0x005E9F50 File Offset: 0x005E8150
		public void method_1()
		{
			for (int i = this._elementsContainer.childCount - 1; i >= 0; i--)
			{
				UnityEngine.Object.Destroy(this._elementsContainer.GetChild(i).gameObject);
			}
		}

		// Token: 0x0600F5EE RID: 62958 RVA: 0x005E9F8C File Offset: 0x005E818C
		public void UpdateValue(int value, bool sendCallback = true, int? min = null, int? max = null)
		{
			if (this.list_0 != null && this.list_0.Count != 0)
			{
				if (sendCallback)
				{
					Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuDropdownSelect);
				}
				value = ((min == null || max == null) ? Mathf.Clamp(value, 0, this.list_0.Count - 1) : Mathf.Clamp(value, min.Value, max.Value));
				this.CurrentIndex = value;
				this.SetTextInternal(this.list_0[this.CurrentIndex].Label);
				if (sendCallback)
				{
					this.gclass1626_0.Invoke(value);
				}
				return;
			}
		}

		// Token: 0x0600F5EF RID: 62959 RVA: 0x0021DAE6 File Offset: 0x0021BCE6
		[UsedImplicitly]
		public virtual void Update()
		{
			if ((Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2)) && !this.bool_1 && this.bool_0)
			{
				this.ToggleMenu(false);
			}
		}

		// Token: 0x0600F5F0 RID: 62960 RVA: 0x0021DB17 File Offset: 0x0021BD17
		public virtual void HoverDropDownEventHandler(bool value)
		{
			this.bool_1 = value;
		}

		// Token: 0x0600F5F1 RID: 62961 RVA: 0x0021DB20 File Offset: 0x0021BD20
		public void SetState(bool open)
		{
			if (!this.Interactable)
			{
				return;
			}
			this.ToggleMenu(open);
		}

		// Token: 0x0600F5F2 RID: 62962 RVA: 0x0021DB32 File Offset: 0x0021BD32
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			if (this.Interactable)
			{
				this.HoverDropDownEventHandler(true);
			}
		}

		// Token: 0x0600F5F3 RID: 62963 RVA: 0x0021DB43 File Offset: 0x0021BD43
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this.HoverDropDownEventHandler(false);
		}

		// Token: 0x0600F5F4 RID: 62964 RVA: 0x0021DB4C File Offset: 0x0021BD4C
		public void SetLabelText(string text)
		{
			this.SetTextInternal(text);
		}

		// Token: 0x0600F5F5 RID: 62965 RVA: 0x0021DB55 File Offset: 0x0021BD55
		public override void Close()
		{
			this.ToggleMenu(false);
			this.UI.Dispose();
		}

		// Token: 0x0600F5F6 RID: 62966
		public abstract void SetPanelState(bool open);

		// Token: 0x0600F5F7 RID: 62967
		public abstract void SetTextInternal(string text);

		// Token: 0x0600F5F8 RID: 62968 RVA: 0x0021DB69 File Offset: 0x0021BD69
		public BaseDropDownBox()
		{
		}

		// Token: 0x0600F5F9 RID: 62969 RVA: 0x0021DB92 File Offset: 0x0021BD92
		[CompilerGenerated]
		public void method_2(PointerEventData arg)
		{
			this.HoverDropDownEventHandler(true);
		}

		// Token: 0x0600F5FA RID: 62970 RVA: 0x0021DB9B File Offset: 0x0021BD9B
		[CompilerGenerated]
		public void method_3(PointerEventData arg)
		{
			this.HoverDropDownEventHandler(false);
		}

		// Token: 0x0400BCBB RID: 48315
		[SerializeField]
		private RectTransform _openPanel;

		// Token: 0x0400BCBC RID: 48316
		[SerializeField]
		private RectTransform _elementsContainer;

		// Token: 0x0400BCBD RID: 48317
		[SerializeField]
		private Button _elementTemplate;

		// Token: 0x0400BCBE RID: 48318
		private readonly OnEventClass<int> gclass1626_0 = new OnEventClass<int>();

		// Token: 0x0400BCBF RID: 48319
		private readonly OnEventClass<int> gclass1626_1 = new OnEventClass<int>();

		// Token: 0x0400BCC0 RID: 48320
		private Vector2 vector2_0;

		// Token: 0x0400BCC1 RID: 48321
		private bool bool_0;

		// Token: 0x0400BCC2 RID: 48322
		private bool bool_1;

		// Token: 0x0400BCC3 RID: 48323
		private readonly List<BaseDropDownBox.Struct1160> list_0 = new List<BaseDropDownBox.Struct1160>();

		// Token: 0x0400BCC4 RID: 48324
		private bool bool_2;

		// Token: 0x0400BCC5 RID: 48325
		private Func<int, bool> func_2;

		// Token: 0x0400BCC6 RID: 48326
		[CompilerGenerated]
		private int int_0;

		// Token: 0x02003642 RID: 13890
		public struct Struct1160
		{
			// Token: 0x04011CBE RID: 72894
			public string Label;

			// Token: 0x04011CBF RID: 72895
			public bool Enabled;
		}

		// Token: 0x02003643 RID: 13891
		[CompilerGenerated]
		public class Class3133
		{
			// Token: 0x060150D8 RID: 86232 RVA: 0x007094A8 File Offset: 0x007076A8
			public void method_0()
			{
				this.baseDropDownBox_0.method_1();
				this.baseDropDownBox_0.Show(this.values(), this.validator);
				this.baseDropDownBox_0.UI.AddDisposable(LocaleManagerClass.LocaleManagerClass.AddLocaleUpdateListener(new Action(this.method_0)));
				this.baseDropDownBox_0.SetTextInternal(this.baseDropDownBox_0.list_0[this.baseDropDownBox_0.CurrentIndex].Label);
			}

			// Token: 0x04011CC0 RID: 72896
			public BaseDropDownBox baseDropDownBox_0;

			// Token: 0x04011CC1 RID: 72897
			public Func<IEnumerable<string>> values;

			// Token: 0x04011CC2 RID: 72898
			public Func<int, bool> validator;
		}

		// Token: 0x02003644 RID: 13892
		[CompilerGenerated]
		public class Class3134
		{
			// Token: 0x060150DA RID: 86234 RVA: 0x00709530 File Offset: 0x00707730
			public void method_0()
			{
				this.baseDropDownBox_0.UpdateValue(this.index, true, null, null);
				this.baseDropDownBox_0.ToggleMenu(false);
			}

			// Token: 0x04011CC3 RID: 72899
			public int index;

			// Token: 0x04011CC4 RID: 72900
			public BaseDropDownBox baseDropDownBox_0;
		}
	}
}
