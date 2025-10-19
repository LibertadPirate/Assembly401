using System;
using System.Diagnostics;
using System.Threading;
using Comfort.Common;
using UnityEngine;

namespace UnityDiagnostics
{
	// Token: 0x02000CF4 RID: 3316
	public class CPULagSimulator : MonoBehaviour
	{
		// Token: 0x060066E5 RID: 26341 RVA: 0x001BCD2B File Offset: 0x001BAF2B
		public void Awake()
		{
			this.guistyle_0 = new GUIStyle
			{
				fontStyle = FontStyle.Bold,
				fontSize = 14,
				normal = new GUIStyleState
				{
					textColor = Color.yellow
				}
			};
		}

		// Token: 0x060066E6 RID: 26342 RVA: 0x004262B0 File Offset: 0x004244B0
		public void Start()
		{
			if (!Singleton<GClass1357>.Instantiated)
			{
				BackendConfigAbstractClass.LoadApplicationConfig(new ApplicationConfigClass());
				Singleton<GClass1357>.Create(GClass1357.Create(LoggerMode.Add));
			}
			this.FixedUpdateLagSimulator.TimeMesurer = Singleton<GClass1357>.Instance.SingleFixedUpdatesMeasurer;
			this.UpdateLagSimulator.TimeMesurer = Singleton<GClass1357>.Instance.UpdateMeasurer;
		}

		// Token: 0x060066E7 RID: 26343 RVA: 0x001BCD5D File Offset: 0x001BAF5D
		public void Update()
		{
			this.UpdateLagSimulator.CheckToggleInput();
			this.FixedUpdateLagSimulator.CheckToggleInput();
			this.UpdateLagSimulator.MakeLag();
		}

		// Token: 0x060066E8 RID: 26344 RVA: 0x001BCD80 File Offset: 0x001BAF80
		public void FixedUpdate()
		{
			this.FixedUpdateLagSimulator.MakeLag();
		}

		// Token: 0x060066E9 RID: 26345 RVA: 0x00426304 File Offset: 0x00424504
		public void OnGUI()
		{
			Rect rect = new Rect((float)(Screen.width - 150), 300f, 140f, 32f);
			Rect position = rect;
			position.height += 4f;
			Color color = GUI.color;
			GUI.color = new Color(0.5f, 0.5f, 0.5f, 0.7f);
			GUI.Box(position, "");
			GUI.color = Color.white;
			int num = 16;
			rect.yMin += 2f;
			rect.xMin += 2f;
			this.method_1(string.Format("Update lag: {0}", this.UpdateLagSimulator.Enabled ? this.UpdateLagSimulator.LastLag.ToString() : this.UpdateLagSimulator.ToggleGameKey.ToString()), Color.white, rect);
			rect.yMin += (float)num;
			rect.yMax += (float)num;
			this.method_1(string.Format("FixedUpd lag: {0}", this.FixedUpdateLagSimulator.Enabled ? this.FixedUpdateLagSimulator.LastLag.ToString() : this.FixedUpdateLagSimulator.ToggleGameKey.ToString()), Color.white, rect);
			rect.yMin += (float)num;
			rect.yMax += (float)num;
			GUI.color = color;
		}

		// Token: 0x060066EA RID: 26346 RVA: 0x001BCD8D File Offset: 0x001BAF8D
		public bool method_0()
		{
			return this.UpdateLagSimulator.Enabled || this.FixedUpdateLagSimulator.Enabled;
		}

		// Token: 0x060066EB RID: 26347 RVA: 0x001BCDA9 File Offset: 0x001BAFA9
		public void method_1(string info, Color color, Rect rect)
		{
			this.guistyle_0.normal.textColor = color;
			GUI.Label(rect, info, this.guistyle_0);
		}

		// Token: 0x060066EC RID: 26348 RVA: 0x001BCDC9 File Offset: 0x001BAFC9
		public static CPULagSimulator Add()
		{
			return GClass852.Add<CPULagSimulator>(true);
		}

		// Token: 0x060066ED RID: 26349 RVA: 0x001BCDD1 File Offset: 0x001BAFD1
		public static void Remove()
		{
			GClass852.Remove<CPULagSimulator>();
		}

