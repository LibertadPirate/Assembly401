using System;
using System.Collections;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Settings
{
	// Token: 0x02001F99 RID: 8089
	public class CommandAxisPair : MonoBehaviour
	{
		// Token: 0x170029BF RID: 10687
		// (get) Token: 0x0600F95B RID: 63835 RVA: 0x0022049C File Offset: 0x0021E69C
		// (set) Token: 0x0600F95C RID: 63836 RVA: 0x002204A4 File Offset: 0x0021E6A4
		public AxisGroup AxisGroup { get; set; }

		// Token: 0x170029C0 RID: 10688
		// (get) Token: 0x0600F95D RID: 63837 RVA: 0x002204AD File Offset: 0x0021E6AD
		// (set) Token: 0x0600F95E RID: 63838 RVA: 0x002204B5 File Offset: 0x0021E6B5
		public bool Positive { get; set; }

		// Token: 0x0600F95F RID: 63839 RVA: 0x002204BE File Offset: 0x0021E6BE
		public void Awake()
		{
			this._keyButton.onClick.AddListener(new UnityAction(this.method_4));
			this._key2Button.onClick.AddListener(new UnityAction(this.method_5));
		}

		// Token: 0x0600F960 RID: 63840 RVA: 0x002204F8 File Offset: 0x0021E6F8
		public IEnumerator method_0(CustomTextMeshProUGUI uiText, int pairIndex)
		{
			CommandAxisPair.Class3198 @class = new CommandAxisPair.Class3198(0);
			@class.commandAxisPair_0 = this;
			@class.uiText = uiText;
			@class.pairIndex = pairIndex;
			return @class;
		}

		// Token: 0x0600F961 RID: 63841 RVA: 0x005F3568 File Offset: 0x005F1768
		public void method_1(CustomTextMeshProUGUI uiText, int index)
		{
			InputSource inputSource = this.Positive ? this.AxisGroup.pairs[index].positive : this.AxisGroup.pairs[index].negative;
			uiText.text = (inputSource.IsEmpty ? "Settings/NotSet".Localized(null) : inputSource.ToString());
		}

		// Token: 0x0600F962 RID: 63842 RVA: 0x005F35D0 File Offset: 0x005F17D0
		public int ConflictIndex(InputSource input)
		{
			for (int i = 0; i < this.AxisGroup.pairs.Count; i++)
			{
				if ((this.Positive ? this.AxisGroup.pairs[i].positive : this.AxisGroup.pairs[i].negative).Equals(input))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600F963 RID: 63843 RVA: 0x005F363C File Offset: 0x005F183C
		public void ResetInput(int index)
		{
			InputSource inputSource = this.Positive ? this.AxisGroup.pairs[index].positive : this.AxisGroup.pairs[index].negative;
			inputSource.isAxis = false;
			inputSource.axisName = null;
			inputSource.keyCode.Clear();
			this.method_1(this._keyName, 0);
			this.method_1(this._key2Name, 1);
			if (this.method_3())
			{
				this.method_2(this._resetBackgroundColor);
			}
		}

		// Token: 0x0600F964 RID: 63844 RVA: 0x00220515 File Offset: 0x0021E715
		public void method_2(Color color)
		{
			this._commandBackground.color = color;
			this._keyBackground.color = color;
			this._key2Background.color = color;
		}

		// Token: 0x0600F965 RID: 63845 RVA: 0x005F36C8 File Offset: 0x005F18C8
		public bool method_3()
		{
			for (int i = 0; i < this.AxisGroup.pairs.Count; i++)
			{
				if (!(this.Positive ? this.AxisGroup.pairs[i].positive : this.AxisGroup.pairs[i].negative).IsEmpty)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600F966 RID: 63846 RVA: 0x005F3730 File Offset: 0x005F1930
		public void Show(AxisGroup axisGroup, bool positive)
		{
			if (axisGroup == null)
			{
				throw new ArgumentNullException("axisGroup");
			}
			this.AxisGroup = axisGroup;
			this.Positive = positive;
			this._commandName.LocalizationKey = string.Format("{0} {1}", axisGroup.axisName, positive ? "positive" : "negative");
			this.method_1(this._keyName, 0);
			this.method_1(this._key2Name, 1);
			this.method_2(this.method_3() ? this._resetBackgroundColor : this._defaultBackgroundColor);
		}

		// Token: 0x0600F968 RID: 63848 RVA: 0x00220543 File Offset: 0x0021E743
		[CompilerGenerated]
		public void method_4()
		{
			base.StartCoroutine(this.method_0(this._keyName, 0));
		}

		// Token: 0x0600F969 RID: 63849 RVA: 0x00220559 File Offset: 0x0021E759
		[CompilerGenerated]
		public void method_5()
		{
			base.StartCoroutine(this.method_0(this._key2Name, 1));
		}

		// Token: 0x0400BEFB RID: 48891
		[SerializeField]
		private LocalizedText _commandName;

		// Token: 0x0400BEFC RID: 48892
		[SerializeField]
		private Button _keyButton;

		// Token: 0x0400BEFD RID: 48893
		[SerializeField]
		private CustomTextMeshProUGUI _keyName;

		// Token: 0x0400BEFE RID: 48894
		[SerializeField]
		private Button _key2Button;

		// Token: 0x0400BEFF RID: 48895
		[SerializeField]
		private CustomTextMeshProUGUI _key2Name;

		// Token: 0x0400BF00 RID: 48896
		[SerializeField]
		private Image _commandBackground;

		// Token: 0x0400BF01 RID: 48897
		[SerializeField]
		private Image _keyBackground;

		// Token: 0x0400BF02 RID: 48898
		[SerializeField]
		private Image _key2Background;

		// Token: 0x0400BF03 RID: 48899
		[SerializeField]
		private Color _defaultBackgroundColor;

		// Token: 0x0400BF04 RID: 48900
		[SerializeField]
		private Color _resetBackgroundColor;

		// Token: 0x0400BF05 RID: 48901
		[CompilerGenerated]
		private AxisGroup axisGroup_0;

		// Token: 0x0400BF06 RID: 48902
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400BF07 RID: 48903
		internal Action action_0;

		// Token: 0x0400BF08 RID: 48904
		internal Action<AxisGroup, InputSource, bool> action_1;
	}
}
