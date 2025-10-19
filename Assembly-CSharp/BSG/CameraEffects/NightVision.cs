using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering;

namespace BSG.CameraEffects
{
	// Token: 0x0200099E RID: 2462
	[RequireComponent(typeof(Camera))]
	public class NightVision : MonoBehaviour, GInterface57
	{
		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x060050A9 RID: 20649 RVA: 0x003C9F50 File Offset: 0x003C8150
		public Material Material_0
		{
			get
			{
				if (!(this.material_0 == null))
				{
					return this.material_0;
				}
				return this.material_0 = new Material(this.Shader);
			}
		}

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x060050AA RID: 20650 RVA: 0x001ADAD6 File Offset: 0x001ABCD6
		// (set) Token: 0x060050AB RID: 20651 RVA: 0x001ADADE File Offset: 0x001ABCDE
		public bool On
		{
			get
			{
				return this._on;
			}
			set
			{
				this._on = value;
			}
		}

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x060050AC RID: 20652 RVA: 0x001ADAE7 File Offset: 0x001ABCE7
		public bool InProcessSwitching
		{
			get
			{
				return this.class687_0.InProcess;
			}
		}

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x060050AD RID: 20653 RVA: 0x001ADAF4 File Offset: 0x001ABCF4
		public Color Color_0
		{
			get
			{
				return this.Color * (1f - 2f * this.class687_0.Value);
			}
		}

		// Token: 0x060050AE RID: 20654 RVA: 0x001ADB18 File Offset: 0x001ABD18
		public void Awake()
		{
			this.method_0();
		}

		// Token: 0x060050AF RID: 20655 RVA: 0x003C9F88 File Offset: 0x003C8188
		public void method_0()
		{
			this._on = false;
			this.class687_0 = new Class687
			{
				SwitchingOn = this.BlackFlashGoingToOn,
				SwitchingOff = this.BlackFlashGoingToOff
			};
			this.ssaa_0 = base.GetComponent<SSAA>();
			this.material_0 = new Material(this.Shader);
			this.class687_0.AddCase(NightVision.smethod_0(this.class687_0.SwitchingOn), new Action(this.method_2), true);
			this.class687_0.AddCase(NightVision.smethod_0(this.class687_0.SwitchingOff), new Action(this.method_3), false);
			this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
			if (this.ssaapropagator_0 != null)
			{
				this.ssaapropagator_0.SetNightVisionMaterial(this.material_0);
			}
			this.bool_1 = (this.ssaa_0 != null);
			if (!this.bool_1)
			{
				this.commandBuffer_0 = new CommandBuffer
				{
					name = "NightVisionCB+1"
				};
				this.camera_0 = base.GetComponent<Camera>();
				this.camera_0.RemoveCommandBuffer(CameraEvent.BeforeImageEffects, this.commandBuffer_0);
				this.camera_0.AddCommandBuffer(CameraEvent.BeforeImageEffects, this.commandBuffer_0);
			}
			this.ApplySettings();
		}

		// Token: 0x060050B0 RID: 20656 RVA: 0x003CA0C0 File Offset: 0x003C82C0
		public void SetMask(NightVisionComponent.EMask mask)
		{
			switch (mask)
			{
			case NightVisionComponent.EMask.Thermal:
				this.Mask = this.ThermalMaskTexture;
				return;
			case NightVisionComponent.EMask.Anvis:
				this.Mask = this.AnvisMaskTexture;
				return;
			case NightVisionComponent.EMask.Binocular:
				this.Mask = this.BinocularMaskTexture;
				return;
			case NightVisionComponent.EMask.GasMask:
				this.Mask = this.GasMaskTexture;
				return;
			case NightVisionComponent.EMask.OldMonocular:
				this.Mask = this.OldMonocularMaskTexture;
				return;
			default:
				throw new ArgumentOutOfRangeException("mask", mask, null);
			}
		}

		// Token: 0x060050B1 RID: 20657 RVA: 0x003CA13C File Offset: 0x003C833C
		public void ApplySettings()
		{
			float num = this.NoiseScale * (float)Screen.height / (float)this.Noise.height;
			this.vector4_0 = new Vector4(num * (float)Screen.width / (float)Screen.height, num, 0f, 0f);
			this.Material_0.SetColor(NightVision.int_0, this.Color_0);
			this.Material_0.SetFloat(NightVision.int_1, this.Intensity);
			this.Material_0.SetFloat(NightVision.int_4, this.NoiseIntensity);
			this.Material_0.SetVector(NightVision.int_3, this.vector4_0);
			this.Material_0.SetTexture(NightVision.int_2, this.Noise);
			this.Material_0.EnableKeyword(NightVision.string_0);
			if (this.bool_1)
			{
				this.Material_0.EnableKeyword(NightVision.string_0);
			}
			if (this.TextureMask == null)
			{
				return;
			}
			this.TextureMask.Mask = this.Mask;
			this.TextureMask.Size = this.MaskSize;
			this.TextureMask.ApplySettings();
		}

