using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200089C RID: 2204
[ExecuteInEditMode]
public class HighLightMesh : MonoBehaviour
{
	// Token: 0x060047C5 RID: 18373 RVA: 0x00393494 File Offset: 0x00391694
	public void Awake()
	{
		this.camera_0 = base.GetComponent<Camera>();
		this.renderTexture_0 = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.R8);
		this.Mat.SetColor(HighLightMesh.int_2, this.Color);
		this.Mat.SetTexture(HighLightMesh.int_4, this.renderTexture_0);
		this.commandBuffer_0 = new CommandBuffer
		{
			name = "HighLight"
		};
		this.camera_0.RemoveCommandBuffer(CameraEvent.AfterImageEffectsOpaque, this.commandBuffer_0);
		this.camera_0.AddCommandBuffer(CameraEvent.AfterImageEffectsOpaque, this.commandBuffer_0);
	}

	// Token: 0x060047C6 RID: 18374 RVA: 0x00393530 File Offset: 0x00391730
	public void Update()
	{
		if (this.color_0 != this.Color)
		{
			this.color_0 = this.Color;
			this.Mat.SetColor(HighLightMesh.int_2, this.Color);
		}
		if (this.int_0 != this.camera_0.pixelWidth || this.int_1 != this.camera_0.pixelHeight || Math.Abs(this.float_0 - this.LineWidth) > Mathf.Epsilon)
		{
			this.int_0 = this.camera_0.pixelWidth;
			this.int_1 = this.camera_0.pixelHeight;
			this.float_0 = this.LineWidth;
			this.Mat.SetVector(HighLightMesh.int_3, new Vector4(this.LineWidth / (float)this.camera_0.pixelWidth, this.LineWidth / (float)this.camera_0.pixelHeight, 0f, 0f));
		}
		if (this.transform_0 != this.Target)
		{
			this.transform_0 = this.Target;
			Renderer[] componentsInChildren = this.Target.GetComponentsInChildren<Renderer>(false);
			LinkedList<HighLightMesh.Class617> linkedList = new LinkedList<HighLightMesh.Class617>();
			foreach (Renderer renderer in componentsInChildren)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = renderer as SkinnedMeshRenderer;
				if (skinnedMeshRenderer != null && skinnedMeshRenderer.enabled)
				{
					linkedList.AddLast(new HighLightMesh.Class617(null, skinnedMeshRenderer.transform, skinnedMeshRenderer));
				}
				else if (renderer is MeshRenderer && renderer.enabled)
				{
					linkedList.AddLast(new HighLightMesh.Class617(renderer.GetComponent<MeshFilter>().sharedMesh, renderer.transform, null));
				}
			}
			this.class617_0 = new HighLightMesh.Class617[linkedList.Count];
			linkedList.CopyTo(this.class617_0, 0);
		}
		this.commandBuffer_0.Clear();
		this.commandBuffer_0.SetRenderTarget(this.renderTexture_0);
		this.commandBuffer_0.ClearRenderTarget(false, true, Color.black);
		if (this.Always)
		{
			this.method_0(3);
		}
		else
		{
			this.method_0(1);
			this.method_0(2);
		}
		this.commandBuffer_0.SetRenderTarget(BuiltinRenderTextureType.CameraTarget);
		this.commandBuffer_0.GetTemporaryRT(HighLightMesh.int_5, -1, -1);
		this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, HighLightMesh.int_5, this.Mat, 4);
		this.commandBuffer_0.Blit(HighLightMesh.int_5, BuiltinRenderTextureType.CameraTarget);
		this.commandBuffer_0.ReleaseTemporaryRT(HighLightMesh.int_5);
	}

	// Token: 0x060047C7 RID: 18375 RVA: 0x003937AC File Offset: 0x003919AC
	public void method_0(int pass)
	{
		if (this.class617_0 == null)
		{
			return;
		}
		HighLightMesh.Class617[] array = this.class617_0;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Draw(this.commandBuffer_0, this.Mat, pass);
		}
	}

	// Token: 0x060047C8 RID: 18376 RVA: 0x001A79A9 File Offset: 0x001A5BA9
	public void OnDisable()
	{
		this.commandBuffer_0.Clear();
		this.transform_0 = null;
	}

	// Token: 0x060047C9 RID: 18377 RVA: 0x001A79BD File Offset: 0x001A5BBD
	public void OnDestroy()
	{
		if (this.renderTexture_0)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_0);
		}
		this.transform_0 = null;
	}

	// Token: 0x04003D04 RID: 15620
	[SerializeField]
	private Material Mat;

	// Token: 0x04003D05 RID: 15621
	public Color Color;

	// Token: 0x04003D06 RID: 15622
	public float LineWidth;

	// Token: 0x04003D07 RID: 15623
	public bool Always;

	// Token: 0x04003D08 RID: 15624
	public Transform Target;

	// Token: 0x04003D09 RID: 15625
	private Transform transform_0;

	// Token: 0x04003D0A RID: 15626
	private float float_0;

	// Token: 0x04003D0B RID: 15627
	private Color color_0;

	// Token: 0x04003D0C RID: 15628
	private HighLightMesh.Class617[] class617_0;

	// Token: 0x04003D0D RID: 15629
	private int int_0;

	// Token: 0x04003D0E RID: 15630
	private int int_1;

	// Token: 0x04003D0F RID: 15631
	private static readonly int int_2 = Shader.PropertyToID("_Color");

	// Token: 0x04003D10 RID: 15632
	private static readonly int int_3 = Shader.PropertyToID("_Offset");

	// Token: 0x04003D11 RID: 15633
	private static readonly int int_4 = Shader.PropertyToID("_MaskRT");

	// Token: 0x04003D12 RID: 15634
	private static readonly int int_5 = Shader.PropertyToID("_FinalRT");

	// Token: 0x04003D13 RID: 15635
	private Camera camera_0;

	// Token: 0x04003D14 RID: 15636
	private CommandBuffer commandBuffer_0;

	// Token: 0x04003D15 RID: 15637
	private RenderTexture renderTexture_0;

	// Token: 0x0200255A RID: 9562
	public class Class617
	{
		// Token: 0x060116AE RID: 71342 RVA: 0x0065FC3C File Offset: 0x0065DE3C
		public Class617([CanBeNull] Mesh mesh, Transform transform, [CanBeNull] SkinnedMeshRenderer smr = null)
		{
			this.Mesh_0 = mesh;
			this.Transform_0 = transform;
			this.SkinnedMeshRenderer_0 = smr;
			if (this.SkinnedMeshRenderer_0 == null)
			{
				return;
			}
			Mesh sharedMesh = this.SkinnedMeshRenderer_0.sharedMesh;
			this.Mesh_0 = new Mesh
			{
				vertices = sharedMesh.vertices,
				triangles = sharedMesh.triangles,
				bindposes = sharedMesh.bindposes,
				boneWeights = sharedMesh.boneWeights,
				name = "HighLightMesh _mesh"
			};
		}

		// Token: 0x060116AF RID: 71343 RVA: 0x0065FCC8 File Offset: 0x0065DEC8
		public void Draw(CommandBuffer cmd, Material mat, int pass)
		{
			if (!(this.Mesh_0 == null) && !(this.Transform_0 == null))
			{
				if (this.SkinnedMeshRenderer_0 != null)
				{
					this.SkinnedMeshRenderer_0.BakeMesh(this.Mesh_0);
				}
				cmd.DrawMesh(this.Mesh_0, this.Transform_0.localToWorldMatrix, mat, 0, pass);
				return;
			}
		}

		// Token: 0x0400DC1B RID: 56347
		[CanBeNull]
		[NonSerialized]
		public Mesh Mesh_0;

		// Token: 0x0400DC1C RID: 56348
		[NonSerialized]
		public Transform Transform_0;

		// Token: 0x0400DC1D RID: 56349
		[CanBeNull]
		[NonSerialized]
		public SkinnedMeshRenderer SkinnedMeshRenderer_0;
	}
}
