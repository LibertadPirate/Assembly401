using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.PostEffects
{
	// Token: 0x020012FF RID: 4863
	[RequireComponent(typeof(Camera))]
	[DisallowMultipleComponent]
	public class OpticCullingMask : MonoBehaviour
	{
		// Token: 0x06009C78 RID: 40056 RVA: 0x004D6920 File Offset: 0x004D4B20
		public void Awake()
		{
			if (OpticCullingMask.mesh_0 == null)
			{
				OpticCullingMask.mesh_0 = SSAOMask.GetQuadMesh(0f);
			}
			if (this._cullingMaskShader == null)
			{
				this._cullingMaskShader = GClass872.Find("Hidden/OpticCullingMask");
			}
			this.material_0 = new Material(this._cullingMaskShader);
			this.int_0 = Shader.PropertyToID("_MaskScale");
			this.UpdateParameters();
			this.commandBuffer_0 = new CommandBuffer
			{
				name = "Optic Culling Mask"
			};
			this.commandBuffer_0.SetRenderTarget(BuiltinRenderTextureType.CameraTarget);
			this.commandBuffer_0.DrawMesh(OpticCullingMask.mesh_0, OpticCullingMask.matrix4x4_0, this.material_0);
			this.camera_0 = base.GetComponent<Camera>();
			this.camera_0.AddCommandBuffer(this.cameraEvent_0, this.commandBuffer_0);
		}

		// Token: 0x06009C79 RID: 40057 RVA: 0x001DFBD2 File Offset: 0x001DDDD2
		public void OnDestroy()
		{
			CommandBuffer commandBuffer = this.commandBuffer_0;
			if (commandBuffer == null)
			{
				return;
			}
			commandBuffer.Release();
		}

		// Token: 0x06009C7A RID: 40058 RVA: 0x001DFBE4 File Offset: 0x001DDDE4
		public void UpdateParameters()
		{
			if (this.material_0 != null)
			{
				this.material_0.SetFloat(this.int_0, this._maskScale);
			}
		}

		// Token: 0x04007EE4 RID: 32484
		[SerializeField]
		private Shader _cullingMaskShader;

		// Token: 0x04007EE5 RID: 32485
		[SerializeField]
		[Range(0f, 2f)]
		public float _maskScale = 1f;

		// Token: 0x04007EE6 RID: 32486
		private static Mesh mesh_0;

		// Token: 0x04007EE7 RID: 32487
		private static readonly Matrix4x4 matrix4x4_0 = Matrix4x4.identity;

		// Token: 0x04007EE8 RID: 32488
		private Camera camera_0;

		// Token: 0x04007EE9 RID: 32489
		private Material material_0;

		// Token: 0x04007EEA RID: 32490
		private CameraEvent cameraEvent_0 = CameraEvent.BeforeGBuffer;

		// Token: 0x04007EEB RID: 32491
		private CommandBuffer commandBuffer_0;

		// Token: 0x04007EEC RID: 32492
		private int int_0;
	}
}
