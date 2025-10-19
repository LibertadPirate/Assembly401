using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Comfort.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001D57 RID: 7511
	public class ErrorScreen : Window<GClass3835>
	{
		// Token: 0x170027BD RID: 10173
		// (get) Token: 0x0600E5E0 RID: 58848 RVA: 0x00210DF8 File Offset: 0x0020EFF8
		public override bool DragEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600E5E1 RID: 58849 RVA: 0x00210DFB File Offset: 0x0020EFFB
		public override void Awake()
		{
			base.Awake();
			this._exitButton.OnClick.AddListener(new UnityAction(this.method_5));
		}

		// Token: 0x0600E5E2 RID: 58850 RVA: 0x005AABDC File Offset: 0x005A8DDC
		public GClass3835 Show(string title, string message, float waitingTime = 0f, ErrorScreen.EButtonType buttonType = ErrorScreen.EButtonType.OkButton, bool removeHtml = true)
		{
			ErrorScreen.Class2741 @class = new ErrorScreen.Class2741();
			@class.errorScreen_0 = this;
			if (!MonoBehaviourSingleton<PreloaderUI>.Instance.CanShowErrorScreen)
			{
				return new GClass3835();
			}
			if (removeHtml)
			{
				message = ErrorScreen.smethod_0(message);
			}
			ItemUiContext.Instance.CloseAllWindows();
			@class.context = base.Show();
			@class.context.OnAccept += this.method_3;
			@class.context.OnDecline += this.method_5;
			@class.context.OnCloseSilent += this.method_4;
			this.UI.AddDisposable(new Action(@class.method_0));
			string text;
			switch (buttonType)
			{
			case ErrorScreen.EButtonType.OkButton:
				text = "OK";
				break;
			case ErrorScreen.EButtonType.CancelButton:
				text = "CANCEL";
				break;
			case ErrorScreen.EButtonType.QuitButton:
				text = "EXIT";
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			this._exitButton.SetHeaderText(text, this._exitButton.HeaderSize);
			if (Singleton<GUISounds>.Instantiated)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.ErrorMessage);
			}
			this.RectTransform.anchoredPosition = Vector2.zero;
			base.Caption.text = (string.IsNullOrEmpty(title) ? "ERROR" : title);
			this.string_1 = message.SubstringIfNecessary(500);
			this._errorDescription.text = this.string_1;
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
			}
			if (waitingTime > 0f)
			{
				this.coroutine_0 = base.StartCoroutine(this.method_2(EFTDateTimeClass.Now.AddSeconds((double)waitingTime)));
			}
			return @class.context;
		}

		// Token: 0x0600E5E3 RID: 58851 RVA: 0x005AAD70 File Offset: 0x005A8F70
		public static string smethod_0(string source)
		{
			int num = source.IndexOf("<");
			int num2 = source.IndexOf("</");
			int num3 = source.LastIndexOf(">");
			if (num >= 0 && num2 >= 0 && num3 >= 0 && num3 >= num)
			{
				string str = source.Substring(0, num);
				string str2 = source.Substring(num3 + 1);
				return str + str2;
			}
			return source;
		}

		// Token: 0x0600E5E4 RID: 58852 RVA: 0x00210E1F File Offset: 0x0020F01F
		public IEnumerator method_2(DateTime endTime)
		{
			ErrorScreen.Class2742 @class = new ErrorScreen.Class2742(0);
			@class.errorScreen_0 = this;
			@class.endTime = endTime;
			return @class;
		}

		// Token: 0x0600E5E5 RID: 58853 RVA: 0x00210E35 File Offset: 0x0020F035
		public void Update()
		{
			if (base.isActiveAndEnabled)
			{
				UIEventSystem.Instance.Enable();
			}
		}

		// Token: 0x0600E5E6 RID: 58854 RVA: 0x00210E49 File Offset: 0x0020F049
		public override void Close()
		{
			this.method_5();
		}

		// Token: 0x0600E5E7 RID: 58855 RVA: 0x00210E51 File Offset: 0x0020F051
		public void method_3()
		{
			this.method_6(true, false);
		}

		// Token: 0x0600E5E8 RID: 58856 RVA: 0x00210E5B File Offset: 0x0020F05B
		public void method_4()
		{
			this.method_6(false, true);
		}

		// Token: 0x0600E5E9 RID: 58857 RVA: 0x00210E65 File Offset: 0x0020F065
		public void method_5()
		{
			this.method_6(false, false);
		}

		// Token: 0x0600E5EA RID: 58858 RVA: 0x005AADCC File Offset: 0x005A8FCC
		public void method_6(bool timeOut, bool silent)
		{
			if (!this.Open)
			{
				return;
			}
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
			}
			GClass3835 windowContext = base.WindowContext;
			this.Open = false;
			base.Close();
			if (silent)
			{
				return;
			}
			if (timeOut)
			{
				windowContext.AcceptAndClose();
				return;
			}
			windowContext.Decline();
		}

		// Token: 0x0400AE0D RID: 44557
		private const string string_0 = "ERROR";

		// Token: 0x0400AE0E RID: 44558
		[SerializeField]
		private TextMeshProUGUI _errorDescription;

		// Token: 0x0400AE0F RID: 44559
		[SerializeField]
		private DefaultUIButton _exitButton;

		// Token: 0x0400AE10 RID: 44560
		private Coroutine coroutine_0;

		// Token: 0x0400AE11 RID: 44561
		private string string_1 = string.Empty;

		// Token: 0x020033AC RID: 13228
		public enum EButtonType
		{
			// Token: 0x040113A5 RID: 70565
			OkButton,
			// Token: 0x040113A6 RID: 70566
			CancelButton,
			// Token: 0x040113A7 RID: 70567
			QuitButton
		}

		// Token: 0x020033AD RID: 13229
		[CompilerGenerated]
		public class Class2741
		{
			// Token: 0x06014913 RID: 84243 RVA: 0x006F24B4 File Offset: 0x006F06B4
			public void method_0()
			{
				this.context.OnAccept -= this.errorScreen_0.method_3;
				this.context.OnDecline -= this.errorScreen_0.method_5;
				this.context.OnCloseSilent -= this.errorScreen_0.method_4;
			}

			// Token: 0x040113A8 RID: 70568
			public GClass3835 context;

			// Token: 0x040113A9 RID: 70569
			public ErrorScreen errorScreen_0;
		}
	}
}
