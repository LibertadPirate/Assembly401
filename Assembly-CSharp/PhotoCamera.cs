using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x0200096B RID: 2411
public class PhotoCamera : MonoBehaviour
{
	// Token: 0x140000F6 RID: 246
	// (add) Token: 0x06004EA9 RID: 20137 RVA: 0x003BF770 File Offset: 0x003BD970
	// (remove) Token: 0x06004EAA RID: 20138 RVA: 0x003BF7A8 File Offset: 0x003BD9A8
	public event PhotoCamera.GDelegate35 OnTextureRenderFinished
	{
		[CompilerGenerated]
		add
		{
			PhotoCamera.GDelegate35 gdelegate = this.gdelegate35_0;
			PhotoCamera.GDelegate35 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				PhotoCamera.GDelegate35 value2 = (PhotoCamera.GDelegate35)Delegate.Combine(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<PhotoCamera.GDelegate35>(ref this.gdelegate35_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
		[CompilerGenerated]
		remove
		{
			PhotoCamera.GDelegate35 gdelegate = this.gdelegate35_0;
			PhotoCamera.GDelegate35 gdelegate2;
			do
			{
				gdelegate2 = gdelegate;
				PhotoCamera.GDelegate35 value2 = (PhotoCamera.GDelegate35)Delegate.Remove(gdelegate2, value);
				gdelegate = Interlocked.CompareExchange<PhotoCamera.GDelegate35>(ref this.gdelegate35_0, value2, gdelegate2);
			}
			while (gdelegate != gdelegate2);
		}
	}

	// Token: 0x06004EAB RID: 20139 RVA: 0x003BF7E0 File Offset: 0x003BD9E0
	public void Awake()
	{
		this.int_0 = LayerMask.NameToLayer("PhotoLayer");
		this.camera_0 = base.gameObject.AddComponent<Camera>();
		this.camera_0.backgroundColor = new Color(1f, 0f, 0f, 0f);
		this.camera_0.orthographic = true;
		this.camera_0.cullingMask = 1 << this.int_0;
		this.camera_0.enabled = false;
		this.light_0 = base.gameObject.AddComponent<Light>();
		this.light_0.type = LightType.Directional;
		this.light_0.color = Color.white;
		this.light_0.enabled = false;
		this.matrix4x4_0 = Matrix4x4.TRS(base.transform.position + this.vector3_0, Quaternion.identity, Vector3.one);
		Debug.Log(this.matrix4x4_0);
	}

	// Token: 0x06004EAC RID: 20140 RVA: 0x003BF8D4 File Offset: 0x003BDAD4
	public void MakeTexture(GameObject gObject, Action<Texture> callback, int cameraOrthoSize, Vector2 renderTextureSize)
	{
		this.camera_0.enabled = true;
		this.renderTexture_0 = new RenderTexture(Mathf.FloorToInt((float)(base.GetComponent<Camera>().pixelWidth * 2)), Mathf.FloorToInt((float)(base.GetComponent<Camera>().pixelHeight * 2)), 24);
		this.renderTexture_0.name = "PhotoCamera RT";
		this.camera_0.targetTexture = this.renderTexture_0;
		this.camera_0.orthographicSize = 0.5f;
		this.gameObject_0 = gObject;
		this.action_0 = callback;
		this.bool_0 = true;
	}

	// Token: 0x06004EAD RID: 20141 RVA: 0x001AC56E File Offset: 0x001AA76E
	public void OnPreCull()
	{
		if (this.bool_0)
		{
			this.light_0.enabled = true;
			this.method_0(this.gameObject_0.transform);
			this.bool_0 = false;
			this.bool_1 = true;
		}
	}

	// Token: 0x06004EAE RID: 20142 RVA: 0x003BF968 File Offset: 0x003BDB68
	public void method_0(Transform t)
	{
		foreach (object obj in t)
		{
			Transform transform = (Transform)obj;
			this.method_0(transform);
			MeshFilter component = transform.gameObject.GetComponent<MeshFilter>();
			MeshRenderer component2 = transform.gameObject.GetComponent<MeshRenderer>();
			if (component != null && component2 != null)
			{
				if (component.sharedMesh.subMeshCount == 1)
				{
					Debug.Log(component.sharedMesh);
					Matrix4x4 matrix = this.matrix4x4_0 * transform.localToWorldMatrix;
					Graphics.DrawMesh(component.sharedMesh, matrix, component2.sharedMaterial, this.int_0, this.camera_0);
					Debug.Log(" m1 " + transform.localToWorldMatrix.ToString());
					string str = " m2 ";
					Matrix4x4 matrix4x = this.matrix4x4_0;
					Debug.Log(str + matrix4x.ToString());
					Debug.Log(" result " + (this.matrix4x4_0 * transform.localToWorldMatrix).ToString());
					Debug.Log(matrix.GetColumn(3));
				}
				else
				{
					for (int i = 0; i < component.sharedMesh.subMeshCount; i++)
					{
						Mesh sharedMesh = component.sharedMesh;
						Debug.Log(((sharedMesh != null) ? sharedMesh.ToString() : null) + " complex " + component.sharedMesh.subMeshCount.ToString());
						int num = (i < component2.sharedMaterials.Length) ? i : (component2.sharedMaterials.Length - 1);
						Graphics.DrawMesh(this.method_1(component.sharedMesh.GetTriangles(i), component.sharedMesh), transform.localToWorldMatrix * this.camera_0.worldToCameraMatrix * this.camera_0.projectionMatrix, component2.sharedMaterials[num], this.int_0, this.camera_0);
					}
				}
			}
		}
	}

	// Token: 0x06004EAF RID: 20143 RVA: 0x003BFBA8 File Offset: 0x003BDDA8
	public Mesh method_1(int[] triangles, Mesh originalMesh)
	{
		Mesh mesh = new Mesh();
		mesh.name = "PhotoCamera GetMeshFromSubmesh";
		mesh.Clear();
		mesh.vertices = originalMesh.vertices;
		mesh.uv = originalMesh.uv;
		mesh.uv2 = originalMesh.uv2;
		mesh.uv2 = originalMesh.uv2;
		mesh.colors = originalMesh.colors;
		mesh.normals = originalMesh.normals;
		mesh.triangles = triangles;
		mesh.tangents = originalMesh.tangents;
		return mesh;
	}

	// Token: 0x06004EB0 RID: 20144 RVA: 0x003BFC28 File Offset: 0x003BDE28
	public void OnPostRender()
	{
		if (!this.bool_1)
		{
			return;
		}
		this.light_0.enabled = false;
		this.action_0(this.renderTexture_0);
		if (this.gdelegate35_0 != null)
		{
			this.gdelegate35_0(this);
		}
		base.GetComponent<Camera>().targetTexture = null;
		base.GetComponent<Camera>().enabled = false;
		this.bool_1 = false;
	}

	// Token: 0x040045DD RID: 17885
	private RenderTexture renderTexture_0;

	// Token: 0x040045DE RID: 17886
	private Camera camera_0;

	// Token: 0x040045DF RID: 17887
	private bool bool_0;

	// Token: 0x040045E0 RID: 17888
	private bool bool_1;

	// Token: 0x040045E1 RID: 17889
	private int int_0;

	// Token: 0x040045E2 RID: 17890
	private Vector3 vector3_0 = new Vector3(0f, 0f, 5f);

	// Token: 0x040045E3 RID: 17891
	[CompilerGenerated]
	private PhotoCamera.GDelegate35 gdelegate35_0;

	// Token: 0x040045E4 RID: 17892
	private Action<Texture> action_0;

	// Token: 0x040045E5 RID: 17893
	private GameObject gameObject_0;

	// Token: 0x040045E6 RID: 17894
	private Matrix4x4 matrix4x4_0;

	// Token: 0x040045E7 RID: 17895
	private Light light_0;

	// Token: 0x020025F4 RID: 9716
	// (Invoke) Token: 0x0601185B RID: 71771
	public delegate void GDelegate35(PhotoCamera sender);
}
