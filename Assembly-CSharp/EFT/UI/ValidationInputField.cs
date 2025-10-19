using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001F5C RID: 8028
	[UsedImplicitly]
	public class ValidationInputField : TMP_InputField
	{
		// Token: 0x1700297B RID: 10619
		// (get) Token: 0x0600F77E RID: 63358 RVA: 0x0021EED6 File Offset: 0x0021D0D6
		public GInterface152<string> OnValidatedTextChanged
		{
			get
			{
				return this.gclass1626_0;
			}
		}

		// Token: 0x0600F77F RID: 63359 RVA: 0x005ED2E8 File Offset: 0x005EB4E8
		public override void Awake()
		{
			base.Awake();
			base.onValueChanged.AddListener(new UnityAction<string>(this.method_1));
			if (this._defaultColor == default(Color))
			{
				this._defaultColor = base.colors.normalColor;
			}
			this.method_0();
		}

		// Token: 0x0600F780 RID: 63360 RVA: 0x0021EEDE File Offset: 0x0021D0DE
		public override void OnEnable()
		{
			base.OnEnable();
			this.method_2();
		}

		// Token: 0x0600F781 RID: 63361 RVA: 0x005ED344 File Offset: 0x005EB544
		public void method_0()
		{
			if (this.regex_1 != null && this.regex_2 != null)
			{
				return;
			}
			string str = ValidationInputField.smethod_0(this._validationType);
			this.regex_1 = new Regex("^[" + str + "]+$");
			this.regex_2 = new Regex("[^" + str + "]");
			this.ValidateCurrentInput();
		}

		// Token: 0x0600F782 RID: 63362 RVA: 0x0021EEEC File Offset: 0x0021D0EC
		public void ValidateCurrentInput()
		{
			this.method_1(base.text);
		}

		// Token: 0x0600F783 RID: 63363 RVA: 0x0021EEFA File Offset: 0x0021D0FA
		public void method_1(string nickname)
		{
			this.ShowError(this.method_3(nickname));
			this.method_2();
			this.gclass1626_0.Invoke(base.text);
		}

		// Token: 0x0600F784 RID: 63364 RVA: 0x005ED3AC File Offset: 0x005EB5AC
		public void method_2()
		{
			string text = "C3C5BBFF";
			if (this._usedSymbolsColor != default(Color))
			{
				text = ColorUtility.ToHtmlStringRGBA(this._usedSymbolsColor);
			}
			if (this._usedSymbolsCount != null)
			{
				this._usedSymbolsCount.SetFormatValues(new object[]
				{
					string.Concat(new string[]
					{
						"<color=#",
						text,
						">",
						base.text.Length.ToString(),
						"/",
						base.characterLimit.ToString(),
						"</color>"
					})
				});
			}
		}

		// Token: 0x0600F785 RID: 63365 RVA: 0x005ED45C File Offset: 0x005EB65C
		public ENicknameError method_3(string textValue)
		{
			if (textValue.Length > 0 && !this.regex_1.IsMatch(textValue))
			{
				base.SetTextWithoutNotify(this.regex_2.Replace(base.text, string.Empty));
				return ENicknameError.WrongSymbol;
			}
			if ((this._validationType.HasFlagNoBox(EValidationType.NotStartWithSpace) && Regex.IsMatch(textValue, "^\\s")) || (this._validationType.HasFlagNoBox(EValidationType.NotEndWithSpace) && Regex.IsMatch(textValue, "\\s$")))
			{
				return ENicknameError.WrongSymbol;
			}
			if (this._minCharsCount > 0 && textValue.Length < this._minCharsCount)
			{
				return ENicknameError.TooShort;
			}
			if (textValue.Length > base.characterLimit)
			{
				return ENicknameError.CharacterLimit;
			}
			if (this._maxDigitsCount >= 0 && this.regex_0.Matches(textValue).Count > this._maxDigitsCount)
			{
				return ENicknameError.DigitsLimit;
			}
			return ENicknameError.ValidNickname;
		}

		// Token: 0x0600F786 RID: 63366 RVA: 0x005ED52C File Offset: 0x005EB72C
		public void ShowErrorFromCode(int errorCode)
		{
			if (errorCode == 225)
			{
				this.ShowError(ENicknameError.NicknameTaken);
				return;
			}
			if (errorCode == 242)
			{
				this.ShowError(ENicknameError.NicknameChangeTimeout);
				return;
			}
			this.ShowError(ENicknameError.InvalidNickname);
		}

		// Token: 0x0600F787 RID: 63367 RVA: 0x005ED564 File Offset: 0x005EB764
		public void ShowError(ENicknameError error)
		{
			bool flag;
			string message = (!(flag = (error == ENicknameError.ValidNickname))) ? error.Localized(EStringCase.None) : string.Empty;
			this.ShowMessage(message, !flag, error);
		}

		// Token: 0x0600F788 RID: 63368 RVA: 0x0021EF20 File Offset: 0x0021D120
		public void HideSymbolCountLabel(bool needHide)
		{
			if (this._usedSymbolsCount != null)
			{
				this._usedSymbolsCount.gameObject.SetActive(!needHide);
			}
		}

		// Token: 0x0600F789 RID: 63369 RVA: 0x005ED594 File Offset: 0x005EB794
		public void ShowMessage(string message, bool isError, ENicknameError errorType)
		{
			this.method_0();
			this.HasError.Value = isError;
			this.CurrentErrorType.Value = errorType;
			if (this._errorLabel != null)
			{
				this._errorLabel.text = message;
			}
			if (!this.HasError || !this.IsActive())
			{
				base.textComponent.color = this._defaultColor;
				if (this._errorLabel != null)
				{
					this._errorLabel.color = Color.black;
				}
				return;
			}
			base.StartCoroutine(base.textComponent.Co_ChangeColorTemporary(0.2f, this._defaultColor, this._outOfRangeColor, new Action(this.method_4)));
			if (this._errorLabel == null)
			{
				return;
			}
			base.StartCoroutine(this._errorLabel.Co_ChangeColorTemporary(0.2f, Color.black, this._outOfRangeColor, new Action(this.method_5)));
		}

		// Token: 0x0600F78A RID: 63370 RVA: 0x0021EF44 File Offset: 0x0021D144
		public void DeSelect()
		{
			if (EventSystem.current != null && !EventSystem.current.alreadySelecting)
			{
				EventSystem.current.SetSelectedGameObject(null);
			}
		}

		// Token: 0x0600F78B RID: 63371 RVA: 0x005ED68C File Offset: 0x005EB88C
		public static string smethod_0(EValidationType validationType)
		{
			string text = string.Empty;
			foreach (ValidationInputField.Struct1167 @struct in ValidationInputField.struct1167_0)
			{
				if (!string.IsNullOrEmpty(@struct.Regex) && validationType.HasFlagNoBox(@struct.Type))
				{
					text += @struct.Regex;
				}
			}
			return text;
		}

		// Token: 0x0600F78E RID: 63374 RVA: 0x0021EF6A File Offset: 0x0021D16A
		[CompilerGenerated]
		public void method_4()
		{
			base.StartCoroutine(base.textComponent.Co_ChangeColorTemporary(0.2f, this._outOfRangeColor, this._defaultColor, null));
		}

		// Token: 0x0600F78F RID: 63375 RVA: 0x0021EF90 File Offset: 0x0021D190
		[CompilerGenerated]
		public void method_5()
		{
			base.StartCoroutine(this._errorLabel.Co_ChangeColorTemporary(0.2f, this._outOfRangeColor, Color.black, null));
		}

		// Token: 0x0400BDA1 RID: 48545
		private const float float_0 = 0.2f;

		// Token: 0x0400BDA2 RID: 48546
		private const string string_0 = "^\\s";

		// Token: 0x0400BDA3 RID: 48547
		private const string string_1 = "\\s$";

		// Token: 0x0400BDA4 RID: 48548
		private static readonly ValidationInputField.Struct1167[] struct1167_0 = new ValidationInputField.Struct1167[]
		{
			new ValidationInputField.Struct1167(EValidationType.Numbers, "0-9"),
			new ValidationInputField.Struct1167(EValidationType.Latin, "a-zA-Z"),
			new ValidationInputField.Struct1167(EValidationType.AnyWordChars, "\\w"),
			new ValidationInputField.Struct1167(EValidationType.Underscore, "_"),
			new ValidationInputField.Struct1167(EValidationType.Period, "\\."),
			new ValidationInputField.Struct1167(EValidationType.Comma, "\\,"),
			new ValidationInputField.Struct1167(EValidationType.Space, "\\ "),
			new ValidationInputField.Struct1167(EValidationType.Slash, "/\\\\"),
			new ValidationInputField.Struct1167(EValidationType.Brackets, "\\(\\)\\[\\]\\{\\}\\<\\>"),
			new ValidationInputField.Struct1167(EValidationType.Hyphen, "\\-"),
			new ValidationInputField.Struct1167(EValidationType.Exclamation, "\\!"),
			new ValidationInputField.Struct1167(EValidationType.Question, "\\?"),
			new ValidationInputField.Struct1167(EValidationType.Quotes, "\\'\\\""),
			new ValidationInputField.Struct1167(EValidationType.At, "\\@"),
			new ValidationInputField.Struct1167(EValidationType.Colons, "\\;\\:"),
			new ValidationInputField.Struct1167(EValidationType.Math, "\\+\\=\\*\\^\\%"),
			new ValidationInputField.Struct1167(EValidationType.And, "\\&"),
			new ValidationInputField.Struct1167(EValidationType.Dollar, "\\$"),
			new ValidationInputField.Struct1167(EValidationType.Separator, "\\|"),
			new ValidationInputField.Struct1167(EValidationType.NumSign, "\\#\\№"),
			new ValidationInputField.Struct1167(EValidationType.NewLine, "\n")
		};

		// Token: 0x0400BDA5 RID: 48549
		private OnEventClass<string> gclass1626_0 = new OnEventClass<string>();

		// Token: 0x0400BDA6 RID: 48550
		[SerializeField]
		private TextMeshProUGUI _errorLabel;

		// Token: 0x0400BDA7 RID: 48551
		[SerializeField]
		private LocalizedText _usedSymbolsCount;

		// Token: 0x0400BDA8 RID: 48552
		[SerializeField]
		private Color _usedSymbolsColor;

		// Token: 0x0400BDA9 RID: 48553
		[SerializeField]
		private Color _outOfRangeColor = Color.red;

		// Token: 0x0400BDAA RID: 48554
		[SerializeField]
		private Color _defaultColor;

		// Token: 0x0400BDAB RID: 48555
		[SerializeField]
		private EValidationType _validationType = EValidationType.Everything;

		// Token: 0x0400BDAC RID: 48556
		[SerializeField]
		private int _minCharsCount = -1;

		// Token: 0x0400BDAD RID: 48557
		[SerializeField]
		private int _maxDigitsCount = -1;

		// Token: 0x0400BDAE RID: 48558
		private readonly Regex regex_0 = new Regex("\\d");

		// Token: 0x0400BDAF RID: 48559
		private Regex regex_1;

		// Token: 0x0400BDB0 RID: 48560
		private Regex regex_2;

		// Token: 0x0400BDB1 RID: 48561
		public readonly BindableStateClass<bool> HasError = new BindableStateClass<bool>(false, null);

		// Token: 0x0400BDB2 RID: 48562
		public readonly BindableStateClass<ENicknameError> CurrentErrorType = new BindableStateClass<ENicknameError>(ENicknameError.ValidNickname, null);

		// Token: 0x02003667 RID: 13927
		public readonly struct Struct1167
		{
			// Token: 0x06015131 RID: 86321 RVA: 0x0025CFE5 File Offset: 0x0025B1E5
			public Struct1167(EValidationType type, string regex)
			{
				this.Type = type;
				this.Regex = regex;
			}

			// Token: 0x04011D2D RID: 73005
			public readonly EValidationType Type;

			// Token: 0x04011D2E RID: 73006
			public readonly string Regex;
		}
	}
}
