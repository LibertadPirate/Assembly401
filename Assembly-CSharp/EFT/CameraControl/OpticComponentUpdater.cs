using System;
using BSG.CameraEffects;
using EFT.PostEffects;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityStandardAssets.ImageEffects;

namespace EFT.CameraControl
{
	// Token: 0x02001C86 RID: 7302
	[ExecuteAlways]
	public class OpticComponentUpdater : MonoBehaviour
	{
		// Token: 0x17002674 RID: 9844
		// (get) Token: 0x0600DD30 RID: 56624 RVA: 0x0020A576 File Offset: 0x00208776
		public Camera MainCamera
		{
			get
			{
				return CameraClass.Instance.Camera;
			}
		}

		// Token: 0x0600DD31 RID: 56625 RVA: 0x00586618 File Offset: 0x00584818
		public void Awake()
		{
			this.tod_Scattering_1 = base.GetComponent<TOD_Scattering>();
			this.mboit_Scattering_1 = base.GetComponent<MBOIT_Scattering>();
			this.undithering_1 = base.GetComponent<Undithering>();
			this.postProcessLayer_1 = base.GetComponent<PostProcessLayer>();
			this.volumetricLightRenderer_1 = base.GetComponent<VolumetricLightRenderer>();
			this.opticCullingMask_0 = base.GetComponent<OpticCullingMask>();
			this.camera_0 = base.GetComponent<Camera>();
			this.volumetricLightRenderer_1 = base.GetComponent<VolumetricLightRenderer>();
			this.chromaticAberration_0 = base.GetComponent<global::ChromaticAberration>();
			this.bloomOptimized_0 = base.GetComponent<BloomOptimized>();
			this.thermalVision_0 = base.GetComponent<ThermalVision>();
			this.cc_FastVignette_0 = base.GetComponent<CC_FastVignette>();
			this.ultimateBloom_0 = base.GetComponent<UltimateBloom>();
			this.tonemapping_0 = base.GetComponent<Tonemapping>();
			this.nightVision_0 = base.GetComponent<NightVision>();
			this.fisheye_0 = base.GetComponent<Fisheye>();
			this.cameraLodBiasController_0 = base.GetComponent<CameraLodBiasController>();
			CameraClass.Instance.OnCameraChanged += this.method_0;
			this.method_0();
		}

		// Token: 0x0600DD32 RID: 56626 RVA: 0x0020A582 File Offset: 0x00208782
		public void SetPivot(Transform pivot)
		{
			this.transform_0 = pivot;
		}

