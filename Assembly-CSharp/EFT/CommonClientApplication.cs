using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Serialization;
using EFT.UI;
using FilesChecker;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT
{
	// Token: 0x0200121D RID: 4637
	public abstract class CommonClientApplication<T> : ClientApplication<T> where T : class, IBackEndSession
	{
		// Token: 0x060091A3 RID: 37283 RVA: 0x001D9947 File Offset: 0x001D7B47
		public void OnValidate()
		{
			if (this._fixedFrameRate < 20)
			{
				this._fixedFrameRate = 20;
			}
			this._fixedDeltaTime = 1f / (float)this._fixedFrameRate;
			GameDateTime.Validate(ref this._localGameDate, ref this._localGameTime, ref this._localGameTimeFactor, false);
		}

		// Token: 0x060091A4 RID: 37284 RVA: 0x004B1F9C File Offset: 0x004B019C
		public override void Awake()
		{
			GClass2313.ResetAudioBuffer();
			Application.targetFrameRate = 60;
			this._commandLineArgs = new GClass2300();
			this._backendUrl = BackendConfigAbstractClass.BackendUrl;
			Binary.FindStoreableCode = false;
			GClass720.Setup(LoggerMode.Replace, true);
			Class393.Setup();
			this.ConfigureApplication();
			GClass3130.Init();
			GClass3381.Init();
			base.Awake();
			EDriveType edriveType = Class1467.smethod_3();
			EDriveType edriveType2 = Class1467.smethod_5();
			this.Logger.LogInfo(string.Format("driveType:{0} swapDriveType:{1}", edriveType, edriveType2), Array.Empty<object>());
			StaticManager.BeginCoroutine(base.CheckNVidiaReflexAvailability());
			if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Direct3D11)
			{
				Application.Quit();
			}
			DLSSWrapper.IsDLSSSupported();
		}

		// Token: 0x060091A5 RID: 37285 RVA: 0x004B2048 File Offset: 0x004B0248
		public override Task StartTask()
		{
			CommonClientApplication<T>.Struct359 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.commonClientApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<CommonClientApplication<T>.Struct359>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091A6 RID: 37286 RVA: 0x004B208C File Offset: 0x004B028C
		public virtual bool ConfigureApplication()
		{
			BackendConfigAbstractClass.Config = new ApplicationConfigClass();
			bool flag = true | BackendConfigAbstractClass.Config.PatchConfig(this._commandLineArgs.ConfigPatch);
			ApplicationConfigClass config = BackendConfigAbstractClass.Config;
			LoggerClass.UnityDebugLogsEnabled = config.Log.UnityDebugLogsEnabled;
			LoggerClass.IsLogsEnabled = !config.Log.DisableAllLogs;
			bool result;
			if (config.Log.DisableAllLogs)
			{
				UnityEngine.Debug.unityLogger.logEnabled = !config.Log.DisableAllLogs;
				Application.SetStackTraceLogType(LogType.Assert, StackTraceLogType.None);
				Application.SetStackTraceLogType(LogType.Error, StackTraceLogType.None);
				Application.SetStackTraceLogType(LogType.Exception, StackTraceLogType.None);
				Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);
				Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
				result = flag;
				if (!flag)
				{
					goto IL_CA;
				}
			}
			else
			{
				result = flag;
				if (!flag)
				{
					goto IL_CA;
				}
			}
			this._backendUrl = config.BackendUrl;
			this._matchingVersion = config.MatchingVersion;
			this._buildVersion = config.BuildVersion;
			this._resetSettings = config.ResetSettings;
			IL_CA:
			this._objectsFactoryConfig = ObjectsFactoryDataClass.Create(config.Pools.AmmoPoolSize, config.Pools.WeaponsPoolSize, config.Pools.MagsPoolSize, config.Pools.ItemsPoolSize, config.Pools.PlayersPoolSize);
			return result;
		}

		// Token: 0x060091A7 RID: 37287 RVA: 0x004B21A8 File Offset: 0x004B03A8
		public Task RunFilesChecking(ConsistencyEnsuranceMode ordinaryFileEnsuranceMode = ConsistencyEnsuranceMode.Fast, ConsistencyEnsuranceMode criticalFileEnsuranceMode = ConsistencyEnsuranceMode.Full, CancellationToken token = default(CancellationToken))
		{
			CommonClientApplication<T>.Struct358 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.commonClientApplication_0 = this;
			@struct.ordinaryFileEnsuranceMode = ordinaryFileEnsuranceMode;
			@struct.criticalFileEnsuranceMode = criticalFileEnsuranceMode;
			@struct.token = token;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<CommonClientApplication<T>.Struct358>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091A8 RID: 37288 RVA: 0x004B2204 File Offset: 0x004B0404
		public Task DefaultBundleCheck(string bundlePath)
		{
			CommonClientApplication<T>.Struct357 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.commonClientApplication_0 = this;
			@struct.bundlePath = bundlePath;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<CommonClientApplication<T>.Struct357>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091A9 RID: 37289
		public abstract Task BundleCheck(string bundlePath);

		// Token: 0x060091AA RID: 37290
		public abstract Task LoadLoginScenes();

		// Token: 0x060091AB RID: 37291
		public abstract Task CreateBackend(ESessionMode sessionMode);

		// Token: 0x060091AC RID: 37292
		public abstract Task LoadMainMenu();

		// Token: 0x060091AD RID: 37293 RVA: 0x001D9986 File Offset: 0x001D7B86
		public CommonClientApplication()
		{
		}

		// Token: 0x060091AE RID: 37294 RVA: 0x001D99B7 File Offset: 0x001D7BB7
		[CompilerGenerated]
		public void method_1()
		{
			this.StartTask().HandleExceptions();
		}

		// Token: 0x060091AF RID: 37295 RVA: 0x001D99C4 File Offset: 0x001D7BC4
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_2()
		{
			return base.StartTask();
		}

		// Token: 0x040079D0 RID: 31184
		[SerializeField]
		protected bool _developMode;

		// Token: 0x040079D1 RID: 31185
		[SerializeField]
		protected int _fixedFrameRate = 60;

		// Token: 0x040079D2 RID: 31186
		[SerializeField]
		protected float _fixedDeltaTime = 0.016666668f;

		// Token: 0x040079D3 RID: 31187
		[SerializeField]
		protected string _localGameDate;

		// Token: 0x040079D4 RID: 31188
		[SerializeField]
		protected string _localGameTime;

		// Token: 0x040079D5 RID: 31189
		[SerializeField]
		protected float _localGameTimeFactor = 1f;

		// Token: 0x040079D6 RID: 31190
		[SerializeField]
		protected bool _resetSettings;

		// Token: 0x040079D7 RID: 31191
		[SerializeField]
		protected string _matchingVersion;

		// Token: 0x040079D8 RID: 31192
		protected ObjectsFactoryDataClass _objectsFactoryConfig;

		// Token: 0x040079D9 RID: 31193
		protected GClass2300 _commandLineArgs;

		// Token: 0x040079DA RID: 31194
		protected string _backendUrl;

		// Token: 0x040079DB RID: 31195
		protected bool _sessionCreated;

		// Token: 0x040079DC RID: 31196
		protected string _buildVersion = "";

		// Token: 0x02002A9F RID: 10911
		[CompilerGenerated]
		public class Class1476
		{
			// Token: 0x06012A92 RID: 76434 RVA: 0x0024309D File Offset: 0x0024129D
			public Task<ICheckResult> method_0()
			{
				return this.filesChecker.EnsureConsistency(this.ordinaryFileEnsuranceMode, this.criticalFileEnsuranceMode, null, this.token);
			}

			// Token: 0x0400F1E9 RID: 61929
			public IFilesChecker filesChecker;

			// Token: 0x0400F1EA RID: 61930
			public ConsistencyEnsuranceMode ordinaryFileEnsuranceMode;

			// Token: 0x0400F1EB RID: 61931
			public ConsistencyEnsuranceMode criticalFileEnsuranceMode;

			// Token: 0x0400F1EC RID: 61932
			public CancellationToken token;
		}

		// Token: 0x02002AA0 RID: 10912
		[CompilerGenerated]
		public class Class1477
		{
			// Token: 0x06012A94 RID: 76436 RVA: 0x002430C5 File Offset: 0x002412C5
			public void method_0()
			{
				MonoBehaviourSingleton<PreloaderUI>.Instance.CloseErrorScreen();
				this.completionSource.SetResult(true);
			}

			// Token: 0x0400F1ED RID: 61933
			public TaskCompletionSource<bool> completionSource;
		}

		// Token: 0x02002AA1 RID: 10913
		[CompilerGenerated]
		public class Class1478
		{
			// Token: 0x06012A96 RID: 76438 RVA: 0x002430E5 File Offset: 0x002412E5
			public Task<ICheckResult> method_0()
			{
				return this.filesChecker.EnsureConsistencySingle(this.resultPath, this.ordinaryFileEnsuranceMode, this.criticalFileEnsuranceMode, CancellationToken.None);
			}

			// Token: 0x0400F1EE RID: 61934
			public IFilesChecker filesChecker;

			// Token: 0x0400F1EF RID: 61935
			public string resultPath;

			// Token: 0x0400F1F0 RID: 61936
			public ConsistencyEnsuranceMode ordinaryFileEnsuranceMode;

			// Token: 0x0400F1F1 RID: 61937
			public ConsistencyEnsuranceMode criticalFileEnsuranceMode;
		}

		// Token: 0x02002AA2 RID: 10914
		[CompilerGenerated]
		public class Class1479
		{
			// Token: 0x06012A98 RID: 76440 RVA: 0x00243111 File Offset: 0x00241311
			public void method_0()
			{
				MonoBehaviourSingleton<PreloaderUI>.Instance.CloseErrorScreen();
				this.completionSource.SetResult(true);
			}

			// Token: 0x0400F1F2 RID: 61938
			public TaskCompletionSource<object> completionSource;
		}
	}
}
