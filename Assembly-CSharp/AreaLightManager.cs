using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000856 RID: 2134
[RequireComponent(typeof(Camera))]
public class AreaLightManager : MonoBehaviour
{
	// Token: 0x06004504 RID: 17668 RVA: 0x00380D50 File Offset: 0x0037EF50
	public void Awake()
	{
		this.material_0 = new Material(this.ClearStencilShader);
		this.material_0.SetFloat("_StencilValue", 192f);
		this.camera_0 = base.GetComponent<Camera>();
		this.mesh_0 = AmbientLight.GetQuadMesh();
		this.commandBuffer_0 = new CommandBuffer
		{
			name = "ClearStencil For AreaLight"
		};
		this.commandBuffer_0.DrawMesh(this.mesh_0, Matrix4x4.identity, this.material_0);
		this.camera_0.AddCommandBuffer(CameraEvent.AfterImageEffectsOpaque, this.commandBuffer_0);
	}

	// Token: 0x040038DB RID: 14555
	[SerializeField]
	private Shader ClearStencilShader;

	// Token: 0x040038DC RID: 14556
	private const int int_0 = 192;

	// Token: 0x040038DD RID: 14557
	private Material material_0;

	// Token: 0x040038DE RID: 14558
	private CommandBuffer commandBuffer_0;

	// Token: 0x040038DF RID: 14559
	private Camera camera_0;

	// Token: 0x040038E0 RID: 14560
	private Mesh mesh_0;
}
