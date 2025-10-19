using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using Diz.Binding;
using EFT;
using EFT.Customization;
using EFT.Dialogs;
using EFT.HandBook;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.Trading;
using EFT.UI.Ragfair;
using JsonType;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001252 RID: 4690
public class BackendDummyClass : IBackendInterface<BackendDummyClass.GClass2321>, IBackendStatus
{
	// Token: 0x060093B8 RID: 37816 RVA: 0x001DAFB1 File Offset: 0x001D91B1
	public static BackendDummyClass smethod_0(string ipAddress = "localhost", int port = 7777, bool loadTemplatesFromBackend = false)
	{
		return new BackendDummyClass(ipAddress, port, loadTemplatesFromBackend);
	}

	// Token: 0x060093B9 RID: 37817 RVA: 0x001DAFBB File Offset: 0x001D91BB
	public BackendDummyClass(string ipAddress, int port, bool loadTemplatesFromBackend = false)
	{
		this.String_0 = ipAddress;
		this.Int_0 = port;
		this.Bool_0 = loadTemplatesFromBackend;
		this.Status = BackendStatus.Stopped;
	}

	// Token: 0x17001644 RID: 5700
	// (get) Token: 0x060093BA RID: 37818 RVA: 0x001DAFDF File Offset: 0x001D91DF
	// (set) Token: 0x060093BB RID: 37819 RVA: 0x001DAFE7 File Offset: 0x001D91E7
	public BackendStatus Status { get; set; }

	// Token: 0x17001645 RID: 5701
	// (get) Token: 0x060093BC RID: 37820 RVA: 0x001DAFF0 File Offset: 0x001D91F0
	// (set) Token: 0x060093BD RID: 37821 RVA: 0x001DAFF8 File Offset: 0x001D91F8
	public BackendDummyClass.GClass2321 Session
	{
		get
		{
			return this.Gclass2321_0;
		}
		set
		{
			if (this.Status == BackendStatus.Started)
			{
				this.Logout().HandleExceptions();
			}
		}
	}

	// Token: 0x17001646 RID: 5702
	// (get) Token: 0x060093BE RID: 37822 RVA: 0x001DB00E File Offset: 0x001D920E
	// (set) Token: 0x060093BF RID: 37823 RVA: 0x001DB016 File Offset: 0x001D9216
	public ITraderInteractions TradingSession
	{
		get
		{
			return this.Gclass2321_0;
		}
		set
		{
			if (this.Status == BackendStatus.Started)
			{
				this.Logout().HandleExceptions();
			}
		}
	}

	// Token: 0x060093C0 RID: 37824 RVA: 0x001DB02C File Offset: 0x001D922C
	public void ManualUpdate()
	{
	}

	// Token: 0x060093C1 RID: 37825 RVA: 0x001DB02E File Offset: 0x001D922E
	public void FlushOperationQueue(Callback callback)
	{
	}

	// Token: 0x060093C2 RID: 37826 RVA: 0x001DB030 File Offset: 0x001D9230
	public Task<IResult> FlushOperationQueue()
	{
		return SuccessfulResult.Task;
	}

	// Token: 0x060093C3 RID: 37827 RVA: 0x001DB037 File Offset: 0x001D9237
	public Task<ESessionMode> GetSessionMode(ESessionMode sessionMode, bool sessionIsRecreated)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060093C4 RID: 37828 RVA: 0x001DB03E File Offset: 0x001D923E
	public Task<GClass1408> GetTemplates(GClass1408 returnInCaseOfCache)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060093C5 RID: 37829 RVA: 0x001DB045 File Offset: 0x001D9245
	public void RegisterDevice(string email, string activateCode, Callback onFinished)
	{
		onFinished.Succeed();
	}

	// Token: 0x060093C6 RID: 37830 RVA: 0x001DB04D File Offset: 0x001D924D
	public Task<BackendDummyClass.GClass2321> CreateClientSession()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060093C7 RID: 37831 RVA: 0x001DB054 File Offset: 0x001D9254
	public Task RegenerateToken()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060093C8 RID: 37832 RVA: 0x001DB05B File Offset: 0x001D925B
	public Task ValidateVersion()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060093C9 RID: 37833 RVA: 0x004B887C File Offset: 0x004B6A7C
	public Task<Result<GClass903>> Login(string login, string password)
	{
		if (this.Status != BackendStatus.Stopped)
		{
			return Task.FromResult<Result<GClass903>>(new Result<GClass903>
			{
				Error = "Session already stopped"
			});
		}
		this.Gclass2321_0 = new BackendDummyClass.GClass2321(this, !this.Bool_0);
		return Task.FromResult<Result<GClass903>>(new Result<GClass903>(new GClass903
		{
			BanTime = 0.0,
			Session = this.Gclass2321_0,
			TradingSession = this.Gclass2321_0,
			UtcTime = 0.0
		}));
	}

	// Token: 0x060093CA RID: 37834 RVA: 0x004B8908 File Offset: 0x004B6B08
	public static void LoadFromFile<T>(string fileName, Callback<T> onFinished)
	{
		TextAsset textAsset = GClass861.Load<TextAsset>(fileName);
		if (textAsset == null)
		{
			Debug.LogErrorFormat("{0} can't load file '{1}'", new object[]
			{
				"ClientBackEndEmulator",
				fileName
			});
			onFinished(new Result<T>(default(T), "File not found"));
			return;
		}
		string text = textAsset.text;
		try
		{
			GenericParsedJsonResponseClass<T> genericParsedJsonResponseClass = text.ParseJsonTo(Array.Empty<JsonConverter>());
			onFinished(new Result<T>(genericParsedJsonResponseClass.data, (genericParsedJsonResponseClass.err != 0) ? genericParsedJsonResponseClass.err.ToString() : null));
		}
		catch (JsonSerializationException)
		{
			JsonParserClass.LogJsonDeserializationError<T>(text);
			onFinished(new Result<T>(default(T), "File not found"));
		}
		catch (Exception)
		{
			Debug.LogErrorFormat("{0} can't parse file '{1}'", new object[]
			{
				"ClientBackEndEmulator",
				fileName
			});
			onFinished(new Result<T>(default(T), "File not found"));
		}
		Debug.Log("Loaded from file: " + fileName);
	}

	// Token: 0x060093CB RID: 37835 RVA: 0x004B8A20 File Offset: 0x004B6C20
	public static void smethod_1<T>(string url, Callback<T> onFinished)
	{
		GenericParsedJsonResponseClass<T> genericParsedJsonResponseClass = new GClass845().UploadString(url, string.Empty, "POST").ParseJsonTo(Array.Empty<JsonConverter>());
		Debug.Log("Loaded from backend: " + url);
		onFinished(new Result<T>(genericParsedJsonResponseClass.data, (genericParsedJsonResponseClass.err != 0) ? genericParsedJsonResponseClass.err.ToString() : null));
	}

	// Token: 0x060093CC RID: 37836 RVA: 0x004B8A84 File Offset: 0x004B6C84
	public Task<GClass1807> GetMainMenuLocalization(string locale)
	{
		TaskCompletionSource<GClass1807> taskCompletionSource = new TaskCompletionSource<GClass1807>();
		BackendDummyClass.LoadFromFile<GClass1807>("TestBackendLocale" + locale, new Callback<GClass1807>(taskCompletionSource.SetFromRequestResult<GClass1807>));
		return taskCompletionSource.Task;
	}

	// Token: 0x060093CD RID: 37837 RVA: 0x001DB062 File Offset: 0x001D9262
	public Task<Dictionary<string, string>> GetAvailableLanguages()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060093CE RID: 37838 RVA: 0x001DB069 File Offset: 0x001D9269
	public Task Logout()
	{
		this.Destroy();
		return Task.CompletedTask;
	}

	// Token: 0x060093CF RID: 37839 RVA: 0x001DB077 File Offset: 0x001D9277
	public void EnableDiagnostics(bool webDiagnosticsEnabled)
	{
	}

	// Token: 0x060093D0 RID: 37840 RVA: 0x001DB079 File Offset: 0x001D9279
	public Task Destroy()
	{
		if (this.Gclass2321_0 == null)
		{
			this.Status = BackendStatus.Stopped;
			return null;
		}
		this.Status = BackendStatus.Stopped;
		BackendDummyClass.GClass2321 gclass2321_ = this.Gclass2321_0;
		if (gclass2321_ != null)
		{
			gclass2321_.Destroy();
		}
		this.Gclass2321_0 = null;
		return null;
	}

	// Token: 0x04007B60 RID: 31584
	[NonSerialized]
	public string String_0;

	// Token: 0x04007B61 RID: 31585
	[NonSerialized]
	public int Int_0;

	// Token: 0x04007B62 RID: 31586
	[NonSerialized]
	public float Float_0;

	// Token: 0x04007B63 RID: 31587
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04007B64 RID: 31588
	[NonSerialized]
	public BackendDummyClass.GClass2321 Gclass2321_0;

	// Token: 0x04007B65 RID: 31589
	[CompilerGenerated]
	[NonSerialized]
	public BackendStatus BackendStatus_0;

	// Token: 0x02002B42 RID: 11074
	public class GClass2321 : ISession, IBackEndSession, GInterface19, ITraderInteractions, IChatInteractions, IPlayerAndPetProfile, GInterface221, IRepairInteractions, GInterface225<RaidSettings>, IQuestActions
	{
		// Token: 0x06012C2A RID: 76842 RVA: 0x002440AC File Offset: 0x002422AC
		public string GetPhpSessionId()
		{
			return null;
		}

		// Token: 0x17003013 RID: 12307
		// (get) Token: 0x06012C2B RID: 76843 RVA: 0x002440AF File Offset: 0x002422AF
		public GInterface17 Cache
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17003014 RID: 12308
		// (get) Token: 0x06012C2C RID: 76844 RVA: 0x002440B2 File Offset: 0x002422B2
		public ESeason Season
		{
			get
			{
				return ESeason.Summer;
			}
		}

		// Token: 0x17003015 RID: 12309
		// (get) Token: 0x06012C2D RID: 76845 RVA: 0x002440B5 File Offset: 0x002422B5
		public SeasonsSettingsClass SeasonsSettings
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17003016 RID: 12310
		// (get) Token: 0x06012C2E RID: 76846 RVA: 0x002440B8 File Offset: 0x002422B8
		public WeatherClass Weather
		{
			get
			{
				return WeatherClass.CreateDefault();
			}
		}

		// Token: 0x17003017 RID: 12311
		// (get) Token: 0x06012C2F RID: 76847 RVA: 0x002440BF File Offset: 0x002422BF
		// (set) Token: 0x06012C30 RID: 76848 RVA: 0x002440C7 File Offset: 0x002422C7
		public string LocationTime { get; set; }

