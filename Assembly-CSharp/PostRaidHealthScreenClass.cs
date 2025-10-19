using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Screens;
using EFT.UI.SessionEnd;

// Token: 0x02001232 RID: 4658
public class PostRaidHealthScreenClass : Operation, NotifierView.GInterface484
{
	// Token: 0x060092F1 RID: 37617 RVA: 0x004B61F8 File Offset: 0x004B43F8
	public static PostRaidHealthScreenClass smethod_0(ISession session, string profileId, Profile savageProfile, LocationSettingsClass.Location location, ExitStatus exitStatus, TimeSpan exitTime, RaidSettings raidSettings)
	{
		PostRaidHealthScreenClass postRaidHealthScreenClass;
		using (CounterCreatorAbstractClass.StartWithToken("SessionResultShowOperation.Execute"))
		{
			if (session.ProfileOfPet != null)
			{
				savageProfile.EftStats = session.ProfileOfPet.EftStats;
			}
			postRaidHealthScreenClass = new PostRaidHealthScreenClass
			{
				PreloaderUI_0 = MonoBehaviourSingleton<PreloaderUI>.Instance,
				ISession = session,
				String_0 = profileId,
				Profile_0_1 = savageProfile,
				Location_0 = location,
				ExitStatus_0 = exitStatus,
				TimeSpan_0 = exitTime,
				RaidSettings_0 = raidSettings
			};
			postRaidHealthScreenClass.Gclass2303_0.Start();
			postRaidHealthScreenClass.method_2().HandleExceptions();
		}
		return postRaidHealthScreenClass;
	}

	// Token: 0x17001629 RID: 5673
	// (get) Token: 0x060092F2 RID: 37618 RVA: 0x001DA691 File Offset: 0x001D8891
	public bool Boolean_0
	{
		get
		{
			return this.Profile_0_1.Id == this.String_0;
		}
	}

	// Token: 0x1700162A RID: 5674
	// (get) Token: 0x060092F3 RID: 37619 RVA: 0x001DA6A9 File Offset: 0x001D88A9
	public bool Boolean_1
	{
		get
		{
			return this.RaidSettings_0.RaidMode == ERaidMode.Online || this.RaidSettings_0.IsPveOffline;
		}
	}

	// Token: 0x1700162B RID: 5675
	// (get) Token: 0x060092F4 RID: 37620 RVA: 0x001DA6C5 File Offset: 0x001D88C5
	public Profile Profile_0
	{
		get
		{
			if (!this.Boolean_0)
			{
				return this.ISession.Profile;
			}
			return this.Profile_0_1;
		}
	}

	// Token: 0x1700162C RID: 5676
	// (get) Token: 0x060092F5 RID: 37621 RVA: 0x001DA6E1 File Offset: 0x001D88E1
	public LastPlayerStateClass LastPlayerStateClass
	{
		get
		{
			return this.ISession.LastPlayerState;
		}
	}

	// Token: 0x1700162D RID: 5677
	// (get) Token: 0x060092F6 RID: 37622 RVA: 0x001DA6EE File Offset: 0x001D88EE
	public bool Boolean_2
	{
		get
		{
			return MonoBehaviourSingleton<SessionEndUI>.Instance == null;
		}
	}

	// Token: 0x1700162E RID: 5678
	// (get) Token: 0x060092F7 RID: 37623 RVA: 0x001DA6FB File Offset: 0x001D88FB
	public bool Boolean_3
	{
		get
		{
			return this.ExitStatus_0 == ExitStatus.Runner || this.ExitStatus_0 == ExitStatus.Survived;
		}
	}