		// Token: 0x060050B2 RID: 20658 RVA: 0x003CA25C File Offset: 0x003C845C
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

		// Token: 0x060050B3 RID: 20659 RVA: 0x001ADB20 File Offset: 0x001ABD20
		public void FastForwardSwitch()
		{
			if (this.class687_0.InProcess)
			{
				this.class687_0.Process(float.PositiveInfinity);
			}
			this.Update();
		}

		// Token: 0x060050B4 RID: 20660 RVA: 0x003CA2C8 File Offset: 0x003C84C8
		public void OnDisable()
		{
			if (this.commandBuffer_0 != null)
			{
				this.commandBuffer_0.Clear();
			}
			if (this.ssaapropagator_0 != null)
			{
				this.ssaapropagator_0.SetNightVisionMaterial(null);
			}
			Shader.SetGlobalFloat(NightVision.int_5, 0f);
			if (this.bool_1)
			{
				this.Material_0.SetKeyword(NightVision.string_0, true);
			}
		}

		// Token: 0x060050B5 RID: 20661 RVA: 0x003CA32C File Offset: 0x003C852C
		public void Update()
		{
			if (this.class687_0.InProcess)
			{
				this.class687_0.Process(Time.deltaTime);
			}
			else if (this.nullable_0 != null)
			{
				this.class687_0.Switch(this.nullable_0.Value);
				this.nullable_0 = null;
			}
			this.Material_0.SetColor(NightVision.int_0, this.Color_0);
			if (this.bool_1)
			{
				this.Material_0.SetKeyword(NightVision.string_0, true);
			}
		}

		// Token: 0x060050B6 RID: 20662 RVA: 0x003CA3B8 File Offset: 0x003C85B8
		public void OnPreCull()
		{
			Shader.SetGlobalFloat(NightVision.int_5, (float)(this.On ? 1 : 0));
			if (this.commandBuffer_0 != null)
			{
				this.commandBuffer_0.Clear();
			}
			if (!this.On)
			{
				if (this.ssaapropagator_0 != null)
				{
					this.ssaapropagator_0.SetNightVisionMaterial(null);
				}
				return;
			}
			if (this.ssaapropagator_0 != null)
			{
				this.ssaapropagator_0.SetNightVisionMaterial(this.Material_0);
			}
			RenderTargetIdentifier renderTargetIdentifier = this.ssaa_0 ? this.ssaa_0.GetRTIdentifier() : BuiltinRenderTextureType.CameraTarget;
			Singleton<LevelSettings>.Instance.AmbientType = AmbientType.NightVision;
			if (this.commandBuffer_0 != null)
			{
				this.commandBuffer_0.GetTemporaryRT(NightVision.int_6, -1, -1);
				this.commandBuffer_0.Blit(renderTargetIdentifier, NightVision.int_6, this.Material_0);
				this.commandBuffer_0.Blit(NightVision.int_6, renderTargetIdentifier);
				this.commandBuffer_0.ReleaseTemporaryRT(NightVision.int_6);
			}
		}

		// Token: 0x060050B7 RID: 20663 RVA: 0x001ADB45 File Offset: 0x001ABD45
		public void OnPostRender()
		{
			if (Singleton<LevelSettings>.Instance)
			{
				Singleton<LevelSettings>.Instance.AmbientType = AmbientType.Default;
			}
		}

		// Token: 0x060050B8 RID: 20664 RVA: 0x003CA4BC File Offset: 0x003C86BC
		public void method_1(bool on)
		{
			this._on = on;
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
		}

		// Token: 0x060050B9 RID: 20665 RVA: 0x003CA51C File Offset: 0x003C871C
		public static float smethod_0(AnimationCurve curve)
		{
			NightVision.Class714 @class = new NightVision.Class714();
			float result = 0f;
			@class.v = float.MinValue;
			IEnumerable<Keyframe> keys = curve.keys;
			Func<Keyframe, bool> predicate;
			if ((predicate = @class.func_0) == null)
			{
				predicate = (@class.func_0 = new Func<Keyframe, bool>(@class.method_0));
			}
			foreach (Keyframe keyframe in keys.Where(predicate))
			{
				result = keyframe.time;
				@class.v = keyframe.value;
			}
			return result;
		}

		// Token: 0x060050BA RID: 20666 RVA: 0x001ADB5E File Offset: 0x001ABD5E
		public void OnDestroy()
		{
			Shader.SetGlobalFloat(NightVision.int_5, 0f);
		}

		// Token: 0x060050BD RID: 20669 RVA: 0x001ADB94 File Offset: 0x001ABD94
		[CompilerGenerated]
		public void method_2()
		{
			this.method_1(true);
		}

