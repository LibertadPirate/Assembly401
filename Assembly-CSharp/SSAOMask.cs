using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020008E7 RID: 2279
[RequireComponent(typeof(Camera))]
[ExecuteAlways]
[DisallowMultipleComponent]
public class SSAOMask : MonoBehaviour
{
	// Token: 0x060049D4 RID: 18900 RVA: 0x003A2850 File Offset: 0x003A0A50
	public void Start()
	{
		if (SSAOMask.mesh_0 == null)
		{
			SSAOMask.mesh_0 = SSAOMask.GetQuadMesh(0.1f);
		}
		if (this._maskShader == null)
		{
			this._maskShader = GClass872.Find("Hidden/SSAOMask");
		}
		this.commandBuffer_0 = new CommandBuffer();
		this.commandBuffer_0.name = "SSAO Mask";
		this.camera_0 = base.GetComponent<Camera>();
		this.ssaa_0 = base.GetComponent<SSAA>();
		this.camera_0.RemoveCommandBuffer(this.cameraEvent_0, this.commandBuffer_0);
		this.camera_0.AddCommandBuffer(this.cameraEvent_0, this.commandBuffer_0);
		this.material_0 = new Material(this._maskShader);
		int num = this.ssaa_0 ? this.ssaa_0.GetInputWidth() : this.camera_0.pixelWidth;
		int num2 = this.ssaa_0 ? this.ssaa_0.GetInputHeight() : this.camera_0.pixelHeight;
		this.int_0 = num2;
		this.int_1 = num;
		this.method_0();
	}

	// Token: 0x060049D5 RID: 18901 RVA: 0x003A296C File Offset: 0x003A0B6C
	public void method_0()
	{
		if (this.commandBuffer_0 == null)
		{
			return;
		}
		this.commandBuffer_0.Clear();
		if (this.renderTexture_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_0);
		}
		int width = this.ssaa_0 ? this.ssaa_0.GetInputWidth() : this.camera_0.pixelWidth;
		int height = this.ssaa_0 ? this.ssaa_0.GetInputHeight() : this.camera_0.pixelHeight;
		this.renderTexture_0 = new RenderTexture(width, height, 0, RenderTextureFormat.R8)
		{
			name = "SSAOMask _maskTexture " + this.camera_0.name
		};
		this.commandBuffer_0.SetRenderTarget(this.renderTexture_0, BuiltinRenderTextureType.CurrentActive);
		this.commandBuffer_0.ClearRenderTarget(false, true, Color.white);
		this.commandBuffer_0.DrawMesh(SSAOMask.mesh_0, SSAOMask.matrix4x4_0, this.material_0);
		Shader.SetGlobalTexture(SSAOMask.int_2, this.renderTexture_0);
	}

	// Token: 0x060049D6 RID: 18902 RVA: 0x003A2A78 File Offset: 0x003A0C78
	public void OnPreCull()
	{
		if (this.camera_0 == null)
		{
			return;
		}
		int num = this.ssaa_0 ? this.ssaa_0.GetInputWidth() : this.camera_0.pixelWidth;
		int num2 = this.ssaa_0 ? this.ssaa_0.GetInputHeight() : this.camera_0.pixelHeight;
		if (num2 != this.int_0 || num != this.int_1)
		{
			this.int_0 = num2;
			this.int_1 = num;
			this.method_0();
		}
	}

	// Token: 0x060049D7 RID: 18903 RVA: 0x001A8F0D File Offset: 0x001A710D
	public void OnDestroy()
	{
		if (this.commandBuffer_0 != null)
		{
			this.camera_0.RemoveCommandBuffer(this.cameraEvent_0, this.commandBuffer_0);
		}
		if (this.renderTexture_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_0);
		}
	}

	// Token: 0x060049D8 RID: 18904 RVA: 0x003A2B08 File Offset: 0x003A0D08
	public static Mesh GetQuadMesh(float z = 0.1f)
	{
		Vector3[] vertices = new Vector3[]
		{
			new Vector3(-1f, -1f, z),
			new Vector3(1f, -1f, z),
			new Vector3(-1f, 1f, z),
			new Vector3(1f, 1f, z)
		};
		Vector2[] uv = new Vector2[]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		};
		int[] triangles = new int[]
		{
			0,
			1,
			3,
			3,
			2,
			0
		};
		Mesh mesh = new Mesh();
		mesh.vertices = vertices;
		mesh.uv = uv;
		mesh.triangles = triangles;
		mesh.RecalculateBounds();
		mesh.name = "QuadMeshForAmbientLight";
		return mesh;
	}

	// Token: 0x04003FA9 RID: 16297
	[SerializeField]
	private Shader _maskShader;

	// Token: 0x04003FAA RID: 16298
	private static Mesh mesh_0;

	// Token: 0x04003FAB RID: 16299
	private static readonly Matrix4x4 matrix4x4_0 = Matrix4x4.identity;

	// Token: 0x04003FAC RID: 16300
	private Camera camera_0;

	// Token: 0x04003FAD RID: 16301
	private SSAA ssaa_0;

	// Token: 0x04003FAE RID: 16302
	private CameraEvent cameraEvent_0 = CameraEvent.BeforeLighting;

	// Token: 0x04003FAF RID: 16303
	private CommandBuffer commandBuffer_0;

	// Token: 0x04003FB0 RID: 16304
	private RenderTexture renderTexture_0;

	// Token: 0x04003FB1 RID: 16305
	private Material material_0;

	// Token: 0x04003FB2 RID: 16306
	private int int_0;

	// Token: 0x04003FB3 RID: 16307
	private int int_1;

	// Token: 0x04003FB4 RID: 16308
	private static readonly int int_2 = Shader.PropertyToID("_SSAOMask");
}