		// Token: 0x04005A51 RID: 23121
		private GUIStyle guistyle_0;

		// Token: 0x04005A52 RID: 23122
		public CPULagSimulator.LagSimulator FixedUpdateLagSimulator = new CPULagSimulator.LagSimulator
		{
			ToggleGameKey = KeyCode.Keypad2
		};

		// Token: 0x04005A53 RID: 23123
		public CPULagSimulator.LagSimulator UpdateLagSimulator = new CPULagSimulator.LagSimulator
		{
			ToggleGameKey = KeyCode.Keypad1
		};

		// Token: 0x02002773 RID: 10099
		public enum ELoadType
		{
			// Token: 0x0400E4DD RID: 58589
			Calculation,
			// Token: 0x0400E4DE RID: 58590
			ThreadSleep
		}

		// Token: 0x02002774 RID: 10100
		[Serializable]
		public class LagSimulator
		{
			// Token: 0x17002E61 RID: 11873
			// (get) Token: 0x06011C85 RID: 72837 RVA: 0x00239121 File Offset: 0x00237321
			// (set) Token: 0x06011C86 RID: 72838 RVA: 0x00239129 File Offset: 0x00237329
			public int LastLag { get; set; }

			// Token: 0x06011C87 RID: 72839 RVA: 0x00672FB8 File Offset: 0x006711B8
			public void MakeLag()
			{
				if (this.method_1())
				{
					int num = UnityEngine.Random.Range(-this.LagDispersion, this.LagDispersion);
					this.LastLag = Mathf.Clamp(this.ConstantLagMS + num, 0, 5000);
					this.LastLag = Math.Max(0, this.LastLag - (int)this.TimeMesurer.CurrentMilliseconds);
					if (this.LoadType == CPULagSimulator.ELoadType.Calculation)
					{
						this.method_0((long)this.LastLag);
					}
					else
					{
						Thread.Sleep(this.LastLag);
					}
					this.LastLagFrame = Time.frameCount;
				}
			}

			// Token: 0x06011C88 RID: 72840 RVA: 0x00673048 File Offset: 0x00671248
			public void method_0(long ms)
			{
				Quaternion rotation = UnityEngine.Random.rotationUniform;
				this.Stopwatch.Restart();
				while (this.Stopwatch.ElapsedMilliseconds < ms)
				{
					rotation = Quaternion.Inverse(rotation);
				}
				this.Stopwatch.Stop();
			}

			// Token: 0x06011C89 RID: 72841 RVA: 0x00239132 File Offset: 0x00237332
			public bool method_1()
			{
				return this.Enabled && Time.frameCount > this.LastLagFrame + this.FramesBetweenSpikes;
			}

			// Token: 0x06011C8A RID: 72842 RVA: 0x00239152 File Offset: 0x00237352
			public void CheckToggleInput()
			{
				if (Input.GetKeyUp(this.ToggleGameKey))
				{
					this.Enabled = !this.Enabled;
				}
			}

			// Token: 0x0400E4DF RID: 58591
			public const int MIN_LAG = 0;

			// Token: 0x0400E4E0 RID: 58592
			public const int MAX_LAG = 5000;

			// Token: 0x0400E4E1 RID: 58593
			[NonSerialized]
			public Stopwatch Stopwatch = new Stopwatch();

			// Token: 0x0400E4E2 RID: 58594
			public bool Enabled;

			// Token: 0x0400E4E3 RID: 58595
			public GClass1361 TimeMesurer;

			// Token: 0x0400E4E4 RID: 58596
			public KeyCode ToggleGameKey;

			// Token: 0x0400E4E5 RID: 58597
			[Range(0f, 5000f)]
			public int FramesBetweenSpikes;

			// Token: 0x0400E4E6 RID: 58598
			[Range(0f, 5000f)]
			public int LagDispersion;

			// Token: 0x0400E4E7 RID: 58599
			[Range(0f, 5000f)]
			public int ConstantLagMS;

			// Token: 0x0400E4E9 RID: 58601
			public CPULagSimulator.ELoadType LoadType;

			// Token: 0x0400E4EA RID: 58602
			[NonSerialized]
			public int LastLagFrame;
		}
	}
}
