using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.GlobalEvents;
using EFT.Interactive;
using EFT.UI;
using UnityEngine;

// Token: 0x0200101E RID: 4126
public class HalloweenEventControllerClass : IDisposable
{
	// Token: 0x17001307 RID: 4871
	// (get) Token: 0x06007FD2 RID: 32722 RVA: 0x001CD114 File Offset: 0x001CB314
	public static HalloweenEventControllerClass Instance
	{
		get
		{
			if (!(Singleton<GameWorld>.Instance == null))
			{
				return Singleton<GameWorld>.Instance.HalloweenEventController;
			}
			return null;
		}
	}

	// Token: 0x140001B2 RID: 434
	// (add) Token: 0x06007FD3 RID: 32723 RVA: 0x004762DC File Offset: 0x004744DC
	// (remove) Token: 0x06007FD4 RID: 32724 RVA: 0x00476310 File Offset: 0x00474510
	public static event Action OnInitialized
	{
		[CompilerGenerated]
		add
		{
			Action action = HalloweenEventControllerClass.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref HalloweenEventControllerClass.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = HalloweenEventControllerClass.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref HalloweenEventControllerClass.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06007FD5 RID: 32725 RVA: 0x001CD12F File Offset: 0x001CB32F
	public HalloweenEventControllerClass()
	{
		this.method_0(this.CancellationTokenSource_0.Token).HandleExceptions();
	}

	// Token: 0x06007FD6 RID: 32726 RVA: 0x00476344 File Offset: 0x00474544
	public Task method_0(CancellationToken cancellationToken)
	{
		HalloweenEventControllerClass.Struct305 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HalloweenEventControllerClass = this;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HalloweenEventControllerClass.Struct305>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06007FD7 RID: 32727 RVA: 0x001CD167 File Offset: 0x001CB367
	public void method_1(HalloweenSyncStateEvent syncEvent)
	{
		this.SetEventState(syncEvent.EventState, false);
	}

	// Token: 0x06007FD8 RID: 32728 RVA: 0x001CD176 File Offset: 0x001CB376
	public void method_2(DateTime initialTime)
	{
		this.Gclass1908_2.Hour = initialTime.Hour;
		this.Gclass1908_2.Minute = initialTime.Minute;
		this.Bool_1 = true;
	}

	// Token: 0x06007FD9 RID: 32729 RVA: 0x001CD1A3 File Offset: 0x001CB3A3
	public void RegisterClientVisual(HalloweenEventVisual container)
	{
		this.method_0(this.CancellationTokenSource_0.Token).HandleExceptions();
		this.HalloweenEventVisual_0 = container;
	}

	// Token: 0x06007FDA RID: 32730 RVA: 0x00476390 File Offset: 0x00474590
	public void HandleReconnect(SyncClientEventState syncEvent)
	{
		this.EeventState_0 = syncEvent.EventState;
		if (!syncEvent.ExitName.IsNullOrEmpty())
		{
			this.method_3(syncEvent.ExitName);
		}
		if (this.EeventState_0 == EEventState.NotStarted)
		{
			return;
		}
		this.DateTime_1 = EFTDateTimeClass.UniversalDateTimeFromUnixTime(syncEvent.EventStartTimestamp);
		this.DateTime_0 = EFTDateTimeClass.UniversalDateTimeFromUnixTime(syncEvent.GameInitialTime);
		this.method_2(this.DateTime_0);
		this.Vector3_0 = syncEvent.RitualPosition;
		MonoBehaviourSingleton<GameUI>.Instance.TimerPanel.ForceUpdateExfiltrationPointsVisitedStatus();
		this.SetEventState(this.EeventState_0, true);
	}

	// Token: 0x06007FDB RID: 32731 RVA: 0x00476424 File Offset: 0x00474624
	public void method_3(string exitName)
	{
		this.String_0 = exitName;
		ExfiltrationPoint exfiltrationPoint = ExfiltrationControllerClass.Instance.ExfiltrationPoints.FirstOrDefault(new Func<ExfiltrationPoint, bool>(this.method_14));
		if (exfiltrationPoint == null)
		{
			return;
		}
		float exitTimeMultiplier = Singleton<BackendConfigSettingsClass>.Instance.EventSettings.ExitTimeMultiplier;
		exfiltrationPoint.Settings.ExfiltrationTime *= exitTimeMultiplier;
		MonoBehaviourSingleton<GameUI>.Instance.TimerPanel.ForceUpdateExfiltrationPointsVisitedStatus();
	}

	// Token: 0x06007FDC RID: 32732 RVA: 0x001CD1C2 File Offset: 0x001CB3C2
	public void method_4(HalloweenSyncExitsEvent exitsEvent)
	{
		this.method_3(exitsEvent.ExitName);
	}

	// Token: 0x06007FDD RID: 32733 RVA: 0x001CD1D0 File Offset: 0x001CB3D0
	public void method_5(HalloweenSummonStartedEvent halloweenSummonStartedEvent)
	{
		this.Vector3_0 = halloweenSummonStartedEvent.PointPosition;
		this.SetEventState(EEventState.SummonStart, false);
	}

	// Token: 0x06007FDE RID: 32734 RVA: 0x00476490 File Offset: 0x00474690
	public void SetEventState(EEventState eventState, bool force = false)
	{
		this.EeventState_0 = eventState;
		switch (eventState)
		{
		case EEventState.NotStarted:
			this.method_9();
			return;
		case EEventState.Started:
			this.method_6(force);
			return;
		case EEventState.SummonStart:
			this.method_7(force);
			return;
		case EEventState.SummonSuccess:
			this.method_8(eventState, force);
			return;
		case EEventState.SummonFailed:
			this.method_8(eventState, force);
			return;
		default:
			throw new ArgumentOutOfRangeException("eventState", eventState, null);
		}
	}

	// Token: 0x06007FDF RID: 32735 RVA: 0x001CD1E6 File Offset: 0x001CB3E6
	public void method_6(bool force = false)
	{
		if (!this.Bool_1)
		{
			this.DateTime_0 = WeatherEventController.Instance.GameDateTime.Calculate();
		}
		this.method_2(this.DateTime_0);
		this.method_11(this.Gclass1908_1, force);
		this.method_10();
	}

	// Token: 0x06007FE0 RID: 32736 RVA: 0x004764F8 File Offset: 0x004746F8
	public void method_7(bool force = false)
	{
		if (force)
		{
			this.method_6(true);
		}
		else
		{
			this.DateTime_1 = EFTDateTimeClass.UtcNow;
		}
		MonoBehaviourSingleton<GameUI>.Instance.TimerPanel.SetEventTimerText(EEventState.SummonStart.Localized(EStringCase.None));
		MonoBehaviourSingleton<GameUI>.Instance.TimerPanel.ShowEventTimer(this.DateTime_1.AddSeconds((double)this.Int_0));
		Vector3[] positions = new Vector3[]
		{
			this.Vector3_0
		};
		this.HalloweenEventVisual_0.Initialize(positions);
		this.HalloweenEventVisual_0.StartEventVisual(this.Int_1, force);
	}

	// Token: 0x06007FE1 RID: 32737 RVA: 0x00476588 File Offset: 0x00474788
	public void method_8(EEventState state, bool force = false)
	{
		if (state != EEventState.SummonSuccess)
		{
			if (state == EEventState.SummonFailed)
			{
				this.method_11(this.Gclass1908_2, force);
				this.method_13();
			}
		}
		else
		{
			this.method_11(this.Gclass1908_0, force);
		}
		MonoBehaviourSingleton<GameUI>.Instance.TimerPanel.SetEventTimerText(state.Localized(EStringCase.None));
		MonoBehaviourSingleton<GameUI>.Instance.TimerPanel.ShowEventTimer(EFTDateTimeClass.UtcNow);
		this.HalloweenEventVisual_0.StopEventVisual(this.Int_1, force);
	}

	// Token: 0x06007FE2 RID: 32738 RVA: 0x001CD224 File Offset: 0x001CB424
	public void method_9()
	{
		if (this.EeventState_0 == EEventState.NotStarted)
		{
			return;
		}
		this.HalloweenEventVisual_0.StopEventVisual(this.Int_1, false);
		this.method_12();
		this.method_13();
	}

	// Token: 0x06007FE3 RID: 32739 RVA: 0x001CD24D File Offset: 0x001CB44D
	public void method_10()
	{
		MonoBehaviourSingleton<GameUI>.Instance.TimerPanel.ForceUpdateExfiltrationPointsVisitedStatus();
	}

	// Token: 0x06007FE4 RID: 32740 RVA: 0x00476600 File Offset: 0x00474800
	public void method_11(GClass1908 desiredWeather, bool force = false)
	{
		this.method_13();
		if (desiredWeather == null)
		{
			desiredWeather = this.Gclass1908_1;
		}
		WeatherEventController.Instance.SecToChange = (force ? 2f : ((float)this.Int_1));
		WeatherEventController.Instance.SetWeather(desiredWeather);
		WeatherEventController.Instance.Activate(true, 0, force);
	}

	// Token: 0x06007FE5 RID: 32741 RVA: 0x001CD25E File Offset: 0x001CB45E
	public void method_12()
	{
		WeatherEventController.Instance.SecToChange = (float)this.Int_1;
		WeatherEventController.Instance.SetWeather(this.Gclass1908_2);
		WeatherEventController.Instance.Activate(true, 0, false);
		this.method_13();
	}

	// Token: 0x06007FE6 RID: 32742 RVA: 0x001CD294 File Offset: 0x001CB494
	public void method_13()
	{
		WeatherEventController.Instance.EventActive = false;
		WeatherEventController.Instance.Activate(false, 0, false);
		WeatherEventController.Instance.currentPercantage = 0f;
		GClass4.Instance.CurrentTime.LockCurrentTime = false;
	}

	// Token: 0x06007FE7 RID: 32743 RVA: 0x001CD2CD File Offset: 0x001CB4CD
	public void DebugAllPlaces()
	{
		this.HalloweenEventVisual_0.DebugSpawnAllPlaces();
	}

	// Token: 0x06007FE8 RID: 32744 RVA: 0x001CD2DA File Offset: 0x001CB4DA
	public void Dispose()
	{
		this.CancellationTokenSource_0.Cancel();
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		Action action_2 = this.Action_1;
		if (action_2 != null)
		{
			action_2();
		}
		Action action_3 = this.Action_2;
		if (action_3 == null)
		{
			return;
		}
		action_3();
	}

	// Token: 0x06007FE9 RID: 32745 RVA: 0x001CD319 File Offset: 0x001CB519
	[CompilerGenerated]
	public bool method_14(ExfiltrationPoint ep)
	{
		return ep.Settings.Name.Equals(this.String_0);
	}

	// Token: 0x04006C0D RID: 27661
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0 = new CancellationTokenSource();

	// Token: 0x04006C0E RID: 27662
	[NonSerialized]
	public int Int_0 = 65;

	// Token: 0x04006C0F RID: 27663
	[NonSerialized]
	public int Int_1 = 5;

	// Token: 0x04006C10 RID: 27664
	[NonSerialized]
	public GClass1908 Gclass1908_0;

	// Token: 0x04006C11 RID: 27665
	[NonSerialized]
	public GClass1908 Gclass1908_1;

	// Token: 0x04006C12 RID: 27666
	[NonSerialized]
	public GClass1908 Gclass1908_2;

	// Token: 0x04006C13 RID: 27667
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04006C14 RID: 27668
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04006C15 RID: 27669
	[NonSerialized]
	public Action Action_1;

	// Token: 0x04006C16 RID: 27670
	[NonSerialized]
	public DateTime DateTime_0;

	// Token: 0x04006C17 RID: 27671
	[NonSerialized]
	public DateTime DateTime_1;

	// Token: 0x04006C18 RID: 27672
	[NonSerialized]
	public EEventState EeventState_0;

	// Token: 0x04006C19 RID: 27673
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04006C1A RID: 27674
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04006C1B RID: 27675
	[NonSerialized]
	public string String_0;

	// Token: 0x04006C1C RID: 27676
	[NonSerialized]
	public HalloweenEventVisual HalloweenEventVisual_0;

	// Token: 0x04006C1D RID: 27677
	[NonSerialized]
	public Action Action_2;

	// Token: 0x04006C1E RID: 27678
	[CompilerGenerated]
	private static Action action_3;
}
