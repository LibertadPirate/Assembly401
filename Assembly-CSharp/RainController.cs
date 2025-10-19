using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Weather;
using UnityEngine;
using WaterSSR;

// Token: 0x0200091E RID: 2334
public class RainController : MonoBehaviour
{
	// Token: 0x17000B19 RID: 2841
	// (get) Token: 0x06004B8E RID: 19342 RVA: 0x001AA08A File Offset: 0x001A828A
	public static LoggerClass LoggerClass
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x17000B1A RID: 2842
	// (get) Token: 0x06004B8F RID: 19343 RVA: 0x003AE2FC File Offset: 0x003AC4FC
	public RainController.Class668 Class668_0
	{
		get
		{
			RainController.Class668 result;
			if ((result = this.class668_0) == null)
			{
				result = (this.class668_0 = new RainController.Class670(this));
			}
			return result;
		}
	}

	// Token: 0x17000B1B RID: 2843
	// (get) Token: 0x06004B90 RID: 19344 RVA: 0x001AA091 File Offset: 0x001A8291
	// (set) Token: 0x06004B91 RID: 19345 RVA: 0x001AA09E File Offset: 0x001A829E
	public float StormSideSpeed
	{
		get
		{
			return this._snowFlakes.StormSideSpeed;
		}
		set
		{
			this._snowFlakes.StormSideSpeed = value;
		}
	}

	// Token: 0x17000B1C RID: 2844
	// (get) Token: 0x06004B92 RID: 19346 RVA: 0x001AA0AC File Offset: 0x001A82AC
	// (set) Token: 0x06004B93 RID: 19347 RVA: 0x001AA0B3 File Offset: 0x001A82B3
	public static bool IsCameraUnderRain { get; set; }

	// Token: 0x17000B1D RID: 2845
	// (get) Token: 0x06004B94 RID: 19348 RVA: 0x001AA0BB File Offset: 0x001A82BB
	// (set) Token: 0x06004B95 RID: 19349 RVA: 0x001AA0C2 File Offset: 0x001A82C2
	public static float Intensity { get; set; }

	// Token: 0x17000B1E RID: 2846
	// (get) Token: 0x06004B96 RID: 19350 RVA: 0x001AA0CA File Offset: 0x001A82CA
	// (set) Token: 0x06004B97 RID: 19351 RVA: 0x001AA0D1 File Offset: 0x001A82D1
	public static float Opaqueness { get; set; }

	// Token: 0x17000B1F RID: 2847
	// (get) Token: 0x06004B98 RID: 19352 RVA: 0x001AA0D9 File Offset: 0x001A82D9
	// (set) Token: 0x06004B99 RID: 19353 RVA: 0x001AA0E0 File Offset: 0x001A82E0
	public static float Wetting { get; set; }

	// Token: 0x140000EF RID: 239
	// (add) Token: 0x06004B9A RID: 19354 RVA: 0x003AE324 File Offset: 0x003AC524
	// (remove) Token: 0x06004B9B RID: 19355 RVA: 0x003AE358 File Offset: 0x003AC558
	public static event Action<float> WettingChangedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = RainController.action_0;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref RainController.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = RainController.action_0;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref RainController.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000B20 RID: 2848
	// (get) Token: 0x06004B9C RID: 19356 RVA: 0x001AA0E8 File Offset: 0x001A82E8
	public static RainController.ERainIntensity IntensityType
	{
		get
		{
			if (RainController.Intensity > 0.7f)
			{
				return RainController.ERainIntensity.High;
			}
			if (RainController.Intensity > 0.2f)
			{
				return RainController.ERainIntensity.Med;
			}
			if (RainController.Intensity > 0.01f)
			{
				return RainController.ERainIntensity.Low;
			}
			return RainController.ERainIntensity.None;
		}
	}

	// Token: 0x17000B21 RID: 2849
	// (get) Token: 0x06004B9D RID: 19357 RVA: 0x001AA115 File Offset: 0x001A8315
	// (set) Token: 0x06004B9E RID: 19358 RVA: 0x001AA11C File Offset: 0x001A831C
	public static Vector3 FallingVectorV3 { get; set; }