		// Token: 0x0600DD33 RID: 56627 RVA: 0x00586710 File Offset: 0x00584910
		public void CopyComponentFromOptic(OpticSight opticSight)
		{
			this.opticSight_0 = opticSight;
			float fieldOfView;
			if (this.opticSight_0.CameraData.IsAdjustableOptic)
			{
				ScopeSmoothCameraData scopeSmoothCameraData = (ScopeSmoothCameraData)this.opticSight_0.CameraData;
				this.scopeZoomHandler_0 = scopeSmoothCameraData.ScopeZoomHandler;
				fieldOfView = this.scopeZoomHandler_0.FiledOfView;
			}
			else
			{
				fieldOfView = ((ScopeCameraData)this.opticSight_0.CameraData).FieldOfView;
			}
			this.transform_0 = opticSight.ScopeData.transform;
			int instanceID = opticSight.gameObject.GetInstanceID();
			if (this.int_0 == instanceID)
			{
				return;
			}
			ScopeThermalVisionData thermalVisionData = opticSight.ScopeData.ThermalVisionData;
			bool flag = thermalVisionData != null && thermalVisionData.ThermalVision;
			this.int_0 = instanceID;
			this.camera_0.fieldOfView = fieldOfView;
			this.camera_0.nearClipPlane = this.opticSight_0.CameraData.NearClipPlane;
			this.camera_0.farClipPlane = (flag ? this.opticSight_0.CameraData.FarClipPlane : CameraClass.Instance.Camera.farClipPlane);
			GInterface466 cameraData = opticSight.CameraData;
			this.opticCullingMask_0.enabled = (cameraData != null && cameraData.OpticCullingMask);
			if (this.opticCullingMask_0.enabled)
			{
				this.opticCullingMask_0._maskScale = cameraData.OpticCullingMaskScale;
				this.opticCullingMask_0.UpdateParameters();
			}
			this.cameraLodBiasController_0.enabled = (cameraData != null && cameraData.CameraLodBiasController);
			if (this.cameraLodBiasController_0.enabled)
			{
				this.cameraLodBiasController_0.LodBiasFactor = cameraData.LodBiasFactor;
				this.cameraLodBiasController_0.SetMaxFov(this.camera_0.fieldOfView);
			}
			ScopeEffectsData postEffectsData = opticSight.ScopeData.PostEffectsData;
			this.chromaticAberration_0.enabled = (postEffectsData != null && postEffectsData.ChromaticAberration);
			if (this.chromaticAberration_0.enabled)
			{
				this.chromaticAberration_0.Aniso = postEffectsData.ChromaticAberrationAniso;
				this.chromaticAberration_0.Shift = postEffectsData.ChromaticAberrationShift;
			}
			this.bloomOptimized_0.enabled = (postEffectsData != null && postEffectsData.BloomOptimized);
			if (this.bloomOptimized_0.enabled)
			{
				this.bloomOptimized_0.intensity = postEffectsData.BloomOptimizedIntensity;
				this.bloomOptimized_0.threshold = postEffectsData.BloomOptimizedThreshold;
				this.bloomOptimized_0.blurSize = postEffectsData.BloomOptimizedBlurSize;
			}
			this.thermalVision_0.enabled = flag;
			if (this.thermalVision_0.enabled)
			{
				this.thermalVision_0.On = thermalVisionData.ThermalVision;
				this.thermalVision_0.IsGlitch = thermalVisionData.ThermalVisionIsGlitch;
				this.thermalVision_0.IsPixelated = thermalVisionData.ThermalVisionIsPixelated;
				this.thermalVision_0.IsNoisy = thermalVisionData.ThermalVisionIsNoisy;
				this.thermalVision_0.IsMotionBlurred = thermalVisionData.ThermalVisionIsMotionBlurred;
				this.thermalVision_0.IsFpsStuck = thermalVisionData.ThermalVisionIsFpsStuck;
				this.thermalVision_0.ThermalVisionUtilities = thermalVisionData.ThermalVisionUtilities;
				this.thermalVision_0.StuckFpsUtilities = thermalVisionData.StuckFPSUtilities;
				this.thermalVision_0.MotionBlurUtilities = thermalVisionData.MotionBlurUtilities;
				this.thermalVision_0.GlitchUtilities = thermalVisionData.GlitchUtilities;
				this.thermalVision_0.PixelationUtilities = thermalVisionData.PixelationUtilities;
				this.thermalVision_0.ChromaticAberrationThermalShift = thermalVisionData.ChromaticAberrationThermalShift;
				this.thermalVision_0.UnsharpBias = thermalVisionData.UnsharpBias;
				this.thermalVision_0.UnsharpRadiusBlur = thermalVisionData.UnsharpRadiusBlur;
			}
			this.cc_FastVignette_0.enabled = (postEffectsData != null && postEffectsData.FastVignette);
			this.ultimateBloom_0.enabled = (postEffectsData != null && postEffectsData.UltimateBloom);
			this.fisheye_0.enabled = (postEffectsData != null && postEffectsData.Fisheye);
			this.tonemapping_0.enabled = (postEffectsData != null && postEffectsData.Tonemapping);
			if (this.tonemapping_0.enabled)
			{
				this.tonemapping_0.white = postEffectsData.White;
				this.tonemapping_0.adaptionSpeed = postEffectsData.AdaptionSpeed;
				this.tonemapping_0.exposureAdjustment = postEffectsData.ExposureAdjustment;
				this.tonemapping_0.middleGrey = postEffectsData.MiddleGrey;
				this.tonemapping_0.adaptiveTextureSize = postEffectsData.AdaptiveTextureSize;
				this.tonemapping_0.type = postEffectsData.Type;
			}
			ScopeNightVisionData nightVisionData = opticSight.ScopeData.NightVisionData;
			this.nightVision_0.enabled = (nightVisionData != null && nightVisionData.NightVision);
			if (this.nightVision_0.enabled)
			{
				this.nightVision_0.On = nightVisionData.NightVision;
				this.nightVision_0.Intensity = nightVisionData.Intensity;
				this.nightVision_0.MaskSize = nightVisionData.MaskSize;
				this.nightVision_0.NoiseIntensity = nightVisionData.NoiseIntensity;
				this.nightVision_0.NoiseScale = nightVisionData.NoiseScale;
				this.nightVision_0.Color = nightVisionData.Color;
			}
			this.float_0 = this.camera_0.fieldOfView;
		}

