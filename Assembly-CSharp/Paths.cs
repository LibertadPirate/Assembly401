using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x020006E2 RID: 1762
public class Paths : MonoBehaviour
{
	// Token: 0x06003A3B RID: 14907 RVA: 0x00352E34 File Offset: 0x00351034
	public void Start()
	{
		this.target.DOPath(this.waypoints, 4f, this.pathType, PathMode.Full3D, 10, null).SetOptions(true, AxisConstraint.None, AxisConstraint.None).SetLookAt(0.001f, null, null).SetEase(Ease.Linear).SetLoops(-1);
	}

	// Token: 0x04002E91 RID: 11921
	public Transform target;

	// Token: 0x04002E92 RID: 11922
	public PathType pathType = PathType.CatmullRom;

	// Token: 0x04002E93 RID: 11923
	public Vector3[] waypoints = new Vector3[]
	{
		new Vector3(4f, 2f, 6f),
		new Vector3(8f, 6f, 14f),
		new Vector3(4f, 6f, 14f),
		new Vector3(0f, 6f, 6f),
		new Vector3(-3f, 0f, 0f)
	};
}
