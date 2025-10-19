using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace WaterSSR
{
	// Token: 0x02000993 RID: 2451
	[ExecuteAlways]
	[GAttribute8(19000)]
	public class WaterRendererv3 : MonoBehaviour
	{
		// Token: 0x06005044 RID: 20548 RVA: 0x003C7AC0 File Offset: 0x003C5CC0
		public void OnEnable()
		{
			if (this._shader == null)
			{
				base.enabled = false;
				return;
			}
			if (this.material_0 == null)
			{
				this.material_0 = new Material(this._shader);
			}
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_2));
			WaterForSSRv3.OnAdd += this.method_0;
			WaterForSSRv3.OnRemove += this.method_1;
			this.method_3();
		}

		// Token: 0x06005045 RID: 20549 RVA: 0x003C7B4C File Offset: 0x003C5D4C
		public void OnDisable()
		{
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_2));
			WaterForSSRv3.OnAdd -= this.method_0;
			WaterForSSRv3.OnRemove -= this.method_1;
			this.list_0.Clear();
			this.list_1.Clear();
			this.gclass1001_0.DestroyBuffers();
			if (this.material_0 != null)
			{
				UnityEngine.Object.Destroy(this.material_0);
				this.material_0 = null;
			}
		}

		// Token: 0x06005046 RID: 20550 RVA: 0x001AD6CE File Offset: 0x001AB8CE
		public void method_0(WaterForSSRv3 water)
		{
			if (!this.list_0.Contains(water))
			{
				this.list_0.Add(water);
			}
		}

		// Token: 0x06005047 RID: 20551 RVA: 0x001AD6EA File Offset: 0x001AB8EA
		public void method_1(WaterForSSRv3 water)
		{
			if (this.list_0.Contains(water))
			{
				this.list_0.Remove(water);
			}
		}

		// Token: 0x06005048 RID: 20552 RVA: 0x003C7BDC File Offset: 0x003C5DDC
		public void method_2(Camera camera)
		{
			if (!camera.CompareTag("MainCamera") && !camera.CompareTag("OpticCamera") && Application.isPlaying)
			{
				return;
			}
			CommandBuffer commandBuffer;
			if (this.gclass1001_0.UpdateOnPreCullRender(out commandBuffer) && this.method_4())
			{
				WaterRendererv3.smethod_1(camera, this);
				commandBuffer.Clear();
				this.list_1.Clear();
				commandBuffer.GetTemporaryRT(WaterRendererv3.int_0, -1, -1, 16, FilterMode.Point, RenderTextureFormat.ARGB32);
				commandBuffer.GetTemporaryRT(WaterRendererv3.int_1, -1, -1, 16, FilterMode.Point, RenderTextureFormat.ARGB32);
				WaterRendererv3.smethod_0(commandBuffer, WaterRendererv3.int_0, WaterRendererv3.int_1);
				commandBuffer.BeginSample("GBuffer Pass");
				commandBuffer.SetRenderTarget(WaterRendererv3.renderTargetIdentifier_0, BuiltinRenderTextureType.CameraTarget);
				foreach (WaterForSSRv3 waterForSSRv in this.list_0)
				{
					if (!(waterForSSRv == null) && waterForSSRv.isActiveAndEnabled)
					{
						WaterObject[] targets = waterForSSRv.Targets;
						MaterialPropertyBlock settingsBlock = waterForSSRv.GetSettingsBlock();
						foreach (WaterObject waterObject in targets)
						{
							if (waterObject.Enabled)
							{
								this.list_1.Add(waterObject);
								commandBuffer.DrawMesh(waterObject.Mesh, waterObject.TRS, this.material_0, 0, 0, settingsBlock);
							}
						}
					}
				}
				commandBuffer.EndSample("GBuffer Pass");
				commandBuffer.BeginSample("Alpha Restore Pass");
				commandBuffer.SetRenderTarget(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.ResolvedDepth);
				foreach (WaterObject waterObject2 in this.list_1)
				{
					commandBuffer.DrawMesh(waterObject2.Mesh, waterObject2.TRS, this.material_0, 0, 1);
				}
				commandBuffer.EndSample("Alpha Restore Pass");
				commandBuffer.ReleaseTemporaryRT(WaterRendererv3.int_0);
				commandBuffer.ReleaseTemporaryRT(WaterRendererv3.int_1);
				return;
			}
		}

		// Token: 0x06005049 RID: 20553 RVA: 0x003C7DE4 File Offset: 0x003C5FE4
		public void method_3()
		{
			foreach (WaterForSSRv3 water in GClass870.FindUnityObjectsOfType<WaterForSSRv3>())
			{
				this.method_0(water);
			}
		}

		// Token: 0x0600504A RID: 20554 RVA: 0x003C7E10 File Offset: 0x003C6010
		public bool method_4()
		{
			if (this.list_0.Count < 1)
			{
				return false;
			}
			for (int i = 0; i < this.list_0.Count; i++)
			{
				WaterForSSRv3 waterForSSRv = this.list_0[i];
				if (waterForSSRv != null && waterForSSRv.isActiveAndEnabled)
				{
					WaterObject[] targets = waterForSSRv.Targets;
					for (int j = 0; j < targets.Length; j++)
					{
						if (targets[j].Enabled)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0600504B RID: 20555 RVA: 0x003C7E84 File Offset: 0x003C6084
		public static void smethod_0(CommandBuffer buffer, int G0ID, int G2ID)
		{
			buffer.BeginSample("Init");
			buffer.Blit(BuiltinRenderTextureType.GBuffer0, G0ID);
			buffer.Blit(BuiltinRenderTextureType.GBuffer2, G2ID);
			buffer.SetGlobalTexture(G0ID, G0ID);
			buffer.SetGlobalTexture(G2ID, G2ID);
			buffer.EndSample("Init");
		}

		// Token: 0x0600504C RID: 20556 RVA: 0x001AD707 File Offset: 0x001AB907
		public static void DisableSnowMask(bool disable)
		{
			WaterRendererv3.bool_0 = disable;
		}

		// Token: 0x0600504D RID: 20557 RVA: 0x003C7EE8 File Offset: 0x003C60E8
		public static void smethod_1(Camera currentCamera, UnityEngine.Object owner)
		{
			if (WaterRendererv3.bool_0 != WaterRendererv3.bool_1)
			{
				WaterRendererv3.renderTargetIdentifier_0 = null;
			}
			if (WaterRendererv3.renderTargetIdentifier_0 == null)
			{
				if (WaterRendererv3.bool_0)
				{
					WaterRendererv3.renderTargetIdentifier_0 = new RenderTargetIdentifier[]
					{
						BuiltinRenderTextureType.GBuffer0,
						BuiltinRenderTextureType.GBuffer1,
						BuiltinRenderTextureType.GBuffer2,
						currentCamera.allowHDR ? BuiltinRenderTextureType.CameraTarget : BuiltinRenderTextureType.GBuffer3
					};
				}
				else
				{
					WaterRendererv3.renderTargetIdentifier_0 = new RenderTargetIdentifier[]
					{
						BuiltinRenderTextureType.GBuffer0,
						BuiltinRenderTextureType.GBuffer1,
						BuiltinRenderTextureType.GBuffer2,
						currentCamera.allowHDR ? BuiltinRenderTextureType.CameraTarget : BuiltinRenderTextureType.GBuffer3,
						Class679.Class679_0.method_1(currentCamera, owner)
					};
				}
				WaterRendererv3.bool_1 = WaterRendererv3.bool_0;
			}
			WaterRendererv3.renderTargetIdentifier_0[3] = (currentCamera.allowHDR ? BuiltinRenderTextureType.CameraTarget : BuiltinRenderTextureType.GBuffer3);
			if (!WaterRendererv3.bool_1)
			{
				WaterRendererv3.renderTargetIdentifier_0[4] = Class679.Class679_0.method_1(currentCamera, owner);
			}
		}

		// Token: 0x040046EC RID: 18156
		private static readonly int int_0 = Shader.PropertyToID("_WaterForSSR_SavedG0");

		// Token: 0x040046ED RID: 18157
		private static readonly int int_1 = Shader.PropertyToID("_WaterForSSR_SavedG2");

		// Token: 0x040046EE RID: 18158
		private static RenderTargetIdentifier[] renderTargetIdentifier_0;

		// Token: 0x040046EF RID: 18159
		private readonly GClass1001 gclass1001_0 = new GClass1001("Draw Water v3", CameraEvent.BeforeReflections);

		// Token: 0x040046F0 RID: 18160
		private readonly List<WaterForSSRv3> list_0 = new List<WaterForSSRv3>();

		// Token: 0x040046F1 RID: 18161
		private readonly List<WaterObject> list_1 = new List<WaterObject>();

		// Token: 0x040046F2 RID: 18162
		private static bool bool_0 = false;

		// Token: 0x040046F3 RID: 18163
		private static bool bool_1 = false;

		// Token: 0x040046F4 RID: 18164
		[SerializeField]
		private Shader _shader;

		// Token: 0x040046F5 RID: 18165
		private Material material_0;

		// Token: 0x040046F6 RID: 18166
		private const string string_0 = "GBuffer Pass";

		// Token: 0x040046F7 RID: 18167
		private const string string_1 = "Alpha Restore Pass";

		// Token: 0x040046F8 RID: 18168
		private const string string_2 = "Init";
	}
}
