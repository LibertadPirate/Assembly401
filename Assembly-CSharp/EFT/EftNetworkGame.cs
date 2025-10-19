using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.UI;
using EFT.UI.Matchmaker;
using EFT.UI.Screens;
using EFT.Weather;

namespace EFT
{
	// Token: 0x0200128E RID: 4750
	public class EftNetworkGame : CommonNetworkGame<ISession, EftGamePlayerOwner, RaidSettings>
	{
		// Token: 0x0600972B RID: 38699 RVA: 0x004C1EA0 File Offset: 0x004C00A0
		public static EftNetworkGame Create(ISession session, ClientGameWorld gameWorld, ProfileStatusClass profileStatus, RaidSettings raidSettings, Profile savageProfile, InsuranceCompanyClass insurance, IInputTree inputTree, GameUI gameUI, MetricsEventsClass metricsEvents, MetricsCollectorClass metricsCollector, EUpdateQueue updateQueue, TimeSpan sessionTime, Action runCallback, Callback<ExitStatus, TimeSpan, MetricsClass> callback)
		{
			EftNetworkGame eftNetworkGame = CommonNetworkGame<ISession, EftGamePlayerOwner, RaidSettings>.smethod_1<EftNetworkGame>(session, gameWorld, profileStatus, raidSettings, savageProfile, insurance, inputTree, gameUI, metricsEvents, metricsCollector, updateQueue, sessionTime, runCallback, callback);
			eftNetworkGame.gparam_1 = session;
			return eftNetworkGame;
		}

		// Token: 0x170016BD RID: 5821
		// (get) Token: 0x0600972C RID: 38700 RVA: 0x001DC664 File Offset: 0x001DA864
		public bool CoopEnabled
		{
			get
			{
				return this.eraidMode_0 == ERaidMode.Coop;
			}
		}

		// Token: 0x0600972D RID: 38701 RVA: 0x001DC66F File Offset: 0x001DA86F
		public override EftGamePlayerOwner vmethod_8()
		{
			return EftGamePlayerOwner.Create(this.clientPlayer_0, this.iInputTree, this.insuranceCompanyClass, this.gparam_1, this.gameUI_0, base.GameDateTime, this.location_0);
		}

		// Token: 0x0600972E RID: 38702 RVA: 0x004C1ED4 File Offset: 0x004C00D4
		public override void vmethod_9()
		{
			EftNetworkGame.Class1651 @class = new EftNetworkGame.Class1651();
			@class.eftNetworkGame_0 = this;
			@class.reconnectionScreenController = new ReconnectionScreen.GClass3885(this.clientPlayer_0.Profile, this.location_0, this.esideType_0, true, false, this.gparam_1);
			@class.reconnectionScreenController.OnLeave += this.ginterface228_0.StopGame;
			this.CompositeDisposable.AddDisposable(new Action(@class.method_0));
			@class.reconnectionScreenController.ShowScreen(EScreenState.Queued);
		}

		// Token: 0x0600972F RID: 38703 RVA: 0x001DC6A0 File Offset: 0x001DA8A0
		public override void vmethod_12()
		{
			CurrentScreenSingletonClass.Instance.CloseAllScreensForced();
		}

		// Token: 0x06009730 RID: 38704 RVA: 0x004C1F58 File Offset: 0x004C0158
		public override void vmethod_4(int seconds)
		{
			new MatchmakerFinalCountdown.FinalCountdownScreenClass(base.Profile_0, EFTDateTimeClass.Now.AddSeconds((double)seconds)).ShowScreen(EScreenState.Root);
		}

		// Token: 0x06009731 RID: 38705 RVA: 0x004C1F88 File Offset: 0x004C0188
		public override Task vmethod_1()
		{
			EftNetworkGame.Struct545 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.eftNetworkGame_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EftNetworkGame.Struct545>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009732 RID: 38706 RVA: 0x001DC6AC File Offset: 0x001DA8AC
		public override void vmethod_3(Player player)
		{
			if (!this.CoopEnabled)
			{
				return;
			}
			if (this.raidSettings_0.MetabolismDisabled)
			{
				player.HealthController.DisableMetabolism();
			}
		}

		// Token: 0x06009733 RID: 38707 RVA: 0x001DC6CF File Offset: 0x001DA8CF
		public override void SetMatchmakerStatus(string status, float? progress = null)
		{
			base.InvokeMatchingStatusChanged(status, progress);
		}

		// Token: 0x06009734 RID: 38708 RVA: 0x004C1FCC File Offset: 0x004C01CC
		public void method_24()
		{
			if (WeatherController.Instance == null)
			{
				return;
			}
			DateTime dateTime = EFTDateTimeClass.StartOfDay();
			DateTime dateTime2 = dateTime.AddDays(1.0);
			WeatherClass weatherClass = WeatherClass.CreateDefault();
			WeatherClass weatherClass2 = WeatherClass.CreateDefault();
			weatherClass.Cloudness = (weatherClass2.Cloudness = this.raidSettings_0.TimeAndWeatherSettings.CloudinessType.ToValue());
			weatherClass.Rain = (weatherClass2.Rain = (float)this.raidSettings_0.TimeAndWeatherSettings.RainType.ToValue());
			weatherClass.Wind = (weatherClass2.Wind = this.raidSettings_0.TimeAndWeatherSettings.WindType.ToValue());
			weatherClass.ScaterringFogDensity = (weatherClass2.ScaterringFogDensity = this.raidSettings_0.TimeAndWeatherSettings.FogType.ToValue());
			weatherClass.Time = dateTime.Ticks;
			weatherClass2.Time = dateTime2.Ticks;
			WeatherController.Instance.method_0(new WeatherClass[]
			{
				weatherClass,
				weatherClass2
			});
		}

		// Token: 0x04007C71 RID: 31857
		private RaidSettings raidSettings_0;

		// Token: 0x02002BF5 RID: 11253
		[CompilerGenerated]
		public class Class1651
		{
			// Token: 0x06012F0F RID: 77583 RVA: 0x00245D64 File Offset: 0x00243F64
			public void method_0()
			{
				this.reconnectionScreenController.OnLeave -= this.eftNetworkGame_0.ginterface228_0.StopGame;
			}

			// Token: 0x0400F821 RID: 63521
			public ReconnectionScreen.GClass3885 reconnectionScreenController;

			// Token: 0x0400F822 RID: 63522
			public EftNetworkGame eftNetworkGame_0;
		}
	}
}
