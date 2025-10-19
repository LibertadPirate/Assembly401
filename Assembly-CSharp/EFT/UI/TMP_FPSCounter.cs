using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DBD RID: 7613
	public class TMP_FPSCounter : MonoBehaviour
	{
		// Token: 0x1700280A RID: 10250
		// (get) Token: 0x0600E948 RID: 59720 RVA: 0x00213C87 File Offset: 0x00211E87
		// (set) Token: 0x0600E949 RID: 59721 RVA: 0x00213C8F File Offset: 0x00211E8F
		public bool Active { get; set; }

		// Token: 0x0600E94A RID: 59722 RVA: 0x005B64B8 File Offset: 0x005B46B8
		public void Awake()
		{
			this.class2799_0 = new TMP_FPSCounter.Class2799[]
			{
				new TMP_FPSCounter.Class2799(this, new Func<IEnumerator>(this.method_0), 30f),
				new TMP_FPSCounter.Class2799(this, new Func<IEnumerator>(this.method_1), 100f),
				new TMP_FPSCounter.Class2799(this, new Func<IEnumerator>(this.method_2), 170f),
				new TMP_FPSCounter.Class2799(this, new Func<IEnumerator>(this.method_3), 170f)
			};
			if (!Singleton<GClass1357>.Instantiated)
			{
				Singleton<GClass1357>.Create(GClass1357.Create(LoggerMode.Add));
			}
			this.gclass1357_0 = Singleton<GClass1357>.Instance;
			this.iFPSMeasureStatistics_1 = this.gclass1357_0.FixedUpdatesBetweenUpdateMeasurer.MeasureStatistics;
			this.iFPSMeasureStatistics = this.gclass1357_0.SingleFixedUpdatesMeasurer.MeasureStatistics;
			this.iFPSMeasureStatistics_2 = this.gclass1357_0.UpdateMeasurer.MeasureStatistics;
			this.iFPSMeasureStatistics_5 = this.gclass1357_0.GameUpdateMeasurer.MeasureStatistics;
			this.iFPSMeasureStatistics_3 = this.gclass1357_0.RenderMeasurer.MeasureStatistics;
			this.iFPSMeasureStatistics_4 = this.gclass1357_0.GameFrameMeasurer.MeasureStatistics;
			this.gclass1354_0 = GClass1355.CreateAvgMeasurer("GPU", 200);
			this.gclass1354_1 = GClass1355.CreateAvgMeasurer("DISK", 200);
			this.gclass1354_2 = GClass1355.CreateAvgMeasurer("DISK", 200);
			this.gclass1354_3 = GClass1355.CreateAvgMeasurer("DISK", 200);
			this.gclass1354_4 = GClass1355.CreateAvgMeasurer("MEMORY", 200);
			this.gclass1354_5 = GClass1355.CreateAvgMeasurer("MEMORY", 200);
			this.iFPSMeasureStatistics_8 = this.gclass1354_0.MeasureStatistics;
			this.iFPSMeasureStatistics_9 = this.gclass1354_1.MeasureStatistics;
			this.iFPSMeasureStatistics_10 = this.gclass1354_2.MeasureStatistics;
			this.iFPSMeasureStatistics_11 = this.gclass1354_3.MeasureStatistics;
			this.iFPSMeasureStatistics_12 = this.gclass1354_4.MeasureStatistics;
			this.iFPSMeasureStatistics_13 = this.gclass1354_5.MeasureStatistics;
			this.iFPSMeasureStatistics_6 = this.gclass1357_0.UpdateCountMeasurer.MeasureStatistics;
			this.iFPSMeasureStatistics_7 = this.gclass1357_0.FixedUpdateCountMeasurer.MeasureStatistics;
		}

		// Token: 0x0600E94B RID: 59723 RVA: 0x005B66EC File Offset: 0x005B48EC
		public void Show(int level)
		{
			this.Active = true;
			base.gameObject.SetActive(true);
			TMP_FPSCounter.Class2799[] array = this.class2799_0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Stop();
			}
			level = Mathf.Clamp(level, 0, this.class2799_0.Length);
			if (level < 1)
			{
				return;
			}
			float num = 0f;
			for (int j = 0; j < level; j++)
			{
				this.class2799_0[j].Start();
				num = Mathf.Max(num, this.class2799_0[j].Width);
			}
			this._layoutElement.minWidth = num;
		}

		// Token: 0x0600E94C RID: 59724 RVA: 0x00213C98 File Offset: 0x00211E98
		public IEnumerator method_0()
		{
			TMP_FPSCounter.Class2801 @class = new TMP_FPSCounter.Class2801(0);
			@class.tmp_FPSCounter_0 = this;
			return @class;
		}

		// Token: 0x0600E94D RID: 59725 RVA: 0x00213CA7 File Offset: 0x00211EA7
		public IEnumerator method_1()
		{
			TMP_FPSCounter.Class2802 @class = new TMP_FPSCounter.Class2802(0);
			@class.tmp_FPSCounter_0 = this;
			return @class;
		}

		// Token: 0x0600E94E RID: 59726 RVA: 0x00213CB6 File Offset: 0x00211EB6
		public IEnumerator method_2()
		{
			TMP_FPSCounter.Class2800 @class = new TMP_FPSCounter.Class2800(0);
			@class.tmp_FPSCounter_0 = this;
			return @class;
		}

		// Token: 0x0600E94F RID: 59727 RVA: 0x00213CC5 File Offset: 0x00211EC5
		public IEnumerator method_3()
		{
			return new TMP_FPSCounter.Class2803(0);
		}

		// Token: 0x0600E950 RID: 59728 RVA: 0x005B6780 File Offset: 0x005B4980
		public void LateUpdate()
		{
			if (this.bool_1)
			{
				this.mutex_0.WaitOne();
				this.gclass1354_5.AddValue(Texture.desiredTextureMemory);
				this.gclass1354_1.Commit();
				this.gclass1354_2.Commit();
				this.gclass1354_3.Commit();
				this.gclass1354_4.Commit();
				this.gclass1354_5.Commit();
				this.gclass1354_0.Commit();
				this.float_1 += Time.deltaTime;
				if (this.float_1 > 2f)
				{
					this.bool_1 = false;
				}
				this.mutex_0.ReleaseMutex();
			}
			if (this.ShowGraphs && GraphManager.Graph != null)
			{
				Rect rectangle = new Rect(0f, 0f, 0.75f * (float)Screen.width, 0.2f * (float)Screen.height);
				GraphManager.Graph.Plot("frame", (float)Singleton<GClass1357>.Instance.GetCurrentFrameTime(), Color.green, false, Color.red, rectangle);
				return;
			}
		}

		// Token: 0x0600E951 RID: 59729 RVA: 0x005B6888 File Offset: 0x005B4A88
		public void GetPerformanceState(out double fpsMeasure, out double gameUpdate, out double renderMeasurer, out double frameMeasurer, out double diskIdleMeasurer, out double diskReadBytesMeasurer, out double diskWriteBytesMeasurer, out double localVRAMUsageMBytes, out double privateMemMBytes, out double desiredTextureMemoryMBytes, out double totalReservedMemory, out double gpuUtilization)
		{
			fpsMeasure = this.iFPSMeasureStatistics_6.LastValue;
			gameUpdate = this.iFPSMeasureStatistics_5.Average;
			renderMeasurer = this.iFPSMeasureStatistics_3.Average;
			frameMeasurer = this.iFPSMeasureStatistics_4.Average;
			diskIdleMeasurer = this.iFPSMeasureStatistics_9.Average;
			diskReadBytesMeasurer = this.iFPSMeasureStatistics_10.Average;
			diskWriteBytesMeasurer = this.iFPSMeasureStatistics_11.Average;
			privateMemMBytes = this.iFPSMeasureStatistics_12.Average / 1024.0 / 1024.0;
			gpuUtilization = this.iFPSMeasureStatistics_8.Average;
			if (CameraClass.Instance.Camera != null)
			{
				ulong num;
				ulong num2;
				ulong num3;
				CameraClass.Instance.GetVRamUsage(out num, out num2, out num3);
				localVRAMUsageMBytes = num3 / 1048576.0;
			}
			else
			{
				localVRAMUsageMBytes = 0.0;
			}
			if (!this.bool_1)
			{
				this.bool_1 = true;
			}
			this.float_1 = 0f;
			desiredTextureMemoryMBytes = this.iFPSMeasureStatistics_13.Average / 1024.0 / 1024.0;
			totalReservedMemory = (double)(Profiler.GetTotalReservedMemoryLong() / 1024L / 1024L);
		}

		// Token: 0x0600E952 RID: 59730 RVA: 0x00213CCD File Offset: 0x00211ECD
		public IEnumerator PerformanceTest(int overall, int every, string label = "label", Action onTestComplete = null)
		{
			TMP_FPSCounter.Class2804 @class = new TMP_FPSCounter.Class2804(0);
			@class.tmp_FPSCounter_0 = this;
			@class.overall = overall;
			@class.every = every;
			@class.label = label;
			@class.onTestComplete = onTestComplete;
			return @class;
		}

		// Token: 0x0600E953 RID: 59731 RVA: 0x00213CF9 File Offset: 0x00211EF9
		public void Hide()
		{
			this.Active = false;
			base.gameObject.SetActive(false);
		}

		// Token: 0x0400B0DB RID: 45275
		[SerializeField]
		private LayoutElement _layoutElement;

		// Token: 0x0400B0DC RID: 45276
		[SerializeField]
		private TextMeshProUGUI _fpsCounterLabel;

		// Token: 0x0400B0DD RID: 45277
		[SerializeField]
		private TextMeshProUGUI _fpsMaxCounterLabel;

		// Token: 0x0400B0DE RID: 45278
		[SerializeField]
		private TextMeshProUGUI _rttTimeCounterLabel;

		// Token: 0x0400B0DF RID: 45279
		[SerializeField]
		private TextMeshProUGUI _serverFixedUpdateCounterLabel;

		// Token: 0x0400B0E0 RID: 45280
		[SerializeField]
		private TextMeshProUGUI _serverTimeDiffCounterLabel;

		// Token: 0x0400B0E1 RID: 45281
		[SerializeField]
		private GameObject _extendedLabelsPanel;

		// Token: 0x0400B0E2 RID: 45282
		[SerializeField]
		private TextMeshProUGUI _averageFpsLabel;

		// Token: 0x0400B0E3 RID: 45283
		[SerializeField]
		private TextMeshProUGUI _fixedUpdateFpsLabel;

		// Token: 0x0400B0E4 RID: 45284
		[SerializeField]
		private TextMeshProUGUI _averageFixedUpdateFpsLabel;

		// Token: 0x0400B0E5 RID: 45285
		[SerializeField]
		private TextMeshProUGUI _singleFixedUpdateFpsLabel;

		// Token: 0x0400B0E6 RID: 45286
		[SerializeField]
		private TextMeshProUGUI _fixedUpdateBetweenUpdatesLabel;

		// Token: 0x0400B0E7 RID: 45287
		[SerializeField]
		private TextMeshProUGUI _updateMeasurerLabel;

		// Token: 0x0400B0E8 RID: 45288
		[SerializeField]
		private TextMeshProUGUI _gameUpdateLabel;

		// Token: 0x0400B0E9 RID: 45289
		[SerializeField]
		private TextMeshProUGUI _renderMsLabel;

		// Token: 0x0400B0EA RID: 45290
		[SerializeField]
		private TextMeshProUGUI _frameMsLabel;

		// Token: 0x0400B0EB RID: 45291
		[SerializeField]
		private TextMeshProUGUI _distantShadowObjectsLabel;

		// Token: 0x0400B0EC RID: 45292
		[SerializeField]
		private TextMeshProUGUI LocalVRamTotal;

		// Token: 0x0400B0ED RID: 45293
		[SerializeField]
		private TextMeshProUGUI LocalVRamUsage;

		// Token: 0x0400B0EE RID: 45294
		[SerializeField]
		private TextMeshProUGUI MaxLocalVRamUsage;

		// Token: 0x0400B0EF RID: 45295
		[SerializeField]
		private TextMeshProUGUI TotalLocalVRam;

		// Token: 0x0400B0F0 RID: 45296
		[SerializeField]
		private TextMeshProUGUI DiskUsage;

		// Token: 0x0400B0F1 RID: 45297
		[SerializeField]
		private TextMeshProUGUI DiskRead;

		// Token: 0x0400B0F2 RID: 45298
		[SerializeField]
		private TextMeshProUGUI DiskWrite;

		// Token: 0x0400B0F3 RID: 45299
		[SerializeField]
		private TextMeshProUGUI VirtualMemoryBytes;

		// Token: 0x0400B0F4 RID: 45300
		[SerializeField]
		private TextMeshProUGUI GpuUtilization;

		// Token: 0x0400B0F5 RID: 45301
		[SerializeField]
		private TextMeshProUGUI _networkRttLabel;

		// Token: 0x0400B0F6 RID: 45302
		[SerializeField]
		private TextMeshProUGUI _networkLossLabel;

		// Token: 0x0400B0F7 RID: 45303
		[SerializeField]
		private TextMeshProUGUI _bufferCountLabel;

		// Token: 0x0400B0F8 RID: 45304
		[SerializeField]
		private TextMeshProUGUI _cameraPositionLabel;

		// Token: 0x0400B0F9 RID: 45305
		[SerializeField]
		private TextMeshProUGUI _desiredTextureMemory;

		// Token: 0x0400B0FA RID: 45306
		[SerializeField]
		private TextMeshProUGUI _totalMemoryReserved;

		// Token: 0x0400B0FB RID: 45307
		[SerializeField]
		private GameObject _webSocketLabelsPanel;

		// Token: 0x0400B0FC RID: 45308
		[SerializeField]
		private TextMeshProUGUI _webSocketConnStatus;

		// Token: 0x0400B0FD RID: 45309
		[SerializeField]
		private TextMeshProUGUI _webSocketCloseStatusCode;

		// Token: 0x0400B0FE RID: 45310
		[SerializeField]
		private TextMeshProUGUI _webSocketConnIsAlive;

		// Token: 0x0400B0FF RID: 45311
		[SerializeField]
		private TextMeshProUGUI _webSocketRequestsInProgressCount;

		// Token: 0x0400B100 RID: 45312
		private const int int_0 = 4;

		// Token: 0x0400B101 RID: 45313
		private const int int_1 = 1;

		// Token: 0x0400B102 RID: 45314
		private const float float_0 = 0.1f;

		// Token: 0x0400B103 RID: 45315
		private const string string_0 = "(inf)";

		// Token: 0x0400B104 RID: 45316
		private const string string_1 = "0.00";

		// Token: 0x0400B105 RID: 45317
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400B106 RID: 45318
		public bool ShowGraphs;

		// Token: 0x0400B107 RID: 45319
		private readonly List<double> list_0 = new List<double>();

		// Token: 0x0400B108 RID: 45320
		private GClass1357 gclass1357_0;

		// Token: 0x0400B109 RID: 45321
		private IFPSMeasureStatistics iFPSMeasureStatistics;

		// Token: 0x0400B10A RID: 45322
		private IFPSMeasureStatistics iFPSMeasureStatistics_1;

		// Token: 0x0400B10B RID: 45323
		private IFPSMeasureStatistics iFPSMeasureStatistics_2;

		// Token: 0x0400B10C RID: 45324
		private IFPSMeasureStatistics iFPSMeasureStatistics_3;

		// Token: 0x0400B10D RID: 45325
		private IFPSMeasureStatistics iFPSMeasureStatistics_4;

		// Token: 0x0400B10E RID: 45326
		private IFPSMeasureStatistics iFPSMeasureStatistics_5;

		// Token: 0x0400B10F RID: 45327
		private IFPSMeasureStatistics iFPSMeasureStatistics_6;

		// Token: 0x0400B110 RID: 45328
		private IFPSMeasureStatistics iFPSMeasureStatistics_7;

		// Token: 0x0400B111 RID: 45329
		private IFPSMeasureStatistics iFPSMeasureStatistics_8;

		// Token: 0x0400B112 RID: 45330
		private IFPSMeasureStatistics iFPSMeasureStatistics_9;

		// Token: 0x0400B113 RID: 45331
		private IFPSMeasureStatistics iFPSMeasureStatistics_10;

		// Token: 0x0400B114 RID: 45332
		private IFPSMeasureStatistics iFPSMeasureStatistics_11;

		// Token: 0x0400B115 RID: 45333
		private IFPSMeasureStatistics iFPSMeasureStatistics_12;

		// Token: 0x0400B116 RID: 45334
		private IFPSMeasureStatistics iFPSMeasureStatistics_13;

		// Token: 0x0400B117 RID: 45335
		private bool bool_1;

		// Token: 0x0400B118 RID: 45336
		private float float_1;

		// Token: 0x0400B119 RID: 45337
		private const float float_2 = 2f;

		// Token: 0x0400B11A RID: 45338
		private GClass1354 gclass1354_0;

		// Token: 0x0400B11B RID: 45339
		private GClass1354 gclass1354_1;

		// Token: 0x0400B11C RID: 45340
		private GClass1354 gclass1354_2;

		// Token: 0x0400B11D RID: 45341
		private GClass1354 gclass1354_3;

		// Token: 0x0400B11E RID: 45342
		private GClass1354 gclass1354_4;

		// Token: 0x0400B11F RID: 45343
		private GClass1354 gclass1354_5;

		// Token: 0x0400B120 RID: 45344
		private Mutex mutex_0 = new Mutex();

		// Token: 0x0400B121 RID: 45345
		private TMP_FPSCounter.Class2799[] class2799_0;

		// Token: 0x02003411 RID: 13329
		public class Class2799
		{
			// Token: 0x06014A85 RID: 84613 RVA: 0x00258423 File Offset: 0x00256623
			public Class2799(MonoBehaviour parent, Func<IEnumerator> routineGenerator, float width)
			{
				this.MonoBehaviour_0 = parent;
				this.Func_0 = routineGenerator;
				this.Width = width;
			}

			// Token: 0x06014A86 RID: 84614 RVA: 0x00258440 File Offset: 0x00256640
			public void Start()
			{
				this.Stop();
				this.Coroutine_0 = this.MonoBehaviour_0.StartCoroutine(this.Func_0());
			}

			// Token: 0x06014A87 RID: 84615 RVA: 0x00258464 File Offset: 0x00256664
			public void Stop()
			{
				if (this.Coroutine_0 != null)
				{
					this.MonoBehaviour_0.StopCoroutine(this.Coroutine_0);
					this.Coroutine_0 = null;
				}
			}

			// Token: 0x0401155A RID: 71002
			public readonly float Width;

			// Token: 0x0401155B RID: 71003
			[NonSerialized]
			public MonoBehaviour MonoBehaviour_0;

			// Token: 0x0401155C RID: 71004
			[NonSerialized]
			public Func<IEnumerator> Func_0;

			// Token: 0x0401155D RID: 71005
			[NonSerialized]
			public Coroutine Coroutine_0;
		}
	}
}