		// Token: 0x060050BE RID: 20670 RVA: 0x001ADB9D File Offset: 0x001ABD9D
		[CompilerGenerated]
		public void method_3()
		{
			this.method_1(false);
		}

		// Token: 0x0400474D RID: 18253
		public Shader Shader;

		// Token: 0x0400474E RID: 18254
		public float Intensity;

		// Token: 0x0400474F RID: 18255
		public Texture Noise;

		// Token: 0x04004750 RID: 18256
		public Texture Mask;

		// Token: 0x04004751 RID: 18257
		public float MaskSize = 1f;

		// Token: 0x04004752 RID: 18258
		public float NoiseIntensity;

		// Token: 0x04004753 RID: 18259
		public float NoiseScale;

		// Token: 0x04004754 RID: 18260
		[ColorUsage(false)]
		public Color Color;

		// Token: 0x04004755 RID: 18261
		public TextureMask TextureMask;

		// Token: 0x04004756 RID: 18262
		public MonoBehaviour[] SwitchComponentsOn;

		// Token: 0x04004757 RID: 18263
		public MonoBehaviour[] SwitchComponentsOff;

		// Token: 0x04004758 RID: 18264
		public AnimationCurve BlackFlashGoingToOn;

		// Token: 0x04004759 RID: 18265
		public AnimationCurve BlackFlashGoingToOff;

		// Token: 0x0400475A RID: 18266
		public AudioClip SwitchOn;

		// Token: 0x0400475B RID: 18267
		public AudioClip SwitchOff;

		// Token: 0x0400475C RID: 18268
		public Texture ThermalMaskTexture;

		// Token: 0x0400475D RID: 18269
		public Texture AnvisMaskTexture;

		// Token: 0x0400475E RID: 18270
		public Texture BinocularMaskTexture;

		// Token: 0x0400475F RID: 18271
		public Texture GasMaskTexture;

		// Token: 0x04004760 RID: 18272
		public Texture OldMonocularMaskTexture;

		// Token: 0x04004761 RID: 18273
		public float ambientFactor = 1.2f;

		// Token: 0x04004762 RID: 18274
		[SerializeField]
		private bool _on;

		// Token: 0x04004763 RID: 18275
		private static readonly int int_0 = Shader.PropertyToID("_Color");

		// Token: 0x04004764 RID: 18276
		private static readonly int int_1 = Shader.PropertyToID("_Intensity");

		// Token: 0x04004765 RID: 18277
		private static readonly int int_2 = Shader.PropertyToID("_Noise");

		// Token: 0x04004766 RID: 18278
		private static readonly int int_3 = Shader.PropertyToID("_NoiseScale");

		// Token: 0x04004767 RID: 18279
		private static readonly int int_4 = Shader.PropertyToID("_NoiseIntensity");

		// Token: 0x04004768 RID: 18280
		private static readonly int int_5 = Shader.PropertyToID("_NightVisionOn");

		// Token: 0x04004769 RID: 18281
		private static readonly int int_6 = Shader.PropertyToID("_FinalNvRT");

		// Token: 0x0400476A RID: 18282
		private static readonly string string_0 = "NIGHT_VISION_NOISE";

		// Token: 0x0400476B RID: 18283
		private Material material_0;

		// Token: 0x0400476C RID: 18284
		private Material material_1;

		// Token: 0x0400476D RID: 18285
		private int int_7;

		// Token: 0x0400476E RID: 18286
		private int int_8;

		// Token: 0x0400476F RID: 18287
		private Class687 class687_0;

		// Token: 0x04004770 RID: 18288
		[CanBeNull]
		private SSAA ssaa_0;

		// Token: 0x04004771 RID: 18289
		private SSAAPropagator ssaapropagator_0;

		// Token: 0x04004772 RID: 18290
		private bool? nullable_0;

		// Token: 0x04004773 RID: 18291
		private bool bool_0 = true;

		// Token: 0x04004774 RID: 18292
		private CommandBuffer commandBuffer_0;

		// Token: 0x04004775 RID: 18293
		private Camera camera_0;

		// Token: 0x04004776 RID: 18294
		private bool bool_1;

		// Token: 0x04004777 RID: 18295
		private Vector4 vector4_0;

		// Token: 0x04004778 RID: 18296
		private Color color_0;

		// Token: 0x02002609 RID: 9737
		[CompilerGenerated]
		public class Class714
		{
			// Token: 0x06011880 RID: 71808 RVA: 0x002366D8 File Offset: 0x002348D8
			public bool method_0(Keyframe key)
			{
				return key.value > this.v;
			}

			// Token: 0x0400DF1C RID: 57116
			public float v;

			// Token: 0x0400DF1D RID: 57117
			public Func<Keyframe, bool> func_0;
		}
	}
}
