using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Utils;
using EFT.Communications;
using EFT.Hideout;
using EFT.InputSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E6F RID: 7791
	public class PreloaderUI : MonoBehaviourSingleton<PreloaderUI>
	{
		// Token: 0x170028E5 RID: 10469
		// (get) Token: 0x0600F04A RID: 61514 RVA: 0x002192A4 File Offset: 0x002174A4
		public InputNode ErrorScreenInputNode
		{
			get
			{
				return this._criticalErrorScreenContainer;
			}
		}

		// Token: 0x170028E6 RID: 10470
		// (get) Token: 0x0600F04B RID: 61515 RVA: 0x002192AC File Offset: 0x002174AC
		public BattleUIMalfunctionGlow MalfunctionGlow
		{
			get
			{
				return this._malfunctionGlow;
			}
		}

		// Token: 0x170028E7 RID: 10471
		// (get) Token: 0x0600F04C RID: 61516 RVA: 0x002192B4 File Offset: 0x002174B4
		public HideoutLoadingScreen HideoutLoadingScreen
		{
			get
			{
				return this._hideoutLoadingScreen;
			}
		}

		// Token: 0x170028E8 RID: 10472
		// (get) Token: 0x0600F04D RID: 61517 RVA: 0x002192BC File Offset: 0x002174BC
		public TMP_FPSCounter FPSCounter
		{
			get
			{
				return this._fpsCounter;
			}
		}

		// Token: 0x170028E9 RID: 10473
		// (get) Token: 0x0600F04E RID: 61518 RVA: 0x002192C4 File Offset: 0x002174C4
		public string Size
		{
			get
			{
				return this._alphaVersionLabel.LocalizationKey;
			}
		}

		// Token: 0x170028EA RID: 10474
		// (set) Token: 0x0600F04F RID: 61519 RVA: 0x002192D1 File Offset: 0x002174D1
		public bool RaidInfoVisibility
		{
			set
			{
				this._raidStartIntro.AlphaMultiplier = (value ? 1f : 0f);
			}
		}

		// Token: 0x170028EB RID: 10475
		// (get) Token: 0x0600F050 RID: 61520 RVA: 0x002192ED File Offset: 0x002174ED
		public bool CanShowErrorScreen
		{
			get
			{
				return !this.UnknownErrorScreen.isActiveAndEnabled;
			}
		}

		// Token: 0x0600F051 RID: 61521 RVA: 0x005D2EB8 File Offset: 0x005D10B8
		public override void Awake()
		{
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			ItemUiContext.Init(this._UIContext);
			this.Console.InitConsole();
			if (this.ErrorScreen != null)
			{
				this._criticalErrorScreenContainer.AddChildNode(this.ErrorScreen);
				this.ErrorScreen.HideGameObject();
			}
			this._alphaVersionLabel.SetFormatValues(new object[]
			{
				VersionNumberClass.Current.Major
			});
			this.string_2 = this._alphaVersionLabel.FormattedText;
			base.Awake();
		}

		// Token: 0x0600F052 RID: 61522 RVA: 0x002192FD File Offset: 0x002174FD
		public void OnDisable()
		{
			if (this.coroutine_1 != null)
			{
				base.StopCoroutine(this.coroutine_1);
				this.coroutine_1 = null;
				this.bool_1 = true;
			}
		}

		// Token: 0x0600F053 RID: 61523 RVA: 0x00219321 File Offset: 0x00217521
		public override void OnDestroy()
		{
			if (this.coroutine_1 != null)
			{
				base.StopCoroutine(this.coroutine_1);
				this.coroutine_1 = null;
				this.bool_1 = true;
			}
			this.MenuTaskBar.Close();
			base.OnDestroy();
		}

		// Token: 0x0600F054 RID: 61524 RVA: 0x005D2F48 File Offset: 0x005D1148
		public void Update()
		{
			if (!this.Console.gameObject.activeSelf)
			{
				foreach (KeyValuePair<KeyCode, string> keyValuePair in this.Binds)
				{
					KeyCode keyCode;
					string text;
					keyValuePair.Deconstruct(out keyCode, out text);
					KeyCode key = keyCode;
					string input = text;
					if (Input.GetKeyDown(key))
					{
						this.Console.TryCommand(input);
					}
				}
			}
			this.method_3();
			this.method_4();
		}

		// Token: 0x0600F055 RID: 61525 RVA: 0x00219356 File Offset: 0x00217556
		public void InitConsole(Profile profile)
		{
			this.Console.OnProfileReceive(profile);
		}

		// Token: 0x0600F056 RID: 61526 RVA: 0x00219364 File Offset: 0x00217564
		public void SetCanvasAsParent(GameObject @object)
		{
			@object.transform.SetParent(this._childrenContainer);
		}

		// Token: 0x0600F057 RID: 61527 RVA: 0x00219377 File Offset: 0x00217577
		public void ShowRaidStartInfo(long raidNumber, DateTime registrationDate, GameDateTime locationTime, EPlayerSide side, string playerName, string location)
		{
			this.SetBlackImageAlpha(1f);
			this.FadeBlackScreen(0.5f, -0.3f);
			this._raidStartIntro.ShowIntro(raidNumber, registrationDate, locationTime, side, playerName, location);
		}

		// Token: 0x0600F058 RID: 61528 RVA: 0x005D2FD8 File Offset: 0x005D11D8
		public void StartBlackScreenShow(float to, float step, Action callback)
		{
			this._overlapBlackImage.gameObject.SetActive(true);
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
			}
			this.coroutine_0 = base.StartCoroutine(this.method_5(to, step, callback));
		}

		// Token: 0x0600F059 RID: 61529 RVA: 0x002193A8 File Offset: 0x002175A8
		public void SetMenuTaskBarVisibility(bool visible)
		{
			this.MenuTaskBar.method_13(visible);
			this._bottomPanelBackground.gameObject.SetActive(visible);
		}

		// Token: 0x0600F05A RID: 61530 RVA: 0x005D3028 File Offset: 0x005D1228
		public void FadeBlackScreen(float pause, float step)
		{
			PreloaderUI.Class2987 @class = new PreloaderUI.Class2987();
			@class.preloaderUI_0 = this;
			@class.step = step;
			this.WaitSeconds(pause, new Action(@class.method_0));
		}

		// Token: 0x0600F05B RID: 61531 RVA: 0x002193C7 File Offset: 0x002175C7
		public void SetBlackImageAlpha(float alpha)
		{
			if (alpha >= 1f)
			{
				this._overlapBlackImage.gameObject.SetActive(true);
			}
			this._overlapBlackImage.color = new Color(0f, 0f, 0f, alpha);
		}

		// Token: 0x0600F05C RID: 61532 RVA: 0x00219402 File Offset: 0x00217602
		public void SetLoaderStatus(bool status)
		{
			this._loader.SetActive(status);
		}

		// Token: 0x0600F05D RID: 61533 RVA: 0x00219410 File Offset: 0x00217610
		public void SetStreamMode(bool status)
		{
			this.bool_0 = status;
			this._rttObject.SetActive(false);
			this._lossObject.SetActive(false);
		}

		// Token: 0x0600F05E RID: 61534 RVA: 0x005D3060 File Offset: 0x005D1260
		public string GenerateScreenshotPath()
		{
			if (!Directory.Exists(PreloaderUI.string_1))
			{
				Directory.CreateDirectory(PreloaderUI.string_1);
			}
			string text = Path.Combine(PreloaderUI.string_1, EFTDateTimeClass.Now.ToString("yyyy-MM-dd[HH-mm]"));
			Camera main = Camera.main;
			if (main != null)
			{
				Transform transform = main.gameObject.transform;
				text += string.Format("_{0}_{1}", transform.position, transform.localRotation).Replace("(", "").Replace(")", "");
			}
			GInterface0 instance = GClass4.Instance;
			if (instance != null)
			{
				text += string.Format("_{0:0.00}", instance.Cycle.Hour);
			}
			return text;
		}

		// Token: 0x0600F05F RID: 61535 RVA: 0x005D3130 File Offset: 0x005D1330
		public void MakeScreenshot()
		{
			MetricsCollectorClass instance = Singleton<MetricsCollectorClass>.Instance;
			if (instance != null)
			{
				instance.TryPauseFrameRelatedMetrics(GClass14.EPauseReason.Snapshot);
			}
			string text = this.GenerateScreenshotPath();
			ScreenCapture.CaptureScreenshot(this.method_0(text));
			NotificationManagerClass.DisplayMessageNotification(text, ENotificationDurationType.Default, ENotificationIconType.Default, null);
			MetricsCollectorClass instance2 = Singleton<MetricsCollectorClass>.Instance;
			if (instance2 == null)
			{
				return;
			}
			instance2.TryResumeFrameRelatedMetrics(GClass14.EPauseReason.Snapshot);
		}

		// Token: 0x0600F060 RID: 61536 RVA: 0x005D3184 File Offset: 0x005D1384
		public string method_0(string path)
		{
			int num;
			if (!(this.string_6 == path))
			{
				num = 0;
			}
			else
			{
				int num2 = this.int_1 + 1;
				this.int_1 = num2;
				num = num2;
			}
			int num3 = num;
			this.string_6 = path;
			this.int_1 = num3;
			do
			{
				path = string.Format("{0} ({1}){2}", this.string_6, num3, ".png");
				num3 = UnityEngine.Random.Range(100000, 999999);
			}
			while (File.Exists(path));
			return path;
		}

		// Token: 0x0600F061 RID: 61537 RVA: 0x005D3200 File Offset: 0x005D1400
		public void ShowErrorScreen(string header, Exception exception, Action acceptCallback = null)
		{
			Debug.LogException(exception);
			string text = exception.Message ?? "";
			while (exception.InnerException != null)
			{
				exception = exception.InnerException;
				Debug.LogException(exception);
				text = text + "\n" + exception.Message;
			}
			this.ShowErrorScreen(header, text, acceptCallback);
		}

		// Token: 0x0600F062 RID: 61538 RVA: 0x005D3258 File Offset: 0x005D1458
		public void ShowErrorScreen(string header, string message, Action acceptCallback = null)
		{
			if (!AsyncWorker.CheckIsMainThread())
			{
				Debug.LogError("You are trying to show error screen from non-main thread!");
				return;
			}
			this.list_0.Add(new GClass3740
			{
				header = header,
				message = message,
				acceptCallback = acceptCallback
			});
			this.method_1().HandleExceptions();
		}

		// Token: 0x0600F063 RID: 61539 RVA: 0x005D32A8 File Offset: 0x005D14A8
		public GClass3835 ShowCriticalErrorScreen(string header, string message, ErrorScreen.EButtonType buttonType, float waitingTime)
		{
			PreloaderUI.Class2988 @class = new PreloaderUI.Class2988();
			@class.preloaderUI_0 = this;
			if (!AsyncWorker.CheckIsMainThread())
			{
				Debug.LogError("You are trying to show error screen from non-main thread!");
				return new GClass3835();
			}
			@class.errorScreen = UnityEngine.Object.Instantiate<ErrorScreen>(this._criticalErrorScreenTemplate, this._criticalErrorScreenContainer.transform, false);
			this._criticalErrorScreenContainer.AddChildNode(@class.errorScreen);
			@class.context = @class.errorScreen.Show(header, message, waitingTime, buttonType, true);
			@class.context.OnClose += @class.method_0;
			return @class.context;
		}

		// Token: 0x0600F064 RID: 61540 RVA: 0x00219431 File Offset: 0x00217631
		public void CloseErrorScreen()
		{
			this.ErrorScreen.Close();
		}

		// Token: 0x0600F065 RID: 61541 RVA: 0x0021943E File Offset: 0x0021763E
		public void ClearErrorQueue()
		{
			this.list_0.Clear();
			this.ErrorScreen.Close();
		}

		// Token: 0x0600F066 RID: 61542 RVA: 0x005D333C File Offset: 0x005D153C
		public Task method_1()
		{
			PreloaderUI.Struct1094 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.preloaderUI_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PreloaderUI.Struct1094>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F067 RID: 61543 RVA: 0x00219456 File Offset: 0x00217656
		public void ResetTimersForShowRttAndLoss()
		{
			this._lossObject.SetActive(false);
			if (this.coroutine_1 != null)
			{
				base.StopCoroutine(this.coroutine_1);
			}
			this.coroutine_1 = base.StartCoroutine(this.method_2());
		}

		// Token: 0x0600F068 RID: 61544 RVA: 0x0021948A File Offset: 0x0021768A
		public IEnumerator method_2()
		{
			PreloaderUI.Class2990 @class = new PreloaderUI.Class2990(0);
			@class.preloaderUI_0 = this;
			return @class;
		}

		// Token: 0x0600F069 RID: 61545 RVA: 0x005D3380 File Offset: 0x005D1580
		public void method_3()
		{
			if (this.bool_0)
			{
				return;
			}
			double rtt = NetworkGameSession.Rtt;
			if (rtt > this.double_2)
			{
				this.float_3 = 0f;
			}
			this.float_3 += Time.deltaTime;
			this._rttObject.SetActive(rtt > 0.0 && this.float_3 <= 2f && GClass2340.InRaid);
			if (this._rttObject.activeSelf && Math.Abs(rtt - this.double_0) > (double)Mathf.Epsilon)
			{
				this.double_0 = rtt;
				this._rttLabel.text = rtt.ToString(CultureInfo.InvariantCulture);
				this._rttLabel.color = GClass842.GClass843.ToRTTColor(rtt);
				return;
			}
		}

		// Token: 0x0600F06A RID: 61546 RVA: 0x005D3440 File Offset: 0x005D1640
		public void method_4()
		{
			int lossPercent = NetworkGameSession.LossPercent;
			bool clientServerConnectionLags = NetworkGameSession.ClientServerConnectionLags;
			bool flag = lossPercent > this.int_0 || clientServerConnectionLags;
			bool flag2 = Math.Abs((double)lossPercent - this.double_1) > (double)Mathf.Epsilon || clientServerConnectionLags;
			if (flag)
			{
				this.float_4 = 0f;
			}
			else
			{
				this.float_4 += Time.deltaTime;
			}
			this._lossObject.SetActive(this.bool_1 && (flag || this.float_4 < 2f) && GClass2340.InRaid);
			if (this._lossObject.activeSelf && flag2)
			{
				this.double_1 = (double)lossPercent;
				this._lossLabel.text = ((lossPercent > 0) ? (lossPercent.ToString(CultureInfo.InvariantCulture) + "%") : "");
				this._lossLabel.color = GClass842.GClass843.ToLossColor(lossPercent);
				return;
			}
		}

		// Token: 0x0600F06B RID: 61547 RVA: 0x00219499 File Offset: 0x00217699
		public void OnApplicationFocus(bool hasFocus)
		{
			if (hasFocus)
			{
				GClass3746.SetCursorLockMode(Cursor.visible, Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.DisplaySettings.Value.FullScreenMode);
			}
		}

		// Token: 0x0600F06C RID: 61548 RVA: 0x002194C6 File Offset: 0x002176C6
		public IEnumerator method_5(float to, float step, Action callback = null)
		{
			PreloaderUI.Class2991 @class = new PreloaderUI.Class2991(0);
			@class.preloaderUI_0 = this;
			@class.to = to;
			@class.step = step;
			@class.callback = callback;
			return @class;
		}

		// Token: 0x0600F06D RID: 61549 RVA: 0x002194EA File Offset: 0x002176EA
		public void SetSessionId(string id)
		{
			this.string_3 = id;
			this.method_6();
		}

		// Token: 0x0600F06E RID: 61550 RVA: 0x002194F9 File Offset: 0x002176F9
		public void SetCommitsNotMatchText(string commitsNotMatchText)
		{
			this.string_4 = commitsNotMatchText;
			this.method_6();
		}

		// Token: 0x0600F06F RID: 61551 RVA: 0x00219508 File Offset: 0x00217708
		public void SetSessionModeText(string sessionMode)
		{
			this.string_5 = sessionMode;
			this.method_6();
		}

		// Token: 0x0600F070 RID: 61552 RVA: 0x005D3524 File Offset: 0x005D1724
		public void method_6()
		{
			string text = this.string_2;
			if (!string.IsNullOrEmpty(this.string_3))
			{
				text = text + " | " + this.string_3;
			}
			if (!string.IsNullOrEmpty(this.string_5))
			{
				text = text + " | " + this.string_5;
			}
			if (!string.IsNullOrEmpty(this.string_4))
			{
				text = text + " | " + this.string_4;
			}
			this._alphaVersionLabel.LocalizationKey = text;
		}

		// Token: 0x0600F071 RID: 61553 RVA: 0x00219517 File Offset: 0x00217717
		public void SetWatermarkStatus(Profile profile, bool watermarkEnabled)
		{
			if (watermarkEnabled)
			{
				this.method_7(profile);
				return;
			}
			this.StopClientWatermark();
		}

		// Token: 0x0600F072 RID: 61554 RVA: 0x0021952A File Offset: 0x0021772A
		public void method_7(Profile profile)
		{
			this.ClientWatermark.Show(profile);
		}

		// Token: 0x0600F073 RID: 61555 RVA: 0x00219538 File Offset: 0x00217738
		public void StopClientWatermark()
		{
			if (this.ClientWatermark.isActiveAndEnabled)
			{
				this.ClientWatermark.Stop();
			}
		}

		// Token: 0x0600F074 RID: 61556 RVA: 0x00219552 File Offset: 0x00217752
		public void ShowPveLoadingScreen()
		{
			this._pveLoadingScreen.Show();
		}

		// Token: 0x0600F075 RID: 61557 RVA: 0x0021955F File Offset: 0x0021775F
		public void ClosePveLoadingScreen()
		{
			this._pveLoadingScreen.LoadComplete();
		}

		// Token: 0x0600F076 RID: 61558 RVA: 0x0021956C File Offset: 0x0021776C
		public void SetNetworkViewSettings(GClass1706.GClass1709 clientSettingsNetworkStateView)
		{
			if (clientSettingsNetworkStateView == null)
			{
				return;
			}
			this.double_2 = (double)clientSettingsNetworkStateView.RttThreshold;
			this.int_0 = clientSettingsNetworkStateView.LossThreshold;
		}

		// Token: 0x0400B715 RID: 46869
		private const float float_0 = 2f;

		// Token: 0x0400B716 RID: 46870
		private const float float_1 = 2f;

		// Token: 0x0400B717 RID: 46871
		private const float float_2 = 30f;

		// Token: 0x0400B718 RID: 46872
		private const string string_0 = ".png";

		// Token: 0x0400B719 RID: 46873
		private static readonly string string_1 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Escape from Tarkov", "Screenshots");

		// Token: 0x0400B71A RID: 46874
		[SerializeField]
		private LocalizedText _alphaVersionLabel;

		// Token: 0x0400B71B RID: 46875
		[SerializeField]
		private RectTransform _childrenContainer;

		// Token: 0x0400B71C RID: 46876
		[SerializeField]
		private Image _overlapBlackImage;

		// Token: 0x0400B71D RID: 46877
		[SerializeField]
		private RaidStartIntro _raidStartIntro;

		// Token: 0x0400B71E RID: 46878
		[SerializeField]
		private TMP_FPSCounter _fpsCounter;

		// Token: 0x0400B71F RID: 46879
		[SerializeField]
		private HideoutLoadingScreen _hideoutLoadingScreen;

		// Token: 0x0400B720 RID: 46880
		[SerializeField]
		private PveGameModeLoadingScreen _pveLoadingScreen;

		// Token: 0x0400B721 RID: 46881
		[SerializeField]
		private GameObject _rttObject;

		// Token: 0x0400B722 RID: 46882
		[SerializeField]
		private TextMeshProUGUI _rttLabel;

		// Token: 0x0400B723 RID: 46883
		[SerializeField]
		private GameObject _lossObject;

		// Token: 0x0400B724 RID: 46884
		[SerializeField]
		private TextMeshProUGUI _lossLabel;

		// Token: 0x0400B725 RID: 46885
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400B726 RID: 46886
		[SerializeField]
		private ItemUiContext _UIContext;

		// Token: 0x0400B727 RID: 46887
		[SerializeField]
		private GameObject _bottomPanelBackground;

		// Token: 0x0400B728 RID: 46888
		[SerializeField]
		private ErrorScreen ErrorScreen;

		// Token: 0x0400B729 RID: 46889
		[SerializeField]
		private ErrorScreen _criticalErrorScreenTemplate;

		// Token: 0x0400B72A RID: 46890
		[SerializeField]
		private EmptyInputNode _criticalErrorScreenContainer;

		// Token: 0x0400B72B RID: 46891
		[SerializeField]
		private BattleUIMalfunctionGlow _malfunctionGlow;

		// Token: 0x0400B72C RID: 46892
		[SerializeField]
		public TMP_Text WetLog;

		// Token: 0x0400B72D RID: 46893
		public Dictionary<KeyCode, string> Binds = new Dictionary<KeyCode, string>();

		// Token: 0x0400B72E RID: 46894
		public ClientWatermark ClientWatermark;

		// Token: 0x0400B72F RID: 46895
		public ConsoleScreen Console;

		// Token: 0x0400B730 RID: 46896
		public UnknownErrorScreen UnknownErrorScreen;

		// Token: 0x0400B731 RID: 46897
		public NotifierView NotifierView;

		// Token: 0x0400B732 RID: 46898
		public MenuTaskBar MenuTaskBar;

		// Token: 0x0400B733 RID: 46899
		private Coroutine coroutine_0;

		// Token: 0x0400B734 RID: 46900
		private double double_0;

		// Token: 0x0400B735 RID: 46901
		private double double_1;

		// Token: 0x0400B736 RID: 46902
		private float float_3;

		// Token: 0x0400B737 RID: 46903
		private float float_4;

		// Token: 0x0400B738 RID: 46904
		private string string_2;

		// Token: 0x0400B739 RID: 46905
		private string string_3;

		// Token: 0x0400B73A RID: 46906
		private string string_4;

		// Token: 0x0400B73B RID: 46907
		private string string_5;

		// Token: 0x0400B73C RID: 46908
		private bool bool_0;

		// Token: 0x0400B73D RID: 46909
		private double double_2 = 100.0;

		// Token: 0x0400B73E RID: 46910
		private int int_0;

		// Token: 0x0400B73F RID: 46911
		private bool bool_1;

		// Token: 0x0400B740 RID: 46912
		private Coroutine coroutine_1;

		// Token: 0x0400B741 RID: 46913
		private List<GClass3740> list_0 = new List<GClass3740>();

		// Token: 0x0400B742 RID: 46914
		private string string_6;

		// Token: 0x0400B743 RID: 46915
		private int int_1;

		// Token: 0x0200354E RID: 13646
		[CompilerGenerated]
		public class Class2987
		{
			// Token: 0x06014E4C RID: 85580 RVA: 0x007008C0 File Offset: 0x006FEAC0
			public void method_0()
			{
				if (this.preloaderUI_0.coroutine_0 != null)
				{
					this.preloaderUI_0.StopCoroutine(this.preloaderUI_0.coroutine_0);
					this.preloaderUI_0.coroutine_0 = null;
				}
				PreloaderUI preloaderUI = this.preloaderUI_0;
				MonoBehaviour monoBehaviour = this.preloaderUI_0;
				PreloaderUI preloaderUI2 = this.preloaderUI_0;
				float to = 0f;
				float num = this.step;
				Action callback;
				if ((callback = this.action_0) == null)
				{
					callback = (this.action_0 = new Action(this.method_1));
				}
				preloaderUI.coroutine_0 = monoBehaviour.StartCoroutine(preloaderUI2.method_5(to, num, callback));
			}

			// Token: 0x06014E4D RID: 85581 RVA: 0x0025AE66 File Offset: 0x00259066
			public void method_1()
			{
				this.preloaderUI_0._overlapBlackImage.gameObject.SetActive(false);
			}

			// Token: 0x04011972 RID: 72050
			public PreloaderUI preloaderUI_0;

			// Token: 0x04011973 RID: 72051
			public float step;

			// Token: 0x04011974 RID: 72052
			public Action action_0;
		}

		// Token: 0x0200354F RID: 13647
		[CompilerGenerated]
		public class Class2988
		{
			// Token: 0x06014E4F RID: 85583 RVA: 0x0025AE86 File Offset: 0x00259086
			public void method_0()
			{
				UnityEngine.Object.Destroy(this.errorScreen.gameObject);
				this.preloaderUI_0._criticalErrorScreenContainer.RemoveChildNode(this.errorScreen);
				this.context.OnClose -= this.method_0;
			}

			// Token: 0x04011975 RID: 72053
			public ErrorScreen errorScreen;

			// Token: 0x04011976 RID: 72054
			public PreloaderUI preloaderUI_0;

			// Token: 0x04011977 RID: 72055
			public GClass3835 context;
		}

		// Token: 0x02003550 RID: 13648
		[CompilerGenerated]
		public class Class2989
		{
			// Token: 0x06014E51 RID: 85585 RVA: 0x0025AECD File Offset: 0x002590CD
			public void method_0()
			{
				Action acceptCallback = this.nextErrorData.acceptCallback;
				if (acceptCallback != null)
				{
					acceptCallback();
				}
				this.context.OnClose -= this.method_0;
			}

			// Token: 0x04011978 RID: 72056
			public GClass3740 nextErrorData;

			// Token: 0x04011979 RID: 72057
			public GClass3835 context;
		}
	}
}