	// Token: 0x06004B9F RID: 19359 RVA: 0x001AA124 File Offset: 0x001A8324
	public void Awake()
	{
		CameraClass.Instance.OnCameraChanged += this.method_0;
	}

	// Token: 0x06004BA0 RID: 19360 RVA: 0x001AA13C File Offset: 0x001A833C
	public void Update()
	{
		RainController.IsCameraUnderRain = this._depthPhotograper.CheckIfCameraUnderRain(this.transform_0);
		this.method_15();
	}

	// Token: 0x06004BA1 RID: 19361 RVA: 0x001AA15A File Offset: 0x001A835A
	public void OnDestroy()
	{
		this.Class668_0.vmethod_12();
		CameraClass.Instance.OnCameraChanged -= this.method_0;
	}

	// Token: 0x06004BA2 RID: 19362 RVA: 0x001AA17D File Offset: 0x001A837D
	public void method_0()
	{
		this.Class668_0.vmethod_8(CameraClass.Instance);
	}

	// Token: 0x06004BA3 RID: 19363 RVA: 0x001AA18F File Offset: 0x001A838F
	public void method_1()
	{
		this.Class668_0.vmethod_12();
	}

	// Token: 0x06004BA4 RID: 19364 RVA: 0x001AA19C File Offset: 0x001A839C
	public void method_2()
	{
		this.Class668_0.vmethod_0();
	}

	// Token: 0x06004BA5 RID: 19365 RVA: 0x001AA1A9 File Offset: 0x001A83A9
	public void method_3()
	{
		this.Class668_0.vmethod_1();
	}

	// Token: 0x06004BA6 RID: 19366 RVA: 0x001AA1B6 File Offset: 0x001A83B6
	public void method_4(Vector3 springSnowFactor)
	{
		this.Class668_0.vmethod_2(springSnowFactor);
	}

	// Token: 0x06004BA7 RID: 19367 RVA: 0x001AA1C4 File Offset: 0x001A83C4
	public void method_5()
	{
		this.Class668_0.vmethod_3();
	}

	// Token: 0x06004BA8 RID: 19368 RVA: 0x001AA1D1 File Offset: 0x001A83D1
	public void method_6()
	{
		this.Class668_0.vmethod_4();
	}

	// Token: 0x06004BA9 RID: 19369 RVA: 0x001AA1DE File Offset: 0x001A83DE
	public void method_7()
	{
		this.Class668_0.vmethod_5();
	}

	// Token: 0x06004BAA RID: 19370 RVA: 0x001AA1EB File Offset: 0x001A83EB
	public void method_8()
	{
		this.Class668_0.vmethod_6();
	}

	// Token: 0x06004BAB RID: 19371 RVA: 0x001AA1F8 File Offset: 0x001A83F8
	public void method_9()
	{
		this.Class668_0.vmethod_7();
	}

	// Token: 0x06004BAC RID: 19372 RVA: 0x001AA205 File Offset: 0x001A8405
	public void method_10(float wetting)
	{
		this.Class668_0.vmethod_11(wetting);
	}

	// Token: 0x06004BAD RID: 19373 RVA: 0x001AA213 File Offset: 0x001A8413
	public void method_11(float wetting, float fogginess, Vector2 mainWind, float t01)
	{
		this.Class668_0.vmethod_10(wetting, fogginess, mainWind, t01);
	}

	// Token: 0x06004BAE RID: 19374 RVA: 0x001AA225 File Offset: 0x001A8425
	public void method_12(bool debug)
	{
		this.Class668_0.vmethod_9(debug);
	}

	// Token: 0x06004BAF RID: 19375 RVA: 0x001AA233 File Offset: 0x001A8433
	public void method_13(float opaqueness)
	{
		this.Class668_0.vmethod_14(opaqueness);
	}

	// Token: 0x06004BB0 RID: 19376 RVA: 0x001AA241 File Offset: 0x001A8441
	public void method_14(in Vector3 rainDir, float rain, float laingWater, float cloudiness, float hour)
	{
		this.Class668_0.vmethod_15(rainDir, rain, laingWater, cloudiness, hour);
	}

