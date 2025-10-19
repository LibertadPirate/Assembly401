using System;
using UnityEngine;

// Token: 0x020006DF RID: 1759
public class DragTarget : MonoBehaviour
{
	// Token: 0x06003A2F RID: 14895 RVA: 0x0019E05E File Offset: 0x0019C25E
	public void Start()
	{
		this.transform_0 = base.transform;
		this.camera_0 = Camera.main;
	}

	// Token: 0x06003A30 RID: 14896 RVA: 0x00352C50 File Offset: 0x00350E50
	public void OnMouseDown()
	{
		Vector2 vector = Input.mousePosition;
		float z = this.camera_0.WorldToScreenPoint(this.transform_0.position).z;
		Vector3 b = this.camera_0.ScreenToWorldPoint(new Vector3(vector.x, vector.y, z));
		this.vector3_0 = this.transform_0.position - b;
	}

	// Token: 0x06003A31 RID: 14897 RVA: 0x00352CBC File Offset: 0x00350EBC
	public void OnMouseDrag()
	{
		Vector2 vector = Input.mousePosition;
		float z = this.camera_0.WorldToScreenPoint(this.transform_0.position).z;
		this.transform_0.position = this.camera_0.ScreenToWorldPoint(new Vector3(vector.x, vector.y, z)) + this.vector3_0;
	}

	// Token: 0x04002E86 RID: 11910
	private Transform transform_0;

	// Token: 0x04002E87 RID: 11911
	private Camera camera_0;

	// Token: 0x04002E88 RID: 11912
	private Vector3 vector3_0;
}
