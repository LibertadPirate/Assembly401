using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.MovingPlatforms;
using UnityEngine;

// Token: 0x02001CB3 RID: 7347
public class GClass3698 : ExfiltrationRequirement
{
	// Token: 0x0600E0A1 RID: 57505 RVA: 0x00597C88 File Offset: 0x00595E88
	public override void Start(ExfiltrationPoint point)
	{
		GClass3698.Class2657 @class = new GClass3698.Class2657();
		@class.point = point;
		@class.gclass3698_0 = this;
		MovingPlatform[] array = LocationScene.GetAllObjectsAndWhenISayAllIActuallyMeanIt<MovingPlatform>().ToArray<MovingPlatform>();
		this.Locomotive_0 = (array[int.Parse(this.Id)] as Locomotive);
		if (this.Locomotive_0 == null)
		{
			Debug.LogError("Platform " + this.Id + " isn't a locomotive.");
			return;
		}
		this.Action_0 = this.Locomotive_0.TravelState.Bind(new Action<Locomotive.ETravelState>(@class.method_0));
		@class.gameTimer = Singleton<AbstractGame>.Instance.GameTimer;
		if (@class.gameTimer.Status != GameTimerClass.EGameTimerStatus.Unknown)
		{
			@class.method_1(false);
			return;
		}
		@class.gameTimer.StartedEvent += @class.method_2;
	}

	// Token: 0x0600E0A2 RID: 57506 RVA: 0x0020D743 File Offset: 0x0020B943
	public override bool Met(Player player, ExfiltrationPoint point)
	{
		return this.Locomotive_0.TravelState.Value == Locomotive.ETravelState.Departing || this.Locomotive_0.TravelState.Value == Locomotive.ETravelState.OnRouteBack;
	}

	// Token: 0x0600E0A3 RID: 57507 RVA: 0x0020D76D File Offset: 0x0020B96D
	public override void OnDestroy()
	{
		Action action_ = this.Action_0;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600E0A4 RID: 57508 RVA: 0x0020D77F File Offset: 0x0020B97F
	public override string GetLocalizedTip(string profileId)
	{
		return ((this.Locomotive_0.TravelState.Value == Locomotive.ETravelState.Arrived) ? "EXFILTRATION_WAIT_DEPARTURE" : "EXFILTRATION_WAIT_ARRIVAL").Localized(null);
	}

	// Token: 0x0400A9C1 RID: 43457
	[NonSerialized]
	public Action Action_0;

	// Token: 0x0400A9C2 RID: 43458
	[NonSerialized]
	public Locomotive Locomotive_0;

	// Token: 0x0400A9C3 RID: 43459
	[NonSerialized]
	public const string String_0 = "EXFILTRATION_WAIT_ARRIVAL";

	// Token: 0x0400A9C4 RID: 43460
	[NonSerialized]
	public const string String_1 = "EXFILTRATION_WAIT_DEPARTURE";

	// Token: 0x02003338 RID: 13112
	[CompilerGenerated]
	public class Class2657
	{
		// Token: 0x06014760 RID: 83808 RVA: 0x006EED94 File Offset: 0x006ECF94
		public void method_0(Locomotive.ETravelState state)
		{
			if (state > Locomotive.ETravelState.OnRouteToDestination)
			{
				foreach (Player player in this.point.Entered)
				{
					this.point.Proceed(player, false);
				}
			}
			if (state == Locomotive.ETravelState.Arrived)
			{
				this.point.SetStatusLogged(EExfiltrationStatus.AwaitsManualActivation, "TrainRequirement-1");
				return;
			}
			if (state == Locomotive.ETravelState.Departing)
			{
				this.point.SetStatusLogged(EExfiltrationStatus.Countdown, "TrainRequirement-2");
			}
		}

		// Token: 0x06014761 RID: 83809 RVA: 0x006EEE1C File Offset: 0x006ED01C
		public void method_1(bool deferred = false)
		{
			float num = this.gameTimer.PastTimeSeconds();
			float num2 = (float)this.point.Settings.StartTime - num;
			DateTime utcNow = EFTDateTimeClass.UtcNow;
			DateTime dateTime = utcNow + TimeSpan.FromSeconds((double)num2);
			string text = deferred ? "Locomotive Init:" : "Locomotive Deferred Init:";
			ExfiltrationControllerClass.Instance.LogInfo("{0} DateTime current:{1} depart:{2} tMinus: {3} pastTime:{4} is deferred:{5}", new object[]
			{
				text,
				utcNow,
				dateTime,
				num2,
				num,
				deferred
			});
			this.gclass3698_0.Locomotive_0.SetBoardingTime((float)this.gclass3698_0.Count);
			this.gclass3698_0.Locomotive_0.Init(dateTime);
		}

		// Token: 0x06014762 RID: 83810 RVA: 0x00256421 File Offset: 0x00254621
		public void method_2()
		{
			this.gameTimer.StartedEvent -= this.method_2;
			this.method_1(true);
		}

		// Token: 0x040111EA RID: 70122
		public ExfiltrationPoint point;

		// Token: 0x040111EB RID: 70123
		public GameTimerClass gameTimer;

		// Token: 0x040111EC RID: 70124
		public GClass3698 gclass3698_0;
	}
}