	// Token: 0x06004BB1 RID: 19377 RVA: 0x001AA255 File Offset: 0x001A8455
	public static void smethod_0(RainCondensator rainCondensator)
	{
		if (!RainController.list_0.Contains(rainCondensator))
		{
			RainController.list_0.Add(rainCondensator);
		}
	}

	// Token: 0x06004BB2 RID: 19378 RVA: 0x001AA26F File Offset: 0x001A846F
	public static void smethod_1(RainCondensator rainCondensator)
	{
		if (RainController.list_0.Contains(rainCondensator))
		{
			RainController.list_0.Remove(rainCondensator);
		}
	}

	// Token: 0x06004BB3 RID: 19379 RVA: 0x003AE38C File Offset: 0x003AC58C
	public void method_15()
	{
		if (RainController.Intensity <= 0f)
		{
			return;
		}
		for (int i = 0; i < RainController.list_0.Count; i++)
		{
			RainController.list_0[i].UpdateValues();
		}
	}

	// Token: 0x04004267 RID: 16999
	[GAttribute6(0f, 1f, -1f)]
	public Vector2 PuddleWaterLevel = new Vector2(0f, 0.95f);

	// Token: 0x04004268 RID: 17000
	[SerializeField]
	private DepthPhotograper _depthPhotograper;

	// Token: 0x04004269 RID: 17001
	[SerializeField]
	private RainSplashController _rainSplashController;

	// Token: 0x0400426A RID: 17002
	[SerializeField]
	private RainFallDrops _rainFallDrops;

	// Token: 0x0400426B RID: 17003
	[SerializeField]
	private WetRenderer _wetRenderer;

	// Token: 0x0400426C RID: 17004
	[SerializeField]
	private RippleController _rippleController;

	// Token: 0x0400426D RID: 17005
	[SerializeField]
	private SnowFlakes _snowFlakes;

	// Token: 0x0400426E RID: 17006
	[SerializeField]
	private SnowWetRenderer _snowWetRenderer;

	// Token: 0x0400426F RID: 17007
	[SerializeField]
	private SnowRippleController _snowRippleController;

	// Token: 0x04004270 RID: 17008
	private RainController.Class668 class668_0;

	// Token: 0x04004271 RID: 17009
	[CompilerGenerated]
	private static bool bool_0;

	// Token: 0x04004272 RID: 17010
	[CompilerGenerated]
	private static float float_0;

	// Token: 0x04004273 RID: 17011
	[CompilerGenerated]
	private static float float_1;

	// Token: 0x04004274 RID: 17012
	[CompilerGenerated]
	private static float float_2;

	// Token: 0x04004275 RID: 17013
	[CompilerGenerated]
	private static Action<float> action_0;

	// Token: 0x04004276 RID: 17014
	[CompilerGenerated]
	private static Vector3 vector3_0;

	// Token: 0x04004277 RID: 17015
	private RainScreenDrops rainScreenDrops_0;

	// Token: 0x04004278 RID: 17016
	private ScreenWater screenWater_0;

	// Token: 0x04004279 RID: 17017
	private Transform transform_0;

	// Token: 0x0400427A RID: 17018
	private static readonly List<RainCondensator> list_0 = new List<RainCondensator>();

	// Token: 0x0400427B RID: 17019
	private static readonly int int_0 = Shader.PropertyToID("_WaterLevel");

	// Token: 0x0400427C RID: 17020
	private static readonly int int_1 = Shader.PropertyToID("_RainIntensity");

	// Token: 0x020025B8 RID: 9656
	public enum ERainIntensity
	{
		// Token: 0x0400DDDC RID: 56796
		None,
		// Token: 0x0400DDDD RID: 56797
		Low,
		// Token: 0x0400DDDE RID: 56798
		Med,
		// Token: 0x0400DDDF RID: 56799
		High
	}

	// Token: 0x020025B9 RID: 9657
	public enum ERainControllerStatus : byte
	{
		// Token: 0x0400DDE1 RID: 56801
		Summer,
		// Token: 0x0400DDE2 RID: 56802
		WinterStorm,
		// Token: 0x0400DDE3 RID: 56803
		WinterStormReconnect,
		// Token: 0x0400DDE4 RID: 56804
		Winter,
		// Token: 0x0400DDE5 RID: 56805
		Spring,
		// Token: 0x0400DDE6 RID: 56806
		SpringEarly,
		// Token: 0x0400DDE7 RID: 56807
		Autumn,
		// Token: 0x0400DDE8 RID: 56808
		AutumnLate
	}

