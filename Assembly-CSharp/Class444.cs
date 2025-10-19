using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.GlobalEvents;
using EFT.Weather;
using UnityEngine;

// Token: 0x02000665 RID: 1637
public class Class444 : Class443, GInterface29, IDisposable
{
	// Token: 0x1700091D RID: 2333
	// (get) Token: 0x060036F3 RID: 14067 RVA: 0x0019B45B File Offset: 0x0019965B
	public ESeason Season
	{
		get
		{
			Class444.Interface3 interface3_ = this.Interface3_0;
			if (interface3_ == null)
			{
				return ESeason.Summer;
			}
			return interface3_.Season;
		}
	}

	// Token: 0x1700091E RID: 2334
	// (get) Token: 0x060036F4 RID: 14068 RVA: 0x0019B46E File Offset: 0x0019966E
	public ESeasonStatus Status
	{
		get
		{
			Class444.Interface3 interface3_ = this.Interface3_0;
			if (interface3_ == null)
			{
				return ESeasonStatus.Summer;
			}
			return interface3_.Status;
		}
	}

	// Token: 0x140000B4 RID: 180
	// (add) Token: 0x060036F5 RID: 14069 RVA: 0x00347918 File Offset: 0x00345B18
	// (remove) Token: 0x060036F6 RID: 14070 RVA: 0x00347950 File Offset: 0x00345B50
	public event Action<ESeasonStatus> StatusChangedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<ESeasonStatus> action = this.action_1;
			Action<ESeasonStatus> action2;
			do
			{
				action2 = action;
				Action<ESeasonStatus> value2 = (Action<ESeasonStatus>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<ESeasonStatus>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ESeasonStatus> action = this.action_1;
			Action<ESeasonStatus> action2;
			do
			{
				action2 = action;
				Action<ESeasonStatus> value2 = (Action<ESeasonStatus>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<ESeasonStatus>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700091F RID: 2335
	// (get) Token: 0x060036F7 RID: 14071 RVA: 0x0019B481 File Offset: 0x00199681
	public float SnowLevelOnTerrain
	{
		get
		{
			return RainController.Wetting;
		}
	}

	// Token: 0x140000B5 RID: 181
	// (add) Token: 0x060036F8 RID: 14072 RVA: 0x0019B488 File Offset: 0x00199688
	// (remove) Token: 0x060036F9 RID: 14073 RVA: 0x0019B490 File Offset: 0x00199690
	public event Action<float> SnowLevelOnTerrainChangedEvent
	{
		add
		{
			RainController.WettingChangedEvent += value;
		}
		remove
		{
			RainController.WettingChangedEvent -= value;
		}
	}

	// Token: 0x060036FA RID: 14074 RVA: 0x00347988 File Offset: 0x00345B88
	public void Dispose()
	{
		Class444.Interface3 @interface = Interlocked.Exchange<Class444.Interface3>(ref this.Interface3_0, null);
		if (@interface == null)
		{
			return;
		}
		@interface.Dispose();
		Class443.Logger.LogTrace("SeasonsController disposed", Array.Empty<object>());
		Action action = Interlocked.Exchange<Action>(ref this.Action_2, null);
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x060036FB RID: 14075 RVA: 0x003479D8 File Offset: 0x00345BD8
	public Task Run(ESeason season, SeasonsSettingsClass seasonsSettings)
	{
		Class444.Struct82 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class444_0 = this;
		@struct.season = season;
		@struct.seasonsSettings = seasonsSettings;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class444.Struct82>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060036FC RID: 14076 RVA: 0x00347A2C File Offset: 0x00345C2C
	public Task method_0(ESeason season, SeasonsSettingsClass seasonsSettings)
	{
		if (WeatherController.Instance == null)
		{
			if (FactoryWinterController.Instance == null)
			{
				this.Interface3_0 = new Class444.Class454(this);
				return Task.CompletedTask;
			}
			if (season == ESeason.Winter)
			{
				Class444.Class456 @class = new Class444.Class456(this);
				this.Interface3_0 = @class;
				return @class.Run();
			}
			ESeasonStatus eseasonStatus;
			switch (season)
			{
			case ESeason.Summer:
				eseasonStatus = ESeasonStatus.Summer;
				goto IL_8C;
			case ESeason.Autumn:
				eseasonStatus = ESeasonStatus.Autumn;
				goto IL_8C;
			case ESeason.Spring:
				eseasonStatus = ESeasonStatus.Spring;
				goto IL_8C;
			case ESeason.AutumnLate:
				eseasonStatus = ESeasonStatus.AutumnLate;
				goto IL_8C;
			case ESeason.SpringEarly:
				eseasonStatus = ESeasonStatus.SpringEarly;
				goto IL_8C;
			}
			throw new ArgumentOutOfRangeException("season", season, null);
			IL_8C:
			ESeasonStatus status = eseasonStatus;
			Class444.Class455 class2 = new Class444.Class455(this, status, season);
			this.Interface3_0 = class2;
			return class2.Run();
		}
		else
		{
			switch (season)
			{
			case ESeason.Summer:
			{
				Class444.Class446 class3 = new Class444.Class446(this);
				this.Interface3_0 = class3;
				return class3.Run();
			}
			case ESeason.Autumn:
			{
				Class444.Class449 class4 = new Class444.Class449(this);
				this.Interface3_0 = class4;
				return class4.Run();
			}
			case ESeason.Winter:
			{
				Class444.Class453 class5 = new Class444.Class453(this);
				this.Interface3_0 = class5;
				return class5.Run();
			}
			case ESeason.Spring:
			{
				Class444.Class447 class6 = new Class444.Class447(this);
				this.Interface3_0 = class6;
				return class6.Run();
			}
			case ESeason.AutumnLate:
			{
				Class444.Class450 class7 = new Class444.Class450(this);
				this.Interface3_0 = class7;
				return class7.Run();
			}
			case ESeason.SpringEarly:
			{
				Class444.Class448 class8 = new Class444.Class448(this, seasonsSettings.SpringSnowFactor);
				this.Interface3_0 = class8;
				return class8.Run();
			}
			default:
				throw new ArgumentOutOfRangeException("season", season, null);
			}
		}
	}

	// Token: 0x060036FD RID: 14077 RVA: 0x0019B498 File Offset: 0x00199698
	public Task HandleReconnect(ESeasonStatus seasonStatus, SeasonsSettingsClass seasonsSettings)
	{
		Class443.Logger.LogTrace(string.Format("ReconnectHandler SeasonStatus:{0}", seasonStatus), Array.Empty<object>());
		return this.Interface3_0.HandleReconnect(this.Ginterface49_0, seasonStatus, seasonsSettings);
	}

	// Token: 0x060036FE RID: 14078 RVA: 0x0019B4CC File Offset: 0x001996CC
	public void method_1(StormStartedEvent stormStartedEvent)
	{
		Class443.Logger.LogTrace("StormStartedHandler", Array.Empty<object>());
		this.Interface3_0.StormStarted(this.Ginterface49_0);
	}

	// Token: 0x060036FF RID: 14079 RVA: 0x00347BA4 File Offset: 0x00345DA4
	public void Register(GInterface49 winterVisual)
	{
		if (this.Ginterface49_0 != null)
		{
			Class443.Logger.LogError("WinterVisual double registration", Array.Empty<object>());
		}
		this.Ginterface49_0 = winterVisual;
		Class443.Logger.LogTrace("Register winterVisual complete", Array.Empty<object>());
		this.Interface3_0.SetupVisual(this.Ginterface49_0);
	}

	// Token: 0x06003700 RID: 14080 RVA: 0x0019B4F3 File Offset: 0x001996F3
	public void Unregister(GInterface49 winterVisual)
	{
		if (this.Ginterface49_0 == winterVisual)
		{
			Class443.Logger.LogTrace("Visual unregister succeed", Array.Empty<object>());
		}
		else
		{
			Class443.Logger.LogError("Visual unregister failed", Array.Empty<object>());
		}
		this.Ginterface49_0 = null;
	}

	// Token: 0x04002B89 RID: 11145
	[NonSerialized]
	public Class444.Interface3 Interface3_0;

	// Token: 0x04002B8A RID: 11146
	[CompilerGenerated]
	private Action<ESeasonStatus> action_1;

	// Token: 0x04002B8B RID: 11147
	[NonSerialized]
	public GInterface49 Ginterface49_0;

	// Token: 0x04002B8C RID: 11148
	[NonSerialized]
	public Action Action_2;

	// Token: 0x020023F6 RID: 9206
	public interface Interface3 : IDisposable
	{
		// Token: 0x17002D19 RID: 11545
		// (get) Token: 0x060112C8 RID: 70344
		ESeason Season { get; }

		// Token: 0x17002D1A RID: 11546
		// (get) Token: 0x060112C9 RID: 70345
		ESeasonStatus Status { get; }

		// Token: 0x060112CA RID: 70346
		Task Run();

		// Token: 0x060112CB RID: 70347
		void StormStarted(GInterface49 visual);

		// Token: 0x060112CC RID: 70348
		void SetupVisual(GInterface49 visual);

		// Token: 0x060112CD RID: 70349
		Task HandleReconnect(GInterface49 visual, ESeasonStatus status, SeasonsSettingsClass seasonsSettings);
	}

	// Token: 0x020023F7 RID: 9207
	public abstract class Class445
	{
		// Token: 0x17002D1B RID: 11547
		// (get) Token: 0x060112CE RID: 70350 RVA: 0x002329A2 File Offset: 0x00230BA2
		public static RainController RainController_0
		{
			get
			{
				return WeatherController.Instance.RainController;
			}
		}

		// Token: 0x17002D1C RID: 11548
		// (get) Token: 0x060112CF RID: 70351 RVA: 0x002329AE File Offset: 0x00230BAE
		// (set) Token: 0x060112D0 RID: 70352 RVA: 0x002329B6 File Offset: 0x00230BB6
		public Class444 Class444_0 { get; set; }

		// Token: 0x060112D1 RID: 70353 RVA: 0x0065284C File Offset: 0x00650A4C
		public Class445(Class444 controller, ESeasonStatus status, ESeason season)
		{
			this.Class444_0 = controller;
			this.Season = season;
			this.Status = status;
			Class443.Logger.LogTrace(string.Format("{0} status:{1} created", base.GetType().FullName, status), Array.Empty<object>());
		}

		// Token: 0x17002D1D RID: 11549
		// (get) Token: 0x060112D2 RID: 70354 RVA: 0x002329BF File Offset: 0x00230BBF
		public ESeason Season { get; }

		// Token: 0x17002D1E RID: 11550
		// (get) Token: 0x060112D3 RID: 70355 RVA: 0x002329C7 File Offset: 0x00230BC7
		public ESeasonStatus Status { get; }

		// Token: 0x060112D4 RID: 70356 RVA: 0x002329CF File Offset: 0x00230BCF
		public void Dispose()
		{
			if (this.Class444_0 != null && this.Class444_0.Interface3_0 == this)
			{
				this.Class444_0.Interface3_0 = null;
			}
			this.Class444_0 = null;
		}

		// Token: 0x060112D5 RID: 70357 RVA: 0x002329FA File Offset: 0x00230BFA
		public virtual Task HandleReconnect(GInterface49 visual, ESeasonStatus status, SeasonsSettingsClass seasonsSettings)
		{
			Class443.Logger.LogTrace(string.Format("HandleReconnect from Status:{0} to status:{1}", this.Status, status), Array.Empty<object>());
			return Task.CompletedTask;
		}

		// Token: 0x0400D629 RID: 54825
		[CompilerGenerated]
		[NonSerialized]
		public Class444 Class444_0_1;

		// Token: 0x0400D62A RID: 54826
		[CompilerGenerated]
		[NonSerialized]
		public ESeason Eseason_0;

		// Token: 0x0400D62B RID: 54827
		[CompilerGenerated]
		[NonSerialized]
		public ESeasonStatus EseasonStatus_0;
	}

	// Token: 0x020023F8 RID: 9208
	public class Class446 : Class444.Class445, Class444.Interface3, IDisposable
	{
		// Token: 0x060112D6 RID: 70358 RVA: 0x00232A2B File Offset: 0x00230C2B
		public Class446(Class444 controller) : base(controller, ESeasonStatus.Summer, ESeason.Summer)
		{
		}

		// Token: 0x060112D7 RID: 70359 RVA: 0x006528A0 File Offset: 0x00650AA0
		public Task Run()
		{
			Class444.Class446.Struct76 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Class444.Class446.Struct76>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060112D8 RID: 70360 RVA: 0x006528DC File Offset: 0x00650ADC
		public void StormStarted(GInterface49 visual)
		{
			Class444.Class451 @class = new Class444.Class451(base.Class444_0);
			base.Class444_0.Interface3_0 = @class;
			base.Dispose();
			Action<ESeasonStatus> action_ = @class.Class444_0.action_1;
			if (action_ != null)
			{
				action_(@class.Status);
			}
			@class.SetupVisual(visual);
			Class443.Logger.LogTrace("Storm started", Array.Empty<object>());
		}

		// Token: 0x060112D9 RID: 70361 RVA: 0x00652940 File Offset: 0x00650B40
		public void SetupVisual(GInterface49 visual)
		{
			WeatherObstacle winterWeatherObstacle = visual.WinterWeatherObstacle;
			if (winterWeatherObstacle == null)
			{
				Class443.Logger.LogError("StateSummer obstacle is null", Array.Empty<object>());
				return;
			}
			UnityEngine.Object.DestroyImmediate(winterWeatherObstacle.gameObject);
			DepthPhotograper instance = DepthPhotograper.Instance;
			if (instance != null)
			{
				instance.Render();
				return;
			}
			Class443.Logger.LogError("DepthPhotograper not found", Array.Empty<object>());
		}

		// Token: 0x060112DA RID: 70362 RVA: 0x006529A8 File Offset: 0x00650BA8
		public override Task HandleReconnect(GInterface49 visual, ESeasonStatus status, SeasonsSettingsClass seasonsSettings)
		{
			Class444.Class446.Class457 @class = new Class444.Class446.Class457();
			@class.class446_0 = this;
			@class.visual = visual;
			Class443.Logger.LogTrace(string.Format("SummerState.HandleReconnect status:{0}", status), Array.Empty<object>());
			switch (status)
			{
			case ESeasonStatus.Summer:
				return Task.CompletedTask;
			case ESeasonStatus.Autumn:
			{
				Class444.Class449 state = new Class444.Class449(base.Class444_0);
				return @class.method_0(state);
			}
			case ESeasonStatus.Winter:
			{
				Class444.Class453 state2 = new Class444.Class453(base.Class444_0);
				return @class.method_0(state2);
			}
			case ESeasonStatus.Spring:
			{
				Class444.Class447 state3 = new Class444.Class447(base.Class444_0);
				return @class.method_0(state3);
			}
			case ESeasonStatus.AutumnLate:
			{
				Class444.Class450 state4 = new Class444.Class450(base.Class444_0);
				return @class.method_0(state4);
			}
			case ESeasonStatus.SpringEarly:
			{
				Class444.Class448 state5 = new Class444.Class448(base.Class444_0, seasonsSettings.SpringSnowFactor);
				return @class.method_0(state5);
			}
			case ESeasonStatus.Storm:
			{
				Class444.Class452 state6 = new Class444.Class452(base.Class444_0);
				return @class.method_0(state6);
			}
			default:
				throw new ArgumentOutOfRangeException("status", status, null);
			}
		}

		// Token: 0x0200393D RID: 14653
		[CompilerGenerated]
		public class Class457
		{
			// Token: 0x06015A27 RID: 88615 RVA: 0x00721B5C File Offset: 0x0071FD5C
			public Task method_0(Class444.Interface3 state)
			{
				Class444.Class446.Class457.Struct75 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.class457_0 = this;
				@struct.state = state;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<Class444.Class446.Class457.Struct75>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x040126AE RID: 75438
			public Class444.Class446 class446_0;

			// Token: 0x040126AF RID: 75439
			public GInterface49 visual;

			// Token: 0x02003AFA RID: 15098
			[StructLayout(LayoutKind.Auto)]
			public struct Struct75 : IAsyncStateMachine
			{
				// Token: 0x0601623C RID: 90684 RVA: 0x0073E26C File Offset: 0x0073C46C
				public void MoveNext()
				{
					int num = this.int_0;
					Class444.Class446.Class457 @class = this.class457_0;
					try
					{
						TaskAwaiter taskAwaiter_;
						if (num != 0)
						{
							@class.class446_0.Class444_0.Interface3_0 = this.state;
							@class.class446_0.Dispose();
							Action<ESeasonStatus> action_ = @class.class446_0.Class444_0.action_1;
							if (action_ != null)
							{
								action_(this.state.Status);
							}
							taskAwaiter_ = this.state.Run().GetAwaiter();
							if (!taskAwaiter_.IsCompleted)
							{
								this.int_0 = 0;
								this.TaskAwaiter_0 = taskAwaiter_;
								this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter, Class444.Class446.Class457.Struct75>(ref taskAwaiter_, ref this);
								return;
							}
						}
						else
						{
							taskAwaiter_ = this.TaskAwaiter_0;
							this.TaskAwaiter_0 = default(TaskAwaiter);
							this.int_0 = -1;
						}
						taskAwaiter_.GetResult();
						this.state.SetupVisual(@class.visual);
						Class443.Logger.LogTrace(string.Format("state:{0} started", this.state.Status), Array.Empty<object>());
					}
					catch (Exception exception)
					{
						this.int_0 = -2;
						this.asyncTaskMethodBuilder_0.SetException(exception);
						return;
					}
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetResult();
				}

				// Token: 0x0601623D RID: 90685 RVA: 0x00269FC2 File Offset: 0x002681C2
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x04012D52 RID: 77138
				public int int_0;

				// Token: 0x04012D53 RID: 77139
				public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

				// Token: 0x04012D54 RID: 77140
				public Class444.Class446.Class457 class457_0;

				// Token: 0x04012D55 RID: 77141
				public Class444.Interface3 state;

				// Token: 0x04012D56 RID: 77142
				[NonSerialized]
				public TaskAwaiter TaskAwaiter_0;
			}
		}
	}

	// Token: 0x020023F9 RID: 9209
	public class Class447 : Class444.Class445, Class444.Interface3, IDisposable
	{
		// Token: 0x060112DB RID: 70363 RVA: 0x00232A36 File Offset: 0x00230C36
		public Class447(Class444 controller) : base(controller, ESeasonStatus.Spring, ESeason.Spring)
		{
		}

		// Token: 0x060112DC RID: 70364 RVA: 0x00652AA8 File Offset: 0x00650CA8
		public Task Run()
		{
			Class444.Class447.Struct77 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Class444.Class447.Struct77>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060112DD RID: 70365 RVA: 0x00652AE4 File Offset: 0x00650CE4
		public void StormStarted(GInterface49 visual)
		{
			Class444.Class451 @class = new Class444.Class451(base.Class444_0);
			base.Class444_0.Interface3_0 = @class;
			base.Dispose();
			Action<ESeasonStatus> action_ = @class.Class444_0.action_1;
			if (action_ != null)
			{
				action_(@class.Status);
			}
			@class.SetupVisual(visual);
			Class443.Logger.LogTrace("Storm started", Array.Empty<object>());
		}

		// Token: 0x060112DE RID: 70366 RVA: 0x00652B48 File Offset: 0x00650D48
		public void SetupVisual(GInterface49 visual)
		{
			WeatherObstacle winterWeatherObstacle = visual.WinterWeatherObstacle;
			if (winterWeatherObstacle == null)
			{
				Class443.Logger.LogError("StateSpring obstacle is null", Array.Empty<object>());
				return;
			}
			UnityEngine.Object.DestroyImmediate(winterWeatherObstacle.gameObject);
			DepthPhotograper instance = DepthPhotograper.Instance;
			if (instance != null)
			{
				instance.Render();
				return;
			}
			Class443.Logger.LogError("DepthPhotograper not found", Array.Empty<object>());
		}
	}

	// Token: 0x020023FA RID: 9210
	public class Class448 : Class444.Class445, Class444.Interface3, IDisposable
	{
		// Token: 0x060112DF RID: 70367 RVA: 0x00232A41 File Offset: 0x00230C41
		public Class448(Class444 controller, Vector3 springSnowFactor) : base(controller, ESeasonStatus.SpringEarly, ESeason.SpringEarly)
		{
			this.Vector3_0 = springSnowFactor;
		}

		// Token: 0x060112E0 RID: 70368 RVA: 0x00652BB0 File Offset: 0x00650DB0
		public Task Run()
		{
			Class444.Class448.Struct78 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.class448_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Class444.Class448.Struct78>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060112E1 RID: 70369 RVA: 0x00652BF4 File Offset: 0x00650DF4
		public void StormStarted(GInterface49 visual)
		{
			Class444.Class451 @class = new Class444.Class451(base.Class444_0);
			base.Class444_0.Interface3_0 = @class;
			base.Dispose();
			Action<ESeasonStatus> action_ = @class.Class444_0.action_1;
			if (action_ != null)
			{
				action_(@class.Status);
			}
			@class.SetupVisual(visual);
			Class443.Logger.LogTrace("Storm started", Array.Empty<object>());
		}

		// Token: 0x060112E2 RID: 70370 RVA: 0x00232A53 File Offset: 0x00230C53
		public void SetupVisual(GInterface49 visual)
		{
		}

		// Token: 0x0400D62C RID: 54828
		[NonSerialized]
		public Vector3 Vector3_0;
	}

	// Token: 0x020023FB RID: 9211
	public class Class449 : Class444.Class445, Class444.Interface3, IDisposable
	{
		// Token: 0x060112E3 RID: 70371 RVA: 0x00232A55 File Offset: 0x00230C55
		public Class449(Class444 controller) : base(controller, ESeasonStatus.Autumn, ESeason.Autumn)
		{
		}

		// Token: 0x060112E4 RID: 70372 RVA: 0x00652C58 File Offset: 0x00650E58
		public Task Run()
		{
			Class444.Class449.Struct79 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Class444.Class449.Struct79>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060112E5 RID: 70373 RVA: 0x00652C94 File Offset: 0x00650E94
		public void StormStarted(GInterface49 visual)
		{
			Class444.Class451 @class = new Class444.Class451(base.Class444_0);
			base.Class444_0.Interface3_0 = @class;
			base.Dispose();
			Action<ESeasonStatus> action_ = @class.Class444_0.action_1;
			if (action_ != null)
			{
				action_(@class.Status);
			}
			@class.SetupVisual(visual);
			Class443.Logger.LogTrace("Storm started", Array.Empty<object>());
		}

		// Token: 0x060112E6 RID: 70374 RVA: 0x00232A60 File Offset: 0x00230C60
		public void SetupVisual(GInterface49 visual)
		{
		}
	}

	// Token: 0x020023FC RID: 9212
	public class Class450 : Class444.Class445, Class444.Interface3, IDisposable
	{
		// Token: 0x060112E7 RID: 70375 RVA: 0x00232A62 File Offset: 0x00230C62
		public Class450(Class444 controller) : base(controller, ESeasonStatus.AutumnLate, ESeason.AutumnLate)
		{
		}

		// Token: 0x060112E8 RID: 70376 RVA: 0x00652CF8 File Offset: 0x00650EF8
		public Task Run()
		{
			Class444.Class450.Struct80 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Class444.Class450.Struct80>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060112E9 RID: 70377 RVA: 0x00652D34 File Offset: 0x00650F34
		public void StormStarted(GInterface49 visual)
		{
			Class444.Class451 @class = new Class444.Class451(base.Class444_0);
			base.Class444_0.Interface3_0 = @class;
			base.Dispose();
			Action<ESeasonStatus> action_ = @class.Class444_0.action_1;
			if (action_ != null)
			{
				action_(@class.Status);
			}
			@class.SetupVisual(visual);
			Class443.Logger.LogTrace("Storm started", Array.Empty<object>());
		}

		// Token: 0x060112EA RID: 70378 RVA: 0x00232A6D File Offset: 0x00230C6D
		public void SetupVisual(GInterface49 visual)
		{
		}
	}

	// Token: 0x020023FD RID: 9213
	public class Class451 : Class444.Class445, Class444.Interface3, IDisposable
	{
		// Token: 0x060112EB RID: 70379 RVA: 0x00232A6F File Offset: 0x00230C6F
		public Class451(Class444 controller) : base(controller, ESeasonStatus.Storm, ESeason.Summer)
		{
			Class444.Class445.RainController_0.method_8();
		}

		// Token: 0x060112EC RID: 70380 RVA: 0x00232A84 File Offset: 0x00230C84
		public Task Run()
		{
			return Task.CompletedTask;
		}

		// Token: 0x060112ED RID: 70381 RVA: 0x00232A8B File Offset: 0x00230C8B
		public void StormStarted(GInterface49 visual)
		{
			Class443.Logger.LogError("Storm already started", Array.Empty<object>());
		}

		// Token: 0x060112EE RID: 70382 RVA: 0x00232AA1 File Offset: 0x00230CA1
		public void SetupVisual(GInterface49 visual)
		{
			visual.StormSetup();
		}
	}

	// Token: 0x020023FE RID: 9214
	public class Class452 : Class444.Class445, Class444.Interface3, IDisposable
	{
		// Token: 0x060112EF RID: 70383 RVA: 0x00232AA9 File Offset: 0x00230CA9
		public Class452(Class444 controller) : base(controller, ESeasonStatus.Storm, ESeason.Summer)
		{
			Class444.Class445.RainController_0.method_9();
		}

		// Token: 0x060112F0 RID: 70384 RVA: 0x00232ABE File Offset: 0x00230CBE
		public Task Run()
		{
			return Task.CompletedTask;
		}

		// Token: 0x060112F1 RID: 70385 RVA: 0x00232AC5 File Offset: 0x00230CC5
		public void StormStarted(GInterface49 visual)
		{
			Class443.Logger.LogError("Winter already started", Array.Empty<object>());
		}

		// Token: 0x060112F2 RID: 70386 RVA: 0x00232ADB File Offset: 0x00230CDB
		public void SetupVisual(GInterface49 visual)
		{
			visual.StormSetupOnReconnect();
		}
	}

	// Token: 0x020023FF RID: 9215
	public class Class453 : Class444.Class445, Class444.Interface3, IDisposable
	{
		// Token: 0x060112F3 RID: 70387 RVA: 0x00232AE3 File Offset: 0x00230CE3
		public Class453(Class444 controller) : base(controller, ESeasonStatus.Winter, ESeason.Winter)
		{
		}

		// Token: 0x060112F4 RID: 70388 RVA: 0x00652D98 File Offset: 0x00650F98
		public Task Run()
		{
			Class444.Class453.Struct81 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Class444.Class453.Struct81>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060112F5 RID: 70389 RVA: 0x00232AEE File Offset: 0x00230CEE
		public void StormStarted(GInterface49 visual)
		{
			Class443.Logger.LogError("Winter already started", Array.Empty<object>());
		}

		// Token: 0x060112F6 RID: 70390 RVA: 0x00652DD4 File Offset: 0x00650FD4
		public void SetupVisual(GInterface49 visual)
		{
			WeatherObstacle winterWeatherObstacle = visual.WinterWeatherObstacle;
			if (winterWeatherObstacle == null)
			{
				Class443.Logger.LogError("WinterWeatherObstacle not found", Array.Empty<object>());
				return;
			}
			WeatherObstacle instance = WeatherObstacle.Instance;
			if (instance != null)
			{
				UnityEngine.Object.DestroyImmediate(instance.gameObject);
			}
			WeatherObstacle.Instance = winterWeatherObstacle;
			winterWeatherObstacle.gameObject.SetActive(true);
			DepthPhotograper instance2 = DepthPhotograper.Instance;
			if (instance2 != null)
			{
				instance2.Render();
				return;
			}
			Class443.Logger.LogError("DepthPhotograper not found", Array.Empty<object>());
		}
	}

	// Token: 0x02002400 RID: 9216
	public class Class454 : Class444.Class445, Class444.Interface3, IDisposable
	{
		// Token: 0x060112F7 RID: 70391 RVA: 0x00232B04 File Offset: 0x00230D04
		public Class454(Class444 controller) : base(controller, ESeasonStatus.Summer, ESeason.Summer)
		{
		}

		// Token: 0x060112F8 RID: 70392 RVA: 0x00232B0F File Offset: 0x00230D0F
		public Task Run()
		{
			Class443.Logger.LogTrace("StateUnknown.Run", Array.Empty<object>());
			return Task.CompletedTask;
		}

		// Token: 0x060112F9 RID: 70393 RVA: 0x00232B2A File Offset: 0x00230D2A
		public void StormStarted(GInterface49 visual)
		{
			Class443.Logger.LogTrace("StateUnknown.StormStarted", Array.Empty<object>());
		}

		// Token: 0x060112FA RID: 70394 RVA: 0x00232B40 File Offset: 0x00230D40
		public void SetupVisual(GInterface49 visual)
		{
			Class443.Logger.LogTrace("StateUnknown.SetupVisual", Array.Empty<object>());
		}
	}

	// Token: 0x02002401 RID: 9217
	public class Class455 : Class444.Class445, Class444.Interface3, IDisposable
	{
		// Token: 0x060112FB RID: 70395 RVA: 0x00232B56 File Offset: 0x00230D56
		public Class455(Class444 controller, ESeasonStatus status, ESeason season) : base(controller, status, season)
		{
		}

		// Token: 0x060112FC RID: 70396 RVA: 0x00232B61 File Offset: 0x00230D61
		public Task Run()
		{
			Class443.Logger.LogTrace("StateFactoryDefault.Run", Array.Empty<object>());
			return Task.CompletedTask;
		}

		// Token: 0x060112FD RID: 70397 RVA: 0x00232B7C File Offset: 0x00230D7C
		public void StormStarted(GInterface49 visual)
		{
			Class443.Logger.LogTrace("StateFactoryDefault.StormStarted", Array.Empty<object>());
		}

		// Token: 0x060112FE RID: 70398 RVA: 0x00232B92 File Offset: 0x00230D92
		public void SetupVisual(GInterface49 visual)
		{
			Class443.Logger.LogTrace("StateFactoryDefault.SetupVisual", Array.Empty<object>());
		}
	}

	// Token: 0x02002402 RID: 9218
	public class Class456 : Class444.Class445, Class444.Interface3, IDisposable
	{
		// Token: 0x060112FF RID: 70399 RVA: 0x00232BA8 File Offset: 0x00230DA8
		public Class456(Class444 controller) : base(controller, ESeasonStatus.Winter, ESeason.Winter)
		{
		}

		// Token: 0x06011300 RID: 70400 RVA: 0x00232BB3 File Offset: 0x00230DB3
		public Task Run()
		{
			Class443.Logger.LogTrace("StateFactoryWinter.Run", Array.Empty<object>());
			FactoryWinterController.Instance.method_0();
			return Task.CompletedTask;
		}

		// Token: 0x06011301 RID: 70401 RVA: 0x00232BD8 File Offset: 0x00230DD8
		public void StormStarted(GInterface49 visual)
		{
			Class443.Logger.LogTrace("StateFactoryWinter.StormStarted", Array.Empty<object>());
		}

		// Token: 0x06011302 RID: 70402 RVA: 0x00232BEE File Offset: 0x00230DEE
		public void SetupVisual(GInterface49 visual)
		{
			Class443.Logger.LogTrace("StateFactoryWinter.SetupVisual", Array.Empty<object>());
		}
	}
}
