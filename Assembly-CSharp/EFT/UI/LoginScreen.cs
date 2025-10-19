using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E4B RID: 7755
	public abstract class LoginScreen<TController, TScreenType> : BaseScreen<TController, LoginScreen<TController, TScreenType>, TScreenType> where TController : UserInterfaceClass<TScreenType>.GClass3860<TController, LoginScreen<TController, TScreenType>>, GInterface480 where TScreenType : struct, Enum
	{
		// Token: 0x170028CC RID: 10444
		// (get) Token: 0x0600EEB9 RID: 61113 RVA: 0x00217FDA File Offset: 0x002161DA
		public QueueScreen QueueScreen
		{
			get
			{
				return this._queuePanel;
			}
		}

		// Token: 0x0600EEBA RID: 61114 RVA: 0x005CBEEC File Offset: 0x005CA0EC
		public void Awake()
		{
			this._nextButton.OnClick.AddListener(new UnityAction(this.method_4));
			this._exitButton.OnClick.AddListener(new UnityAction(LoginScreen<TController, TScreenType>.Class2943.class2943_0.method_0));
		}

		// Token: 0x0600EEBB RID: 61115 RVA: 0x00217FE2 File Offset: 0x002161E2
		public void method_3(bool value)
		{
			this._blockPanel.SetActive(value);
		}

		// Token: 0x0600EEBC RID: 61116 RVA: 0x00217FF0 File Offset: 0x002161F0
		public override void Show(TController controller)
		{
			this.Show(controller.Login, controller.Password, controller.SavePassword);
		}

		// Token: 0x0600EEBD RID: 61117 RVA: 0x005CBF44 File Offset: 0x005CA144
		public void Show(string login, string password, bool saveToggle)
		{
			this.Display();
			this.SetNextButtonStatus(true);
			this._loginInput.text = login;
			this.string_0 = password;
			this._passwordInput.text = password;
			this._passwordToggle.isOn = saveToggle;
			this._errorLabel.text = "";
			this.method_3(false);
		}

		// Token: 0x0600EEBE RID: 61118 RVA: 0x005CBFA0 File Offset: 0x005CA1A0
		public void method_4()
		{
			if (!this.bool_1)
			{
				return;
			}
			this.SetNextButtonStatus(false);
			if (this.string_0 != this._passwordInput.text)
			{
				this.string_0 = this._passwordInput.text;
				this.string_0 = Class304.GetMd5Hash(this.string_0);
			}
			this.ScreenController.LogIn(this._loginInput.text, this.string_0, this._passwordToggle.isOn, new Action<string, double>(this.method_6));
		}

		// Token: 0x0600EEBF RID: 61119 RVA: 0x005CC030 File Offset: 0x005CA230
		public void method_5(string login, string password)
		{
			if (!this.bool_1)
			{
				return;
			}
			this.SetNextButtonStatus(false);
			this._loginInput.text = login;
			this._passwordInput.text = password;
			this.string_0 = password;
			this.string_0 = Class304.GetMd5Hash(this.string_0);
			this.ScreenController.LogIn(login, this.string_0, false, new Action<string, double>(this.method_6));
		}

		// Token: 0x0600EEC0 RID: 61120 RVA: 0x00218019 File Offset: 0x00216219
		public void method_6(string err, double banTime)
		{
			this.SetNextButtonStatus(true);
			this.method_3(false);
			this._errorLabel.text = err.Localized(null) + LoginScreen<TController, TScreenType>.smethod_0(banTime);
			this._queuePanel.HideGameObject();
		}

		// Token: 0x0600EEC1 RID: 61121 RVA: 0x005CC0A4 File Offset: 0x005CA2A4
		public static string smethod_0(double unix)
		{
			if (unix <= 0.0)
			{
				return string.Empty;
			}
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
			dateTime = dateTime.AddSeconds(unix).ToLocalTime();
			return string.Concat(new string[]
			{
				"\n",
				"Account is blocked until".Localized(null),
				" ",
				dateTime.ToString(),
				"\n",
				"You can recover your password using the website.".Localized(null)
			});
		}

		// Token: 0x0600EEC2 RID: 61122 RVA: 0x00218051 File Offset: 0x00216251
		public void SetNextButtonStatus(bool status)
		{
			this._nextButton.gameObject.SetActive(status);
			this.bool_1 = status;
		}

		// Token: 0x0600EEC3 RID: 61123 RVA: 0x005CC130 File Offset: 0x005CA330
		public void Update()
		{
			PreloaderUI instance = MonoBehaviourSingleton<PreloaderUI>.Instance;
			ConsoleScreen consoleScreen = (instance != null) ? instance.Console : null;
			if ((!(consoleScreen != null) || !consoleScreen.IsConsoleVisible) && (Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Return)) && !string.IsNullOrEmpty(this._loginInput.text) && !string.IsNullOrEmpty(this._passwordInput.text))
			{
				this.method_4();
				return;
			}
			if (Input.GetKeyDown(KeyCode.Tab))
			{
				if (this._loginInput.isFocused)
				{
					this._passwordInput.Select();
					return;
				}
				if (this._passwordInput.isFocused)
				{
					this._loginInput.Select();
				}
			}
		}

		// Token: 0x0600EEC4 RID: 61124 RVA: 0x0021806B File Offset: 0x0021626B
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600EEC5 RID: 61125 RVA: 0x00218073 File Offset: 0x00216273
		public LoginScreen()
		{
		}

		// Token: 0x0400B582 RID: 46466
		[SerializeField]
		private QueueScreen _queuePanel;

		// Token: 0x0400B583 RID: 46467
		[SerializeField]
		private CustomTextMeshProInputField _loginInput;

		// Token: 0x0400B584 RID: 46468
		[SerializeField]
		private CustomTextMeshProInputField _passwordInput;

		// Token: 0x0400B585 RID: 46469
		[SerializeField]
		private Toggle _passwordToggle;

		// Token: 0x0400B586 RID: 46470
		[SerializeField]
		private CustomTextMeshProUGUI _errorLabel;

		// Token: 0x0400B587 RID: 46471
		[SerializeField]
		private DefaultUIButton _nextButton;

		// Token: 0x0400B588 RID: 46472
		[SerializeField]
		private DefaultUIButton _exitButton;

		// Token: 0x0400B589 RID: 46473
		[SerializeField]
		private GameObject _blockPanel;

		// Token: 0x0400B58A RID: 46474
		private string string_0;

		// Token: 0x0400B58B RID: 46475
		private bool bool_1;

		// Token: 0x02003514 RID: 13588
		[CompilerGenerated]
		[Serializable]
		public class Class2943
		{
			// Token: 0x06014D8B RID: 85387 RVA: 0x0025A552 File Offset: 0x00258752
			public void method_0()
			{
				Application.Quit();
			}

			// Token: 0x040118D8 RID: 71896
			public static readonly LoginScreen<TController, TScreenType>.Class2943 class2943_0 = new LoginScreen<TController, TScreenType>.Class2943();

			// Token: 0x040118D9 RID: 71897
			public static UnityAction unityAction_0;
		}
	}
}