	// Token: 0x020025BA RID: 9658
	public abstract class Class668 : IDisposable
	{
		// Token: 0x17002DC6 RID: 11718
		// (get) Token: 0x060117B5 RID: 71605 RVA: 0x00235B6E File Offset: 0x00233D6E
		// (set) Token: 0x060117B6 RID: 71606 RVA: 0x00235B76 File Offset: 0x00233D76
		public RainController RainController_0 { get; set; }

		// Token: 0x060117B7 RID: 71607 RVA: 0x00235B7F File Offset: 0x00233D7F
		public Class668(RainController controller, RainController.ERainControllerStatus status)
		{
			this.RainController_0 = controller;
			this.ERainControllerStatus_0 = status;
		}

		// Token: 0x17002DC7 RID: 11719
		// (get) Token: 0x060117B8 RID: 71608 RVA: 0x00235B95 File Offset: 0x00233D95
		public RainController.ERainControllerStatus ERainControllerStatus_0 { get; }

		// Token: 0x060117B9 RID: 71609 RVA: 0x00235B9D File Offset: 0x00233D9D
		public void Dispose()
		{
			if (this.RainController_0 != null && this.RainController_0.class668_0 == this)
			{
				this.RainController_0.class668_0 = null;
			}
			this.RainController_0 = null;
		}

		// Token: 0x060117BA RID: 71610 RVA: 0x00235BCE File Offset: 0x00233DCE
		public virtual void vmethod_0()
		{
			RainController.LoggerClass.LogError(string.Format("Invalid switch from Status:{0} to {1}", this.ERainControllerStatus_0, RainController.ERainControllerStatus.Summer), Array.Empty<object>());
		}

		// Token: 0x060117BB RID: 71611 RVA: 0x00235BFA File Offset: 0x00233DFA
		public virtual void vmethod_1()
		{
			RainController.LoggerClass.LogError(string.Format("Invalid switch from Status:{0} to {1}", this.ERainControllerStatus_0, RainController.ERainControllerStatus.Spring), Array.Empty<object>());
		}

		// Token: 0x060117BC RID: 71612 RVA: 0x00235C26 File Offset: 0x00233E26
		public virtual void vmethod_2(Vector3 springSnowFactor)
		{
			RainController.LoggerClass.LogError(string.Format("Invalid switch from Status:{0} to {1}", this.ERainControllerStatus_0, RainController.ERainControllerStatus.SpringEarly), Array.Empty<object>());
		}

		// Token: 0x060117BD RID: 71613 RVA: 0x00235C52 File Offset: 0x00233E52
		public virtual void vmethod_3()
		{
			RainController.LoggerClass.LogError(string.Format("Invalid switch from Status:{0} to {1}", this.ERainControllerStatus_0, RainController.ERainControllerStatus.Autumn), Array.Empty<object>());
		}

		// Token: 0x060117BE RID: 71614 RVA: 0x00235C7E File Offset: 0x00233E7E
		public virtual void vmethod_4()
		{
			RainController.LoggerClass.LogError(string.Format("Invalid switch from Status:{0} to {1}", this.ERainControllerStatus_0, RainController.ERainControllerStatus.AutumnLate), Array.Empty<object>());
		}

		// Token: 0x060117BF RID: 71615 RVA: 0x00235CAA File Offset: 0x00233EAA
		public virtual void vmethod_5()
		{
			RainController.LoggerClass.LogError(string.Format("Invalid switch from Status:{0} to {1}", this.ERainControllerStatus_0, RainController.ERainControllerStatus.Winter), Array.Empty<object>());
		}

		// Token: 0x060117C0 RID: 71616 RVA: 0x00235CD6 File Offset: 0x00233ED6
		public virtual void vmethod_6()
		{
			RainController.LoggerClass.LogError(string.Format("Invalid switch from Status:{0} to {1}", this.ERainControllerStatus_0, RainController.ERainControllerStatus.WinterStorm), Array.Empty<object>());
		}

