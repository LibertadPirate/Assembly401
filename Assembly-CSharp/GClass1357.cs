using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using CustomPlayerLoopSystem;
using EFT;
using NLog;
using UnityEngine;

// Token: 0x02000CF7 RID: 3319
public class GClass1357 : IDisposable
{
	// Token: 0x14000128 RID: 296
	// (add) Token: 0x06006711 RID: 26385 RVA: 0x00426844 File Offset: 0x00424A44
	// (remove) Token: 0x06006712 RID: 26386 RVA: 0x0042687C File Offset: 0x00424A7C
	public event Action<double> OnFrameLengthReceived
	{
		[CompilerGenerated]
		add
		{
			Action<double> action = this.action_0;
			Action<double> action2;
			do
			{
				action2 = action;
				Action<double> value2 = (Action<double>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<double>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<double> action = this.action_0;
			Action<double> action2;
			do
			{
				action2 = action;
				Action<double> value2 = (Action<double>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<double>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06006713 RID: 26387 RVA: 0x004268B4 File Offset: 0x00424AB4
	public static GClass1357 Create(LoggerMode loggerMode)
	{
		GClass1357 gclass = new GClass1357();
		gclass.method_7();
		StartOfFrame.OnUpdate += gclass.method_0;
		EndOfFrame.OnUpdate += gclass.method_1;
		StartOfFixedUpdate.OnUpdate += gclass.method_2;
		EndOfFixedUpdate.OnUpdate += gclass.method_3;
		StartOfUpdate.OnUpdate += gclass.method_4;
		EndOfUpdate.OnUpdate += gclass.method_5;
		StartOfPostLateUpdate.OnUpdate += gclass.method_6;
		gclass.Float_1 = BackendConfigAbstractClass.Config.Log.UpdateMetricsInterval;
		gclass.Gclass714_0 = new GClass1357.GClass714(loggerMode, BackendConfigAbstractClass.Config.Log.FrameMeasurerLoggerConfig);
		return gclass;
	}

	// Token: 0x06006714 RID: 26388 RVA: 0x00426974 File Offset: 0x00424B74
	public void Dispose()
	{
		if (this.Gclass714_0 != null)
		{
			this.Gclass714_0.Dispose();
		}
		this.Ginterface170_0 = null;
		StartOfFrame.OnUpdate -= this.method_0;
		EndOfFrame.OnUpdate -= this.method_1;
		StartOfFixedUpdate.OnUpdate -= this.method_2;
		EndOfFixedUpdate.OnUpdate -= this.method_3;
		StartOfUpdate.OnUpdate -= this.method_4;
		EndOfUpdate.OnUpdate -= this.method_5;
		StartOfPostLateUpdate.OnUpdate -= this.method_6;
	}

	// Token: 0x06006715 RID: 26389 RVA: 0x00426A14 File Offset: 0x00424C14
	public void method_0()
	{
		this.GameFrameMeasurer.StopMeasure(false);
		double currentFrameTime = this.GetCurrentFrameTime();
		this.GameUpdateMeasurer.MeasureStatistics.AddMeasurement(new GStruct132
		{
			Value = currentFrameTime - this.RenderMeasurer.MeasureStatistics.LastValue
		});
		Action<double> action = this.action_0;
		if (action != null)
		{
			action(currentFrameTime);
		}
		this.FixedUpdateCountMeasurer.StartCounting();
		this.Gclass714_0.TrackUpdate(this);
		this.GameFrameMeasurer.StartMeasure();
	}

	// Token: 0x06006716 RID: 26390 RVA: 0x00426A9C File Offset: 0x00424C9C
	public void method_1()
	{
		this.FixedUpdatesBetweenUpdateMeasurer.MeasureStatistics.AddMeasurement(new GStruct132
		{
			Value = this.Double_0
		});
		this.Double_0 = 0.0;
		this.FixedUpdateCountMeasurer.StopCounting();
		this.RenderMeasurer.StopMeasure(false);
		this.Gclass714_0.TryToLogAvgStatistics(this);
		this.Gclass714_0.TryToLogAvgNetworkQuality(this.NetworkQuality);
		this.method_8();
	}

	// Token: 0x06006717 RID: 26391 RVA: 0x00426B18 File Offset: 0x00424D18
	public void method_2()
	{
		this.SingleFixedUpdatesMeasurer.StartMeasure();
		if (Singleton<GameWorld>.Instantiated)
		{
			ulong totalOutgoingBytes = Singleton<GameWorld>.Instance.TotalOutgoingBytes;
			this.PacketsOutgoingMeasurer.StopMeasure(totalOutgoingBytes);
			this.PacketsOutgoingMeasurer.StartMeasure(totalOutgoingBytes);
			ulong totalIngoingBytes = Singleton<GameWorld>.Instance.TotalIngoingBytes;
			this.PacketsIngoingMeasurer.StopMeasure(totalIngoingBytes);
			this.PacketsIngoingMeasurer.StartMeasure(totalIngoingBytes);
		}
	}

	// Token: 0x06006718 RID: 26392 RVA: 0x00426B88 File Offset: 0x00424D88
	public void method_3()
	{
		this.SingleFixedUpdatesMeasurer.StopMeasure(false);
		double lastValue = this.SingleFixedUpdatesMeasurer.MeasureStatistics.LastValue;
		this.Double_0 += lastValue;
		this.FixedUpdateCountMeasurer.Increment();
		this.NetworkQuality.Commit();
		this.Gclass714_0.TrackFixedUpdate(this);
	}

	// Token: 0x06006719 RID: 26393 RVA: 0x00426BE4 File Offset: 0x00424DE4
	public void method_4()
	{
		this.UpdateMeasurer.StartMeasure();
		if (Singleton<GameWorld>.Instantiated)
		{
			this.PacketsOutgoingMeasurer.StopMeasure(Singleton<GameWorld>.Instance.TotalOutgoingBytes);
			this.PacketsIngoingMeasurer.StopMeasure(Singleton<GameWorld>.Instance.TotalIngoingBytes);
		}
	}

	// Token: 0x0600671A RID: 26394 RVA: 0x001BCF19 File Offset: 0x001BB119
	public void method_5()
	{
		this.UpdateMeasurer.StopMeasure(false);
	}

	// Token: 0x0600671B RID: 26395 RVA: 0x00426C34 File Offset: 0x00424E34
	public void method_6()
	{
		if (Time.realtimeSinceStartup - this.Float_2 > 1f)
		{
			this.UpdateCountMeasurer.StopCounting();
			this.UpdateCountMeasurer.StartCounting();
			this.Float_2 = Time.realtimeSinceStartup;
		}
		this.UpdateCountMeasurer.Increment();
		this.RenderMeasurer.StartMeasure();
	}

	// Token: 0x17000E7C RID: 3708
	// (get) Token: 0x0600671C RID: 26396 RVA: 0x001BCF27 File Offset: 0x001BB127
	// (set) Token: 0x0600671D RID: 26397 RVA: 0x001BCF2F File Offset: 0x001BB12F
	public int PlayerRTT { get; set; }

	// Token: 0x17000E7D RID: 3709
	// (get) Token: 0x0600671E RID: 26398 RVA: 0x001BCF38 File Offset: 0x001BB138
	// (set) Token: 0x0600671F RID: 26399 RVA: 0x001BCF40 File Offset: 0x001BB140
	public int ServerFixedUpdateTime { get; set; }

	// Token: 0x17000E7E RID: 3710
	// (get) Token: 0x06006720 RID: 26400 RVA: 0x001BCF49 File Offset: 0x001BB149
	// (set) Token: 0x06006721 RID: 26401 RVA: 0x001BCF51 File Offset: 0x001BB151
	public int ServerTime { get; set; }

	// Token: 0x17000E7F RID: 3711
	// (get) Token: 0x06006722 RID: 26402 RVA: 0x001BCF5A File Offset: 0x001BB15A
	// (set) Token: 0x06006723 RID: 26403 RVA: 0x001BCF62 File Offset: 0x001BB162
	public GClass1361 FixedUpdatesBetweenUpdateMeasurer { get; set; }

	// Token: 0x17000E80 RID: 3712
	// (get) Token: 0x06006724 RID: 26404 RVA: 0x001BCF6B File Offset: 0x001BB16B
	// (set) Token: 0x06006725 RID: 26405 RVA: 0x001BCF73 File Offset: 0x001BB173
	public GClass1361 SingleFixedUpdatesMeasurer { get; set; }

	// Token: 0x17000E81 RID: 3713
	// (get) Token: 0x06006726 RID: 26406 RVA: 0x001BCF7C File Offset: 0x001BB17C
	// (set) Token: 0x06006727 RID: 26407 RVA: 0x001BCF84 File Offset: 0x001BB184
	public GClass1361 UpdateMeasurer { get; set; }

	// Token: 0x17000E82 RID: 3714
	// (get) Token: 0x06006728 RID: 26408 RVA: 0x001BCF8D File Offset: 0x001BB18D
	// (set) Token: 0x06006729 RID: 26409 RVA: 0x001BCF95 File Offset: 0x001BB195
	public GClass1361 GameUpdateMeasurer { get; set; }

	// Token: 0x17000E83 RID: 3715
	// (get) Token: 0x0600672A RID: 26410 RVA: 0x001BCF9E File Offset: 0x001BB19E
	// (set) Token: 0x0600672B RID: 26411 RVA: 0x001BCFA6 File Offset: 0x001BB1A6
	public GClass1361 RenderMeasurer { get; set; }

	// Token: 0x17000E84 RID: 3716
	// (get) Token: 0x0600672C RID: 26412 RVA: 0x001BCFAF File Offset: 0x001BB1AF
	// (set) Token: 0x0600672D RID: 26413 RVA: 0x001BCFB7 File Offset: 0x001BB1B7
	public GClass1361 GameFrameMeasurer { get; set; }

	// Token: 0x17000E85 RID: 3717
	// (get) Token: 0x0600672E RID: 26414 RVA: 0x001BCFC0 File Offset: 0x001BB1C0
	// (set) Token: 0x0600672F RID: 26415 RVA: 0x001BCFC8 File Offset: 0x001BB1C8
	public GClass1362 NetOutgoingMeasurer { get; set; }

	// Token: 0x17000E86 RID: 3718
	// (get) Token: 0x06006730 RID: 26416 RVA: 0x001BCFD1 File Offset: 0x001BB1D1
	// (set) Token: 0x06006731 RID: 26417 RVA: 0x001BCFD9 File Offset: 0x001BB1D9
	public GClass1362 PacketsOutgoingMeasurer { get; set; }

	// Token: 0x17000E87 RID: 3719
	// (get) Token: 0x06006732 RID: 26418 RVA: 0x001BCFE2 File Offset: 0x001BB1E2
	// (set) Token: 0x06006733 RID: 26419 RVA: 0x001BCFEA File Offset: 0x001BB1EA
	public GClass1362 PacketsIngoingMeasurer { get; set; }

	// Token: 0x17000E88 RID: 3720
	// (get) Token: 0x06006734 RID: 26420 RVA: 0x001BCFF3 File Offset: 0x001BB1F3
	// (set) Token: 0x06006735 RID: 26421 RVA: 0x001BCFFB File Offset: 0x001BB1FB
	public GClass1359 UpdateCountMeasurer { get; set; }

	// Token: 0x17000E89 RID: 3721
	// (get) Token: 0x06006736 RID: 26422 RVA: 0x001BD004 File Offset: 0x001BB204
	// (set) Token: 0x06006737 RID: 26423 RVA: 0x001BD00C File Offset: 0x001BB20C
	public GClass1359 FixedUpdateCountMeasurer { get; set; }

	// Token: 0x17000E8A RID: 3722
	// (get) Token: 0x06006738 RID: 26424 RVA: 0x001BD015 File Offset: 0x001BB215
	public double CurrentFrameWithoutFixedUpdates
	{
		get
		{
			return this.GameFrameMeasurer.MeasureStatistics.LastValue - this.FixedUpdatesBetweenUpdateMeasurer.MeasureStatistics.LastValue;
		}
	}

	// Token: 0x0600673A RID: 26426 RVA: 0x00426C8C File Offset: 0x00424E8C
	public void method_7()
	{
		int framesCountForAvgForTimeMeasurers = BackendConfigAbstractClass.Config.Log.FramesCountForAvgForTimeMeasurers;
		int framesCountForAvgForIncrementMeasurers = BackendConfigAbstractClass.Config.Log.FramesCountForAvgForIncrementMeasurers;
		this.FixedUpdatesBetweenUpdateMeasurer = GClass1355.CreateMeasureTimer(GClass1357.FIXED_UPDATE, framesCountForAvgForTimeMeasurers);
		this.SingleFixedUpdatesMeasurer = GClass1355.CreateMeasureTimer(GClass1357.SINGLE_FIXED_UPDATE, framesCountForAvgForTimeMeasurers);
		this.UpdateMeasurer = GClass1355.CreateMeasureTimer(GClass1357.UPDATE, framesCountForAvgForTimeMeasurers);
		this.GameUpdateMeasurer = GClass1355.CreateMeasureTimer(GClass1357.GAME_UPDATE, framesCountForAvgForTimeMeasurers);
		this.RenderMeasurer = GClass1355.CreateMeasureTimer(GClass1357.RENDER, framesCountForAvgForTimeMeasurers);
		this.GameFrameMeasurer = GClass1355.CreateMeasureTimer(GClass1357.FRAME, framesCountForAvgForTimeMeasurers);
		this.UpdateCountMeasurer = GClass1355.CreateDiagnosticsCounter(GClass1357.UPDATE, framesCountForAvgForIncrementMeasurers);
		this.FixedUpdateCountMeasurer = GClass1355.CreateDiagnosticsCounter(GClass1357.FIXED_UPDATE, framesCountForAvgForIncrementMeasurers);
		this.NetOutgoingMeasurer = GClass1355.CreateValueChangeMeasurer(GClass1357.NET_OUTGOINIG, framesCountForAvgForTimeMeasurers);
		this.PacketsOutgoingMeasurer = GClass1355.CreateValueChangeMeasurer(GClass1357.PACKETS_OUTGOINIG, framesCountForAvgForTimeMeasurers);
		this.PacketsIngoingMeasurer = GClass1355.CreateValueChangeMeasurer(GClass1357.PACKETS_INGOINIG, framesCountForAvgForTimeMeasurers);
		this.NetworkQuality.CreateMeasurers();
	}

	// Token: 0x0600673B RID: 26427 RVA: 0x001BD04B File Offset: 0x001BB24B
	public double GetCurrentFrameTime()
	{
		return this.GameFrameMeasurer.MeasureStatistics.LastValue;
	}

	// Token: 0x0600673C RID: 26428 RVA: 0x00426D80 File Offset: 0x00424F80
	public void method_8()
	{
		if (this.Ginterface170_0 != null && this.Float_1 >= 0f && this.Float_0 + this.Float_1 <= Time.time)
		{
			this.Float_0 = Time.time;
			int num = (int)this.NetOutgoingMeasurer.MeasureStatistics.Average;
			int num2 = (int)this.NetworkQuality.PacketsQueueCount.MeasureStatistics.Average;
			this.Ginterface170_0.UpdateMetric("NetOut", num);
			this.Ginterface170_0.UpdateMetric("PacketsQueue", num2);
			return;
		}
	}

	// Token: 0x0600673D RID: 26429 RVA: 0x001BD05D File Offset: 0x001BB25D
	public void SetMetricsHandler(GInterface170 metrics)
	{
		this.Ginterface170_0 = metrics;
	}

	// Token: 0x04005A64 RID: 23140
	public static readonly string FIXED_UPDATE = "FrameMeasurer_FixedUpdate";

	// Token: 0x04005A65 RID: 23141
	public static readonly string SINGLE_FIXED_UPDATE = "FrameMeasurer_SingleFixedUpdate";

	// Token: 0x04005A66 RID: 23142
	public static readonly string UPDATE = "FrameMeasurer_Update";

	// Token: 0x04005A67 RID: 23143
	public static readonly string GAME_UPDATE = "FrameMeasurer_GameUpdate";

	// Token: 0x04005A68 RID: 23144
	public static readonly string RENDER = "FrameMeasurer_Render";

	// Token: 0x04005A69 RID: 23145
	public static readonly string FRAME = "FrameMeasurer_Frame";

	// Token: 0x04005A6A RID: 23146
	public static readonly string NET_OUTGOINIG = "FrameMeasurer_NetOutgoing";

	// Token: 0x04005A6B RID: 23147
	public static readonly string PACKETS_OUTGOINIG = "FrameMeasurer_PacketsOutgoing";

	// Token: 0x04005A6C RID: 23148
	public static readonly string PACKETS_INGOINIG = "FrameMeasurer_PacketsIngoing";

	// Token: 0x04005A6D RID: 23149
	[CompilerGenerated]
	private Action<double> action_0;

	// Token: 0x04005A6E RID: 23150
	[NonSerialized]
	public double Double_0;

	// Token: 0x04005A6F RID: 23151
	[NonSerialized]
	public float Float_0;

	// Token: 0x04005A70 RID: 23152
	[NonSerialized]
	public float Float_1;

	// Token: 0x04005A71 RID: 23153
	[NonSerialized]
	public float Float_2;

	// Token: 0x04005A72 RID: 23154
	[NonSerialized]
	public GInterface170 Ginterface170_0;

	// Token: 0x04005A73 RID: 23155
	[NonSerialized]
	public GClass1357.GClass714 Gclass714_0;

	// Token: 0x04005A74 RID: 23156
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04005A75 RID: 23157
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x04005A76 RID: 23158
	[CompilerGenerated]
	[NonSerialized]
	public int Int_2;

	// Token: 0x04005A77 RID: 23159
	[CompilerGenerated]
	[NonSerialized]
	public GClass1361 Gclass1361_0;

	// Token: 0x04005A78 RID: 23160
	[CompilerGenerated]
	[NonSerialized]
	public GClass1361 Gclass1361_1;

	// Token: 0x04005A79 RID: 23161
	[CompilerGenerated]
	[NonSerialized]
	public GClass1361 Gclass1361_2;

	// Token: 0x04005A7A RID: 23162
	[CompilerGenerated]
	[NonSerialized]
	public GClass1361 Gclass1361_3;

	// Token: 0x04005A7B RID: 23163
	[CompilerGenerated]
	[NonSerialized]
	public GClass1361 Gclass1361_4;

	// Token: 0x04005A7C RID: 23164
	[CompilerGenerated]
	[NonSerialized]
	public GClass1361 Gclass1361_5;

	// Token: 0x04005A7D RID: 23165
	[CompilerGenerated]
	[NonSerialized]
	public GClass1362 Gclass1362_0;

	// Token: 0x04005A7E RID: 23166
	[CompilerGenerated]
	[NonSerialized]
	public GClass1362 Gclass1362_1;

	// Token: 0x04005A7F RID: 23167
	[CompilerGenerated]
	[NonSerialized]
	public GClass1362 Gclass1362_2;

	// Token: 0x04005A80 RID: 23168
	[CompilerGenerated]
	[NonSerialized]
	public GClass1359 Gclass1359_0;

	// Token: 0x04005A81 RID: 23169
	[CompilerGenerated]
	[NonSerialized]
	public GClass1359 Gclass1359_1;

	// Token: 0x04005A82 RID: 23170
	public readonly GClass1356 NetworkQuality = new GClass1356();

	// Token: 0x02002777 RID: 10103
	public class GClass714 : LoggerClass
	{
		// Token: 0x06011C90 RID: 72848 RVA: 0x00673088 File Offset: 0x00671288
		public GClass714(LoggerMode loggerMode, GClass1357.GClass714.GClass1358 config) : base("fps", loggerMode, false)
		{
			this.Gclass1358_0 = config;
			this.Gclass735_0 = new GClass735<double>(this, "TooHigh", "Frame", (double)this.Gclass1358_0.BadFrame);
			this.Gclass735_1 = new GClass735<double>(this, "TooHigh", "FixedUpdate", (double)this.Gclass1358_0.BadFixedUpdate);
			this.Gclass735_2 = new GClass735<double>(this, "TooHigh", "FrameWithoutFixedUpdates", (double)this.Gclass1358_0.BadFrameWithoutFixedUpdates);
		}

		// Token: 0x06011C91 RID: 72849 RVA: 0x002391B9 File Offset: 0x002373B9
		public void TrackFixedUpdate(GClass1357 frameMeasurer)
		{
			this.Gclass735_1.Check(frameMeasurer.SingleFixedUpdatesMeasurer.MeasureStatistics.LastValue);
		}

		// Token: 0x06011C92 RID: 72850 RVA: 0x002391D6 File Offset: 0x002373D6
		public void TrackUpdate(GClass1357 frameMeasurer)
		{
			this.Gclass735_0.Check(frameMeasurer.GetCurrentFrameTime());
			this.Gclass735_2.Check(frameMeasurer.CurrentFrameWithoutFixedUpdates);
		}

		// Token: 0x06011C93 RID: 72851 RVA: 0x002391FA File Offset: 0x002373FA
		public override void Dispose()
		{
			this.Gclass735_0.Dispose();
			this.Gclass735_1.Dispose();
			this.Gclass735_2.Dispose();
			base.Dispose();
		}

		// Token: 0x06011C94 RID: 72852 RVA: 0x00673110 File Offset: 0x00671310
		public void TryToLogAvgStatistics(GClass1357 frameMeasurer)
		{
			if (this.Gclass1358_0.AvgStatisticsLogInterval >= 0f && base.IsEnabled(LogLevel.Info) && this.Float_0 + this.Gclass1358_0.AvgStatisticsLogInterval <= Time.time)
			{
				this.Float_0 = Time.time;
				base.LogInfoFields(new object[]
				{
					"FrameMeasurer",
					"AvgStatistics",
					"Frame",
					frameMeasurer.GameFrameMeasurer.MeasureStatistics.Average.ToString("0.00"),
					"Fps",
					frameMeasurer.UpdateCountMeasurer.MeasureStatistics.Average.ToString("00.0"),
					"SingeFixedUpdate",
					frameMeasurer.SingleFixedUpdatesMeasurer.MeasureStatistics.Average.ToString("0.00"),
					"OverallFixedUpdates",
					frameMeasurer.FixedUpdatesBetweenUpdateMeasurer.MeasureStatistics.Average.ToString("0.00"),
					"FixedUpdatesPerFrame",
					frameMeasurer.FixedUpdateCountMeasurer.MeasureStatistics.Average.ToString("00.0"),
					"Update",
					frameMeasurer.UpdateMeasurer.MeasureStatistics.Average.ToString("0.00")
				});
				return;
			}
		}

		// Token: 0x06011C95 RID: 72853 RVA: 0x00673280 File Offset: 0x00671480
		public void TryToLogAvgNetworkQuality(GClass1356 networkQuality)
		{
			if (this.Gclass1358_0.NetworkQualityLogInterval >= 0f && base.IsEnabled(LogLevel.Info) && this.Float_1 + this.Gclass1358_0.NetworkQualityLogInterval <= Time.time)
			{
				this.Float_1 = Time.time;
				base.LogInfoFields(new object[]
				{
					"AvgNetworkQuality",
					networkQuality
				});
				return;
			}
		}

		// Token: 0x0400E4ED RID: 58605
		[NonSerialized]
		public GClass735<double> Gclass735_0;

		// Token: 0x0400E4EE RID: 58606
		[NonSerialized]
		public GClass735<double> Gclass735_1;

		// Token: 0x0400E4EF RID: 58607
		[NonSerialized]
		public GClass735<double> Gclass735_2;

		// Token: 0x0400E4F0 RID: 58608
		[NonSerialized]
		public GClass1357.GClass714.GClass1358 Gclass1358_0;

		// Token: 0x0400E4F1 RID: 58609
		[NonSerialized]
		public float Float_0;

		// Token: 0x0400E4F2 RID: 58610
		[NonSerialized]
		public float Float_1;

		// Token: 0x02003963 RID: 14691
		public class GClass1358
		{
			// Token: 0x0401274C RID: 75596
			public float AvgStatisticsLogInterval;

			// Token: 0x0401274D RID: 75597
			public float NetworkQualityLogInterval;

			// Token: 0x0401274E RID: 75598
			public float BadFrame;

			// Token: 0x0401274F RID: 75599
			public float BadFixedUpdate;

			// Token: 0x04012750 RID: 75600
			public float BadFrameWithoutFixedUpdates;
		}
	}
}
