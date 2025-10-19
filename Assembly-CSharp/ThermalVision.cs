using System;
using System.Runtime.CompilerServices;
using BSG.CameraEffects;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020008F4 RID: 2292
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class ThermalVision : MonoBehaviour, GInterface57
{
	// Token: 0x17000AE5 RID: 2789
	// (get) Token: 0x06004A19 RID: 18969 RVA: 0x001A926C File Offset: 0x001A746C
	public bool InProcessSwitching
	{
		get
		{
			return this.class687_0.InProcess;
		}
	}

	// Token: 0x06004A1A RID: 18970 RVA: 0x001A9279 File Offset: 0x001A7479
	public void Awake()
	{
		this.method_0();
	}

	// Token: 0x06004A1B RID: 18971 RVA: 0x003A4488 File Offset: 0x003A2688
	public void method_0()
	{
		this.class687_0 = new Class687
		{
			SwitchingOn = this.BlackFlashGoingToOn,
			SwitchingOff = this.BlackFlashGoingToOff
		};
		this.class687_0.AddCase(ThermalVision.smethod_0(this.class687_0.SwitchingOn), new Action(this.method_3), true);
		this.class687_0.AddCase(ThermalVision.smethod_0(this.class687_0.SwitchingOff), new Action(this.method_4), false);
		this.camera_0 = base.GetComponent<Camera>();
		this.gclass980_0 = new GClass980(this);
		this.gclass978_0 = new GClass978(this);
		this.gclass977_0 = new GClass977(this);
		this.gclass979_0 = new GClass979(this, this.camera_0);
		this.ssaa_0 = base.GetComponent<SSAA>();
		this.mboit_Scattering_0 = base.GetComponent<MBOIT_Scattering>();
		this.volumetricLightRenderer_0 = this.camera_0.GetComponent<VolumetricLightRenderer>();
		this.chromaticAberration_0 = this.camera_0.GetComponent<ChromaticAberration>();
		this.float_0 = this.chromaticAberration_0.Shift;
		Shader shader = GClass872.Find("Hidden/ThermalVision");
		this.material_0 = new Material(shader);
		if (this.commandBuffer_0 == null)
		{
			this.commandBuffer_0 = new CommandBuffer
			{
				name = "Thermal Vision+01"
			};
		}
		this.camera_0.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, this.commandBuffer_0);
		this.camera_0.AddCommandBuffer(CameraEvent.AfterForwardAlpha, this.commandBuffer_0);
		if (this.commandBuffer_1 == null)
		{
			this.commandBuffer_1 = new CommandBuffer
			{
				name = "CopyGBuffer0CB"
			};
		}
		this.camera_0.RemoveCommandBuffer(CameraEvent.BeforeForwardAlpha, this.commandBuffer_1);
		this.camera_0.AddCommandBuffer(CameraEvent.BeforeForwardAlpha, this.commandBuffer_1);
	}

	// Token: 0x06004A1C RID: 18972 RVA: 0x003A4634 File Offset: 0x003A2834
	public void Update()
	{
		if (!this.camera_0.enabled)
		{
			return;
		}
		if (this.class687_0.InProcess)
		{
			this.class687_0.Process(Time.deltaTime);
			return;
		}
		if (this.nullable_0 != null)
		{
			this.class687_0.Switch(this.nullable_0.Value);
			this.nullable_0 = null;
		}
	}

	// Token: 0x06004A1D RID: 18973 RVA: 0x001A9281 File Offset: 0x001A7481
	public void FastForwardSwitch()
	{
		if (this.class687_0.InProcess)
		{
			this.class687_0.Process(float.PositiveInfinity);
		}
		this.Update();
	}

	// Token: 0x06004A1E RID: 18974 RVA: 0x003A46A0 File Offset: 0x003A28A0
	public void OnDisable()
	{
		if (this.mboit_Scattering_0 != null)
		{
			this.mboit_Scattering_0.ThermalVisionIsEnabled = false;
		}
		this.volumetricLightRenderer_0.IsOn = true;
		CommandBuffer commandBuffer = this.commandBuffer_0;
		if (commandBuffer != null)
		{
			commandBuffer.Clear();
		}
		CommandBuffer commandBuffer2 = this.commandBuffer_1;
		if (commandBuffer2 != null)
		{
			commandBuffer2.Clear();
		}
		Shader.SetGlobalFloat(ThermalVision.int_8, 0f);
	}

	// Token: 0x06004A1F RID: 18975 RVA: 0x003A4704 File Offset: 0x003A2904
	public void OnPreCull()
	{
		if (this.volumetricLightRenderer_0.IsOn == this.On)
		{
			this.volumetricLightRenderer_0.IsOn = !this.On;
		}
		if (this.mboit_Scattering_0 != null)
		{
			this.mboit_Scattering_0.ThermalVisionIsEnabled = this.On;
		}
		if (!this.On)
		{
			this.gclass978_0.IsNeedClear = true;
			if (this.ssaa_0 != null)
			{
				this.ssaa_0.SetThermalVisionOn(false, null);
			}
			return;
		}
		RenderTargetIdentifier renderTargetIdentifier = this.ssaa_0 ? this.ssaa_0.GetRTIdentifier() : BuiltinRenderTextureType.CameraTarget;
		this.commandBuffer_1.Blit(BuiltinRenderTextureType.GBuffer0, BuiltinRenderTextureType.CameraTarget);
		Shader.SetGlobalFloat(ThermalVision.int_8, 1f);
		this.float_1 = QualitySettings.shadowDistance;
		QualitySettings.shadowDistance = 0f;
		this.SetMaterialProperties();
		this.commandBuffer_0.GetTemporaryRT(ThermalVision.int_0, -1, -1);
		this.commandBuffer_0.SetRenderTarget(BuiltinRenderTextureType.CurrentActive, BuiltinRenderTextureType.CurrentActive);
		if (this.ssaa_0 != null)
		{
			this.ssaa_0.SetThermalVisionOn(true, this.material_0);
		}
		this.commandBuffer_0.Blit(renderTargetIdentifier, ThermalVision.int_0);
		this.commandBuffer_0.Blit(ThermalVision.int_0, renderTargetIdentifier, this.material_0, 2);
		this.commandBuffer_0.Blit(renderTargetIdentifier, ThermalVision.int_0, this.material_0, 0);
		this.commandBuffer_0.Blit(ThermalVision.int_0, renderTargetIdentifier);
		this.commandBuffer_0.ReleaseTemporaryRT(ThermalVision.int_0);
		if (this.IsFpsStuck)
		{
			this.gclass980_0.UpdateTexture(this.commandBuffer_0, this.camera_0);
		}
		if (this.IsMotionBlurred)
		{
			this.gclass978_0.UpdateTexture(this.commandBuffer_0, this.camera_0, this.ssaa_0, renderTargetIdentifier);
		}
		if (this.IsGlitch)
		{
			this.gclass977_0.UpdateTexture(this.commandBuffer_0);
		}
		if (this.IsPixelated)
		{
			this.gclass979_0.UpdateTexture(this.commandBuffer_0);
		}
	}

	// Token: 0x06004A20 RID: 18976 RVA: 0x001A92A6 File Offset: 0x001A74A6
	public void OnPostRender()
	{
		Shader.SetGlobalFloat(ThermalVision.int_8, 0f);
		this.commandBuffer_1.Clear();
		this.commandBuffer_0.Clear();
		if (!this.On)
		{
			return;
		}
		QualitySettings.shadowDistance = this.float_1;
	}

	// Token: 0x06004A21 RID: 18977 RVA: 0x003A4920 File Offset: 0x003A2B20
	public void SetMask(NightVisionComponent.EMask mask)
	{
		switch (mask)
		{
		case NightVisionComponent.EMask.Thermal:
			this.ThermalVisionUtilities.MaskDescription.Mask = this.ThermalVisionUtilities.MaskDescription.ThermalMaskTexture;
			return;
		case NightVisionComponent.EMask.Anvis:
			this.ThermalVisionUtilities.MaskDescription.Mask = this.ThermalVisionUtilities.MaskDescription.AnvisMaskTexture;
			return;
		case NightVisionComponent.EMask.Binocular:
			this.ThermalVisionUtilities.MaskDescription.Mask = this.ThermalVisionUtilities.MaskDescription.BinocularMaskTexture;
			return;
		case NightVisionComponent.EMask.GasMask:
			this.ThermalVisionUtilities.MaskDescription.Mask = this.ThermalVisionUtilities.MaskDescription.GasMaskTexture;
			return;
		case NightVisionComponent.EMask.OldMonocular:
			this.ThermalVisionUtilities.MaskDescription.Mask = this.ThermalVisionUtilities.MaskDescription.OldMonocularMaskTexture;
			return;
		default:
			throw new ArgumentOutOfRangeException("mask", mask, null);
		}
	}

	// Token: 0x06004A22 RID: 18978 RVA: 0x003A4A00 File Offset: 0x003A2C00
	public void method_1(bool on)
	{
		this.On = on;
		if (on)
		{
			this.float_0 = this.chromaticAberration_0.Shift;
		}
		this.TextureMask.TryToEnable(this, on);
		MonoBehaviour[] array = this.SwitchComponentsOn;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = on;
		}
		array = this.SwitchComponentsOff;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = !on;
		}
		this.chromaticAberration_0.Shift = (on ? this.ChromaticAberrationThermalShift : this.float_0);
	}

	// Token: 0x06004A23 RID: 18979 RVA: 0x001A92E1 File Offset: 0x001A74E1
	public void Toggle()
	{
		this.StartSwitch(!this.class687_0.On);
	}

	// Token: 0x06004A24 RID: 18980 RVA: 0x003A4A90 File Offset: 0x003A2C90
	public void StartSwitch(bool on)
	{
		if (this.class687_0 == null)
		{
			Debug.LogError("[Switcher] is null in [NightVision].");
			return;
		}
		if (this.bool_0)
		{
			this.bool_0 = false;
			this.method_1(on);
			this.class687_0.ForceSwitch(on);
			return;
		}
		if (this.class687_0.InProcess)
		{
			this.nullable_0 = new bool?(on);
			return;
		}
		this.class687_0.Switch(on);
	}

	// Token: 0x06004A25 RID: 18981 RVA: 0x003A4AFC File Offset: 0x003A2CFC
	public void SetMaterialProperties()
	{
		this.material_0.SetTexture(ThermalVision.int_1, this.method_2());
		this.material_0.SetFloat(ThermalVision.int_2, this.ThermalVisionUtilities.ValuesCoefs.MainTexColorCoef);
		this.material_0.SetFloat(ThermalVision.int_3, this.ThermalVisionUtilities.ValuesCoefs.MinimumTemperatureValue);
		this.material_0.SetTexture(ThermalVision.int_4, this.ThermalVisionUtilities.NoiseParameters.NoiseTex);
		this.material_0.SetFloat(ThermalVision.int_5, this.IsNoisy ? this.ThermalVisionUtilities.NoiseParameters.NoiseIntensity : 0f);
		this.material_0.SetFloat(ThermalVision.int_6, this.ThermalVisionUtilities.DepthFade);
		this.material_0.SetFloat(ThermalVision.int_7, this.ThermalVisionUtilities.ValuesCoefs.RampShift);
		this.material_0.SetFloat(ThermalVision.int_9, this.UnsharpRadiusBlur);
		this.material_0.SetFloat(ThermalVision.int_10, this.UnsharpBias);
		if (this.TextureMask != null)
		{
			this.TextureMask.Mask = this.ThermalVisionUtilities.MaskDescription.Mask;
			this.TextureMask.Size = this.ThermalVisionUtilities.MaskDescription.MaskSize;
			this.TextureMask.ApplySettings();
		}
	}

	// Token: 0x06004A26 RID: 18982 RVA: 0x003A4C64 File Offset: 0x003A2E64
	public Texture method_2()
	{
		for (int i = 0; i < this.ThermalVisionUtilities.RampTexPalletteConnectors.Count; i++)
		{
			RampTexPalletteConnector rampTexPalletteConnector = this.ThermalVisionUtilities.RampTexPalletteConnectors[i];
			if (rampTexPalletteConnector.SelectablePalette == this.ThermalVisionUtilities.CurrentRampPalette)
			{
				return rampTexPalletteConnector.Texture;
			}
		}
		return null;
	}

	// Token: 0x06004A27 RID: 18983 RVA: 0x003A4CBC File Offset: 0x003A2EBC
	public void OnDestroy()
	{
		if (this.commandBuffer_0 != null)
		{
			this.camera_0.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, this.commandBuffer_0);
		}
		if (this.commandBuffer_1 != null)
		{
			this.camera_0.RemoveCommandBuffer(CameraEvent.BeforeForwardAlpha, this.commandBuffer_1);
		}
		GClass980 gclass = this.gclass980_0;
		if (gclass != null)
		{
			gclass.Destroy();
		}
		GClass978 gclass2 = this.gclass978_0;
		if (gclass2 != null)
		{
			gclass2.Dispose();
		}
		this.gclass980_0 = null;
		this.gclass978_0 = null;
		Shader.SetGlobalFloat(ThermalVision.int_8, 0f);
	}

	// Token: 0x06004A28 RID: 18984 RVA: 0x003A4D40 File Offset: 0x003A2F40
	public static float smethod_0(AnimationCurve curve)
	{
		float result = 0f;
		float num = float.MinValue;
		foreach (Keyframe keyframe in curve.keys)
		{
			if (keyframe.value > num)
			{
				result = keyframe.time;
				num = keyframe.value;
			}
		}
		return result;
	}

	// Token: 0x06004A2B RID: 18987 RVA: 0x001A9327 File Offset: 0x001A7527
	[CompilerGenerated]
	public void method_3()
	{
		this.method_1(true);
	}

	// Token: 0x06004A2C RID: 18988 RVA: 0x001A9330 File Offset: 0x001A7530
	[CompilerGenerated]
	public void method_4()
	{
		this.method_1(false);
	}

	// Token: 0x0400403F RID: 16447
	public bool On;

	// Token: 0x04004040 RID: 16448
	public bool IsNoisy;

	// Token: 0x04004041 RID: 16449
	public bool IsFpsStuck;

	// Token: 0x04004042 RID: 16450
	public bool IsMotionBlurred;

	// Token: 0x04004043 RID: 16451
	public bool IsGlitch;

	// Token: 0x04004044 RID: 16452
	public bool IsPixelated;

	// Token: 0x04004045 RID: 16453
	public ThermalVisionUtilities ThermalVisionUtilities;

	// Token: 0x04004046 RID: 16454
	public StuckFPSUtilities StuckFpsUtilities;

	// Token: 0x04004047 RID: 16455
	public MotionBlurUtilities MotionBlurUtilities;

	// Token: 0x04004048 RID: 16456
	public GlitchUtilities GlitchUtilities;

	// Token: 0x04004049 RID: 16457
	public PixelationUtilities PixelationUtilities;

	// Token: 0x0400404A RID: 16458
	public TextureMask TextureMask;

	// Token: 0x0400404B RID: 16459
	public MonoBehaviour[] SwitchComponentsOn;

	// Token: 0x0400404C RID: 16460
	public MonoBehaviour[] SwitchComponentsOff;

	// Token: 0x0400404D RID: 16461
	public float ChromaticAberrationThermalShift = 0.013f;

	// Token: 0x0400404E RID: 16462
	public AnimationCurve BlackFlashGoingToOn;

	// Token: 0x0400404F RID: 16463
	public AnimationCurve BlackFlashGoingToOff;

	// Token: 0x04004050 RID: 16464
	public AudioClip SwitchOn;

	// Token: 0x04004051 RID: 16465
	public AudioClip SwitchOff;

	// Token: 0x04004052 RID: 16466
	[Header("Unsharp Mask")]
	public float UnsharpRadiusBlur = 5f;

	// Token: 0x04004053 RID: 16467
	public float UnsharpBias = 2f;

	// Token: 0x04004054 RID: 16468
	private Class687 class687_0;

	// Token: 0x04004055 RID: 16469
	private bool? nullable_0;

	// Token: 0x04004056 RID: 16470
	private bool bool_0 = true;

	// Token: 0x04004057 RID: 16471
	private CommandBuffer commandBuffer_0;

	// Token: 0x04004058 RID: 16472
	private CommandBuffer commandBuffer_1;

	// Token: 0x04004059 RID: 16473
	private Material material_0;

	// Token: 0x0400405A RID: 16474
	private Camera camera_0;

	// Token: 0x0400405B RID: 16475
	private GClass980 gclass980_0;

	// Token: 0x0400405C RID: 16476
	private GClass978 gclass978_0;

	// Token: 0x0400405D RID: 16477
	private GClass977 gclass977_0;

	// Token: 0x0400405E RID: 16478
	private GClass979 gclass979_0;

	// Token: 0x0400405F RID: 16479
	private VolumetricLightRenderer volumetricLightRenderer_0;

	// Token: 0x04004060 RID: 16480
	private SSAA ssaa_0;

	// Token: 0x04004061 RID: 16481
	private MBOIT_Scattering mboit_Scattering_0;

	// Token: 0x04004062 RID: 16482
	private ChromaticAberration chromaticAberration_0;

	// Token: 0x04004063 RID: 16483
	private float float_0;

	// Token: 0x04004064 RID: 16484
	private float float_1;

	// Token: 0x04004065 RID: 16485
	private static readonly int int_0 = Shader.PropertyToID("_FinalRT");

	// Token: 0x04004066 RID: 16486
	private static readonly int int_1 = Shader.PropertyToID("_RampTex");

	// Token: 0x04004067 RID: 16487
	private static readonly int int_2 = Shader.PropertyToID("_MainTexColorCoef");

	// Token: 0x04004068 RID: 16488
	private static readonly int int_3 = Shader.PropertyToID("_MinimumTemperatureValue");

	// Token: 0x04004069 RID: 16489
	private static readonly int int_4 = Shader.PropertyToID("_Noise");

	// Token: 0x0400406A RID: 16490
	private static readonly int int_5 = Shader.PropertyToID("_NoiseIntensity");

	// Token: 0x0400406B RID: 16491
	private static readonly int int_6 = Shader.PropertyToID("_DepthFade");

	// Token: 0x0400406C RID: 16492
	private static readonly int int_7 = Shader.PropertyToID("_RampShift");

	// Token: 0x0400406D RID: 16493
	private static readonly int int_8 = Shader.PropertyToID("_ThermalVisionOn");

	// Token: 0x0400406E RID: 16494
	private static readonly int int_9 = Shader.PropertyToID("_RadiusBlur");

	// Token: 0x0400406F RID: 16495
	private static readonly int int_10 = Shader.PropertyToID("_Bias");
}