		// Token: 0x060117C1 RID: 71617 RVA: 0x00235D02 File Offset: 0x00233F02
		public virtual void vmethod_7()
		{
			RainController.LoggerClass.LogError(string.Format("Invalid switch from Status:{0} to {1}", this.ERainControllerStatus_0, RainController.ERainControllerStatus.WinterStormReconnect), Array.Empty<object>());
		}

		// Token: 0x060117C2 RID: 71618 RVA: 0x00235D2E File Offset: 0x00233F2E
		public virtual void vmethod_8(CameraClass cameraManager)
		{
			this.RainController_0.transform_0 = cameraManager.Camera.transform;
			this.RainController_0._depthPhotograper.Render();
		}

		// Token: 0x060117C3 RID: 71619
		public abstract void vmethod_9(bool debug);

		// Token: 0x060117C4 RID: 71620
		public abstract void vmethod_10(float wetting, float fogginess, Vector2 mainWind, float t01);

		// Token: 0x060117C5 RID: 71621 RVA: 0x00235D56 File Offset: 0x00233F56
		public virtual void vmethod_11(float wetting)
		{
			RainController.Wetting = wetting;
			Action<float> action_ = RainController.action_0;
			if (action_ == null)
			{
				return;
			}
			action_(RainController.Wetting);
		}

		// Token: 0x060117C6 RID: 71622 RVA: 0x00235D72 File Offset: 0x00233F72
		public virtual void vmethod_12()
		{
			this.vmethod_13(0f);
			Shader.DisableKeyword("Rain");
		}

		// Token: 0x060117C7 RID: 71623 RVA: 0x00663E80 File Offset: 0x00662080
		public virtual void vmethod_13(float value)
		{
			RainController.Intensity = value;
			Shader.SetGlobalFloat(RainController.int_1, RainController.Intensity);
			if (Mathf.Abs(RainController.Intensity) < Mathf.Epsilon)
			{
				Shader.DisableKeyword("Rain");
			}
			else
			{
				Shader.EnableKeyword("Rain");
			}
			if (GlobalEventHandlerClass.Instance != null)
			{
				GlobalEventHandlerClass.CreateEvent<GClass3543>().Invoke(RainController.IntensityType);
			}
		}

		// Token: 0x060117C8 RID: 71624 RVA: 0x00235D89 File Offset: 0x00233F89
		public virtual void vmethod_14(float opaqueness)
		{
			RainController.Opaqueness = Mathf.Clamp01(opaqueness);
		}

		// Token: 0x060117C9 RID: 71625 RVA: 0x00663EE0 File Offset: 0x006620E0
		public virtual void vmethod_15(in Vector3 rainDir, float rain, float laingWater, float cloudness, float hour)
		{
			RainController.FallingVectorV3 = rainDir;
			Vector2 puddleWaterLevel = this.RainController_0.PuddleWaterLevel;
			Shader.SetGlobalFloat(RainController.int_0, Mathf.LerpUnclamped(puddleWaterLevel.x, puddleWaterLevel.y, laingWater));
			this.vmethod_13(rain);
		}

		// Token: 0x0400DDE9 RID: 56809
		[CompilerGenerated]
		[NonSerialized]
		public RainController RainController_0_1;

		// Token: 0x0400DDEA RID: 56810
		[CompilerGenerated]
		[NonSerialized]
		public RainController.ERainControllerStatus ErainControllerStatus_0;
	}

	// Token: 0x020025BB RID: 9659
	public abstract class Class669 : RainController.Class668
	{
		// Token: 0x060117CA RID: 71626 RVA: 0x00235D96 File Offset: 0x00233F96
		public Class669(RainController controller, RainController.ERainControllerStatus status) : base(controller, status)
		{
			base.RainController_0._rainFallDrops.Init();
			if (WeatherController.Instance != null)
			{
				RainController.Wetting = WeatherController.Instance.WeatherCurve.Rain;
			}
		}

		// Token: 0x060117CB RID: 71627 RVA: 0x00663F28 File Offset: 0x00662128
		public override void vmethod_8(CameraClass cameraManager)
		{
			base.vmethod_8(cameraManager);
			base.RainController_0.screenWater_0 = cameraManager.EffectsController.ScreenWater;
			base.RainController_0.rainScreenDrops_0 = cameraManager.EffectsController.RainScreenDrops;
			base.RainController_0.rainScreenDrops_0.Init();
		}