		// Token: 0x17003018 RID: 12312
		// (get) Token: 0x06012C31 RID: 76849 RVA: 0x002440D0 File Offset: 0x002422D0
		// (set) Token: 0x06012C32 RID: 76850 RVA: 0x002440D8 File Offset: 0x002422D8
		public float Acceleration { get; set; }

		// Token: 0x17003019 RID: 12313
		// (get) Token: 0x06012C33 RID: 76851 RVA: 0x002440E1 File Offset: 0x002422E1
		// (set) Token: 0x06012C34 RID: 76852 RVA: 0x002440E9 File Offset: 0x002422E9
		public ChatServerClass[] ChatServers { get; set; }

		// Token: 0x1700301A RID: 12314
		// (get) Token: 0x06012C35 RID: 76853 RVA: 0x002440F2 File Offset: 0x002422F2
		public ESessionMode SessionMode { get; }

		// Token: 0x14000493 RID: 1171
		// (add) Token: 0x06012C36 RID: 76854 RVA: 0x006A0E18 File Offset: 0x0069F018
		// (remove) Token: 0x06012C37 RID: 76855 RVA: 0x006A0E50 File Offset: 0x0069F050
		public event Action<int, string> InventoryErrorHappened
		{
			[CompilerGenerated]
			add
			{
				Action<int, string> action = this.action_0;
				Action<int, string> action2;
				do
				{
					action2 = action;
					Action<int, string> value2 = (Action<int, string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<int, string>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<int, string> action = this.action_0;
				Action<int, string> action2;
				do
				{
					action2 = action;
					Action<int, string> value2 = (Action<int, string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<int, string>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000494 RID: 1172
		// (add) Token: 0x06012C38 RID: 76856 RVA: 0x006A0E88 File Offset: 0x0069F088
		// (remove) Token: 0x06012C39 RID: 76857 RVA: 0x006A0EC0 File Offset: 0x0069F0C0
		public event Action<EBackendErrorCode, string> OnSessionError
		{
			[CompilerGenerated]
			add
			{
				Action<EBackendErrorCode, string> action = this.action_1;
				Action<EBackendErrorCode, string> action2;
				do
				{
					action2 = action;
					Action<EBackendErrorCode, string> value2 = (Action<EBackendErrorCode, string>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<EBackendErrorCode, string>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<EBackendErrorCode, string> action = this.action_1;
				Action<EBackendErrorCode, string> action2;
				do
				{
					action2 = action;
					Action<EBackendErrorCode, string> value2 = (Action<EBackendErrorCode, string>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<EBackendErrorCode, string>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000495 RID: 1173
		// (add) Token: 0x06012C3A RID: 76858 RVA: 0x006A0EF8 File Offset: 0x0069F0F8
		// (remove) Token: 0x06012C3B RID: 76859 RVA: 0x006A0F30 File Offset: 0x0069F130
		public event Action<IInventoryWarning> InventoryWarningHappened
		{
			[CompilerGenerated]
			add
			{
				Action<IInventoryWarning> action = this.action_2;
				Action<IInventoryWarning> action2;
				do
				{
					action2 = action;
					Action<IInventoryWarning> value2 = (Action<IInventoryWarning>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<IInventoryWarning>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<IInventoryWarning> action = this.action_2;
				Action<IInventoryWarning> action2;
				do
				{
					action2 = action;
					Action<IInventoryWarning> value2 = (Action<IInventoryWarning>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<IInventoryWarning>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x06012C3C RID: 76860 RVA: 0x006A0F68 File Offset: 0x0069F168
		public GClass2321(BackendDummyClass backEnd, bool downloadTemplatesFromFile = true)
		{
			this.BackendDummyClass = backEnd;
			this.Bool_0 = downloadTemplatesFromFile;
			this.InsuranceCompany = new InsuranceCompanyClass(this, this.Profile);
		}

		// Token: 0x1700301B RID: 12315
		// (get) Token: 0x06012C3D RID: 76861 RVA: 0x002440FA File Offset: 0x002422FA
		public long TotalInGameTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700301C RID: 12316
		// (get) Token: 0x06012C3E RID: 76862 RVA: 0x00244105 File Offset: 0x00242305
		public Dictionary<EGame, bool> PurchasedGames
		{
			get
			{
				return new Dictionary<EGame, bool>
				{
					{
						EGame.Arena,
						false
					},
					{
						EGame.Eft,
						false
					}
				};
			}
		}

		// Token: 0x1700301D RID: 12317
		// (get) Token: 0x06012C3F RID: 76863 RVA: 0x0024411C File Offset: 0x0024231C
		// (set) Token: 0x06012C40 RID: 76864 RVA: 0x00244124 File Offset: 0x00242324
		public bool IsGameSynced { get; set; }

		// Token: 0x1700301E RID: 12318
		// (get) Token: 0x06012C41 RID: 76865 RVA: 0x0024412D File Offset: 0x0024232D
		public bool ReportAvailable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700301F RID: 12319
		// (get) Token: 0x06012C42 RID: 76866 RVA: 0x00244130 File Offset: 0x00242330
		// (set) Token: 0x06012C43 RID: 76867 RVA: 0x00244138 File Offset: 0x00242338
		public LocationSettingsClass LocationSettings { get; set; }

		// Token: 0x17003020 RID: 12320
		// (get) Token: 0x06012C44 RID: 76868 RVA: 0x00244141 File Offset: 0x00242341
		// (set) Token: 0x06012C45 RID: 76869 RVA: 0x00244149 File Offset: 0x00242349
		public Profile[] AllProfiles { get; set; }

		// Token: 0x17003021 RID: 12321
		// (get) Token: 0x06012C46 RID: 76870 RVA: 0x00244152 File Offset: 0x00242352
		// (set) Token: 0x06012C47 RID: 76871 RVA: 0x0024415A File Offset: 0x0024235A
		public Profile Profile { get; set; }

		// Token: 0x17003022 RID: 12322
		// (get) Token: 0x06012C48 RID: 76872 RVA: 0x00244163 File Offset: 0x00242363
		// (set) Token: 0x06012C49 RID: 76873 RVA: 0x0024416B File Offset: 0x0024236B
		public SessionCountersClass OverallAccountStats { get; set; }

		// Token: 0x17003023 RID: 12323
		// (get) Token: 0x06012C4A RID: 76874 RVA: 0x00244174 File Offset: 0x00242374
		// (set) Token: 0x06012C4B RID: 76875 RVA: 0x0024417C File Offset: 0x0024237C
		public float ProfilesUpdateTime { get; set; }

		// Token: 0x17003024 RID: 12324
		// (get) Token: 0x06012C4C RID: 76876 RVA: 0x00244185 File Offset: 0x00242385
		// (set) Token: 0x06012C4D RID: 76877 RVA: 0x0024418D File Offset: 0x0024238D
		public bool LimitedServersAvailability { get; set; }

		// Token: 0x17003025 RID: 12325
		// (get) Token: 0x06012C4E RID: 76878 RVA: 0x00244196 File Offset: 0x00242396
		// (set) Token: 0x06012C4F RID: 76879 RVA: 0x0024419E File Offset: 0x0024239E
		public LastPlayerStateClass LastPlayerState { get; set; }

		// Token: 0x17003026 RID: 12326
		// (get) Token: 0x06012C50 RID: 76880 RVA: 0x002441A7 File Offset: 0x002423A7
		public Profile ProfileOfPet
		{
			get
			{
				if (this.Profile != null && this.AllProfiles != null)
				{
					return this.AllProfiles.SingleOrDefault(new Func<Profile, bool>(this.method_1));
				}
				return null;
			}
		}

		// Token: 0x17003027 RID: 12327
		// (get) Token: 0x06012C51 RID: 76881 RVA: 0x002441D2 File Offset: 0x002423D2
		// (set) Token: 0x06012C52 RID: 76882 RVA: 0x002441DA File Offset: 0x002423DA
		public ProfileStatusClass[] AllProfileStatus { get; set; }

		// Token: 0x17003028 RID: 12328
		// (get) Token: 0x06012C53 RID: 76883 RVA: 0x002441E3 File Offset: 0x002423E3
		public ProfileStatusClass ActiveProfileStatus
		{
			get
			{
				ProfileStatusClass[] allProfileStatus = this.AllProfileStatus;
				if (allProfileStatus == null)
				{
					return null;
				}
				return allProfileStatus.FirstOrDefault(new Func<ProfileStatusClass, bool>(this.method_2));
			}
		}

		// Token: 0x17003029 RID: 12329
		// (get) Token: 0x06012C54 RID: 76884 RVA: 0x006A0FB8 File Offset: 0x0069F1B8
		public ProfileStatusClass ActivePetStatus
		{
			get
			{
				BackendDummyClass.GClass2321.Class1544 @class = new BackendDummyClass.GClass2321.Class1544();
				@class.profile = this.ProfileOfPet;
				if (@class.profile == null)
				{
					return null;
				}
				return this.AllProfileStatus.SingleOrDefault(new Func<ProfileStatusClass, bool>(@class.method_0));
			}
		}

		// Token: 0x06012C55 RID: 76885 RVA: 0x006A0FF8 File Offset: 0x0069F1F8
		public ProfileStatusClass GetProfileStatus(bool isPet)
		{
			if (!isPet)
			{
				return this.ActiveProfileStatus;
			}
			BackendDummyClass.GClass2321.Class1545 @class = new BackendDummyClass.GClass2321.Class1545();
			@class.profile = this.ProfileOfPet;
			if (@class.profile != null && this.AllProfileStatus != null)
			{
				return this.AllProfileStatus.SingleOrDefault(new Func<ProfileStatusClass, bool>(@class.method_0));
			}
			return null;
		}

		// Token: 0x06012C56 RID: 76886 RVA: 0x00244202 File Offset: 0x00242402
		public Profile GetProfileBySide(ESideType side)
		{
			return null;
		}

		// Token: 0x06012C57 RID: 76887 RVA: 0x00244205 File Offset: 0x00242405
		public string GetSessionId(bool isPet)
		{
			return string.Empty;
		}

		// Token: 0x1700302A RID: 12330
		// (get) Token: 0x06012C58 RID: 76888 RVA: 0x0024420C File Offset: 0x0024240C
		// (set) Token: 0x06012C59 RID: 76889 RVA: 0x00244214 File Offset: 0x00242414
		public GameServerClass[] GameServers { get; set; }

		// Token: 0x06012C5A RID: 76890 RVA: 0x0024421D File Offset: 0x0024241D
		public void ClearProfileUpdaters()
		{
		}

		// Token: 0x06012C5B RID: 76891 RVA: 0x0024421F File Offset: 0x0024241F
		public void RegisterProfileUpdater(string profileId, GInterface219 profileUpdater)
		{
		}

		// Token: 0x06012C5C RID: 76892 RVA: 0x00244221 File Offset: 0x00242421
		public void RegisterCaptchaHandler(GInterface220 captchaHandler)
		{
		}

		// Token: 0x06012C5D RID: 76893 RVA: 0x00244223 File Offset: 0x00242423
		public Task<Result<ECaptchaResult>> RequestCaptcha()
		{
			return Task.FromResult<Result<ECaptchaResult>>(ECaptchaResult.Closed);
		}

		// Token: 0x06012C5E RID: 76894 RVA: 0x00244230 File Offset: 0x00242430
		public Task<GClass1851> GetAvailableCustomizationsStorage()
		{
			return Task.FromResult<GClass1851>(new GClass1851());
		}

		// Token: 0x06012C5F RID: 76895 RVA: 0x006A104C File Offset: 0x0069F24C
		public void ChangeNickname(string profileId, string nickname, Callback<GClass786> callback)
		{
			callback(default(Result<GClass786>));
		}

		// Token: 0x06012C60 RID: 76896 RVA: 0x0024423C File Offset: 0x0024243C
		public void ValidateNickname(string profileNickname, Callback<object> callback)
		{
			BackendDummyClass.LoadFromFile<object>("/client/game/profile/nickname/validate", callback);
		}

		// Token: 0x06012C61 RID: 76897 RVA: 0x00244249 File Offset: 0x00242449
		public void GetReservedNickname(Callback<string> callback)
		{
			BackendDummyClass.LoadFromFile<string>("/client/game/profile/nickname/reserved", callback);
		}

		// Token: 0x06012C62 RID: 76898 RVA: 0x00244256 File Offset: 0x00242456
		public Task<IResult> CreateProfile(EPlayerSide profileSide, string profileNickname, string headId, string voiceId)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012C63 RID: 76899 RVA: 0x00244262 File Offset: 0x00242462
		public Task SendDisconnectEvent(string profileId, string clientHost, string serverHost)
		{
			return Task.CompletedTask;
		}

		// Token: 0x06012C64 RID: 76900 RVA: 0x00244269 File Offset: 0x00242469
		public void StartKeepAliveCoroutine(int keepAliveInterval)
		{
		}

		// Token: 0x06012C65 RID: 76901 RVA: 0x006A1068 File Offset: 0x0069F268
		public Task<GClass1408> GetTemplates(GClass1408 defaultValueInCaseOfCache)
		{
			TaskCompletionSource<GClass1408> taskCompletionSource = new TaskCompletionSource<GClass1408>();
			if (this.Bool_0)
			{
				BackendDummyClass.LoadFromFile<GClass1408>("TestItemTemplates", new Callback<GClass1408>(taskCompletionSource.SetFromRequestResult<GClass1408>));
			}
			else
			{
				BackendDummyClass.smethod_1<GClass1408>(BackendConfigAbstractClass.BackendUrl + "/api/items", new Callback<GClass1408>(taskCompletionSource.SetFromRequestResult<GClass1408>));
			}
			return taskCompletionSource.Task;
		}

		// Token: 0x06012C66 RID: 76902 RVA: 0x006A10C4 File Offset: 0x0069F2C4
		public Task<Dictionary<MongoID, GClass3672>> GetAllCustomizations()
		{
			TaskCompletionSource<Dictionary<MongoID, GClass3672>> taskCompletionSource = new TaskCompletionSource<Dictionary<MongoID, GClass3672>>();
			if (this.Bool_0)
			{
				BackendDummyClass.LoadFromFile<Dictionary<MongoID, GClass3672>>("TestCustomizationTemplates", new Callback<Dictionary<MongoID, GClass3672>>(taskCompletionSource.SetFromRequestResult<Dictionary<MongoID, GClass3672>>));
			}
			else
			{
				BackendDummyClass.smethod_1<Dictionary<MongoID, GClass3672>>(BackendConfigAbstractClass.BackendUrl + "/api/customization", new Callback<Dictionary<MongoID, GClass3672>>(taskCompletionSource.SetFromRequestResult<Dictionary<MongoID, GClass3672>>));
			}
			return taskCompletionSource.Task;
		}

		// Token: 0x06012C67 RID: 76903 RVA: 0x0024426B File Offset: 0x0024246B
		public void AddNotificationToHandle(string notificationType, Action<string> action)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012C68 RID: 76904 RVA: 0x006A1120 File Offset: 0x0069F320
		public Task<Dictionary<string, string>> GetLocalization(string locale)
		{
			TaskCompletionSource<Dictionary<string, string>> taskCompletionSource = new TaskCompletionSource<Dictionary<string, string>>();
			if (this.Bool_0)
			{
				BackendDummyClass.LoadFromFile<Dictionary<string, string>>("TestBackendLocale" + locale, new Callback<Dictionary<string, string>>(taskCompletionSource.SetFromRequestResult<Dictionary<string, string>>));
			}
			else
			{
				BackendDummyClass.smethod_1<Dictionary<string, string>>(BackendConfigAbstractClass.BackendUrl + "/api/locale/ru", new Callback<Dictionary<string, string>>(taskCompletionSource.SetFromRequestResult<Dictionary<string, string>>));
			}
			return taskCompletionSource.Task;
		}

		// Token: 0x06012C69 RID: 76905 RVA: 0x00244272 File Offset: 0x00242472
		public Task<GClass3537<HandbookData>> RequestHandbookInfo()
		{
			return Task.FromResult<GClass3537<HandbookData>>(null);
		}

		// Token: 0x06012C6A RID: 76906 RVA: 0x0024427A File Offset: 0x0024247A
		public Task<IResult> RequestBuilds()
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012C6B RID: 76907 RVA: 0x00244286 File Offset: 0x00242486
		public Task<IResult> SaveMagBuild(MagazineBuildPresetClass preset)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012C6C RID: 76908 RVA: 0x00244292 File Offset: 0x00242492
		public Task SendMetricsJson(string output, string error)
		{
			return null;
		}

		// Token: 0x06012C6D RID: 76909 RVA: 0x00244295 File Offset: 0x00242495
		public Task<bool> WaitForProfileStatus(EProfileStatus status, EProfileStatus interruptStatus, bool isPet)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012C6E RID: 76910 RVA: 0x006A1180 File Offset: 0x0069F380
		public void RefreshProfileStatuses(bool isPet, Callback<ProfileStatusClass[]> callback = null)
		{
			BackendDummyClass.GClass2321.Class1538 @class = new BackendDummyClass.GClass2321.Class1538();
			@class.gclass2321_0 = this;
			@class.callback = callback;
			BackendDummyClass.LoadFromFile<ProfileStatusClass[]>("ProfileInfos", new Callback<ProfileStatusClass[]>(@class.method_0));
		}

		// Token: 0x06012C6F RID: 76911 RVA: 0x006A11B8 File Offset: 0x0069F3B8
		public Task<LocationSettingsClass> GetLevelSettings()
		{
			BackendDummyClass.GClass2321.Class1539 @class = new BackendDummyClass.GClass2321.Class1539();
			@class.gclass2321_0 = this;
			@class.completionSource = new TaskCompletionSource<LocationSettingsClass>();
			BackendDummyClass.LoadFromFile<LocationSettingsClass>("TestLocations", new Callback<LocationSettingsClass>(@class.method_0));
			return @class.completionSource.Task;
		}

		// Token: 0x06012C70 RID: 76912 RVA: 0x006A1200 File Offset: 0x0069F400
		public Task<GClass1435> SetMainProfile(Profile profile)
		{
			foreach (TraderClass traderClass in this.List_0)
			{
				traderClass.Dispose();
			}
			this.List_0.Clear();
			this.Profile = profile;
			foreach (KeyValuePair<MongoID, Profile.TraderInfo> keyValuePair in this.Profile.TradersInfo)
			{
				MongoID mongoID;
				Profile.TraderInfo traderInfo;
				keyValuePair.Deconstruct(out mongoID, out traderInfo);
				Profile.TraderInfo traderInfo2 = traderInfo;
				this.List_0.Add(new TraderClass(this, traderInfo2));
			}
			return Task.FromResult<GClass1435>(null);
		}

		// Token: 0x06012C71 RID: 76913 RVA: 0x006A12CC File Offset: 0x0069F4CC
		public Task GetProfiles()
		{
			BackendDummyClass.GClass2321.Class1540 @class = new BackendDummyClass.GClass2321.Class1540();
			@class.gclass2321_0 = this;
			@class.completionSource = new TaskCompletionSource<Profile[]>();
			BackendDummyClass.LoadFromFile<Profile[]>("TestAccountProfiles", new Callback<Profile[]>(@class.method_0));
			return @class.completionSource.Task;
		}

		// Token: 0x06012C72 RID: 76914 RVA: 0x0024429C File Offset: 0x0024249C
		public void ChangeProfileStatus(ProfileStatusClass status)
		{
		}

		// Token: 0x06012C73 RID: 76915 RVA: 0x0024429E File Offset: 0x0024249E
		public void GetRaidReadyStatus(object readyStatusParams, Callback<GClass1414> callback)
		{
			callback(null);
		}

		// Token: 0x06012C74 RID: 76916 RVA: 0x002442AC File Offset: 0x002424AC
		public void SendClientProfileSettings(bool? groupInvitesRestrict, EMemberCategory? selectedIcon, Callback callback)
		{
			callback(null);
		}

		// Token: 0x06012C75 RID: 76917 RVA: 0x002442B5 File Offset: 0x002424B5
		public void SendGroupInvite(string accountId, bool inLobby, Callback<string> callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012C76 RID: 76918 RVA: 0x002442BC File Offset: 0x002424BC
		public void CancelInvite(string requestId, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012C77 RID: 76919 RVA: 0x002442C4 File Offset: 0x002424C4
		public Task<IResult> CancelAllInvites()
		{
			return Task.FromResult<IResult>(new SuccessfulResult());
		}

		// Token: 0x06012C78 RID: 76920 RVA: 0x002442D0 File Offset: 0x002424D0
		public void AcceptGroupInvite(string requestId, Callback<GroupPlayerDataClass[]> callback)
		{
			callback(null);
		}

		// Token: 0x06012C79 RID: 76921 RVA: 0x002442DE File Offset: 0x002424DE
		public void GetGroupStatus(Callback<GClass1415<RaidSettings>> callback)
		{
			callback(null);
		}

		// Token: 0x06012C7A RID: 76922 RVA: 0x002442EC File Offset: 0x002424EC
		public void DeclineGroupInvite(string requestId, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012C7B RID: 76923 RVA: 0x002442F4 File Offset: 0x002424F4
		public void SetReadyRaidStatus(Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012C7C RID: 76924 RVA: 0x002442FC File Offset: 0x002424FC
		public void SetNotReadyReadyStatus(Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012C7D RID: 76925 RVA: 0x00244304 File Offset: 0x00242504
		public void DisbandRaidGroup(Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012C7E RID: 76926 RVA: 0x0024430C File Offset: 0x0024250C
		public Task<IResult> LeaveMatchmakerGroup()
		{
			return Task.FromResult<IResult>(new SuccessfulResult());
		}

		// Token: 0x06012C7F RID: 76927 RVA: 0x00244318 File Offset: 0x00242518
		public void RemovePlayerFromGroup(string profileAid, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012C80 RID: 76928 RVA: 0x00244320 File Offset: 0x00242520
		public Task<IResult> ExitFromMatchmakerGroupMenu()
		{
			return Task.FromResult<IResult>(new SuccessfulResult());
		}

		// Token: 0x06012C81 RID: 76929 RVA: 0x0024432C File Offset: 0x0024252C
		public void TransferGroupLeadership(string profileAid, Callback callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012C82 RID: 76930 RVA: 0x00244333 File Offset: 0x00242533
		public Task<GClass1398> StartGameGroupLeader(string groupId, bool isPet)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012C83 RID: 76931 RVA: 0x0024433A File Offset: 0x0024253A
		public Task<GClass1398> StartGameGroupPlayer(string groupId, bool isPet)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012C84 RID: 76932 RVA: 0x00244341 File Offset: 0x00242541
		public Task<IResult> CancelGameSearching(bool isPet)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012C85 RID: 76933 RVA: 0x00244348 File Offset: 0x00242548
		public Task<IResult> StartLookingForGroup()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012C86 RID: 76934 RVA: 0x0024434F File Offset: 0x0024254F
		public Task<IResult> StopLookingForGroup()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012C87 RID: 76935 RVA: 0x00244356 File Offset: 0x00242556
		public bool PlayerAlreadyReported(string playerId, EReportType reportType)
		{
			return false;
		}

		// Token: 0x06012C88 RID: 76936 RVA: 0x00244359 File Offset: 0x00242559
		public bool OfferAlreadyReported(long offerId)
		{
			return false;
		}

		// Token: 0x06012C89 RID: 76937 RVA: 0x0024435C File Offset: 0x0024255C
		public void ChatGetDialogList(int limit, int offset, Callback<GClass1059[]> callback)
		{
			callback(null);
		}

		// Token: 0x06012C8A RID: 76938 RVA: 0x0024436A File Offset: 0x0024256A
		public void ChatCreateGroupDialog(string chatName, string[] groupMembers, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012C8B RID: 76939 RVA: 0x00244372 File Offset: 0x00242572
		public void ChatSendMessage(string id, int type, string text, string replyTo, Callback<string> callback)
		{
			callback(string.Empty);
		}

		// Token: 0x06012C8C RID: 76940 RVA: 0x00244385 File Offset: 0x00242585
		public void ChatDeleteMessage(string dialogId, string messageId, Callback<string> callback)
		{
			callback(string.Empty);
		}

		// Token: 0x06012C8D RID: 76941 RVA: 0x00244397 File Offset: 0x00242597
		public Task<bool> ChatDeleteAllMessages(string dialogId)
		{
			return Task.FromResult<bool>(true);
		}

		// Token: 0x06012C8E RID: 76942 RVA: 0x0024439F File Offset: 0x0024259F
		public Task<bool> DeleteDialog(string dialogId)
		{
			return Task.FromResult<bool>(true);
		}

		// Token: 0x06012C8F RID: 76943 RVA: 0x002443A7 File Offset: 0x002425A7
		public void ChatGetDialogMessages(string id, int type, int limit, double time, Callback<GClass1061> callback)
		{
			callback(null);
		}

		// Token: 0x06012C90 RID: 76944 RVA: 0x002443B6 File Offset: 0x002425B6
		public void PinDialog(string dialogId, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012C91 RID: 76945 RVA: 0x002443BE File Offset: 0x002425BE
		public void AllAttachmentsFromDialog(string dialogId, Callback<GClass1061> callback)
		{
			callback(null);
		}

		// Token: 0x06012C92 RID: 76946 RVA: 0x002443CC File Offset: 0x002425CC
		public Task<bool> RedeemProfileRewards(GStruct87[] rewards)
		{
			return Task.FromResult<bool>(true);
		}

		// Token: 0x06012C93 RID: 76947 RVA: 0x002443D4 File Offset: 0x002425D4
		public void UnpinDialog(string dialogId, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012C94 RID: 76948 RVA: 0x002443DC File Offset: 0x002425DC
		public void GetDialogInformation(string dialogId, Callback<GClass1059> callback)
		{
			callback(null);
		}

		// Token: 0x06012C95 RID: 76949 RVA: 0x002443EA File Offset: 0x002425EA
		public void MutePlayer(string uid, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012C96 RID: 76950 RVA: 0x002443F2 File Offset: 0x002425F2
		public void UnmutePlayer(string uid, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012C97 RID: 76951 RVA: 0x002443FA File Offset: 0x002425FA
		public void InviteToDialogue(string dialogId, string[] uid, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012C98 RID: 76952 RVA: 0x00244402 File Offset: 0x00242602
		public void RemoveFromDialogue(string dialogId, string uid, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012C99 RID: 76953 RVA: 0x0024440A File Offset: 0x0024260A
		public void LeaveChatDialogue(string dialogId, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012C9A RID: 76954 RVA: 0x00244412 File Offset: 0x00242612
		public void ChatReadDialogues(string[] dialogs, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012C9B RID: 76955 RVA: 0x0024441A File Offset: 0x0024261A
		public void FindAccountByNickname(string nickname, Callback<UpdatableChatMember[]> callback)
		{
			callback(null);
		}

		// Token: 0x06012C9C RID: 76956 RVA: 0x00244428 File Offset: 0x00242628
		public void GetFriendsList(Callback<GClass1055> callback)
		{
			callback(null);
		}

		// Token: 0x06012C9D RID: 76957 RVA: 0x00244436 File Offset: 0x00242636
		public void RemoveFromFriendsList(string id, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012C9E RID: 76958 RVA: 0x0024443E File Offset: 0x0024263E
		public void GetInputFriendsRequests(Callback<GClass1056[]> callback)
		{
			callback(null);
		}

		// Token: 0x06012C9F RID: 76959 RVA: 0x0024444C File Offset: 0x0024264C
		public void GetOutputFriendsRequests(Callback<GClass1056[]> callback)
		{
			callback(null);
		}

		// Token: 0x06012CA0 RID: 76960 RVA: 0x006A1314 File Offset: 0x0069F514
		public void SendFriendRequest(string id, Callback<GClass3934> callback)
		{
			callback(default(Result<GClass3934>));
		}

		// Token: 0x06012CA1 RID: 76961 RVA: 0x0024445A File Offset: 0x0024265A
		public Task<IResult> CancelFriendRequest(string profileId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012CA2 RID: 76962 RVA: 0x00244461 File Offset: 0x00242661
		public void AcceptFriendRequest(string profileId, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012CA3 RID: 76963 RVA: 0x00244469 File Offset: 0x00242669
		public Task AcceptAllFriendRequests()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012CA4 RID: 76964 RVA: 0x00244470 File Offset: 0x00242670
		public void DeclineFriendRequest(string profileId, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012CA5 RID: 76965 RVA: 0x00244478 File Offset: 0x00242678
		public void TransferChatLeadership(string dialogId, string uid, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012CA6 RID: 76966 RVA: 0x00244480 File Offset: 0x00242680
		public Task<Texture2D> LoadTextureMain(string url)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700302B RID: 12331
		// (get) Token: 0x06012CA7 RID: 76967 RVA: 0x00244487 File Offset: 0x00242687
		public IEnumerable<TraderClass> Traders
		{
			get
			{
				return this.List_0;
			}
		}

		// Token: 0x1700302C RID: 12332
		// (get) Token: 0x06012CA8 RID: 76968 RVA: 0x0024448F File Offset: 0x0024268F
		public IEnumerable<TraderClass> DisplayableTraders
		{
			get
			{
				return this.Traders.Where(new Func<TraderClass, bool>(BackendDummyClass.GClass2321.Class1537.class1537_0.method_0));
			}
		}

		// Token: 0x1700302D RID: 12333
		// (get) Token: 0x06012CA9 RID: 76969 RVA: 0x002444BB File Offset: 0x002426BB
		public IEnumerable<TraderClass> Insurers
		{
			get
			{
				return this.Traders.Where(new Func<TraderClass, bool>(BackendDummyClass.GClass2321.Class1537.class1537_0.method_1));
			}
		}

		// Token: 0x1700302E RID: 12334
		// (get) Token: 0x06012CAA RID: 76970 RVA: 0x002444E7 File Offset: 0x002426E7
		public IEnumerable<TraderClass> Repairers
		{
			get
			{
				return this.Traders.Where(new Func<TraderClass, bool>(BackendDummyClass.GClass2321.Class1537.class1537_0.method_2));
			}
		}

		// Token: 0x1700302F RID: 12335
		// (get) Token: 0x06012CAB RID: 76971 RVA: 0x00244513 File Offset: 0x00242713
		public TraderClass Medic
		{
			get
			{
				return this.Traders.FirstOrDefault(new Func<TraderClass, bool>(BackendDummyClass.GClass2321.Class1537.class1537_0.method_3));
			}
		}

		// Token: 0x17003030 RID: 12336
		// (get) Token: 0x06012CAC RID: 76972 RVA: 0x0024453F File Offset: 0x0024273F
		public RepairControllerClass RepairController
		{
			get
			{
				return this.RepairControllerClass;
			}
		}

		// Token: 0x17003031 RID: 12337
		// (get) Token: 0x06012CAD RID: 76973 RVA: 0x00244547 File Offset: 0x00242747
		public InsuranceCompanyClass InsuranceCompany { get; }

		// Token: 0x17003032 RID: 12338
		// (get) Token: 0x06012CAE RID: 76974 RVA: 0x0024454F File Offset: 0x0024274F
		public RagFairClass RagFair { get; }

		// Token: 0x17003033 RID: 12339
		// (get) Token: 0x06012CAF RID: 76975 RVA: 0x00244557 File Offset: 0x00242757
		public WeaponBuildsStorageClass WeaponBuildsStorage
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17003034 RID: 12340
		// (get) Token: 0x06012CB0 RID: 76976 RVA: 0x0024455A File Offset: 0x0024275A
		public EquipmentBuildsStorageClass EquipmentBuildsStorage
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17003035 RID: 12341
		// (get) Token: 0x06012CB1 RID: 76977 RVA: 0x0024455D File Offset: 0x0024275D
		public MagazineBuildClass MagBuildsStorage
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17003036 RID: 12342
		// (get) Token: 0x06012CB2 RID: 76978 RVA: 0x00244560 File Offset: 0x00242760
		// (set) Token: 0x06012CB3 RID: 76979 RVA: 0x00244568 File Offset: 0x00242768
		public SocialNetworkClass SocialNetwork { get; set; }

		// Token: 0x06012CB4 RID: 76980 RVA: 0x006A1330 File Offset: 0x0069F530
		public TraderClass GetTrader(string traderId)
		{
			BackendDummyClass.GClass2321.Class1541 @class = new BackendDummyClass.GClass2321.Class1541();
			@class.traderId = traderId;
			return this.List_0.First(new Func<TraderClass, bool>(@class.method_0));
		}

		// Token: 0x06012CB5 RID: 76981 RVA: 0x00244571 File Offset: 0x00242771
		public void RagfairAddOffer(bool sellInOnePiece, string[] items, GClass2335[] requirements, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012CB6 RID: 76982 RVA: 0x0024457A File Offset: 0x0024277A
		public void RagfairRemoveOffer(string offerId, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012CB7 RID: 76983 RVA: 0x00244582 File Offset: 0x00242782
		public void RagfairRenewOffer(string offerId, bool priority, int renewalTime, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012CB8 RID: 76984 RVA: 0x0024458B File Offset: 0x0024278B
		public void RagfairPurchaseOffers(CustomizationClass commodities, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012CB9 RID: 76985 RVA: 0x00244593 File Offset: 0x00242793
		public Task<Result<CaptchaData>> GetCaptcha()
		{
			return Task.FromResult<Result<CaptchaData>>(null);
		}

		// Token: 0x06012CBA RID: 76986 RVA: 0x002445A0 File Offset: 0x002427A0
		public Task<Result<GClass2336>> ValidateCaptcha(IEnumerable<string> items, string captchaType)
		{
			return Task.FromResult<Result<GClass2336>>(null);
		}

		// Token: 0x06012CBB RID: 76987 RVA: 0x002445AD File Offset: 0x002427AD
		public void RagfairReportOffer(long offerId, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012CBC RID: 76988 RVA: 0x002445B5 File Offset: 0x002427B5
		public void RagfairGetPrices(Callback<Dictionary<string, float>> callback)
		{
			callback(null);
		}

		// Token: 0x06012CBD RID: 76989 RVA: 0x002445C3 File Offset: 0x002427C3
		public Task<Result<OffersList>> GetOffers(int page, int limit, int sortType, bool direction, int currency, int priceFrom, int priceTo, int quantityFrom, int quantityTo, int conditionFrom, int conditionTo, bool oneHourExpiration, bool removeBartering, int offerOwnerType, bool onlyFunctional, string handbookId, string linkedSearchId, string neededSearchId, Dictionary<string, int> buildItems, int buildCount, bool updateOfferCount)
		{
			return null;
		}

		// Token: 0x06012CBE RID: 76990 RVA: 0x002445C6 File Offset: 0x002427C6
		public void GetMarketPrices(string templateId, Callback<ItemMarketPrices> callback)
		{
			callback(null);
		}

		// Token: 0x06012CBF RID: 76991 RVA: 0x002445D4 File Offset: 0x002427D4
		public void FindById(long id, Callback<Offer> callback)
		{
			callback(null);
		}

		// Token: 0x06012CC0 RID: 76992 RVA: 0x002445E2 File Offset: 0x002427E2
		public void ReadEncyclopedia(string[] ids, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012CC1 RID: 76993 RVA: 0x002445EA File Offset: 0x002427EA
		public Task<IResult> RepairItemsByTrader(string traderId, RepairItem repairItem)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012CC2 RID: 76994 RVA: 0x002445F6 File Offset: 0x002427F6
		public Task<IResult> RepairItemsByRepairKit(RepairItem[] repairKitsInfo, string targetItemId)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012CC3 RID: 76995 RVA: 0x00244602 File Offset: 0x00242802
		public Task<IResult> Unpack(string targetItemId, string profileId)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012CC4 RID: 76996 RVA: 0x006A1364 File Offset: 0x0069F564
		public Task<GClass1435> SelectProfile(string profileId)
		{
			BackendDummyClass.GClass2321.Class1542 @class = new BackendDummyClass.GClass2321.Class1542();
			@class.profileId = profileId;
			TaskCompletionSource<GClass1435> taskCompletionSource = new TaskCompletionSource<GClass1435>();
			this.Profile = this.AllProfiles.FirstOrDefault(new Func<Profile, bool>(@class.method_0));
			taskCompletionSource.SetResult(null);
			return taskCompletionSource.Task;
		}

		// Token: 0x06012CC5 RID: 76997 RVA: 0x0024460E File Offset: 0x0024280E
		public Task<bool> IsMatchingAvailable()
		{
			return Task.FromResult<bool>(true);
		}

		// Token: 0x06012CC6 RID: 76998 RVA: 0x006A13AC File Offset: 0x0069F5AC
		public Task<GClass1398> StartMatching(string locationId, bool isPet, EDateTime dateTime, string keyId)
		{
			TaskCompletionSource<GClass1398> taskCompletionSource = new TaskCompletionSource<GClass1398>();
			StaticManager.BeginCoroutine(this.method_0(locationId, isPet, new Callback<GClass1398>(taskCompletionSource.SetFromRequestResult<GClass1398>)));
			return taskCompletionSource.Task;
		}

		// Token: 0x06012CC7 RID: 76999 RVA: 0x00244616 File Offset: 0x00242816
		public IEnumerator method_0(string locationId, bool isPet, Callback<GClass1398> callback)
		{
			BackendDummyClass.GClass2321.Class1546 @class = new BackendDummyClass.GClass2321.Class1546(0);
			@class.gclass2321_0 = this;
			@class.locationId = locationId;
			@class.isPet = isPet;
			@class.callback = callback;
			return @class;
		}

		// Token: 0x06012CC8 RID: 77000 RVA: 0x0024463A File Offset: 0x0024283A
		public void AbortMatching(bool isPet, Callback callback)
		{
			ProfileStatusClass profileStatus = this.GetProfileStatus(isPet);
			profileStatus.ip = "";
			profileStatus.port = 0;
			profileStatus.status = EProfileStatus.Free;
			callback.Succeed();
		}

		// Token: 0x06012CC9 RID: 77001 RVA: 0x00244661 File Offset: 0x00242861
		public void SendOperationRightNow(object operation, Callback callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012CCA RID: 77002 RVA: 0x00244668 File Offset: 0x00242868
		public void SendOperationQueued(object operation, Action<Callback> execute, Callback callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17003037 RID: 12343
		// (get) Token: 0x06012CCB RID: 77003 RVA: 0x0024466F File Offset: 0x0024286F
		// (set) Token: 0x06012CCC RID: 77004 RVA: 0x00244677 File Offset: 0x00242877
		public bool IsFlushing { get; set; }

		// Token: 0x17003038 RID: 12344
		// (get) Token: 0x06012CCD RID: 77005 RVA: 0x00244680 File Offset: 0x00242880
		// (set) Token: 0x06012CCE RID: 77006 RVA: 0x00244688 File Offset: 0x00242888
		public EOperationQueueStatus QueueStatus { get; set; }

		// Token: 0x17003039 RID: 12345
		// (get) Token: 0x06012CCF RID: 77007 RVA: 0x00244691 File Offset: 0x00242891
		public BindableEvent QueueStatusChanged
		{
			get
			{
				return this.BindableEvent_0;
			}
		}

		// Token: 0x1700303A RID: 12346
		// (get) Token: 0x06012CD0 RID: 77008 RVA: 0x00244699 File Offset: 0x00242899
		// (set) Token: 0x06012CD1 RID: 77009 RVA: 0x002446A1 File Offset: 0x002428A1
		public Action<string> ExamineRequestFailed { get; set; }

		// Token: 0x1700303B RID: 12347
		// (get) Token: 0x06012CD2 RID: 77010 RVA: 0x002446AA File Offset: 0x002428AA
		// (set) Token: 0x06012CD3 RID: 77011 RVA: 0x002446B2 File Offset: 0x002428B2
		public DateTime GetCurrentLocationTime { get; set; }

		// Token: 0x06012CD4 RID: 77012 RVA: 0x002446BB File Offset: 0x002428BB
		public Task<WeatherRequestClass> WeatherRequest()
		{
			return Task.FromResult<WeatherRequestClass>(new WeatherRequestClass());
		}

		// Token: 0x06012CD5 RID: 77013 RVA: 0x002446C7 File Offset: 0x002428C7
		public Task<LocationWeatherTime> GetWeatherAndTime()
		{
			return Task.FromResult<LocationWeatherTime>(LocationWeatherTime.CreateDefault());
		}

		// Token: 0x06012CD6 RID: 77014 RVA: 0x006A13E0 File Offset: 0x0069F5E0
		public void CreateNotifierChannel(Callback<GClass1437> callback)
		{
			callback(default(Result<GClass1437>));
		}

		// Token: 0x1700303C RID: 12348
		// (get) Token: 0x06012CD7 RID: 77015 RVA: 0x002446D3 File Offset: 0x002428D3
		// (set) Token: 0x06012CD8 RID: 77016 RVA: 0x002446DB File Offset: 0x002428DB
		public bool Destroyed { get; set; }

		// Token: 0x06012CD9 RID: 77017 RVA: 0x006A13FC File Offset: 0x0069F5FC
		public void Destroy()
		{
			if (!this.Destroyed)
			{
				this.Destroyed = true;
				this.BackendDummyClass.Session = null;
				this.BackendDummyClass = null;
			}
			foreach (TraderClass traderClass in this.List_0)
			{
				traderClass.Dispose();
			}
			this.List_0.Clear();
		}

		// Token: 0x06012CDA RID: 77018 RVA: 0x002446E4 File Offset: 0x002428E4
		public void TrySendCommands()
		{
		}

		// Token: 0x06012CDB RID: 77019 RVA: 0x002446E6 File Offset: 0x002428E6
		public Task<IResult> FlushOperationQueue()
		{
			return SuccessfulResult.Task;
		}

		// Token: 0x06012CDC RID: 77020 RVA: 0x006A147C File Offset: 0x0069F67C
		public Task<T> GetGlobalConfig<T>() where T : BackendConfigClass
		{
			BackendDummyClass.GClass2321.Struct475<T> @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<T>.Create();
			@struct.gclass2321_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BackendDummyClass.GClass2321.Struct475<T>>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06012CDD RID: 77021 RVA: 0x006A14C0 File Offset: 0x0069F6C0
		public Task<GClass1441> GetClientSettingsConfig()
		{
			TaskCompletionSource<GClass1441> taskCompletionSource = new TaskCompletionSource<GClass1441>();
			BackendDummyClass.LoadFromFile<GClass1441>("TestClientSettings", new Callback<GClass1441>(taskCompletionSource.SetFromRequestResult<GClass1441>));
			return taskCompletionSource.Task;
		}

		// Token: 0x1700303D RID: 12349
		// (get) Token: 0x06012CDE RID: 77022 RVA: 0x002446ED File Offset: 0x002428ED
		// (set) Token: 0x06012CDF RID: 77023 RVA: 0x002446F5 File Offset: 0x002428F5
		public BackendConfigClass BackEndConfig { get; set; }

		// Token: 0x06012CE0 RID: 77024 RVA: 0x002446FE File Offset: 0x002428FE
		public Task<List<RawQuestClass>> RequestQuestsTemplates(bool withCompleted)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012CE1 RID: 77025 RVA: 0x00244705 File Offset: 0x00242905
		public Task<DailyQuestClass[]> GetDailyQuests()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012CE2 RID: 77026 RVA: 0x0024470C File Offset: 0x0024290C
		public Task<IResult> QuestChange(string qid)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012CE3 RID: 77027 RVA: 0x00244713 File Offset: 0x00242913
		public Task<IResult> QuestAccept(string qid, bool isRepeatable)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012CE4 RID: 77028 RVA: 0x0024471F File Offset: 0x0024291F
		public Task<IResult> QuestComplete(string questId, bool removeExcessItems, bool isRepeatable)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012CE5 RID: 77029 RVA: 0x0024472B File Offset: 0x0024292B
		public Task<IResult> AchievementComplete(string qid, bool removeExcessItems)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012CE6 RID: 77030 RVA: 0x00244737 File Offset: 0x00242937
		public void QuestFail(string qid, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012CE7 RID: 77031 RVA: 0x0024473F File Offset: 0x0024293F
		public void SetBotSettings(BackendConfigClass backEndConfig)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012CE8 RID: 77032 RVA: 0x00244746 File Offset: 0x00242946
		public Task<IResult> SaveWeaponBuild(MongoID id, string name, string root, FlatItemsDataClass[] items)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012CE9 RID: 77033 RVA: 0x00244752 File Offset: 0x00242952
		public Task<IResult> SaveEquipmentBuild(MongoID id, string name, string root, FlatItemsDataClass[] items)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012CEA RID: 77034 RVA: 0x0024475E File Offset: 0x0024295E
		public Task<IResult> RemoveBuild(MongoID id)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012CEB RID: 77035 RVA: 0x0024476A File Offset: 0x0024296A
		public Task<IResult> FinishScavSession()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012CEC RID: 77036 RVA: 0x00244771 File Offset: 0x00242971
		public Task<IResult> SetVariableValue(List<GClass3649> variableData)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012CED RID: 77037 RVA: 0x0024477D File Offset: 0x0024297D
		public Task<Profile[]> LoadBots(List<WaveInfoClass> limit)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012CEE RID: 77038 RVA: 0x00244784 File Offset: 0x00242984
		public void GetInsurancePrice(string[] traderId, string[] itemIds, Callback<Dictionary<string, Dictionary<string, int>>> callback)
		{
			callback(null);
		}

		// Token: 0x06012CEF RID: 77039 RVA: 0x00244792 File Offset: 0x00242992
		public void InsureItems(string[] items, string traderId, Callback callback)
		{
			callback.Succeed();
		}

		// Token: 0x06012CF0 RID: 77040 RVA: 0x0024479A File Offset: 0x0024299A
		public Task<IResult> ArenaManagerItemsTransfer(GClass2334[] items, string traderId, int transferTax)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012CF1 RID: 77041 RVA: 0x006A14F0 File Offset: 0x0069F6F0
		public void GetChatServers(string versionId, Callback<ChatServerClass[]> callback)
		{
			callback(new Result<ChatServerClass[]>
			{
				Error = "not implemented"
			});
		}

		// Token: 0x06012CF2 RID: 77042 RVA: 0x002447A6 File Offset: 0x002429A6
		public Task<Result<GClass2213>> GetOtherPlayerProfile(string accountId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012CF3 RID: 77043 RVA: 0x006A1518 File Offset: 0x0069F718
		public void RefreshPings(int sendPingResultInterval, int pingServersInterval, Callback<GameServerClass[]> callback)
		{
			callback(new Result<GameServerClass[]>
			{
				Error = "not implemented"
			});
		}

		// Token: 0x06012CF4 RID: 77044 RVA: 0x002447AD File Offset: 0x002429AD
		public Task<IResult> QuestHandover(string qid, string conditionId, GClass1433[] items)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012CF5 RID: 77045 RVA: 0x002447B9 File Offset: 0x002429B9
		public void ChangeVoice(string voice, Callback callback = null)
		{
		}

		// Token: 0x06012CF6 RID: 77046 RVA: 0x002447BB File Offset: 0x002429BB
		public void CheckLoginQueue(Callback<GClass1395> callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012CF7 RID: 77047 RVA: 0x002447C2 File Offset: 0x002429C2
		public Task<MetricsConfigClass> GetMetricsConfig()
		{
			return Task.FromResult<MetricsConfigClass>(null);
		}

		// Token: 0x06012CF8 RID: 77048 RVA: 0x002447CA File Offset: 0x002429CA
		public Task SendMetrics(MetricsClass metrics)
		{
			return Task.CompletedTask;
		}

		// Token: 0x06012CF9 RID: 77049 RVA: 0x002447D1 File Offset: 0x002429D1
		public Task<IResult> ApplyCustomization(IEnumerable<GClass1852> customizations)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012CFA RID: 77050 RVA: 0x006A1540 File Offset: 0x0069F740
		public GClass2204[] GetHideoutAreasInfo()
		{
			return new GClass2204[]
			{
				new GClass2204
				{
					Type = 0,
					Level = 0
				},
				new GClass2204
				{
					Type = 1,
					Level = 0
				},
				new GClass2204
				{
					Type = 2,
					Level = 0
				},
				new GClass2204
				{
					Type = 3,
					Level = 0
				},
				new GClass2204
				{
					Type = 4,
					Level = 0
				},
				new GClass2204
				{
					Type = 5,
					Level = 0
				},
				new GClass2204
				{
					Type = 6,
					Level = 0
				},
				new GClass2204
				{
					Type = 7,
					Level = 0
				},
				new GClass2204
				{
					Type = 8,
					Level = 0
				},
				new GClass2204
				{
					Type = 9,
					Level = 0
				},
				new GClass2204
				{
					Type = 10,
					Level = 0
				},
				new GClass2204
				{
					Type = 11,
					Level = 0
				},
				new GClass2204
				{
					Type = 12,
					Level = 0
				},
				new GClass2204
				{
					Type = 13,
					Level = 0
				},
				new GClass2204
				{
					Type = 14,
					Level = 0
				},
				new GClass2204
				{
					Type = 15,
					Level = 0
				},
				new GClass2204
				{
					Type = 16,
					Level = 0
				},
				new GClass2204
				{
					Type = 17,
					Level = 0
				},
				new GClass2204
				{
					Type = 18,
					Level = 0
				},
				new GClass2204
				{
					Type = 19,
					Level = 0
				},
				new GClass2204
				{
					Type = 20,
					Level = 0
				}
			};
		}

		// Token: 0x06012CFB RID: 77051 RVA: 0x002447DD File Offset: 0x002429DD
		public Task<GClass846> GetAreaTemplatesUnparsed()
		{
			return Task.FromResult<GClass846>(null);
		}

		// Token: 0x06012CFC RID: 77052 RVA: 0x002447E5 File Offset: 0x002429E5
		public Task<HideoutSettingsClass> GetHideoutSettings()
		{
			return Task.FromResult<HideoutSettingsClass>(null);
		}

		// Token: 0x06012CFD RID: 77053 RVA: 0x002447ED File Offset: 0x002429ED
		public Task<GClass2443> GetProductionRecipes()
		{
			string text = new GClass845
			{
				Encoding = Encoding.UTF8
			}.DownloadString(BackendConfigAbstractClass.BackendUrl + "/client/hideout/production/recipes");
			Debug.Log(text);
			return Task.FromResult<GClass2443>(text.ParseJsonTo(Array.Empty<JsonConverter>()).data);
		}

		// Token: 0x06012CFE RID: 77054 RVA: 0x0024482D File Offset: 0x00242A2D
		public Task<QteData[]> GetAreasQte()
		{
			string text = new GClass845
			{
				Encoding = Encoding.UTF8
			}.DownloadString(BackendConfigAbstractClass.BackendUrl + "/client/hideout/qte");
			Debug.Log(text);
			return Task.FromResult<QteData[]>(text.ParseJsonTo(Array.Empty<JsonConverter>()).data);
		}

		// Token: 0x06012CFF RID: 77055 RVA: 0x0024486D File Offset: 0x00242A6D
		public int GetHideoutShootingRangeScore()
		{
			return 0;
		}

		// Token: 0x06012D00 RID: 77056 RVA: 0x00244870 File Offset: 0x00242A70
		public void SetHideoutShootingRangeScore(int value)
		{
		}

		// Token: 0x06012D01 RID: 77057 RVA: 0x00244872 File Offset: 0x00242A72
		public Task<IResult> HideoutProductionCancel(string recipeId)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012D02 RID: 77058 RVA: 0x0024487E File Offset: 0x00242A7E
		public Task<IResult> HideoutProductionReset(string recipeId)
		{
			return Task.FromResult<IResult>(SuccessfulResult.New);
		}

		// Token: 0x06012D03 RID: 77059 RVA: 0x0024488A File Offset: 0x00242A8A
		public void StartSingleProduction(string schemeId, IEnumerable<GClass1433> items, IEnumerable<GClass1433> tools)
		{
		}

		// Token: 0x06012D04 RID: 77060 RVA: 0x0024488C File Offset: 0x00242A8C
		public Task<IResult> StartScavCaseProduction(string schemeId, IEnumerable<GClass1433> items, IEnumerable<GClass1433> tools)
		{
			return SuccessfulResult.Task;
		}

		// Token: 0x06012D05 RID: 77061 RVA: 0x00244893 File Offset: 0x00242A93
		public void StartContinuousProduction(string schemeId)
		{
		}

		// Token: 0x06012D06 RID: 77062 RVA: 0x00244895 File Offset: 0x00242A95
		public Task<IResult> StartCultistsProduction()
		{
			return SuccessfulResult.Task;
		}

		// Token: 0x06012D07 RID: 77063 RVA: 0x0024489C File Offset: 0x00242A9C
		public void FinishCultistsProduction(string schemeId)
		{
		}

		// Token: 0x06012D08 RID: 77064 RVA: 0x0024489E File Offset: 0x00242A9E
		public Task<IResult> UpgradeZone(int areaType, IEnumerable<GStruct299> items)
		{
			return SuccessfulResult.Task;
		}

		// Token: 0x06012D09 RID: 77065 RVA: 0x002448A5 File Offset: 0x00242AA5
		public Task<IResult> CompleteUpgradeZone(int areaType)
		{
			return SuccessfulResult.Task;
		}

		// Token: 0x06012D0A RID: 77066 RVA: 0x002448AC File Offset: 0x00242AAC
		public Dictionary<string, HideoutImprovementsDataClass> GetHideoutImprovements()
		{
			return null;
		}

		// Token: 0x06012D0B RID: 77067 RVA: 0x002448AF File Offset: 0x00242AAF
		public void StartImprovement(string id, EAreaType areaType, IEnumerable<GClass1433> items)
		{
		}

		// Token: 0x06012D0C RID: 77068 RVA: 0x002448B1 File Offset: 0x00242AB1
		public void PutItemsInAreaSlots(EAreaType areaType, Dictionary<int, GStruct299> items, Action onComplete)
		{
		}

		// Token: 0x06012D0D RID: 77069 RVA: 0x002448B3 File Offset: 0x00242AB3
		public void ToggleArea(EAreaType areaType, bool enabled)
		{
		}

		// Token: 0x06012D0E RID: 77070 RVA: 0x002448B5 File Offset: 0x00242AB5
		public Task<IResult> TakeHideoutProduction(string recipeId)
		{
			return SuccessfulResult.Task;
		}

		// Token: 0x06012D0F RID: 77071 RVA: 0x002448BC File Offset: 0x00242ABC
		public void TakeItemsFromAreaSlots(EAreaType areaType, int[] slots, Callback callback)
		{
		}

		// Token: 0x06012D10 RID: 77072 RVA: 0x002448BE File Offset: 0x00242ABE
		public Task<IResult> TakeItemsFromAreaSlotsAsync(EAreaType areaType, int[] slots)
		{
			return SuccessfulResult.Task;
		}

		// Token: 0x06012D11 RID: 77073 RVA: 0x002448C5 File Offset: 0x00242AC5
		public void RestoreHealth(TreatmentDataClass treatmentData, List<GClass1433> cost, string traderId)
		{
		}

		// Token: 0x06012D12 RID: 77074 RVA: 0x002448C7 File Offset: 0x00242AC7
		public Task<IResult> Logout()
		{
			return SuccessfulResult.Task;
		}

		// Token: 0x06012D13 RID: 77075 RVA: 0x002448CE File Offset: 0x00242ACE
		public Task Destroy_1()
		{
			return SuccessfulResult.Task;
		}

		// Token: 0x06012D14 RID: 77076 RVA: 0x002448D5 File Offset: 0x00242AD5
		public Task<GClass2319> CheckVersion()
		{
			return Task.FromResult<GClass2319>(null);
		}

		// Token: 0x06012D15 RID: 77077 RVA: 0x002448DD File Offset: 0x00242ADD
		public void SendReport(EReportType reportType, string profileId, Callback callback)
		{
			if (callback != null)
			{
				callback.Succeed();
			}
		}

		// Token: 0x06012D16 RID: 77078 RVA: 0x002448E8 File Offset: 0x00242AE8
		public void ReportNickname(string aId, Callback callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D17 RID: 77079 RVA: 0x006A173C File Offset: 0x0069F93C
		public Task<Result<TraderAssortment>> GetTraderAssortment(string traderId)
		{
			BackendDummyClass.GClass2321.Class1543 @class = new BackendDummyClass.GClass2321.Class1543();
			@class.assortment = default(Result<TraderAssortment>);
			BackendDummyClass.LoadFromFile<TraderAssortment>("TestTraderAssortment", new Callback<TraderAssortment>(@class.method_0));
			return Task.FromResult<Result<TraderAssortment>>(@class.assortment);
		}

		// Token: 0x06012D18 RID: 77080 RVA: 0x006A177C File Offset: 0x0069F97C
		public Task<Result<Dictionary<string, double>>> GetTraderMarketPrices(string traderId)
		{
			Dictionary<string, double> dictionary = new Dictionary<string, double>();
			foreach (KeyValuePair<MongoID, ItemTemplate> keyValuePair in Singleton<ItemFactoryClass>.Instance.ItemTemplates)
			{
				MongoID mongoID;
				ItemTemplate itemTemplate;
				keyValuePair.Deconstruct(out mongoID, out itemTemplate);
				MongoID mongoId = mongoID;
				ItemTemplate itemTemplate2 = itemTemplate;
				dictionary[mongoId] = (double)itemTemplate2.CreditsPrice;
			}
			return Task.FromResult<Result<Dictionary<string, double>>>(dictionary);
		}

		// Token: 0x06012D19 RID: 77081 RVA: 0x002448EF File Offset: 0x00242AEF
		public Task<Result<SupplyData>> GetSupplyData(string traderId)
		{
			return Task.FromResult<Result<SupplyData>>(new Result<SupplyData>(new SupplyData
			{
				CurrencyCourses = new Dictionary<string, double>(),
				MarketPrices = new Dictionary<string, double>(),
				SupplyNextTime = 0
			}));
		}

		// Token: 0x06012D1A RID: 77082 RVA: 0x0024491D File Offset: 0x00242B1D
		public Task<IResult> SellAllFromSavage(string playerId, string petId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D1B RID: 77083 RVA: 0x00244924 File Offset: 0x00242B24
		public void BuyCustomizationWear(string offer, IEnumerable<GClass1433> items, Callback onFinished)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D1C RID: 77084 RVA: 0x0024492B File Offset: 0x00242B2B
		public Task<IResult> ConfirmPurchase(string traderId, string itemId, int count, int schemeId, TradingItemReference[] items)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D1D RID: 77085 RVA: 0x00244932 File Offset: 0x00242B32
		public void ConfirmSell(string traderId, TradingItemReference[] items, int price, Callback onFinished)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D1E RID: 77086 RVA: 0x00244939 File Offset: 0x00242B39
		public void GetOffers(string traderId, EPlayerSide side, Callback<CustomizationOffer[]> onFinished)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D1F RID: 77087 RVA: 0x00244940 File Offset: 0x00242B40
		public Task<Texture2D> LoadAvatar(string url)
		{
			return Task.FromResult<Texture2D>(null);
		}

		// Token: 0x06012D20 RID: 77088 RVA: 0x00244948 File Offset: 0x00242B48
		public Task<LocalSettings> LocalRaidStarted(LocalRaidSettings settings)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D21 RID: 77089 RVA: 0x0024494F File Offset: 0x00242B4F
		public Task LocalRaidEnded(LocalRaidSettings settings, RaidEndDescriptorClass results, FlatItemsDataClass[] lostInsuredItems, Dictionary<string, FlatItemsDataClass[]> transferItems)
		{
			return Task.CompletedTask;
		}

		// Token: 0x06012D22 RID: 77090 RVA: 0x00244956 File Offset: 0x00242B56
		public Task<IResult> SendRaidSettings(RaidSettings raidSettings)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D23 RID: 77091 RVA: 0x0024495D File Offset: 0x00242B5D
		public Task<RaidSettings> ReceiveCoopRaidSettings()
		{
			return Task.FromResult<RaidSettings>(null);
		}

		// Token: 0x06012D24 RID: 77092 RVA: 0x00244965 File Offset: 0x00242B65
		public void WorkoutEnded(IEnumerable<bool> qtesResult, string qteId, string accountId, Callback callback)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D25 RID: 77093 RVA: 0x0024496C File Offset: 0x00242B6C
		public Task<IEnumerable<GClass4061>> RequestAchievementsTemplates(bool withCompleted)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D26 RID: 77094 RVA: 0x00244973 File Offset: 0x00242B73
		public Task<Dictionary<MongoID, float>> RequestAchievementsGlobalProgress()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D27 RID: 77095 RVA: 0x0024497A File Offset: 0x00242B7A
		public Task<GClass2365> RequestSurvey()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D28 RID: 77096 RVA: 0x00244981 File Offset: 0x00242B81
		public void MarkSurveyAsViewed(int surveyId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D29 RID: 77097 RVA: 0x00244988 File Offset: 0x00242B88
		public void SendSurveyResult(SurveyAnswersData answerData)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D2A RID: 77098 RVA: 0x0024498F File Offset: 0x00242B8F
		public Task<IResult> ObtainPrestige(PrestigeObtainData[] prestigeObtainData)
		{
			return Task.FromResult<IResult>(null);
		}

		// Token: 0x06012D2B RID: 77099 RVA: 0x006A1804 File Offset: 0x0069FA04
		public Task<Result<TraderDialogsDTO>> GetTraderDialogs(string traderId)
		{
			return Task.FromResult<Result<TraderDialogsDTO>>(default(Result<TraderDialogsDTO>));
		}

		// Token: 0x06012D2C RID: 77100 RVA: 0x00244997 File Offset: 0x00242B97
		public void SetFavoriteItems(IEnumerable<MongoID> items, Callback callback = null)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D2D RID: 77101 RVA: 0x0024499E File Offset: 0x00242B9E
		public Task<HideoutCustomizationOffersCollection> GetHideoutCustomizationOffers()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D2E RID: 77102 RVA: 0x002449A5 File Offset: 0x00242BA5
		public void SetHideoutCustomizationItem(MongoID offerId, Callback callback = null)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D2F RID: 77103 RVA: 0x002449AC File Offset: 0x00242BAC
		public void SetHideoutMannequinPose(Dictionary<string, MongoID> poses, Callback callback = null)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D30 RID: 77104 RVA: 0x002449B3 File Offset: 0x00242BB3
		public void StopKeepAlive()
		{
		}

		// Token: 0x06012D31 RID: 77105 RVA: 0x002449B5 File Offset: 0x00242BB5
		public void ConfigureLobbyRelatedParameters(GClass1706 config)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D32 RID: 77106 RVA: 0x002449BC File Offset: 0x00242BBC
		public Task<GClass1436> IssueWSToken()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D33 RID: 77107 RVA: 0x002449C3 File Offset: 0x00242BC3
		public Task EstablishWSConnection()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06012D34 RID: 77108 RVA: 0x006A1820 File Offset: 0x0069FA20
		[CompilerGenerated]
		public bool method_1(Profile p)
		{
			return p.Id == this.Profile.PetId;
		}

		// Token: 0x06012D35 RID: 77109 RVA: 0x002449CA File Offset: 0x00242BCA
		[CompilerGenerated]
		public bool method_2(ProfileStatusClass t)
		{
			return t.profileid == this.Profile.Id;
		}

		// Token: 0x0400F574 RID: 62836
		[NonSerialized]
		public int Int_0;

		// Token: 0x0400F575 RID: 62837
		[NonSerialized]
		public BackendDummyClass BackendDummyClass;

		// Token: 0x0400F576 RID: 62838
		[NonSerialized]
		public bool Bool_0 = true;

		// Token: 0x0400F577 RID: 62839
		[CompilerGenerated]
		[NonSerialized]
		public string String_0;

		// Token: 0x0400F578 RID: 62840
		[CompilerGenerated]
		[NonSerialized]
		public float Float_0;

		// Token: 0x0400F579 RID: 62841
		[CompilerGenerated]
		[NonSerialized]
		public ChatServerClass[] Gclass1050_0;

		// Token: 0x0400F57A RID: 62842
		[CompilerGenerated]
		[NonSerialized]
		public ESessionMode EsessionMode_0;

		// Token: 0x0400F57B RID: 62843
		[CompilerGenerated]
		private Action<int, string> action_0;

		// Token: 0x0400F57C RID: 62844
		[CompilerGenerated]
		private Action<EBackendErrorCode, string> action_1;

		// Token: 0x0400F57D RID: 62845
		[CompilerGenerated]
		private Action<IInventoryWarning> action_2;

		// Token: 0x0400F57E RID: 62846
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_1;

		// Token: 0x0400F57F RID: 62847
		[CompilerGenerated]
		[NonSerialized]
		public LocationSettingsClass LocationSettingsClass;

		// Token: 0x0400F580 RID: 62848
		[CompilerGenerated]
		[NonSerialized]
		public Profile[] Profile_0;

		// Token: 0x0400F581 RID: 62849
		[CompilerGenerated]
		[NonSerialized]
		public Profile Profile_1;

		// Token: 0x0400F582 RID: 62850
		[CompilerGenerated]
		[NonSerialized]
		public SessionCountersClass SessionCountersClass;

		// Token: 0x0400F583 RID: 62851
		[CompilerGenerated]
		[NonSerialized]
		public float Float_1;

		// Token: 0x0400F584 RID: 62852
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_2;

		// Token: 0x0400F585 RID: 62853
		[CompilerGenerated]
		[NonSerialized]
		public LastPlayerStateClass LastPlayerStateClass;

		// Token: 0x0400F586 RID: 62854
		[CompilerGenerated]
		[NonSerialized]
		public ProfileStatusClass[] Gclass2188_0;

		// Token: 0x0400F587 RID: 62855
		[CompilerGenerated]
		[NonSerialized]
		public GameServerClass[] Gclass1380_0;

		// Token: 0x0400F588 RID: 62856
		[CompilerGenerated]
		[NonSerialized]
		public InsuranceCompanyClass InsuranceCompanyClass;

		// Token: 0x0400F589 RID: 62857
		[CompilerGenerated]
		[NonSerialized]
		public RagFairClass RagFairClass;

		// Token: 0x0400F58A RID: 62858
		[CompilerGenerated]
		[NonSerialized]
		public SocialNetworkClass SocialNetworkClass;

		// Token: 0x0400F58B RID: 62859
		[NonSerialized]
		public List<TraderClass> List_0 = new List<TraderClass>();

		// Token: 0x0400F58C RID: 62860
		[NonSerialized]
		public RepairControllerClass RepairControllerClass;

		// Token: 0x0400F58D RID: 62861
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_3;

		// Token: 0x0400F58E RID: 62862
		[CompilerGenerated]
		[NonSerialized]
		public EOperationQueueStatus EoperationQueueStatus_0;

		// Token: 0x0400F58F RID: 62863
		[NonSerialized]
		public BindableEvent BindableEvent_0 = new BindableEvent();

		// Token: 0x0400F590 RID: 62864
		[NonSerialized]
		public ISession ISession;

		// Token: 0x0400F591 RID: 62865
		[CompilerGenerated]
		[NonSerialized]
		public Action<string> Action_3;

		// Token: 0x0400F592 RID: 62866
		[CompilerGenerated]
		[NonSerialized]
		public DateTime DateTime_0;

		// Token: 0x0400F593 RID: 62867
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_4;

		// Token: 0x0400F594 RID: 62868
		[CompilerGenerated]
		[NonSerialized]
		public BackendConfigClass BackendConfigClass;

		// Token: 0x02003A5A RID: 14938
		[CompilerGenerated]
		[Serializable]
		public class Class1537
		{
			// Token: 0x06016053 RID: 90195 RVA: 0x00268AFE File Offset: 0x00266CFE
			public bool method_0(TraderClass trader)
			{
				return trader.Info.Available;
			}

			// Token: 0x06016054 RID: 90196 RVA: 0x00268B0B File Offset: 0x00266D0B
			public bool method_1(TraderClass trader)
			{
				return trader.Info.Available && trader.Settings.Insurance.Availability;
			}

			// Token: 0x06016055 RID: 90197 RVA: 0x00268B2C File Offset: 0x00266D2C
			public bool method_2(TraderClass trader)
			{
				return trader.Info.Available && trader.Settings.Repair.Availability;
			}

			// Token: 0x06016056 RID: 90198 RVA: 0x00268B4D File Offset: 0x00266D4D
			public bool method_3(TraderClass trader)
			{
				return trader.Info.Available && trader.Settings.Medic;
			}

			// Token: 0x04012AF2 RID: 76530
			public static readonly BackendDummyClass.GClass2321.Class1537 class1537_0 = new BackendDummyClass.GClass2321.Class1537();

			// Token: 0x04012AF3 RID: 76531
			public static Func<TraderClass, bool> func_0;

			// Token: 0x04012AF4 RID: 76532
			public static Func<TraderClass, bool> func_1;

			// Token: 0x04012AF5 RID: 76533
			public static Func<TraderClass, bool> func_2;

			// Token: 0x04012AF6 RID: 76534
			public static Func<TraderClass, bool> func_3;
		}

		// Token: 0x02003A5B RID: 14939
		[CompilerGenerated]
		public class Class1538
		{
			// Token: 0x06016058 RID: 90200 RVA: 0x00736504 File Offset: 0x00734704
			public void method_0(Result<ProfileStatusClass[]> result)
			{
				if (result.Succeed)
				{
					this.gclass2321_0.AllProfileStatus = result.Value;
					this.gclass2321_0.LimitedServersAvailability = false;
				}
				Callback<ProfileStatusClass[]> callback = this.callback;
				if (callback == null)
				{
					return;
				}
				callback(this.gclass2321_0.AllProfileStatus);
			}

			// Token: 0x04012AF7 RID: 76535
			public BackendDummyClass.GClass2321 gclass2321_0;

			// Token: 0x04012AF8 RID: 76536
			public Callback<ProfileStatusClass[]> callback;
		}

		// Token: 0x02003A5C RID: 14940
		[CompilerGenerated]
		public class Class1539
		{
			// Token: 0x0601605A RID: 90202 RVA: 0x00268B79 File Offset: 0x00266D79
			public void method_0(Result<LocationSettingsClass> result)
			{
				if (result.Succeed)
				{
					this.gclass2321_0.LocationSettings = result.Value;
				}
				this.completionSource.SetFromRequestResult(result);
			}

			// Token: 0x04012AF9 RID: 76537
			public BackendDummyClass.GClass2321 gclass2321_0;

			// Token: 0x04012AFA RID: 76538
			public TaskCompletionSource<LocationSettingsClass> completionSource;
		}

		// Token: 0x02003A5D RID: 14941
		[CompilerGenerated]
		public class Class1540
		{
			// Token: 0x0601605C RID: 90204 RVA: 0x00268BAA File Offset: 0x00266DAA
			public void method_0(Result<Profile[]> result)
			{
				this.completionSource.SetFromRequestResult(result);
				if (result.Succeed)
				{
					this.gclass2321_0.ProfilesUpdateTime = Time.time;
					this.gclass2321_0.AllProfiles = result.Value;
				}
			}

			// Token: 0x04012AFB RID: 76539
			public TaskCompletionSource<Profile[]> completionSource;

			// Token: 0x04012AFC RID: 76540
			public BackendDummyClass.GClass2321 gclass2321_0;
		}

		// Token: 0x02003A5E RID: 14942
		[CompilerGenerated]
		public class Class1541
		{
			// Token: 0x0601605E RID: 90206 RVA: 0x00268BEB File Offset: 0x00266DEB
			public bool method_0(TraderClass trader)
			{
				return trader.Id == this.traderId;
			}

			// Token: 0x04012AFD RID: 76541
			public string traderId;
		}

		// Token: 0x02003A5F RID: 14943
		[CompilerGenerated]
		public class Class1542
		{
			// Token: 0x06016060 RID: 90208 RVA: 0x00268C06 File Offset: 0x00266E06
			public bool method_0(Profile profile)
			{
				return profile.Id == this.profileId;
			}

			// Token: 0x04012AFE RID: 76542
			public string profileId;
		}

		// Token: 0x02003A60 RID: 14944
		[CompilerGenerated]
		public class Class1543
		{
			// Token: 0x06016062 RID: 90210 RVA: 0x00268C21 File Offset: 0x00266E21
			public void method_0(Result<TraderAssortment> assort)
			{
				this.assortment = assort;
			}

			// Token: 0x04012AFF RID: 76543
			public Result<TraderAssortment> assortment;
		}

		// Token: 0x02003A61 RID: 14945
		[CompilerGenerated]
		public class Class1544
		{
			// Token: 0x06016064 RID: 90212 RVA: 0x00268C32 File Offset: 0x00266E32
			public bool method_0(ProfileStatusClass status)
			{
				return status.profileid == this.profile.Id;
			}

			// Token: 0x04012B00 RID: 76544
			public Profile profile;
		}

		// Token: 0x02003A62 RID: 14946
		[CompilerGenerated]
		public class Class1545
		{
			// Token: 0x06016066 RID: 90214 RVA: 0x00268C52 File Offset: 0x00266E52
			public bool method_0(ProfileStatusClass status)
			{
				return status.profileid == this.profile.Id;
			}

			// Token: 0x04012B01 RID: 76545
			public Profile profile;
		}
	}
}
