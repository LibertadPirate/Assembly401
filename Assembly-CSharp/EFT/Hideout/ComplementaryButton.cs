using System;
using System.Runtime.CompilerServices;
using EFT.UI;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.Hideout
{
	// Token: 0x02001480 RID: 5248
	public class ComplementaryButton : UIElement
	{
		// Token: 0x1700193C RID: 6460
		// (get) Token: 0x0600A816 RID: 43030 RVA: 0x001E7C9D File Offset: 0x001E5E9D
		// (set) Token: 0x0600A817 RID: 43031 RVA: 0x001E7CA5 File Offset: 0x001E5EA5
		public bool IsUnlocked { get; set; }

		// Token: 0x1700193D RID: 6461
		// (get) Token: 0x0600A818 RID: 43032 RVA: 0x001E7CAE File Offset: 0x001E5EAE
		public Sprite Icon
		{
			get
			{
				return this._defaultIcon;
			}
		}

		// Token: 0x1700193E RID: 6462
		// (get) Token: 0x0600A819 RID: 43033 RVA: 0x001E7CB6 File Offset: 0x001E5EB6
		public int Int32_0
		{
			get
			{
				return Mathf.CeilToInt((float)this.int_0 - this.float_0);
			}
		}

		// Token: 0x1700193F RID: 6463
		// (get) Token: 0x0600A81A RID: 43034 RVA: 0x004F8820 File Offset: 0x004F6A20
		public string String_0
		{
			get
			{
				string result = this.bool_0 ? this.func_0().Localized(null) : this.func_1().Localized(null);
				if (this.Int32_0 > 0)
				{
					result = string.Format("{0} seconds left".Localized(null), this.Int32_0);
				}
				return result;
			}
		}

		// Token: 0x0600A81B RID: 43035 RVA: 0x004F8880 File Offset: 0x004F6A80
		public void Show([CanBeNull] Action<bool> onClick, Action<PointerEventData> onHoverStart = null, Action onHoverEnd = null, bool unlocked = true, int refreshCooldown = 0)
		{
			this.action_2 = onClick;
			this.IsUnlocked = unlocked;
			this.action_0 = onHoverStart;
			this.action_1 = onHoverEnd;
			this.int_0 = refreshCooldown;
			this.float_0 = (float)refreshCooldown;
			this._hoverTrigger.Init(new Action<PointerEventData>(this.PointerEnter), new Action<PointerEventData>(this.method_1));
			this._hoverTrigger.GetOrAddComponent<ClickTrigger>().Init(new Action<PointerEventData>(this.method_2));
			base.ShowGameObject();
		}

		// Token: 0x0600A81C RID: 43036 RVA: 0x001E7CCB File Offset: 0x001E5ECB
		public void SetTooltipMessages(Func<string> hoverOnEnabled, [CanBeNull] Func<string> hoverOnDisabled)
		{
			this.func_0 = hoverOnEnabled;
			this.func_1 = (hoverOnDisabled ?? hoverOnEnabled);
		}

		// Token: 0x0600A81D RID: 43037 RVA: 0x004F8904 File Offset: 0x004F6B04
		public void Update()
		{
			if (!this.IsUnlocked)
			{
				return;
			}
			if (this.int_0 <= 0)
			{
				return;
			}
			if (this.bool_1)
			{
				return;
			}
			this.float_0 = (float)(EFTDateTimeClass.NowUnix - this.double_0);
			if (!this.double_0.IsZero() && this.simpleTooltip_0 != null && !string.IsNullOrEmpty(this.String_0))
			{
				this.simpleTooltip_0.SetText(this.String_0);
			}
			if (this.float_0 < (float)this.int_0)
			{
				return;
			}
			this.double_0 = 0.0;
			this.bool_1 = true;
			this._canvasGroup.alpha = 1f;
		}

		// Token: 0x0600A81E RID: 43038 RVA: 0x001E7CE0 File Offset: 0x001E5EE0
		public void OnDisable()
		{
			this.CloseTooltip();
		}

		// Token: 0x0600A81F RID: 43039 RVA: 0x001E7CE8 File Offset: 0x001E5EE8
		public virtual void PointerEnter(PointerEventData eventData)
		{
			this.ShowTooltip();
			this._hoverObject.SetActive(true);
			Action<PointerEventData> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(eventData);
		}

		// Token: 0x0600A820 RID: 43040 RVA: 0x001E7D0D File Offset: 0x001E5F0D
		public virtual void PointerExit()
		{
			this.CloseTooltip();
			this._hoverObject.SetActive(false);
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600A821 RID: 43041 RVA: 0x001E7D31 File Offset: 0x001E5F31
		public void PointerClick(bool value)
		{
			this.method_0();
		}

		// Token: 0x0600A822 RID: 43042 RVA: 0x004F89B0 File Offset: 0x004F6BB0
		public void ShowTooltip()
		{
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			if (this.simpleTooltip_0 != null && !string.IsNullOrEmpty(this.String_0))
			{
				this.simpleTooltip_0.Show(this.String_0, null, 0f, null);
			}
		}

		// Token: 0x0600A823 RID: 43043 RVA: 0x001E7D39 File Offset: 0x001E5F39
		public void CloseTooltip()
		{
			if (this.simpleTooltip_0 == null)
			{
				return;
			}
			this.simpleTooltip_0.Close();
			this.simpleTooltip_0 = null;
		}

		// Token: 0x0600A824 RID: 43044 RVA: 0x004F8A14 File Offset: 0x004F6C14
		public void method_0()
		{
			if (!this.IsUnlocked)
			{
				return;
			}
			if (this.int_0 > 0)
			{
				if (!this.bool_1)
				{
					return;
				}
				this.float_0 = 0f;
				this.double_0 = EFTDateTimeClass.NowUnix;
				this.bool_1 = false;
				this._canvasGroup.alpha = 0.3f;
			}
			this.bool_0 = !this.bool_0;
			this.SetSelectedStatus(this.bool_0);
			Action<bool> action = this.action_2;
			if (action == null)
			{
				return;
			}
			action(this.bool_0);
		}

		// Token: 0x0600A825 RID: 43045 RVA: 0x004F8A9C File Offset: 0x004F6C9C
		public virtual void SetSelectedStatus(bool selected)
		{
			this.bool_0 = selected;
			if (this._defaultBackground != null && this._selectedBackground != null)
			{
				this._background.sprite = (selected ? this._selectedBackground : this._defaultBackground);
			}
			this.SetIcon(selected ? this._selectedIcon : this._defaultIcon);
			this._hoverObject.SetActive(false);
		}

		// Token: 0x0600A826 RID: 43046 RVA: 0x001E7D5C File Offset: 0x001E5F5C
		public void SetIcon(Sprite sprite)
		{
			this._icon.sprite = sprite;
			this._icon.SetNativeSize();
		}

		// Token: 0x0600A827 RID: 43047 RVA: 0x001E7D75 File Offset: 0x001E5F75
		public void SetUnlockStatus(bool isUnlocked)
		{
			this.IsUnlocked = isUnlocked;
			if (this._canvasGroup == null)
			{
				return;
			}
			this._canvasGroup.alpha = (isUnlocked ? 1f : 0.3f);
		}

		// Token: 0x0600A828 RID: 43048 RVA: 0x001E7DA7 File Offset: 0x001E5FA7
		public override void Close()
		{
			this.CloseTooltip();
			base.Close();
		}

		// Token: 0x0600A82A RID: 43050 RVA: 0x001E7DB5 File Offset: 0x001E5FB5
		[CompilerGenerated]
		public void method_1(PointerEventData arg)
		{
			this.PointerExit();
		}

		// Token: 0x0600A82B RID: 43051 RVA: 0x001E7DBD File Offset: 0x001E5FBD
		[CompilerGenerated]
		public void method_2(PointerEventData arg)
		{
			this.method_0();
		}

		// Token: 0x040087FE RID: 34814
		private const string string_0 = "{0} seconds left";

		// Token: 0x040087FF RID: 34815
		[SerializeField]
		private HoverTrigger _hoverTrigger;

		// Token: 0x04008800 RID: 34816
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x04008801 RID: 34817
		[SerializeField]
		private Image _background;

		// Token: 0x04008802 RID: 34818
		[SerializeField]
		private GameObject _hoverObject;

		// Token: 0x04008803 RID: 34819
		[SerializeField]
		protected Image _icon;

		// Token: 0x04008804 RID: 34820
		[SerializeField]
		private Sprite _defaultBackground;

		// Token: 0x04008805 RID: 34821
		[SerializeField]
		private Sprite _selectedBackground;

		// Token: 0x04008806 RID: 34822
		[SerializeField]
		private Sprite _defaultIcon;

		// Token: 0x04008807 RID: 34823
		[SerializeField]
		private Sprite _selectedIcon;

		// Token: 0x04008808 RID: 34824
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x04008809 RID: 34825
		private Action<PointerEventData> action_0;

		// Token: 0x0400880A RID: 34826
		private Action action_1;

		// Token: 0x0400880B RID: 34827
		private Action<bool> action_2;

		// Token: 0x0400880C RID: 34828
		private bool bool_0;

		// Token: 0x0400880D RID: 34829
		private int int_0;

		// Token: 0x0400880E RID: 34830
		private float float_0;

		// Token: 0x0400880F RID: 34831
		private double double_0;

		// Token: 0x04008810 RID: 34832
		private bool bool_1;

		// Token: 0x04008811 RID: 34833
		private Func<string> func_0 = new Func<string>(ComplementaryButton.Class2021.class2021_0.method_0);

		// Token: 0x04008812 RID: 34834
		private Func<string> func_1 = new Func<string>(ComplementaryButton.Class2021.class2021_0.method_1);

		// Token: 0x04008813 RID: 34835
		[CompilerGenerated]
		private bool bool_2;

		// Token: 0x02002E2D RID: 11821
		[CompilerGenerated]
		[Serializable]
		public class Class2021
		{
			// Token: 0x060135D1 RID: 79313 RVA: 0x0024A561 File Offset: 0x00248761
			public string method_0()
			{
				return string.Empty;
			}

			// Token: 0x060135D2 RID: 79314 RVA: 0x0024A568 File Offset: 0x00248768
			public string method_1()
			{
				return string.Empty;
			}

			// Token: 0x040100A1 RID: 65697
			public static readonly ComplementaryButton.Class2021 class2021_0 = new ComplementaryButton.Class2021();

			// Token: 0x040100A2 RID: 65698
			public static Func<string> func_0;

			// Token: 0x040100A3 RID: 65699
			public static Func<string> func_1;
		}
	}
}