		// Token: 0x060117CC RID: 71628 RVA: 0x00235DD1 File Offset: 0x00233FD1
		public override void vmethod_9(bool debug)
		{
			base.RainController_0._wetRenderer.SetDebugRain(debug);
		}

		// Token: 0x060117CD RID: 71629 RVA: 0x00663F78 File Offset: 0x00662178
		public override void vmethod_13(float value)
		{
			base.vmethod_13(value);
			base.RainController_0._rippleController.Intensity = value;
			base.RainController_0._rainFallDrops.Intensity = value;
			base.RainController_0._rainSplashController.Intensity = value;
			if (base.RainController_0.rainScreenDrops_0 != null)
			{
				base.RainController_0.rainScreenDrops_0.SetIntensity(value);
			}
			if (base.RainController_0.screenWater_0 != null)
			{
				base.RainController_0.screenWater_0.SetIntensity(value);
			}
		}

		// Token: 0x060117CE RID: 71630 RVA: 0x00664008 File Offset: 0x00662208
		public override void vmethod_10(float wetting, float fogginess, Vector2 mainWind, float t01)
		{
			float deltaTime = Time.deltaTime;
			float num = (wetting > 0f) ? (wetting * deltaTime / 60f) : (-t01 * (1f + 0.1f * (1f - fogginess) + 0.3f * mainWind.magnitude) * deltaTime / 180f);
			wetting = Mathf.Clamp01(RainController.Wetting + num);
			base.RainController_0._wetRenderer.Intensity = wetting;
			this.vmethod_11(wetting);
		}

		// Token: 0x060117CF RID: 71631 RVA: 0x00664084 File Offset: 0x00662284
		public override void vmethod_12()
		{
			base.vmethod_12();
			if (base.RainController_0.rainScreenDrops_0 != null)
			{
				base.RainController_0.rainScreenDrops_0.enabled = false;
			}
			if (base.RainController_0.screenWater_0 != null)
			{
				base.RainController_0.screenWater_0.enabled = false;
			}
		}

		// Token: 0x060117D0 RID: 71632 RVA: 0x006640E0 File Offset: 0x006622E0
		public override void vmethod_15(in Vector3 rainDir, float rain, float laingWater, float cloudness, float hour)
		{
			base.vmethod_15(rainDir, rain, laingWater, cloudness, hour);
			cloudness = Mathf.InverseLerp(0f, 1f, cloudness);
			float b = Mathf.InverseLerp(0f, 12f, Mathf.Abs(hour - 12f));
			float num = Mathf.InverseLerp(12f, 0f, Mathf.Abs(hour - 12f));
			float num2 = Mathf.Max(cloudness, b);
			float minAmbientAdditionCoef = (rain + num2) / 2f * (num / 2f + 0.5f);
			base.RainController_0._rainFallDrops.MinAmbientAdditionCoef = minAmbientAdditionCoef;
		}
	}

	// Token: 0x020025BC RID: 9660
	public class Class670 : RainController.Class669
	{
		// Token: 0x060117D1 RID: 71633 RVA: 0x00235DE4 File Offset: 0x00233FE4
		public Class670(RainController controller) : base(controller, RainController.ERainControllerStatus.Summer)
		{
			WaterRendererv3.DisableSnowMask(true);
		}

		// Token: 0x060117D2 RID: 71634 RVA: 0x00235DF4 File Offset: 0x00233FF4
		public override void vmethod_0()
		{
			RainController.LoggerClass.LogTrace("StateSummer.SetupSummer", Array.Empty<object>());
		}

		// Token: 0x060117D3 RID: 71635 RVA: 0x00235E0A File Offset: 0x0023400A
		public override void vmethod_5()
		{
			RainController.LoggerClass.LogTrace("StateSummer.SetupWinter", Array.Empty<object>());
			base.RainController_0.class668_0 = new RainController.Class676(base.RainController_0);
			base.Dispose();
		}

