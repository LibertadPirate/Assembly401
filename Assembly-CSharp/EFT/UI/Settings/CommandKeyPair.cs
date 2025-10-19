using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Settings
{
	// Token: 0x02001F9A RID: 8090
	public class CommandKeyPair : UIElement
	{
		// Token: 0x170029C1 RID: 10689
		// (get) Token: 0x0600F96A RID: 63850 RVA: 0x0022056F File Offset: 0x0021E76F
		// (set) Token: 0x0600F96B RID: 63851 RVA: 0x00220577 File Offset: 0x0021E777
		public KeyGroup KeyGroup { get; set; }

		// Token: 0x170029C2 RID: 10690
		// (get) Token: 0x0600F96C RID: 63852 RVA: 0x005F37C0 File Offset: 0x005F19C0
		public bool DropdownAvailable
		{
			get
			{
				if (this.KeyGroup.keyName.IsPressTypeSelectionAllowed())
				{
					return !this.KeyGroup.variants.Any(new Func<InputSource, bool>(CommandKeyPair.Class3199.class3199_0.method_0));
				}
				return false;
			}
		}

		// Token: 0x0600F96D RID: 63853 RVA: 0x00220580 File Offset: 0x0021E780
		public IEnumerator method_0(TMP_Text uiText, int variantIndex)
		{
			CommandKeyPair.Class3201 @class = new CommandKeyPair.Class3201(0);
			@class.commandKeyPair_0 = this;
			@class.uiText = uiText;
			@class.variantIndex = variantIndex;
			return @class;
		}

		// Token: 0x0600F96E RID: 63854 RVA: 0x005F3814 File Offset: 0x005F1A14
		public void method_1(TMP_Text uiText, int variantIndex)
		{
			uiText.text = ((this.bool_1 || this.KeyGroup.variants.Count <= variantIndex || this.KeyGroup.variants[variantIndex].IsEmpty) ? "Settings/NotSet".Localized(null) : this.KeyGroup.variants[variantIndex].ToString());
		}

		// Token: 0x0600F96F RID: 63855 RVA: 0x005F3884 File Offset: 0x005F1A84
		public void method_2()
		{
			bool active = false;
			bool active2 = false;
			bool active3 = false;
			if (!this.DropdownAvailable)
			{
				active3 = true;
			}
			else if (!this.KeyGroup.PressTypeAvailable)
			{
				active2 = true;
			}
			else
			{
				active = true;
			}
			bool flag = this.KeyGroup.keyName.IsPressTypeSpecific();
			this._typeDropdown.gameObject.SetActive(active);
			this._emptyPressTypeCell.SetActive(active2);
			this._unavailableCell.SetActive(active3);
			this._typeDropdown.SetAsSpecific(flag);
			if (flag)
			{
				this.KeyGroup.pressType = this.KeyGroup.keyName.GetSpecificPressType();
			}
		}

		// Token: 0x0600F970 RID: 63856 RVA: 0x005F391C File Offset: 0x005F1B1C
		public void method_3(int valueIndex)
		{
			this.KeyGroup.pressType = this.list_0[valueIndex];
			if (this.func_0 != null)
			{
				foreach (InputSource arg in this.KeyGroup.variants)
				{
					this.func_0(this.KeyGroup, arg, true);
				}
			}
			this.method_2();
		}

		// Token: 0x0600F971 RID: 63857 RVA: 0x0022059D File Offset: 0x0021E79D
		public void method_4(Color color)
		{
			this._commandBackground.color = color;
			this._keyBackground.color = color;
			this._key2Background.color = color;
			this._pressTypeBackground.color = color;
			this._unavailableBackground.color = color;
		}

		// Token: 0x0600F972 RID: 63858 RVA: 0x005F39A8 File Offset: 0x005F1BA8
		public void ResetInput(int index)
		{
			this.KeyGroup.variants[index].axisName = null;
			this.KeyGroup.variants[index].keyCode.Clear();
			this.KeyGroup.variants[index].isAxis = false;
			this.bool_1 = this.method_5();
			this.method_1(this._keyName, 0);
			this.method_1(this._key2Name, 1);
			if (!this.bool_1)
			{
				return;
			}
			this.method_2();
			this.method_4(this._resetBackgroundColor);
		}

		// Token: 0x0600F973 RID: 63859 RVA: 0x005F3A40 File Offset: 0x005F1C40
		public int ConflictIndex(InputSource input)
		{
			for (int i = 0; i < this.KeyGroup.variants.Count; i++)
			{
				if (this.KeyGroup.variants[i].Equals(input))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600F974 RID: 63860 RVA: 0x002205DB File Offset: 0x0021E7DB
		public bool method_5()
		{
			return this.KeyGroup.variants.All(new Func<InputSource, bool>(CommandKeyPair.Class3199.class3199_0.method_2));
		}

		// Token: 0x0600F975 RID: 63861 RVA: 0x005F3A84 File Offset: 0x005F1C84
		public bool method_6(int index)
		{
			CommandKeyPair.Class3200 @class = new CommandKeyPair.Class3200();
			@class.index = index;
			return !this.KeyGroup.variants.Where(new Func<InputSource, int, bool>(@class.method_0)).Any<InputSource>();
		}

		// Token: 0x0600F976 RID: 63862 RVA: 0x005F3AC4 File Offset: 0x005F1CC4
		public void Show(KeyGroup keyGroup, Dictionary<string, EPressType> pressTypes, bool interactable = true)
		{
			this.UI.Dispose();
			if (keyGroup == null)
			{
				throw new ArgumentNullException("keyGroup");
			}
			this.KeyGroup = keyGroup;
			this._commandName.LocalizationKey = keyGroup.keyName.ToString();
			this.method_1(this._keyName, 0);
			this.method_1(this._key2Name, 1);
			if (this.bool_0)
			{
				this.UI.SubscribeEvent(this._keyButton.onClick, new UnityAction(this.method_11));
				this.UI.SubscribeEvent(this._key2Button.onClick, new UnityAction(this.method_12));
			}
			this.UI.AddDisposable<DropDownBox>(this._typeDropdown);
			this.UI.SubscribeEvent<int>(this._typeDropdown.OnDropdownClosed, new Action<int>(this.method_3));
			this._typeDropdown.Show(pressTypes.Keys, null);
			this.list_0 = new List<EPressType>(pressTypes.Values);
			int num = this.list_0.IndexOf(keyGroup.pressType);
			if (num < 0)
			{
				num = 0;
			}
			this._typeDropdown.UpdateValue(num, false, null, null);
			this._typeDropdown.enabled = true;
			this.bool_0 = interactable;
			if (!this.bool_0)
			{
				this.KeyGroup.keyName.IsPressTypeSpecific();
				this._typeDropdown.gameObject.SetActive(false);
				this._emptyPressTypeCell.SetActive(false);
				this._unavailableCell.SetActive(true);
				this._keyName.color = this._notInteractableTextColor;
				this._key2Name.color = this._notInteractableTextColor;
				this._keyButton.onClick.RemoveAllListeners();
				this._key2Button.onClick.RemoveAllListeners();
				return;
			}
			this.method_2();
			this.bool_1 = this.method_5();
			if (this.bool_1)
			{
				this._keyName.text = "Settings/NotSet".Localized(null);
				this.method_4(this._resetBackgroundColor);
				return;
			}
			this.method_4(this._defaultBackgroundColor);
		}

		// Token: 0x0600F978 RID: 63864 RVA: 0x00220635 File Offset: 0x0021E835
		[CompilerGenerated]
		public void method_7()
		{
			base.StartCoroutine(this.method_0(this._keyName, 0));
		}

		// Token: 0x0600F979 RID: 63865 RVA: 0x0022064B File Offset: 0x0021E84B
		[CompilerGenerated]
		public void method_8()
		{
			base.StartCoroutine(this.method_0(this._key2Name, 1));
		}

		// Token: 0x0600F97A RID: 63866 RVA: 0x00220661 File Offset: 0x0021E861
		[CompilerGenerated]
		public void method_9()
		{
			base.StartCoroutine(this.method_0(this._keyName, 0));
		}

		// Token: 0x0600F97B RID: 63867 RVA: 0x00220677 File Offset: 0x0021E877
		[CompilerGenerated]
		public void method_10()
		{
			base.StartCoroutine(this.method_0(this._key2Name, 1));
		}

		// Token: 0x0600F97C RID: 63868 RVA: 0x0022068D File Offset: 0x0021E88D
		[CompilerGenerated]
		public void method_11()
		{
			base.StartCoroutine(this.method_0(this._keyName, 0));
		}

		// Token: 0x0600F97D RID: 63869 RVA: 0x002206A3 File Offset: 0x0021E8A3
		[CompilerGenerated]
		public void method_12()
		{
			base.StartCoroutine(this.method_0(this._key2Name, 1));
		}

		// Token: 0x0400BF09 RID: 48905
		private const string string_0 = "Settings/NotSet";

		// Token: 0x0400BF0A RID: 48906
		[SerializeField]
		private LocalizedText _commandName;

		// Token: 0x0400BF0B RID: 48907
		[SerializeField]
		private Button _keyButton;

		// Token: 0x0400BF0C RID: 48908
		[SerializeField]
		private TMP_Text _keyName;

		// Token: 0x0400BF0D RID: 48909
		[SerializeField]
		private Button _key2Button;

		// Token: 0x0400BF0E RID: 48910
		[SerializeField]
		private TMP_Text _key2Name;

		// Token: 0x0400BF0F RID: 48911
		[SerializeField]
		private GameObject _emptyPressTypeCell;

		// Token: 0x0400BF10 RID: 48912
		[SerializeField]
		private GameObject _unavailableCell;

		// Token: 0x0400BF11 RID: 48913
		[SerializeField]
		private DropDownBox _typeDropdown;

		// Token: 0x0400BF12 RID: 48914
		[SerializeField]
		private Image _commandBackground;

		// Token: 0x0400BF13 RID: 48915
		[SerializeField]
		private Image _keyBackground;

		// Token: 0x0400BF14 RID: 48916
		[SerializeField]
		private Image _key2Background;

		// Token: 0x0400BF15 RID: 48917
		[SerializeField]
		private Image _pressTypeBackground;

		// Token: 0x0400BF16 RID: 48918
		[SerializeField]
		private Image _unavailableBackground;

		// Token: 0x0400BF17 RID: 48919
		[SerializeField]
		private Color _defaultBackgroundColor;

		// Token: 0x0400BF18 RID: 48920
		[SerializeField]
		private Color _resetBackgroundColor;

		// Token: 0x0400BF19 RID: 48921
		[SerializeField]
		private Color _notInteractableTextColor = new Color(0.317f, 0.313f, 0.286f);

		// Token: 0x0400BF1A RID: 48922
		[CompilerGenerated]
		private KeyGroup keyGroup_0;

		// Token: 0x0400BF1B RID: 48923
		internal Action action_0;

		// Token: 0x0400BF1C RID: 48924
		internal Func<KeyGroup, InputSource, bool, bool> func_0;

		// Token: 0x0400BF1D RID: 48925
		private bool bool_0 = true;

		// Token: 0x0400BF1E RID: 48926
		private bool bool_1;

		// Token: 0x0400BF1F RID: 48927
		private List<EPressType> list_0;

		// Token: 0x0200369E RID: 13982
		[CompilerGenerated]
		[Serializable]
		public class Class3199
		{
			// Token: 0x060151DA RID: 86490 RVA: 0x0025D6B6 File Offset: 0x0025B8B6
			public bool method_0(InputSource variant)
			{
				return variant.isAxis;
			}

			// Token: 0x060151DB RID: 86491 RVA: 0x0025D6BE File Offset: 0x0025B8BE
			public bool method_1(InputSource variant)
			{
				return variant.isAxis;
			}

			// Token: 0x060151DC RID: 86492 RVA: 0x0025D6C6 File Offset: 0x0025B8C6
			public bool method_2(InputSource keyVariant)
			{
				return keyVariant.IsEmpty;
			}

			// Token: 0x04011DED RID: 73197
			public static readonly CommandKeyPair.Class3199 class3199_0 = new CommandKeyPair.Class3199();

			// Token: 0x04011DEE RID: 73198
			public static Func<InputSource, bool> func_0;

			// Token: 0x04011DEF RID: 73199
			public static Func<InputSource, bool> func_1;

			// Token: 0x04011DF0 RID: 73200
			public static Func<InputSource, bool> func_2;
		}

		// Token: 0x0200369F RID: 13983
		[CompilerGenerated]
		public class Class3200
		{
			// Token: 0x060151DE RID: 86494 RVA: 0x0025D6D6 File Offset: 0x0025B8D6
			public bool method_0(InputSource t, int i)
			{
				return i != this.index && !t.IsEmpty;
			}

			// Token: 0x04011DF1 RID: 73201
			public int index;
		}
	}
}