	// Token: 0x1700162F RID: 5679
	// (get) Token: 0x060092F8 RID: 37624 RVA: 0x004B62A8 File Offset: 0x004B44A8
	public SessionResultExitStatus.GClass3899 GClass3899_0
	{
		get
		{
			if (this.Gclass3899_0 != null)
			{
				return this.Gclass3899_0;
			}
			this.Gclass3899_0 = new SessionResultExitStatus.GClass3899(this.Profile_0, this.LastPlayerStateClass, this.Boolean_0 ? ESideType.Savage : ESideType.Pmc, this.ExitStatus_0, this.TimeSpan_0, this.ISession, this.Boolean_1);
			this.Gclass3899_0.OnShowNextScreen += this.method_13;
			this.Gclass3899_0.OnGoToMainMenu += this.method_14;
			return this.Gclass3899_0;
		}
	}

	// Token: 0x17001630 RID: 5680
	// (get) Token: 0x060092F9 RID: 37625 RVA: 0x004B6334 File Offset: 0x004B4534
	public SessionResultKillList.GClass3910 GClass3910_0
	{
		get
		{
			if (this.Gclass3910_0 != null)
			{
				return this.Gclass3910_0;
			}
			this.Gclass3910_0 = new SessionResultKillList.GClass3910(this.Profile_0.EftStats.Victims, this.DogtagComponent_0);
			this.Gclass3910_0.OnShowNextScreen += this.method_0;
			return this.Gclass3910_0;
		}
	}

	// Token: 0x060092FA RID: 37626 RVA: 0x001DA711 File Offset: 0x001D8911
	public void method_0()
	{
		if (this.GClass3887_0 != null)
		{
			this.GClass3887_0.ShowScreen(EScreenState.Queued);
			return;
		}
		this.method_6();
	}

	// Token: 0x17001631 RID: 5681
	// (get) Token: 0x060092FB RID: 37627 RVA: 0x004B6390 File Offset: 0x004B4590
	public ScavengerInventoryScreen.GClass3887 GClass3887_0
	{
		get
		{
			if (!this.Boolean_0 || !this.Boolean_3)
			{
				return null;
			}
			if (this.Gclass3887_0 != null)
			{
				if (!this.Gclass3887_0.HasItems)
				{
					return null;
				}
				return this.Gclass3887_0;
			}
			else
			{
				this.Gclass3887_0 = new ScavengerInventoryScreen.GClass3887(this.Gclass3388_0, this.Gclass3388_1, this.HealthControllerClass, this.Gclass3388_0.Inventory.Stash, this.ISession);
				if (!this.Gclass3887_0.HasItems)
				{
					return null;
				}
				this.Gclass3887_0.OnShowNextScreen += this.method_6;
				return this.Gclass3887_0;
			}
		}
	}

	// Token: 0x17001632 RID: 5682
	// (get) Token: 0x060092FC RID: 37628 RVA: 0x004B6430 File Offset: 0x004B4630
	public SessionResultStatistics.GClass3911 GClass3911_0
	{
		get
		{
			if (this.Gclass3911_0 != null)
			{
				return this.Gclass3911_0;
			}
			this.Gclass3911_0 = new SessionResultStatistics.GClass3911(this.Profile_0, this.Location_0);
			this.Gclass3911_0.OnShowNextScreen += this.method_1;
			return this.Gclass3911_0;
		}
	}

	// Token: 0x060092FD RID: 37629 RVA: 0x001DA72E File Offset: 0x001D892E
	public void method_1()
	{
		if (this.GClass3909_0 != null)
		{
			this.GClass3909_0.ShowScreen(EScreenState.Queued);
			return;
		}
		this.method_10().HandleExceptions();
	}

	// Token: 0x17001633 RID: 5683
	// (get) Token: 0x060092FE RID: 37630 RVA: 0x004B6480 File Offset: 0x004B4680
	public SessionResultExperienceCount.GClass3909 GClass3909_0
	{
		get
		{
			if (this.Boolean_0)
			{
				return null;
			}
			if (this.Gclass3909_0 != null)
			{
				return this.Gclass3909_0;
			}
			this.Gclass3909_0 = new SessionResultExperienceCount.GClass3909(this.Profile_0, this.Boolean_1, this.ExitStatus_0);
			this.Gclass3909_0.OnShowNextScreen += this.method_7;
			return this.Gclass3909_0;
		}
	}