		// Token: 0x060117D4 RID: 71636 RVA: 0x00235E3C File Offset: 0x0023403C
		public override void vmethod_6()
		{
			RainController.LoggerClass.LogTrace("StateSummer.SetupWinterStorm", Array.Empty<object>());
			base.RainController_0.class668_0 = new RainController.Class677(base.RainController_0);
			base.Dispose();
		}

		// Token: 0x060117D5 RID: 71637 RVA: 0x00235E6E File Offset: 0x0023406E
		public override void vmethod_7()
		{
			RainController.LoggerClass.LogTrace("StateSummer.SetupWinterStormReconnect", Array.Empty<object>());
			base.RainController_0.class668_0 = new RainController.Class678(base.RainController_0);
			base.Dispose();
		}

		// Token: 0x060117D6 RID: 71638 RVA: 0x00235EA0 File Offset: 0x002340A0
		public override void vmethod_2(Vector3 springSnowFactor)
		{
			RainController.LoggerClass.LogTrace("StateSummer.SetupSpringEarly", Array.Empty<object>());
			base.RainController_0.class668_0 = new RainController.Class671(base.RainController_0, springSnowFactor);
			base.Dispose();
		}

		// Token: 0x060117D7 RID: 71639 RVA: 0x00235ED3 File Offset: 0x002340D3
		public override void vmethod_1()
		{
			RainController.LoggerClass.LogTrace("StateSummer.SetupSpring", Array.Empty<object>());
			base.RainController_0.class668_0 = new RainController.Class672(base.RainController_0);
			base.Dispose();
		}

		// Token: 0x060117D8 RID: 71640 RVA: 0x00235F05 File Offset: 0x00234105
		public override void vmethod_3()
		{
			RainController.LoggerClass.LogTrace("StateSummer.SetupAutumn", Array.Empty<object>());
			base.RainController_0.class668_0 = new RainController.Class673(base.RainController_0);
			base.Dispose();
		}

		// Token: 0x060117D9 RID: 71641 RVA: 0x00235F37 File Offset: 0x00234137
		public override void vmethod_4()
		{
			RainController.LoggerClass.LogTrace("StateSummer.SetupAutumnLate", Array.Empty<object>());
			base.RainController_0.class668_0 = new RainController.Class674(base.RainController_0);
			base.Dispose();
		}
	}

	// Token: 0x020025BD RID: 9661
	public class Class671 : RainController.Class669
	{
		// Token: 0x060117DA RID: 71642 RVA: 0x0066417C File Offset: 0x0066237C
		public Class671(RainController controller, Vector3 springSnowFactor) : base(controller, RainController.ERainControllerStatus.SpringEarly)
		{
			WaterRendererv3.DisableSnowMask(false);
			base.RainController_0._snowWetRenderer.Wetting = 0.74f;
			base.RainController_0._snowWetRenderer.Opaqueness = 3.6f;
			base.RainController_0._snowWetRenderer.SpringSnowFactor = springSnowFactor;
			base.RainController_0._snowWetRenderer.WinterShow = false;
			base.RainController_0._snowWetRenderer.enabled = true;
			WetRenderer.WetOffMaskUsed = true;
			base.RainController_0._wetRenderer.enabled = true;
		}
	}

	// Token: 0x020025BE RID: 9662
	public class Class672 : RainController.Class669
	{
		// Token: 0x060117DB RID: 71643 RVA: 0x00235F69 File Offset: 0x00234169
		public Class672(RainController controller) : base(controller, RainController.ERainControllerStatus.Summer)
		{
			WaterRendererv3.DisableSnowMask(true);
		}
	}

	// Token: 0x020025BF RID: 9663
	public class Class673 : RainController.Class669
	{
		// Token: 0x060117DC RID: 71644 RVA: 0x00235F79 File Offset: 0x00234179
		public Class673(RainController controller) : base(controller, RainController.ERainControllerStatus.Autumn)
		{
			WaterRendererv3.DisableSnowMask(true);
		}
	}

	// Token: 0x020025C0 RID: 9664
	public class Class674 : RainController.Class669
	{
		// Token: 0x060117DD RID: 71645 RVA: 0x00235F89 File Offset: 0x00234189
		public Class674(RainController controller) : base(controller, RainController.ERainControllerStatus.AutumnLate)
		{
			WaterRendererv3.DisableSnowMask(true);
		}
	}

