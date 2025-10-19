using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace PostEffects
{
	// Token: 0x020009C8 RID: 2504
	[ExecuteInEditMode]
	[RequireComponent(typeof(Camera))]
	public class ContactShadows : MonoBehaviour
	{
		// Token: 0x06005210 RID: 21008 RVA: 0x001AEBC6 File Offset: 0x001ACDC6
		public void Awake()
		{
			this.method_0();
			this.method_1();
		}

		// Token: 0x06005211 RID: 21009 RVA: 0x001AEBD4 File Offset: 0x001ACDD4
		public void OnValidate()
		{
			this.method_1();
		}

		// Token: 0x06005212 RID: 21010 RVA: 0x003D2860 File Offset: 0x003D0A60
		public void method_0()
		{
			this.camera_0 = base.GetComponent<Camera>();
			this.ssaa_0 = base.GetComponent<SSAA>();
			if (this._shader == null)
			{
				this._shader = GClass872.Find("Hidden/PostEffects/ContactShadows");
			}
			if (this.material_0 == null)
			{
				this.material_0 = new Material(this._shader);
				this.material_0.hideFlags = HideFlags.DontSave;
			}
			this.int_0 = Shader.PropertyToID("_ShadowMask");
			this.int_1 = Shader.PropertyToID("_PrevMask");
			this.int_2 = Shader.PropertyToID("_TempMask");
			this.int_3 = Shader.PropertyToID("_UnfilteredMask");
		}

		// Token: 0x06005213 RID: 21011 RVA: 0x003D2910 File Offset: 0x003D0B10
		public void method_1()
		{
			if (this.material_0 == null)
			{
				return;
			}
			this.material_0.SetFloat(ContactShadows.int_4, this._rejectionDepth);
			this.material_0.SetFloat(ContactShadows.int_5, this._contrast);
			this.material_0.SetInt(ContactShadows.int_6, this._sampleCount);
			float value = Mathf.Pow(1f - this._temporalFilter, 2f);
			this.material_0.SetFloat(ContactShadows.int_7, value);
		}

		// Token: 0x06005214 RID: 21012 RVA: 0x003D2998 File Offset: 0x003D0B98
		public void OnDestroy()
		{
			if (this.material_0 != null)
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(this.material_0);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(this.material_0);
				}
			}
			if (this.renderTexture_0 != null)
			{
				RenderTexture.ReleaseTemporary(this.renderTexture_0);
			}
			if (this.renderTexture_1 != null)
			{
				RenderTexture.ReleaseTemporary(this.renderTexture_1);
			}
			if (this.commandBuffer_0 != null)
			{
				this.commandBuffer_0.Release();
			}
			if (this.commandBuffer_1 != null)
			{
				this.commandBuffer_1.Release();
			}
		}

		// Token: 0x06005215 RID: 21013 RVA: 0x001AEBDC File Offset: 0x001ACDDC
		public void OnPreCull()
		{
			this.method_3();
			if (this._light != null)
			{
				this.method_4();
				this._light.AddCommandBuffer(LightEvent.AfterScreenspaceMask, this.commandBuffer_0);
				this._light.AddCommandBuffer(LightEvent.AfterScreenspaceMask, this.commandBuffer_1);
			}
		}

		// Token: 0x06005216 RID: 21014 RVA: 0x003D2A2C File Offset: 0x003D0C2C
		public void OnPreRender()
		{
			if (this._light != null)
			{
				this._light.RemoveCommandBuffer(LightEvent.AfterScreenspaceMask, this.commandBuffer_0);
				this._light.RemoveCommandBuffer(LightEvent.AfterScreenspaceMask, this.commandBuffer_1);
				this.commandBuffer_0.Clear();
				this.commandBuffer_1.Clear();
			}
		}

		// Token: 0x06005217 RID: 21015 RVA: 0x001AEC1C File Offset: 0x001ACE1C
		public void Update()
		{
			this.camera_0.depthTextureMode |= DepthTextureMode.Depth;
			if (this._light != null)
			{
				return;
			}
			if (!GClass4.IsAvailable)
			{
				return;
			}
			this._light = GClass4.Instance.LightObject;
		}

		// Token: 0x06005218 RID: 21016 RVA: 0x003D2A84 File Offset: 0x003D0C84
		public static Matrix4x4 smethod_0()
		{
			Camera current = Camera.current;
			Matrix4x4 nonJitteredProjectionMatrix = current.nonJitteredProjectionMatrix;
			Matrix4x4 worldToCameraMatrix = current.worldToCameraMatrix;
			return GL.GetGPUProjectionMatrix(nonJitteredProjectionMatrix, true) * worldToCameraMatrix;
		}

		// Token: 0x06005219 RID: 21017 RVA: 0x003D2AB0 File Offset: 0x003D0CB0
		public Vector2 method_2()
		{
			Camera current = Camera.current;
			int num = this._downsample ? 2 : 1;
			float num2 = (float)(this.ssaa_0 ? this.ssaa_0.GetInputWidth() : current.pixelWidth);
			int num3 = this.ssaa_0 ? this.ssaa_0.GetInputHeight() : current.pixelHeight;
			return new Vector2(num2 / (float)num, (float)(num3 / num));
		}

		// Token: 0x0600521A RID: 21018 RVA: 0x003D2B20 File Offset: 0x003D0D20
		public void method_3()
		{
			if (this.renderTexture_1 != null)
			{
				RenderTexture.ReleaseTemporary(this.renderTexture_1);
				this.renderTexture_1 = null;
			}
			if (this._light == null)
			{
				return;
			}
			if (this.commandBuffer_0 == null)
			{
				this.commandBuffer_0 = new CommandBuffer();
				this.commandBuffer_1 = new CommandBuffer();
				this.commandBuffer_0.name = "Contact Shadow Ray Tracing";
				this.commandBuffer_1.name = "Contact Shadow Temporal Filter";
			}
			else
			{
				this.commandBuffer_0.Clear();
				this.commandBuffer_1.Clear();
			}
			this.material_0.SetVector(ContactShadows.int_8, base.transform.InverseTransformDirection(-this._light.transform.forward) * this._light.shadowBias / ((float)this._sampleCount - 1.5f));
			if (this._noiseTextures != null)
			{
				Texture2D texture = this._noiseTextures.GetTexture();
				Vector2 v = this.method_2() / (float)texture.width;
				this.material_0.SetVector(ContactShadows.int_9, v);
				this.material_0.SetTexture(ContactShadows.int_10, texture);
			}
			this.material_0.SetMatrix(ContactShadows.int_11, this.matrix4x4_0 * base.transform.localToWorldMatrix);
			this.matrix4x4_0 = ContactShadows.smethod_0();
		}

		// Token: 0x0600521B RID: 21019 RVA: 0x003D2C90 File Offset: 0x003D0E90
		public void method_4()
		{
			Vector2 vector = this.method_2();
			RenderTextureFormat format = RenderTextureFormat.R8;
			RenderTexture temporary = RenderTexture.GetTemporary(Mathf.FloorToInt(vector.x), Mathf.FloorToInt(vector.y), 0, RenderTextureFormat.R8);
			if (this._temporalFilter == 0f)
			{
				this.commandBuffer_0.SetGlobalTexture(this.int_0, BuiltinRenderTextureType.CurrentActive);
				this.commandBuffer_0.SetRenderTarget(temporary);
				this.commandBuffer_0.DrawProcedural(Matrix4x4.identity, this.material_0, 0, MeshTopology.Triangles, 3);
			}
			else
			{
				this.commandBuffer_0.SetGlobalTexture(this.int_0, BuiltinRenderTextureType.CurrentActive);
				this.commandBuffer_0.GetTemporaryRT(this.int_3, Mathf.FloorToInt(vector.x), Mathf.FloorToInt(vector.y), 0, FilterMode.Point, format);
				this.commandBuffer_0.SetRenderTarget(this.int_3);
				this.commandBuffer_0.DrawProcedural(Matrix4x4.identity, this.material_0, 0, MeshTopology.Triangles, 3);
				this.commandBuffer_0.SetGlobalTexture(this.int_1, this.renderTexture_0);
				this.commandBuffer_0.SetRenderTarget(temporary);
				this.commandBuffer_0.DrawProcedural(Matrix4x4.identity, this.material_0, 1 + (Time.frameCount & 1), MeshTopology.Triangles, 3);
			}
			if (this._downsample)
			{
				this.commandBuffer_1.SetGlobalTexture(this.int_2, temporary);
				this.commandBuffer_1.DrawProcedural(Matrix4x4.identity, this.material_0, 3, MeshTopology.Triangles, 3);
			}
			else
			{
				this.commandBuffer_1.Blit(temporary, BuiltinRenderTextureType.CurrentActive);
			}
			this.renderTexture_1 = this.renderTexture_0;
			this.renderTexture_0 = temporary;
		}

		// Token: 0x0400486F RID: 18543
		[SerializeField]
		private Light _light;

		// Token: 0x04004870 RID: 18544
		[SerializeField]
		[Range(0f, 5f)]
		private float _rejectionDepth = 0.5f;

		// Token: 0x04004871 RID: 18545
		[SerializeField]
		[Range(0f, 32f)]
		private int _sampleCount = 16;

		// Token: 0x04004872 RID: 18546
		[SerializeField]
		[Range(0f, 1f)]
		private float _temporalFilter = 0.5f;

		// Token: 0x04004873 RID: 18547
		[SerializeField]
		[Range(0f, 1f)]
		private float _contrast = 0.5f;

		// Token: 0x04004874 RID: 18548
		[SerializeField]
		private bool _downsample;

		// Token: 0x04004875 RID: 18549
		[SerializeField]
		private NoiseTextureSet _noiseTextures;

		// Token: 0x04004876 RID: 18550
		[SerializeField]
		[HideInInspector]
		private Shader _shader;

		// Token: 0x04004877 RID: 18551
		private Material material_0;

		// Token: 0x04004878 RID: 18552
		private RenderTexture renderTexture_0;

		// Token: 0x04004879 RID: 18553
		private RenderTexture renderTexture_1;

		// Token: 0x0400487A RID: 18554
		private CommandBuffer commandBuffer_0;

		// Token: 0x0400487B RID: 18555
		private CommandBuffer commandBuffer_1;

		// Token: 0x0400487C RID: 18556
		private Matrix4x4 matrix4x4_0 = Matrix4x4.identity;

		// Token: 0x0400487D RID: 18557
		private Camera camera_0;

		// Token: 0x0400487E RID: 18558
		private SSAA ssaa_0;

		// Token: 0x0400487F RID: 18559
		private int int_0;

		// Token: 0x04004880 RID: 18560
		private int int_1;

		// Token: 0x04004881 RID: 18561
		private int int_2;

		// Token: 0x04004882 RID: 18562
		private int int_3;

		// Token: 0x04004883 RID: 18563
		private static readonly int int_4 = Shader.PropertyToID("_RejectionDepth");

		// Token: 0x04004884 RID: 18564
		private static readonly int int_5 = Shader.PropertyToID("_Contrast");

		// Token: 0x04004885 RID: 18565
		private static readonly int int_6 = Shader.PropertyToID("_SampleCount");

		// Token: 0x04004886 RID: 18566
		private static readonly int int_7 = Shader.PropertyToID("_Convergence");

		// Token: 0x04004887 RID: 18567
		private static readonly int int_8 = Shader.PropertyToID("_LightVector");

		// Token: 0x04004888 RID: 18568
		private static readonly int int_9 = Shader.PropertyToID("_NoiseScale");

		// Token: 0x04004889 RID: 18569
		private static readonly int int_10 = Shader.PropertyToID("_NoiseTex");

		// Token: 0x0400488A RID: 18570
		private static readonly int int_11 = Shader.PropertyToID("_Reprojection");
	}
}
