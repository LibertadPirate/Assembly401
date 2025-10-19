using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.CameraControl
{
	// Token: 0x02001C8D RID: 7309
	public class OpticRetrice : MonoBehaviour
	{
		// Token: 0x1700267A RID: 9850
		// (get) Token: 0x0600DD72 RID: 56690 RVA: 0x0020A790 File Offset: 0x00208990
		public SkinnedMeshRenderer Renderer
		{
			get
			{
				return this._renderer;
			}
		}

		// Token: 0x1700267B RID: 9851
		// (get) Token: 0x0600DD73 RID: 56691 RVA: 0x0020A798 File Offset: 0x00208998
		public bool CanUpdate
		{
			get
			{
				return this.bool_0;
			}
		}

		// Token: 0x0600DD74 RID: 56692 RVA: 0x00587F34 File Offset: 0x00586134
		public void SetOpticSight(OpticSight opticSight)
		{
			this.bool_0 = (opticSight != null);
			if (!this.bool_0)
			{
				this._renderer.gameObject.SetActive(false);
				this._renderer.sharedMesh = null;
				return;
			}
			ScopeReticle reticle = opticSight.ScopeData.Reticle;
			this.bool_0 &= (reticle != null && reticle.Mesh != null);
			if (!this.bool_0)
			{
				return;
			}
			this.material_0 = reticle.Material;
			this._renderer.sharedMesh = reticle.Mesh;
			this._renderer.gameObject.SetActive(true);
		}

		// Token: 0x0600DD75 RID: 56693 RVA: 0x00587FDC File Offset: 0x005861DC
		public void UpdateTransform(OpticSight opticSight)
		{
			ScopeReticle reticle = opticSight.ScopeData.Reticle;
			this._renderer.transform.localPosition = reticle.Position;
			this._renderer.transform.localEulerAngles = reticle.Rotation;
			this.float_1 = reticle.Scale * 0.1f;
		}

		// Token: 0x0600DD76 RID: 56694 RVA: 0x0020A7A0 File Offset: 0x002089A0
		public void Clear()
		{
			if (this.commandBuffer_0 != null)
			{
				this.commandBuffer_0.Clear();
			}
		}

		// Token: 0x0600DD77 RID: 56695 RVA: 0x0020A7B5 File Offset: 0x002089B5
		public void Awake()
		{
			this.method_0();
		}

		// Token: 0x0600DD78 RID: 56696 RVA: 0x00588034 File Offset: 0x00586234
		public void method_0()
		{
			this.commandBuffer_0 = new CommandBuffer
			{
				name = "Retrice Buffer"
			};
			this.camera_0 = base.GetComponent<Camera>();
			this.camera_0.RemoveCommandBuffer(this._cameraEvent, this.commandBuffer_0);
			this.camera_0.AddCommandBuffer(this._cameraEvent, this.commandBuffer_0);
		}

		// Token: 0x0600DD79 RID: 56697 RVA: 0x00588094 File Offset: 0x00586294
		public void OnPreCull()
		{
			if (!this.bool_0)
			{
				this.commandBuffer_0.Clear();
				return;
			}
			if (this._renderer == null)
			{
				this.commandBuffer_0.Clear();
				return;
			}
			if (this.commandBuffer_0 != null)
			{
				this.commandBuffer_0.Clear();
				this.commandBuffer_0.SetGlobalFloat(OpticRetrice.int_1, this.float_1);
				this.commandBuffer_0.SetGlobalMatrix(OpticRetrice.int_0, GL.GetGPUProjectionMatrix(this.camera_0.nonJitteredProjectionMatrix, true));
				this.commandBuffer_0.DrawRenderer(this._renderer, this.material_0, 0, 0);
			}
		}

		// Token: 0x0600DD7A RID: 56698 RVA: 0x0020A7BD File Offset: 0x002089BD
		public void OnDisable()
		{
			this.Clear();
			this._renderer.gameObject.SetActive(false);
		}

		// Token: 0x0600DD7B RID: 56699 RVA: 0x0020A7D6 File Offset: 0x002089D6
		public void OnDestroy()
		{
			if (this.commandBuffer_0 != null)
			{
				this.commandBuffer_0.Clear();
				this.commandBuffer_0 = null;
			}
		}

		// Token: 0x0400A8AE RID: 43182
		private static readonly int int_0 = Shader.PropertyToID("_NonJitteredProj");

		// Token: 0x0400A8AF RID: 43183
		private static readonly int int_1 = Shader.PropertyToID("_Scale");

		// Token: 0x0400A8B0 RID: 43184
		private const float float_0 = 0.1f;

		// Token: 0x0400A8B1 RID: 43185
		private CommandBuffer commandBuffer_0;

		// Token: 0x0400A8B2 RID: 43186
		private Camera camera_0;

		// Token: 0x0400A8B3 RID: 43187
		private Material material_0;

		// Token: 0x0400A8B4 RID: 43188
		private float float_1 = 1f;

		// Token: 0x0400A8B5 RID: 43189
		private bool bool_0;

		// Token: 0x0400A8B6 RID: 43190
		[SerializeField]
		private SkinnedMeshRenderer _renderer;

		// Token: 0x0400A8B7 RID: 43191
		[SerializeField]
		private CameraEvent _cameraEvent = CameraEvent.BeforeImageEffectsOpaque;
	}
}
