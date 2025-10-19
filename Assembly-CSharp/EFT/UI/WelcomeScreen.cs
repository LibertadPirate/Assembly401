using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001DD0 RID: 7632
	public class WelcomeScreen<TController, TScreenType> : BaseScreen<TController, WelcomeScreen<TController, TScreenType>, TScreenType> where TController : UserInterfaceClass<TScreenType>.GClass3860<TController, WelcomeScreen<TController, TScreenType>>, GInterface477 where TScreenType : struct, Enum
	{
		// Token: 0x0600EA09 RID: 59913 RVA: 0x00214557 File Offset: 0x00212757
		public override void Show(TController controller)
		{
			this.Show(controller.Session);
		}

		// Token: 0x0600EA0A RID: 59914 RVA: 0x005B83F8 File Offset: 0x005B65F8
		public void Show(IBackEndSession session)
		{
			this.iBackEndSession = session;
			this.ShowGameObject(false);
			if (this.dictionary_0 == null)
			{
				this.dictionary_0 = new Dictionary<string, LocalizationButtonCap>
				{
					{
						"fr",
						null
					},
					{
						"ge",
						null
					},
					{
						"ru",
						null
					},
					{
						"en",
						null
					}
				};
				for (int i = this.dictionary_0.Count - 1; i >= 0; i--)
				{
					WelcomeScreen<TController, TScreenType>.Class2809 @class = new WelcomeScreen<TController, TScreenType>.Class2809();
					@class.welcomeScreen_0 = this;
					@class.localizationString = this.dictionary_0.ElementAt(i).Key;
					LocalizationButtonCap localizationButtonCap = UnityEngine.Object.Instantiate<LocalizationButtonCap>(this._toggleTemplate, this._togglesContainer);
					localizationButtonCap.Show(new Action<bool>(@class.method_0));
					localizationButtonCap.gameObject.SetActive(true);
					this.dictionary_0[@class.localizationString] = localizationButtonCap;
				}
				this._acceptButton.OnClick.AddListener(new UnityAction(this.method_3));
			}
			this.cancellationTokenSource_0 = new CancellationTokenSource();
			this._acceptButton.Interactable = false;
			this.method_5().HandleExceptions();
			this.method_4(true);
		}

		// Token: 0x0600EA0B RID: 59915 RVA: 0x005B8520 File Offset: 0x005B6720
		public void method_3()
		{
			WelcomeScreen<TController, TScreenType>.Struct1031 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.welcomeScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<WelcomeScreen<TController, TScreenType>.Struct1031>(ref @struct);
		}

		// Token: 0x0600EA0C RID: 59916 RVA: 0x005B8558 File Offset: 0x005B6758
		public void method_4(bool value)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.SetLoaderStatus(!value);
			this._acceptButton.gameObject.SetActive(value);
			foreach (KeyValuePair<string, LocalizationButtonCap> keyValuePair in this.dictionary_0)
			{
				string text;
				LocalizationButtonCap localizationButtonCap;
				keyValuePair.Deconstruct(out text, out localizationButtonCap);
				localizationButtonCap.CanvasGroup.interactable = value;
			}
		}

		// Token: 0x0600EA0D RID: 59917 RVA: 0x005B85DC File Offset: 0x005B67DC
		public Task method_5()
		{
			WelcomeScreen<TController, TScreenType>.Struct1030 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.welcomeScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<WelcomeScreen<TController, TScreenType>.Struct1030>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EA0E RID: 59918 RVA: 0x0021456A File Offset: 0x0021276A
		public void method_6(bool value)
		{
			this._descriptionText.SetActive(!value);
			this._loader.SetActive(value);
		}

		// Token: 0x0600EA0F RID: 59919 RVA: 0x00214587 File Offset: 0x00212787
		public Task method_7(string locale)
		{
			return LocaleClass.ReloadBackendLocale(null, this.iBackEndSession, locale);
		}

		// Token: 0x0600EA10 RID: 59920 RVA: 0x00214596 File Offset: 0x00212796
		public void SetButtonAvailability(bool value)
		{
			this._loadingCaption.SetActive(!value);
			this._acceptButton.gameObject.SetActive(value);
		}

		// Token: 0x0600EA11 RID: 59921 RVA: 0x005B8620 File Offset: 0x005B6820
		public void method_8(string locale)
		{
			Singleton<SharedGameSettingsClass>.Instance.Game.Settings.Language.Value = locale;
			LocaleManagerClass.LocaleManagerClass.UpdateApplicationLanguage();
			if (locale != LocaleManagerClass.DefaultLanguage)
			{
				this.bool_1 = true;
				this.method_6(false);
			}
		}

		// Token: 0x0600EA12 RID: 59922 RVA: 0x005B866C File Offset: 0x005B686C
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Enter) && this._acceptButton.gameObject.activeSelf && this._acceptButton.Interactable)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.ButtonClick);
				this.method_3();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600EA13 RID: 59923 RVA: 0x002145B8 File Offset: 0x002127B8
		public override void Close()
		{
			CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource_0;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
			}
			base.Close();
		}

		// Token: 0x0400B182 RID: 45442
		[SerializeField]
		private DefaultUIButton _acceptButton;

		// Token: 0x0400B183 RID: 45443
		[SerializeField]
		private GameObject _loadingCaption;

		// Token: 0x0400B184 RID: 45444
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400B185 RID: 45445
		[SerializeField]
		private GameObject _descriptionText;

		// Token: 0x0400B186 RID: 45446
		[SerializeField]
		private LocalizationButtonCap _toggleTemplate;

		// Token: 0x0400B187 RID: 45447
		[SerializeField]
		private RectTransform _togglesContainer;

		// Token: 0x0400B188 RID: 45448
		private IBackEndSession iBackEndSession;

		// Token: 0x0400B189 RID: 45449
		private Dictionary<string, LocalizationButtonCap> dictionary_0;

		// Token: 0x0400B18A RID: 45450
		private CancellationTokenSource cancellationTokenSource_0;

		// Token: 0x0400B18B RID: 45451
		private bool bool_1;

		// Token: 0x0200342F RID: 13359
		[CompilerGenerated]
		public class Class2809
		{
			// Token: 0x06014AF6 RID: 84726 RVA: 0x00258815 File Offset: 0x00256A15
			public void method_0(bool arg)
			{
				if (arg)
				{
					this.welcomeScreen_0.method_8(this.localizationString);
				}
			}

			// Token: 0x040115E5 RID: 71141
			public string localizationString;

			// Token: 0x040115E6 RID: 71142
			public WelcomeScreen<T, U> welcomeScreen_0;
		}
	}
}