	// Token: 0x17001634 RID: 5684
	// (get) Token: 0x060092FF RID: 37631 RVA: 0x004B64E0 File Offset: 0x004B46E0
	public HealthTreatmentScreen.GClass3898 GClass3898_0
	{
		get
		{
			ISession isession = this.ISession;
			TraderClass traderClass = (isession != null) ? isession.Medic : null;
			if (traderClass == null || !HealthTreatmentScreen.IsAvailable(this.Profile_0, this.HealthControllerClass, traderClass.Info) || !this.Boolean_1)
			{
				return null;
			}
			if (this.Gclass3898_0 != null)
			{
				return this.Gclass3898_0;
			}
			this.Gclass3898_0 = new HealthTreatmentScreen.GClass3898(this.Profile_0, this.Gclass3388_0, this.HealthControllerClass, ItemUiContext.Instance, this.ISession);
			this.Gclass3898_0.OnShowNextScreen += this.method_15;
			return this.Gclass3898_0;
		}
	}

	// Token: 0x06009300 RID: 37632 RVA: 0x004B657C File Offset: 0x004B477C
	public Task method_2()
	{
		PostRaidHealthScreenClass.Struct456 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.PostRaidHealthScreenClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<PostRaidHealthScreenClass.Struct456>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009301 RID: 37633 RVA: 0x001DA750 File Offset: 0x001D8950
	public void OnProfileChangeApplied(ENotificationRequirements requirement)
	{
		if (requirement - ENotificationRequirements.ReturnToMainMenu <= 2)
		{
			this.method_5().HandleExceptions();
			return;
		}
	}

	// Token: 0x06009302 RID: 37634 RVA: 0x004B65C0 File Offset: 0x004B47C0
	public void method_3(int errorCode, string error)
	{
		PostRaidHealthScreenClass.Class1526 @class = new PostRaidHealthScreenClass.Class1526();
		@class.PostRaidHealthScreenClass = this;
		@class.error = error;
		if (errorCode == 232)
		{
			return;
		}
		this.PreloaderUI_0.ShowErrorScreen("Critical error".Localized(null), @class.error.Localized(null), new Action(@class.method_0));
	}

	// Token: 0x06009303 RID: 37635 RVA: 0x004B6618 File Offset: 0x004B4818
	public Task method_4(string error)
	{
		PostRaidHealthScreenClass.Struct457 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.PostRaidHealthScreenClass = this;
		@struct.error = error;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<PostRaidHealthScreenClass.Struct457>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009304 RID: 37636 RVA: 0x004B6664 File Offset: 0x004B4864
	public Task method_5()
	{
		PostRaidHealthScreenClass.Struct458 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.PostRaidHealthScreenClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<PostRaidHealthScreenClass.Struct458>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009305 RID: 37637 RVA: 0x001DA764 File Offset: 0x001D8964
	public void method_6()
	{
		this.GClass3911_0.ShowScreen(EScreenState.Queued);
	}

	// Token: 0x06009306 RID: 37638 RVA: 0x001DA772 File Offset: 0x001D8972
	public void method_7()
	{
		if (this.GClass3898_0 == null)
		{
			this.method_10().HandleExceptions();
			return;
		}
		this.GClass3898_0.ShowScreen(EScreenState.Queued);
	}

	// Token: 0x06009307 RID: 37639 RVA: 0x004B66A8 File Offset: 0x004B48A8
	public Task method_8()
	{
		PostRaidHealthScreenClass.Struct460 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.PostRaidHealthScreenClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<PostRaidHealthScreenClass.Struct460>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009308 RID: 37640 RVA: 0x004B66EC File Offset: 0x004B48EC
	public Task method_9()
	{
		PostRaidHealthScreenClass.Struct459 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.PostRaidHealthScreenClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<PostRaidHealthScreenClass.Struct459>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009309 RID: 37641 RVA: 0x004B6730 File Offset: 0x004B4930
	public Task method_10()
	{
		PostRaidHealthScreenClass.Struct455 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.PostRaidHealthScreenClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<PostRaidHealthScreenClass.Struct455>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600930A RID: 37642 RVA: 0x004B6774 File Offset: 0x004B4974
	public Task method_11()
	{
		PostRaidHealthScreenClass.Struct454 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.PostRaidHealthScreenClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<PostRaidHealthScreenClass.Struct454>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600930B RID: 37643 RVA: 0x004B67B8 File Offset: 0x004B49B8
	public void method_12()
	{
		LocalQuestControllerClass localQuestControllerClass = this.LocalQuestControllerClass;
		if (localQuestControllerClass != null)
		{
			localQuestControllerClass.Dispose();
		}
		GClass4010 gclass4010_ = this.Gclass4010_0;
		if (gclass4010_ != null)
		{
			gclass4010_.Dispose();
		}
		this.ISession.InventoryErrorHappened -= this.method_3;
		this.Gclass2303_0.Stop();
		this.Succeed = true;
	}

	// Token: 0x0600930D RID: 37645 RVA: 0x001DA7B3 File Offset: 0x001D89B3
	[CompilerGenerated]
	public void method_13()
	{
		this.GClass3910_0.ShowScreen(EScreenState.Queued);
	}

	// Token: 0x0600930E RID: 37646 RVA: 0x001DA7C1 File Offset: 0x001D89C1
	[CompilerGenerated]
	public void method_14()
	{
		this.method_9().HandleExceptions();
	}

	// Token: 0x0600930F RID: 37647 RVA: 0x001DA7CE File Offset: 0x001D89CE
	[CompilerGenerated]
	public void method_15()
	{
		this.method_10().HandleExceptions();
	}

	// Token: 0x06009310 RID: 37648 RVA: 0x004B6810 File Offset: 0x004B4A10
	[CompilerGenerated]
	public void method_16()
	{
		PostRaidHealthScreenClass.Struct453 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.PostRaidHealthScreenClass = this;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<PostRaidHealthScreenClass.Struct453>(ref @struct);
	}

	// Token: 0x04007A5D RID: 31325
	[NonSerialized]
	public ISession ISession;

	// Token: 0x04007A5E RID: 31326
	[NonSerialized]
	public string String_0;

	// Token: 0x04007A5F RID: 31327
	[NonSerialized]
	public Profile Profile_0_1;

	// Token: 0x04007A60 RID: 31328
	[NonSerialized]
	public LocationSettingsClass.Location Location_0;

	// Token: 0x04007A61 RID: 31329
	[NonSerialized]
	public ExitStatus ExitStatus_0;

	// Token: 0x04007A62 RID: 31330
	[NonSerialized]
	public TimeSpan TimeSpan_0;

	// Token: 0x04007A63 RID: 31331
	[NonSerialized]
	public PreloaderUI PreloaderUI_0;

	// Token: 0x04007A64 RID: 31332
	[NonSerialized]
	public GClass3388 Gclass3388_0;

	// Token: 0x04007A65 RID: 31333
	[NonSerialized]
	public GClass3388 Gclass3388_1;

	// Token: 0x04007A66 RID: 31334
	[NonSerialized]
	public HealthControllerClass HealthControllerClass;

	// Token: 0x04007A67 RID: 31335
	[NonSerialized]
	public DogtagComponent[] DogtagComponent_0 = new DogtagComponent[0];

	// Token: 0x04007A68 RID: 31336
	[NonSerialized]
	public RaidSettings RaidSettings_0;

	// Token: 0x04007A69 RID: 31337
	[NonSerialized]
	public double Double_0;

	// Token: 0x04007A6A RID: 31338
	[NonSerialized]
	public GClass2303 Gclass2303_0 = new GClass2303();

	// Token: 0x04007A6B RID: 31339
	[NonSerialized]
	public SessionResultExitStatus.GClass3899 Gclass3899_0;

	// Token: 0x04007A6C RID: 31340
	[NonSerialized]
	public SessionResultKillList.GClass3910 Gclass3910_0;

	// Token: 0x04007A6D RID: 31341
	[NonSerialized]
	public ScavengerInventoryScreen.GClass3887 Gclass3887_0;

	// Token: 0x04007A6E RID: 31342
	[NonSerialized]
	public SessionResultStatistics.GClass3911 Gclass3911_0;

	// Token: 0x04007A6F RID: 31343
	[NonSerialized]
	public SessionResultExperienceCount.GClass3909 Gclass3909_0;

	// Token: 0x04007A70 RID: 31344
	[NonSerialized]
	public HealthTreatmentScreen.GClass3898 Gclass3898_0;

	// Token: 0x04007A71 RID: 31345
	[NonSerialized]
	public LocalQuestControllerClass LocalQuestControllerClass;

	// Token: 0x04007A72 RID: 31346
	[NonSerialized]
	public GClass4010 Gclass4010_0;

	// Token: 0x02002B1D RID: 11037
	[CompilerGenerated]
	[Serializable]
	public class Class1525
	{
		// Token: 0x06012BD7 RID: 76759 RVA: 0x00243D76 File Offset: 0x00241F76
		public IEnumerable<GClass4054> method_0(DailyQuestClass questRange)
		{
			return questRange.Quests;
		}

		// Token: 0x06012BD8 RID: 76760 RVA: 0x00243D7E File Offset: 0x00241F7E
		public DogtagComponent method_1(OtherItemClass x)
		{
			return x.GetItemComponent<DogtagComponent>();
		}

		// Token: 0x06012BD9 RID: 76761 RVA: 0x00243D86 File Offset: 0x00241F86
		public bool method_2(DogtagComponent x)
		{
			return x != null;
		}

		// Token: 0x0400F4C6 RID: 62662
		public static readonly PostRaidHealthScreenClass.Class1525 class1525_0 = new PostRaidHealthScreenClass.Class1525();

		// Token: 0x0400F4C7 RID: 62663
		public static Func<DailyQuestClass, IEnumerable<GClass4054>> func_0;

		// Token: 0x0400F4C8 RID: 62664
		public static Func<OtherItemClass, DogtagComponent> func_1;

		// Token: 0x0400F4C9 RID: 62665
		public static Func<DogtagComponent, bool> func_2;
	}

	// Token: 0x02002B1E RID: 11038
	[CompilerGenerated]
	public class Class1526
	{
		// Token: 0x06012BDB RID: 76763 RVA: 0x00243D94 File Offset: 0x00241F94
		public void method_0()
		{
			this.PostRaidHealthScreenClass.method_4(this.error).HandleExceptions();
		}

		// Token: 0x0400F4CA RID: 62666
		public PostRaidHealthScreenClass PostRaidHealthScreenClass;

		// Token: 0x0400F4CB RID: 62667
		public string error;
	}

	// Token: 0x02002B1F RID: 11039
	[CompilerGenerated]
	public class Class1527
	{
		// Token: 0x06012BDD RID: 76765 RVA: 0x00243DB4 File Offset: 0x00241FB4
		public void method_0()
		{
			this.taskSource.SetResult(true);
		}

		// Token: 0x06012BDE RID: 76766 RVA: 0x00243DC2 File Offset: 0x00241FC2
		public void method_1()
		{
			this.taskSource.SetResult(false);
		}

		// Token: 0x0400F4CC RID: 62668
		public TaskCompletionSource<bool> taskSource;
	}
}