	// Token: 0x020025C1 RID: 9665
	public abstract class Class675 : RainController.Class668
	{
		// Token: 0x060117DE RID: 71646 RVA: 0x0066420C File Offset: 0x0066240C
		public Class675(RainController controller, RainController.ERainControllerStatus status) : base(controller, status)
		{
			base.RainController_0._wetRenderer.enabled = false;
			base.RainController_0._rippleController.enabled = false;
			base.RainController_0._rainFallDrops.gameObject.SetActive(false);
			base.RainController_0._rainSplashController.gameObject.SetActive(false);
			base.RainController_0._snowWetRenderer.WinterShow = true;
			base.RainController_0._snowWetRenderer.enabled = true;
			base.RainController_0._snowRippleController.enabled = true;
			base.RainController_0._snowFlakes.gameObject.SetActive(true);
		}

		// Token: 0x060117DF RID: 71647 RVA: 0x00235F99 File Offset: 0x00234199
		public override void vmethod_10(float wetting, float fogginess, Vector2 mainWind, float t01)
		{
			this.vmethod_11(wetting);
		}

		// Token: 0x060117E0 RID: 71648 RVA: 0x00235FA2 File Offset: 0x002341A2
		public override void vmethod_12()
		{
			base.vmethod_12();
			base.RainController_0._snowWetRenderer.Wetting = 0f;
		}

		// Token: 0x060117E1 RID: 71649 RVA: 0x00235FBF File Offset: 0x002341BF
		public override void vmethod_13(float value)
		{
			base.vmethod_13(value);
			base.RainController_0._snowFlakes.Intensity = value;
			base.RainController_0._snowRippleController.Intensity = value;
		}

		// Token: 0x060117E2 RID: 71650 RVA: 0x00235FEA File Offset: 0x002341EA
		public override void vmethod_9(bool debug)
		{
			base.RainController_0._snowWetRenderer.SetDebugRain(debug);
		}

		// Token: 0x060117E3 RID: 71651 RVA: 0x00235FFD File Offset: 0x002341FD
		public override void vmethod_14(float opaqueness)
		{
			base.vmethod_14(opaqueness);
			base.RainController_0._snowWetRenderer.Opaqueness = RainController.Opaqueness;
		}
	}

	// Token: 0x020025C2 RID: 9666
	public class Class676 : RainController.Class675
	{
		// Token: 0x060117E4 RID: 71652 RVA: 0x0023601B File Offset: 0x0023421B
		public Class676(RainController controller) : base(controller, RainController.ERainControllerStatus.Winter)
		{
			base.RainController_0._snowWetRenderer.Wetting = 1f;
			this.vmethod_11(1f);
			WaterRendererv3.DisableSnowMask(false);
		}
	}

	// Token: 0x020025C3 RID: 9667
	public class Class677 : RainController.Class675
	{
		// Token: 0x060117E5 RID: 71653 RVA: 0x0023604B File Offset: 0x0023424B
		public Class677(RainController controller) : base(controller, RainController.ERainControllerStatus.WinterStorm)
		{
			base.RainController_0._snowWetRenderer.StormEnabled = true;
			base.RainController_0._snowFlakes.StormFactor = 1f;
		}

		// Token: 0x060117E6 RID: 71654 RVA: 0x0023607B File Offset: 0x0023427B
		public override void vmethod_11(float wetting)
		{
			base.RainController_0._snowWetRenderer.Wetting = wetting;
			base.vmethod_11(wetting);
		}
	}

	// Token: 0x020025C4 RID: 9668
	public class Class678 : RainController.Class675
	{
		// Token: 0x060117E7 RID: 71655 RVA: 0x006642B8 File Offset: 0x006624B8
		public Class678(RainController controller) : base(controller, RainController.ERainControllerStatus.WinterStormReconnect)
		{
			base.RainController_0._snowWetRenderer.StormEnabled = true;
			base.RainController_0._snowWetRenderer.Wetting = 1f;
			base.RainController_0._snowFlakes.StormFactor = 1f;
			this.vmethod_11(1f);
		}
	}
}