		// Token: 0x0600DD34 RID: 56628 RVA: 0x00586C2C File Offset: 0x00584E2C
		public void method_0()
		{
			if (this.MainCamera == null)
			{
				return;
			}
			this.tod_Scattering_0 = this.MainCamera.GetComponent<TOD_Scattering>();
			this.mboit_Scattering_0 = this.MainCamera.GetComponent<MBOIT_Scattering>();
			this.undithering_0 = this.MainCamera.GetComponent<Undithering>();
			this.postProcessLayer_0 = this.MainCamera.GetComponent<PostProcessLayer>();
			this.volumetricLightRenderer_0 = this.MainCamera.GetComponent<VolumetricLightRenderer>();
		}

		// Token: 0x0600DD35 RID: 56629 RVA: 0x00586CA0 File Offset: 0x00584EA0
		public void LateUpdate()
		{
			if (this.MainCamera == null || this.transform_0 == null)
			{
				return;
			}
			base.transform.position = this.transform_0.position;
			base.transform.rotation = this.transform_0.rotation;
			this.camera_0.useOcclusionCulling = this.MainCamera.useOcclusionCulling;
			if (this.undithering_1 != null && this.undithering_0 != null)
			{
				this.undithering_1.enabled = this.undithering_0.enabled;
				this.undithering_1.shader = this.undithering_0.shader;
			}
			if (this.volumetricLightRenderer_1 != null && this.volumetricLightRenderer_0 != null)
			{
				this.volumetricLightRenderer_1.enabled = this.volumetricLightRenderer_0.enabled;
				this.volumetricLightRenderer_1.DefaultSpotCookie = this.volumetricLightRenderer_0.DefaultSpotCookie;
				this.volumetricLightRenderer_1.Resolution = this.volumetricLightRenderer_0.Resolution;
			}
			if (this.tod_Scattering_1 != null && this.tod_Scattering_0 != null)
			{
				this.tod_Scattering_1.enabled = this.tod_Scattering_0.enabled;
				this.tod_Scattering_1.DitheringTexture = this.tod_Scattering_0.DitheringTexture;
				this.tod_Scattering_1.GlobalDensity = this.tod_Scattering_0.GlobalDensity;
				this.tod_Scattering_1.HeightFalloff = this.tod_Scattering_0.HeightFalloff;
				this.tod_Scattering_1.SunrizeGlow = this.tod_Scattering_0.SunrizeGlow;
				this.tod_Scattering_1.ZeroLevel = this.tod_Scattering_0.ZeroLevel;
				this.tod_Scattering_1.MBOIT = this.tod_Scattering_0.MBOIT;
				if (this.mboit_Scattering_1 != null && this.mboit_Scattering_0 != null)
				{
					this.mboit_Scattering_1.Sky = this.mboit_Scattering_0.Sky;
					this.mboit_Scattering_1.enabled = this.mboit_Scattering_0.enabled;
					this.mboit_Scattering_1.DitheringTexture = this.mboit_Scattering_0.DitheringTexture;
					this.mboit_Scattering_1.GlobalDensity = this.mboit_Scattering_0.GlobalDensity;
					this.mboit_Scattering_1.HeightFalloff = this.mboit_Scattering_0.HeightFalloff;
					this.mboit_Scattering_1.SunrizeGlow = this.mboit_Scattering_0.SunrizeGlow;
					this.mboit_Scattering_1.ZeroLevel = this.mboit_Scattering_0.ZeroLevel;
					this.mboit_Scattering_1.MBOITDitherScale = this.mboit_Scattering_0.MBOITDitherScale;
					this.mboit_Scattering_1.ScatterColorMultiplier = this.mboit_Scattering_0.ScatterColorMultiplier;
					this.mboit_Scattering_1.ScatterDensityBias = this.mboit_Scattering_0.ScatterDensityBias;
					this.mboit_Scattering_1.ScatterDensityMultiplier = this.mboit_Scattering_0.ScatterDensityMultiplier;
					this.mboit_Scattering_1.SlicesDistributionExponent = this.mboit_Scattering_0.SlicesDistributionExponent;
					this.mboit_Scattering_1.SOFT_SCALE = this.mboit_Scattering_0.SOFT_SCALE;
					float num = Mathf.Min(Mathf.Max(this.float_0, 1f), 11f);
					num = (num - 1f) / 10f;
					float num2 = 1f + num * this.OpticScatterReductionStrength;
					this.mboit_Scattering_1.ScatterDensityPower = this.mboit_Scattering_0.ScatterDensityPower * num2;
					this.mboit_Scattering_1.ScatterGreyscale = this.mboit_Scattering_0.ScatterGreyscale;
					this.mboit_Scattering_1.HeightFalloffFactor = this.mboit_Scattering_0.HeightFalloffFactor;
					this.mboit_Scattering_1.ScatteringMBOITComputeShader = this.mboit_Scattering_0.ScatteringMBOITComputeShader;
					this.mboit_Scattering_1.ScatteringMBOITFinalPassComputeShader = this.mboit_Scattering_0.ScatteringMBOITFinalPassComputeShader;
					this.mboit_Scattering_1.ScatteringMBOITRCPComputeShader = this.mboit_Scattering_0.ScatteringMBOITRCPComputeShader;
					this.mboit_Scattering_1.ScatteringSlicesComputeShader = this.mboit_Scattering_0.ScatteringSlicesComputeShader;
				}
			}
			if (this.postProcessLayer_1 != null && this.postProcessLayer_0 != null)
			{
				this.postProcessLayer_1.enabled = this.postProcessLayer_0.enabled;
				this.postProcessLayer_1.antialiasingMode = this.postProcessLayer_0.antialiasingMode;
				this.postProcessLayer_1.temporalAntialiasing.jitterSpread = this.postProcessLayer_0.temporalAntialiasing.jitterSpread;
				this.postProcessLayer_1.temporalAntialiasing.stationaryBlending = this.postProcessLayer_0.temporalAntialiasing.stationaryBlending;
				this.postProcessLayer_1.temporalAntialiasing.motionBlending = this.postProcessLayer_0.temporalAntialiasing.motionBlending;
				this.postProcessLayer_1.temporalAntialiasing.sharpness = this.postProcessLayer_0.temporalAntialiasing.sharpness;
			}
			if (!this.opticSight_0.CameraData.IsAdjustableOptic)
			{
				return;
			}
			this.scopeZoomHandler_0.UpdateScope();
			this.camera_0.fieldOfView = this.scopeZoomHandler_0.FiledOfView;
		}

