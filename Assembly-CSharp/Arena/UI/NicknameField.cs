using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using EFT;
using EFT.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Arena.UI
{
	// Token: 0x02000F21 RID: 3873
	public class NicknameField : MonoBehaviour
	{
		// Token: 0x14000198 RID: 408
		// (add) Token: 0x0600785D RID: 30813 RVA: 0x00461284 File Offset: 0x0045F484
		// (remove) Token: 0x0600785E RID: 30814 RVA: 0x004612BC File Offset: 0x0045F4BC
		public event Action<string> OnValueChanged
		{
			[CompilerGenerated]
			add
			{
				Action<string> action = this.action_0;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<string>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string> action = this.action_0;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<string>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000199 RID: 409
		// (add) Token: 0x0600785F RID: 30815 RVA: 0x004612F4 File Offset: 0x0045F4F4
		// (remove) Token: 0x06007860 RID: 30816 RVA: 0x0046132C File Offset: 0x0045F52C
		public event Action<string> OnNicknameSubmited
		{
			[CompilerGenerated]
			add
			{
				Action<string> action = this.action_1;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<string>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string> action = this.action_1;
				Action<string> action2;
				do
				{
					action2 = action;
					Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<string>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x06007861 RID: 30817 RVA: 0x001C8B95 File Offset: 0x001C6D95
		public void Awake()
		{
			this._inputField.onValueChanged.AddListener(new UnityAction<string>(this.method_1));
			this._inputField.onEndEdit.AddListener(new UnityAction<string>(this.method_2));
		}

		// Token: 0x06007862 RID: 30818 RVA: 0x00461364 File Offset: 0x0045F564
		public void method_0()
		{
			if (this.color_0 != null)
			{
				return;
			}
			this.color_0 = new Color[this._statusChangableImages.Length];
			for (int i = 0; i < this._statusChangableImages.Length; i++)
			{
				this.color_0[i] = this._statusChangableImages[i].color;
			}
		}

		// Token: 0x06007863 RID: 30819 RVA: 0x004613BC File Offset: 0x0045F5BC
		public void Init(string reservedNickname)
		{
			if (this.regex_1 != null && this.regex_2 != null)
			{
				return;
			}
			this.method_0();
			string str = NicknameField.smethod_0(this._validationType);
			this.regex_1 = new Regex("^[" + str + "]+$");
			this.regex_2 = new Regex("[^" + str + "]");
			if (string.IsNullOrEmpty(this._inputField.text) && !string.IsNullOrEmpty(reservedNickname))
			{
				this._inputField.text = reservedNickname;
				this.method_3(this._inputField.text);
			}
			this.method_4();
			this._statusLabel.text = this._enterNicknameLocalizationKey.Localized(null);
		}

		// Token: 0x06007864 RID: 30820 RVA: 0x001C8BCF File Offset: 0x001C6DCF
		public void UpdateStatusLabel()
		{
			this.method_6(this.enicknameError_0, this.bool_1);
		}

		// Token: 0x06007865 RID: 30821 RVA: 0x001C8BE3 File Offset: 0x001C6DE3
		public void NicknameForceSubmit()
		{
			this.method_2(this._inputField.text);
		}

		// Token: 0x06007866 RID: 30822 RVA: 0x001C8BF6 File Offset: 0x001C6DF6
		public void method_1(string nickname)
		{
			Action<string> action = this.action_0;
			if (action != null)
			{
				action(nickname);
			}
			this.method_3(nickname);
		}

		// Token: 0x06007867 RID: 30823 RVA: 0x001C8C11 File Offset: 0x001C6E11
		public void method_2(string nickname)
		{
			this.method_3(nickname);
			if (!this.bool_0)
			{
				Action<string> action = this.action_1;
				if (action != null)
				{
					action(nickname);
				}
				this._inputField.interactable = false;
			}
		}

		// Token: 0x06007868 RID: 30824 RVA: 0x001C8C40 File Offset: 0x001C6E40
		public void ValidationCallback(ENicknameError error)
		{
			this.method_6(error, true);
			this._inputField.interactable = true;
		}

		// Token: 0x06007869 RID: 30825 RVA: 0x001C8C56 File Offset: 0x001C6E56
		public void method_3(string nickname)
		{
			this.method_6(this.method_5(nickname), false);
			this.method_4();
		}

		// Token: 0x0600786A RID: 30826 RVA: 0x00461478 File Offset: 0x0045F678
		public void method_4()
		{
			if (this._usedSymbolsCount != null)
			{
				this._usedSymbolsCount.SetFormatValues(new object[]
				{
					string.Concat(new string[]
					{
						"<color=#C3C5BBFF>",
						this._inputField.text.Length.ToString(),
						"/",
						this._inputField.characterLimit.ToString(),
						"</color>"
					})
				});
			}
		}

		// Token: 0x0600786B RID: 30827 RVA: 0x004614FC File Offset: 0x0045F6FC
		public ENicknameError method_5(string textValue)
		{
			if (textValue.Length > 0 && !this.regex_1.IsMatch(textValue))
			{
				this._inputField.SetTextWithoutNotify(this.regex_2.Replace(this._inputField.text, string.Empty));
				return ENicknameError.WrongSymbol;
			}
			if (this._minCharsCount > 0 && textValue.Length < this._minCharsCount)
			{
				return ENicknameError.TooShort;
			}
			if (textValue.Length > this._inputField.characterLimit)
			{
				return ENicknameError.CharacterLimit;
			}
			if (this._maxDigitsCount >= 0 && this.regex_0.Matches(textValue).Count > this._maxDigitsCount)
			{
				return ENicknameError.DigitsLimit;
			}
			return ENicknameError.ValidNickname;
		}

		// Token: 0x0600786C RID: 30828 RVA: 0x0046159C File Offset: 0x0045F79C
		public void method_6(ENicknameError error, bool isFromBackend = false)
		{
			this.bool_1 = isFromBackend;
			this.enicknameError_0 = error;
			bool flag;
			string message = (!(flag = (error == ENicknameError.ValidNickname))) ? error.Localized(EStringCase.None) : string.Empty;
			this.bool_0 = !flag;
			this.method_7(message, !flag, isFromBackend);
		}

		// Token: 0x0600786D RID: 30829 RVA: 0x004615E4 File Offset: 0x0045F7E4
		public void method_7(string message, bool isError, bool isFromBackend = false)
		{
			if (!isFromBackend)
			{
				if (this._statusLabel != null)
				{
					this._statusLabel.text = ((!string.IsNullOrEmpty(message)) ? message : this._enterNicknameLocalizationKey.Localized(null));
				}
				for (int i = 0; i < this._statusChangableImages.Length; i++)
				{
					if (this._statusChangableImages[i] != null)
					{
						this._statusChangableImages[i].color = (isError ? this._errorStatusColor : this.color_0[i]);
					}
				}
				return;
			}
			if (this._statusLabel != null)
			{
				this._statusLabel.text = (isError ? message : this._validNicknameLocalizationKey.Localized(null));
			}
			for (int j = 0; j < this._statusChangableImages.Length; j++)
			{
				if (this._statusChangableImages[j] != null)
				{
					this._statusChangableImages[j].color = (isError ? this._errorStatusColor : this._approvedStatusColor);
				}
			}
		}

		// Token: 0x0600786E RID: 30830 RVA: 0x004616D8 File Offset: 0x0045F8D8
		public static string smethod_0(EValidationType validationType)
		{
			string text = string.Empty;
			foreach (NicknameField.Struct274 @struct in NicknameField.struct274_0)
			{
				if (!string.IsNullOrEmpty(@struct.Regex) && validationType.HasFlagNoBox(@struct.Type))
				{
					text += @struct.Regex;
				}
			}
			return text;
		}

		// Token: 0x040065EA RID: 26090
		[SerializeField]
		private Image[] _statusChangableImages;

		// Token: 0x040065EB RID: 26091
		[SerializeField]
		private TMP_Text _statusLabel;

		// Token: 0x040065EC RID: 26092
		[SerializeField]
		private Color _errorStatusColor = Color.red;

		// Token: 0x040065ED RID: 26093
		[SerializeField]
		private Color _approvedStatusColor = Color.green;

		// Token: 0x040065EE RID: 26094
		[Space]
		[SerializeField]
		private TMP_InputField _inputField;

		// Token: 0x040065EF RID: 26095
		[SerializeField]
		private EValidationType _validationType = EValidationType.Everything;

		// Token: 0x040065F0 RID: 26096
		[SerializeField]
		private LocalizedText _usedSymbolsCount;

		// Token: 0x040065F1 RID: 26097
		[SerializeField]
		private int _minCharsCount = -1;

		// Token: 0x040065F2 RID: 26098
		[SerializeField]
		private int _maxDigitsCount = -1;

		// Token: 0x040065F3 RID: 26099
		[Space]
		[SerializeField]
		private string _enterNicknameLocalizationKey = "Enter player nickname";

		// Token: 0x040065F4 RID: 26100
		[SerializeField]
		private string _validNicknameLocalizationKey = "ENicknameError/ValidNickname";

		// Token: 0x040065F5 RID: 26101
		private Color[] color_0;

		// Token: 0x040065F6 RID: 26102
		private static readonly NicknameField.Struct274[] struct274_0 = new NicknameField.Struct274[]
		{
			new NicknameField.Struct274(EValidationType.Numbers, "0-9"),
			new NicknameField.Struct274(EValidationType.Latin, "a-zA-Z"),
			new NicknameField.Struct274(EValidationType.AnyWordChars, "\\w"),
			new NicknameField.Struct274(EValidationType.Underscore, "_"),
			new NicknameField.Struct274(EValidationType.Period, "\\."),
			new NicknameField.Struct274(EValidationType.Comma, "\\,"),
			new NicknameField.Struct274(EValidationType.Space, "\\ "),
			new NicknameField.Struct274(EValidationType.Slash, "/\\\\"),
			new NicknameField.Struct274(EValidationType.Brackets, "\\(\\)\\[\\]\\{\\}\\<\\>"),
			new NicknameField.Struct274(EValidationType.Hyphen, "\\-"),
			new NicknameField.Struct274(EValidationType.Exclamation, "\\!"),
			new NicknameField.Struct274(EValidationType.Question, "\\?"),
			new NicknameField.Struct274(EValidationType.Quotes, "\\'\\\""),
			new NicknameField.Struct274(EValidationType.At, "\\@"),
			new NicknameField.Struct274(EValidationType.Colons, "\\;\\:"),
			new NicknameField.Struct274(EValidationType.Math, "\\+\\=\\*\\^\\%"),
			new NicknameField.Struct274(EValidationType.And, "\\&"),
			new NicknameField.Struct274(EValidationType.Dollar, "\\$"),
			new NicknameField.Struct274(EValidationType.Separator, "\\|"),
			new NicknameField.Struct274(EValidationType.NumSign, "\\#\\№"),
			new NicknameField.Struct274(EValidationType.NewLine, "\n")
		};

		// Token: 0x040065F7 RID: 26103
		private readonly Regex regex_0 = new Regex("\\d");

		// Token: 0x040065F8 RID: 26104
		private Regex regex_1;

		// Token: 0x040065F9 RID: 26105
		private Regex regex_2;

		// Token: 0x040065FA RID: 26106
		private bool bool_0;

		// Token: 0x040065FB RID: 26107
		private bool bool_1;

		// Token: 0x040065FC RID: 26108
		private ENicknameError enicknameError_0 = ENicknameError.ValidNickname;

		// Token: 0x040065FD RID: 26109
		[CompilerGenerated]
		private Action<string> action_0;

		// Token: 0x040065FE RID: 26110
		[CompilerGenerated]
		private Action<string> action_1;

		// Token: 0x02002884 RID: 10372
		public readonly struct Struct274
		{
			// Token: 0x0601207A RID: 73850 RVA: 0x0023BF99 File Offset: 0x0023A199
			public Struct274(EValidationType type, string regex)
			{
				this.Type = type;
				this.Regex = regex;
			}

			// Token: 0x0400E8E0 RID: 59616
			public readonly EValidationType Type;

			// Token: 0x0400E8E1 RID: 59617
			public readonly string Regex;
		}
	}
}
