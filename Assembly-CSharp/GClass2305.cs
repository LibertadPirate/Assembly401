using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.UI;
using EFT.UI.Screens;

// Token: 0x02001229 RID: 4649
public abstract class GClass2305 : Operation
{
	// Token: 0x0600924B RID: 37451
	public abstract GInterface477 GetWelcomeScreenController(IBackEndSession session);

	// Token: 0x0600924C RID: 37452 RVA: 0x004B4184 File Offset: 0x004B2384
	public static Task<Profile> smethod_0(string profileName)
	{
		GClass2305.Struct422 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Profile>.Create();
		@struct.profileName = profileName;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2305.Struct422>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600924D RID: 37453 RVA: 0x001D9EB3 File Offset: 0x001D80B3
	public GInterface477 method_0()
	{
		GInterface477 welcomeScreenController = this.GetWelcomeScreenController(this.ISession);
		welcomeScreenController.OnShowNextScreen += this.method_1;
		welcomeScreenController.ShowScreen(EScreenState.Root);
		welcomeScreenController.SetButtonAvailability(true);
		return welcomeScreenController;
	}

	// Token: 0x0600924E RID: 37454 RVA: 0x001D9EE1 File Offset: 0x001D80E1
	public void method_1()
	{
		this.method_2(false);
	}

	// Token: 0x0600924F RID: 37455 RVA: 0x004B41C8 File Offset: 0x004B23C8
	public void method_2(bool showAsRoot)
	{
		GClass2305.Class1509 @class = new GClass2305.Class1509();
		@class.gclass2305_0 = this;
		@class.showAsRoot = showAsRoot;
		this.ISession.GetReservedNickname(new Callback<string>(@class.method_0));
	}

	// Token: 0x06009250 RID: 37456 RVA: 0x004B4200 File Offset: 0x004B2400
	public void method_3(string nickname, GInterface475 screenController)
	{
		GClass2305.Class1511 @class = new GClass2305.Class1511();
		@class.screenController = screenController;
		this.Gclass2307_0.Nickname = nickname;
		this.ISession.ValidateNickname(nickname, new Callback<object>(@class.method_0));
	}

	// Token: 0x06009251 RID: 37457 RVA: 0x004B4240 File Offset: 0x004B2440
	public void method_4(bool showAsRoot, string reservedNickname)
	{
		GClass2305.Class1512 @class = new GClass2305.Class1512();
		@class.gclass2305_0 = this;
		@class.sideSelectionScreenController = this.GetSideSelectionScreenController(GClass2305.Profile_0, GClass2305.Profile_1, this.Gclass2307_0, this.ISession.SessionMode, showAsRoot, reservedNickname);
		@class.sideSelectionScreenController.OnShowNextScreen += @class.method_0;
		EScreenState state = showAsRoot ? EScreenState.Root : EScreenState.Queued;
		@class.sideSelectionScreenController.OnNickNameSubmitted += @class.method_1;
		@class.sideSelectionScreenController.ShowScreen(state);
	}

	// Token: 0x06009252 RID: 37458
	public abstract GInterface475 GetSideSelectionScreenController(Profile bearProfile, Profile usecProfile, GClass2305.GClass2307 profileData, ESessionMode sessionMode, bool showAsRoot, string reservedNickname);

	// Token: 0x06009253 RID: 37459
	public abstract GInterface476 GetSetNicknameScreenController(string reservedNickname);

	// Token: 0x06009254 RID: 37460 RVA: 0x004B42C8 File Offset: 0x004B24C8
	public Task method_5(GClass2305.GClass2307 preliminaryProfile)
	{
		GClass2305.Struct421 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2305_0 = this;
		@struct.preliminaryProfile = preliminaryProfile;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2305.Struct421>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009255 RID: 37461 RVA: 0x004B4314 File Offset: 0x004B2514
	public Task method_6()
	{
		GClass2305.Struct423 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2305_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2305.Struct423>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009256 RID: 37462 RVA: 0x001D9EEA File Offset: 0x001D80EA
	public GClass2305()
	{
	}

	// Token: 0x04007A20 RID: 31264
	[NonSerialized]
	public const string String_0 = "DefaultBearProfile";

	// Token: 0x04007A21 RID: 31265
	[NonSerialized]
	public const string String_1 = "DefaultUsecProfile";

	// Token: 0x04007A22 RID: 31266
	[NonSerialized]
	public static Profile Profile_0;

	// Token: 0x04007A23 RID: 31267
	[NonSerialized]
	public static Profile Profile_1;

	// Token: 0x04007A24 RID: 31268
	[NonSerialized]
	public GClass2305.GClass2307 Gclass2307_0 = new GClass2305.GClass2307();

	// Token: 0x04007A25 RID: 31269
	[NonSerialized]
	public ISession ISession;

	// Token: 0x04007A26 RID: 31270
	[NonSerialized]
	public GClass2303 Gclass2303_0 = new GClass2303();

	// Token: 0x02002AEF RID: 10991
	public class GClass2307
	{
		// Token: 0x1700300D RID: 12301
		// (get) Token: 0x06012B65 RID: 76645 RVA: 0x00243955 File Offset: 0x00241B55
		// (set) Token: 0x06012B66 RID: 76646 RVA: 0x0024395D File Offset: 0x00241B5D
		public EPlayerSide Side
		{
			get
			{
				return this.EplayerSide_0;
			}
			set
			{
				this.EplayerSide_0 = value;
				this.HasSide = true;
			}
		}

		// Token: 0x1700300E RID: 12302
		// (get) Token: 0x06012B67 RID: 76647 RVA: 0x0024396D File Offset: 0x00241B6D
		// (set) Token: 0x06012B68 RID: 76648 RVA: 0x00243975 File Offset: 0x00241B75
		public bool HasSide { get; set; }

		// Token: 0x0400F3DB RID: 62427
		public string Nickname;

		// Token: 0x0400F3DC RID: 62428
		public string HeadId;

		// Token: 0x0400F3DD RID: 62429
		public string VoiceId;

		// Token: 0x0400F3DE RID: 62430
		[NonSerialized]
		public EPlayerSide EplayerSide_0;

		// Token: 0x0400F3DF RID: 62431
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_0;
	}

	// Token: 0x02002AF0 RID: 10992
	[CompilerGenerated]
	public class Class1509
	{
		// Token: 0x06012B6B RID: 76651 RVA: 0x0069A4B4 File Offset: 0x006986B4
		public void method_0(Result<string> result)
		{
			GClass2305.Class1510 @class = new GClass2305.Class1510();
			@class.class1509_0 = this;
			@class.result = result;
			if (@class.result.Succeed)
			{
				this.gclass2305_0.method_4(this.showAsRoot, @class.result.Value);
				return;
			}
			MonoBehaviourSingleton<PreloaderUI>.Instance.ShowErrorScreen(VersionNumberClass.Current.Major, @class.result.Error, new Action(@class.method_0));
		}

		// Token: 0x0400F3E0 RID: 62432
		public GClass2305 gclass2305_0;

		// Token: 0x0400F3E1 RID: 62433
		public bool showAsRoot;
	}

	// Token: 0x02002AF1 RID: 10993
	[CompilerGenerated]
	public class Class1510
	{
		// Token: 0x06012B6D RID: 76653 RVA: 0x00243996 File Offset: 0x00241B96
		public void method_0()
		{
			this.class1509_0.gclass2305_0.Error = this.result.Error;
		}

		// Token: 0x0400F3E2 RID: 62434
		public Result<string> result;

		// Token: 0x0400F3E3 RID: 62435
		public GClass2305.Class1509 class1509_0;
	}

	// Token: 0x02002AF2 RID: 10994
	[CompilerGenerated]
	public class Class1511
	{
		// Token: 0x06012B6F RID: 76655 RVA: 0x0069A52C File Offset: 0x0069872C
		public void method_0(Result<object> status)
		{
			if (!string.IsNullOrEmpty(status.Error))
			{
				ENicknameError error = EBackendErrorCode.NicknameNotUnique.EqualsToInt(status.ErrorCode) ? ENicknameError.NicknameTaken : ENicknameError.InvalidNickname;
				this.screenController.ShowNicknameError(error);
				GClass651.Logger.LogTrace("Error validating nickname: " + status.Error, Array.Empty<object>());
				return;
			}
			this.screenController.ShowNicknameError(ENicknameError.ValidNickname);
		}

		// Token: 0x0400F3E4 RID: 62436
		public GInterface475 screenController;
	}

	// Token: 0x02002AF3 RID: 10995
	[CompilerGenerated]
	public class Class1512
	{
		// Token: 0x06012B71 RID: 76657 RVA: 0x002439C3 File Offset: 0x00241BC3
		public void method_0()
		{
			this.gclass2305_0.method_5(this.sideSelectionScreenController.ProfileData).HandleExceptions();
		}

		// Token: 0x06012B72 RID: 76658 RVA: 0x002439E0 File Offset: 0x00241BE0
		public void method_1(string nickname)
		{
			this.gclass2305_0.method_3(nickname, this.sideSelectionScreenController);
		}

		// Token: 0x0400F3E5 RID: 62437
		public GClass2305 gclass2305_0;

		// Token: 0x0400F3E6 RID: 62438
		public GInterface475 sideSelectionScreenController;
	}
}