		// Token: 0x0600DD36 RID: 56630 RVA: 0x0020A58B File Offset: 0x0020878B
		public void OnDestroy()
		{
			CameraClass.Instance.OnCameraChanged -= this.method_0;
		}

		// Token: 0x0400A874 RID: 43124
		private Transform transform_0;

		// Token: 0x0400A875 RID: 43125
		private Camera camera_0;

		// Token: 0x0400A876 RID: 43126
		private global::ChromaticAberration chromaticAberration_0;

		// Token: 0x0400A877 RID: 43127
		private BloomOptimized bloomOptimized_0;

		// Token: 0x0400A878 RID: 43128
		private ThermalVision thermalVision_0;

		// Token: 0x0400A879 RID: 43129
		private CC_FastVignette cc_FastVignette_0;

		// Token: 0x0400A87A RID: 43130
		private UltimateBloom ultimateBloom_0;

		// Token: 0x0400A87B RID: 43131
		private Tonemapping tonemapping_0;

		// Token: 0x0400A87C RID: 43132
		private NightVision nightVision_0;

		// Token: 0x0400A87D RID: 43133
		private Fisheye fisheye_0;

		// Token: 0x0400A87E RID: 43134
		private OpticCullingMask opticCullingMask_0;

		// Token: 0x0400A87F RID: 43135
		private TOD_Scattering tod_Scattering_0;

		// Token: 0x0400A880 RID: 43136
		private MBOIT_Scattering mboit_Scattering_0;

		// Token: 0x0400A881 RID: 43137
		private Undithering undithering_0;

		// Token: 0x0400A882 RID: 43138
		private PostProcessLayer postProcessLayer_0;

		// Token: 0x0400A883 RID: 43139
		private VolumetricLightRenderer volumetricLightRenderer_0;

		// Token: 0x0400A884 RID: 43140
		private TOD_Scattering tod_Scattering_1;

		// Token: 0x0400A885 RID: 43141
		private MBOIT_Scattering mboit_Scattering_1;

		// Token: 0x0400A886 RID: 43142
		private Undithering undithering_1;

		// Token: 0x0400A887 RID: 43143
		private PostProcessLayer postProcessLayer_1;

		// Token: 0x0400A888 RID: 43144
		private VolumetricLightRenderer volumetricLightRenderer_1;

		// Token: 0x0400A889 RID: 43145
		private CameraLodBiasController cameraLodBiasController_0;

		// Token: 0x0400A88A RID: 43146
		private int int_0;

		// Token: 0x0400A88B RID: 43147
		private float float_0 = 60f;

		// Token: 0x0400A88C RID: 43148
		private OpticSight opticSight_0;

		// Token: 0x0400A88D RID: 43149
		private ScopeZoomHandler scopeZoomHandler_0;

		// Token: 0x0400A88E RID: 43150
		public float OpticScatterReductionStrength = 1f;
	}
}
