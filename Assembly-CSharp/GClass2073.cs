using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

// Token: 0x020010BA RID: 4282
public class GClass2073
{
	// Token: 0x06008617 RID: 34327 RVA: 0x0048BACC File Offset: 0x00489CCC
	public void ValidateAllLights(IEnumerable<Transform> tactical, Transform camTr)
	{
		foreach (Transform transform in this.Dictionary_0.Keys.ToList<Transform>())
		{
			if (transform == null)
			{
				this.Dictionary_0.Remove(transform);
			}
		}
		Transform[] array = (tactical as Transform[]) ?? tactical.ToArray<Transform>();
		foreach (Transform tactical2 in this.Dictionary_0.Keys.Except(array).ToArray<Transform>())
		{
			this.RemoveLight(tactical2);
		}
		foreach (Transform tactical3 in array)
		{
			this.AddLight(tactical3, camTr);
		}
	}

	// Token: 0x06008618 RID: 34328 RVA: 0x0048BBA4 File Offset: 0x00489DA4
	public void AddLight(Transform tactical, Transform camTr)
	{
		GClass2073.Struct331 @struct;
		@struct.gclass2073_0 = this;
		@struct.camTr = camTr;
		foreach (Light light in tactical.GetComponentsInChildren<Light>(true))
		{
			this.method_1(light.transform, ref @struct);
		}
		foreach (LaserBeam laserBeam in tactical.GetComponentsInChildren<LaserBeam>(true))
		{
			this.method_1(laserBeam.transform, ref @struct);
		}
		MeshRenderer[] componentsInChildren3 = tactical.GetComponentsInChildren<MeshRenderer>(true);
		for (int i = 0; i < componentsInChildren3.Length; i++)
		{
			componentsInChildren3[i].enabled = false;
		}
	}

	// Token: 0x06008619 RID: 34329 RVA: 0x0048BC38 File Offset: 0x00489E38
	public void RemoveLight(Transform tactical)
	{
		foreach (Light light in tactical.GetComponentsInChildren<Light>(true))
		{
			this.method_2(light.transform);
		}
		foreach (LaserBeam laserBeam in tactical.GetComponentsInChildren<LaserBeam>(true))
		{
			this.method_2(laserBeam.transform);
		}
		MeshRenderer[] componentsInChildren3 = tactical.GetComponentsInChildren<MeshRenderer>(true);
		for (int i = 0; i < componentsInChildren3.Length; i++)
		{
			componentsInChildren3[i].enabled = false;
		}
	}

	// Token: 0x0600861A RID: 34330 RVA: 0x0048BCB8 File Offset: 0x00489EB8
	public void SetPause(bool pause)
	{
		this.Bool_0 = pause;
		if (!this.Bool_0)
		{
			return;
		}
		foreach (KeyValuePair<Transform, ValueTuple<Vector3, Vector3, bool>> keyValuePair in this.Dictionary_0)
		{
			Transform transform;
			ValueTuple<Vector3, Vector3, bool> valueTuple;
			keyValuePair.Deconstruct(out transform, out valueTuple);
			ValueTuple<Vector3, Vector3, bool> valueTuple2 = valueTuple;
			Transform transform2 = transform;
			Vector3 item = valueTuple2.Item1;
			Vector3 item2 = valueTuple2.Item2;
			if (transform2.gameObject.activeInHierarchy)
			{
				transform2.position = item;
				transform2.localEulerAngles = item2;
			}
		}
	}

	// Token: 0x0600861B RID: 34331 RVA: 0x001D155A File Offset: 0x001CF75A
	public void SetCameraPositionOffset(Vector3 newOffset)
	{
		this.Vector3_1 = newOffset;
		this.Vector3_2 = new Vector3(-newOffset.x, newOffset.y, newOffset.z);
	}

	// Token: 0x0600861C RID: 34332 RVA: 0x001D1581 File Offset: 0x001CF781
	public void SetCameraRotationOffset(Vector3 newOffset)
	{
		this.Vector3_3 = newOffset;
		this.Vector3_4 = new Vector3(newOffset.x, -newOffset.y, newOffset.z);
	}

	// Token: 0x0600861D RID: 34333 RVA: 0x001D15A8 File Offset: 0x001CF7A8
	public void SetFoVDelta(Vector3 delta)
	{
		this.Vector3_0 = delta;
	}

	// Token: 0x0600861E RID: 34334 RVA: 0x0048BD50 File Offset: 0x00489F50
	public bool method_0(Transform origin, Transform obj)
	{
		if (origin == null)
		{
			return true;
		}
		Vector3 lhs = obj.position - origin.position;
		return new Vector3(Vector3.Dot(lhs, origin.right.normalized), Vector3.Dot(lhs, origin.up.normalized), Vector3.Dot(lhs, origin.forward.normalized)).x > 0f;
	}

	// Token: 0x0600861F RID: 34335 RVA: 0x0048BDC8 File Offset: 0x00489FC8
	public void Update(Vector3 targetPos, Vector3 targetRot)
	{
		if (this.Bool_0)
		{
			return;
		}
		int num = (int)CameraClass.Instance.Fov;
		int num2 = Mathf.Clamp(50 - num, 0, 50);
		foreach (KeyValuePair<Transform, ValueTuple<Vector3, Vector3, bool>> keyValuePair in this.Dictionary_0)
		{
			Transform transform;
			ValueTuple<Vector3, Vector3, bool> valueTuple;
			keyValuePair.Deconstruct(out transform, out valueTuple);
			ref ValueTuple<Vector3, Vector3, bool> ptr = valueTuple;
			Transform transform2 = transform;
			bool item = ptr.Item3;
			if (transform2.gameObject.activeInHierarchy)
			{
				transform2.position = targetPos;
				transform2.Translate(item ? this.Vector3_1 : this.Vector3_2);
				Vector3 b = item ? this.Vector3_3 : this.Vector3_4;
				transform2.eulerAngles = targetRot + b + this.Vector3_0 * (float)num2;
			}
		}
	}

	// Token: 0x06008621 RID: 34337 RVA: 0x001D15B1 File Offset: 0x001CF7B1
	[CompilerGenerated]
	public void method_1(Transform tr, ref GClass2073.Struct331 struct331_0)
	{
		if (!this.Dictionary_0.ContainsKey(tr))
		{
			this.Dictionary_0[tr] = new ValueTuple<Vector3, Vector3, bool>(tr.localPosition, tr.localEulerAngles, this.method_0(struct331_0.camTr, tr));
		}
	}

	// Token: 0x06008622 RID: 34338 RVA: 0x0048BF58 File Offset: 0x0048A158
	[CompilerGenerated]
	public void method_2(Transform tr)
	{
		ValueTuple<Vector3, Vector3, bool> valueTuple;
		if (this.Dictionary_0.TryGetValue(tr, out valueTuple))
		{
			tr.localPosition = valueTuple.Item1;
			tr.localEulerAngles = valueTuple.Item2;
		}
		this.Dictionary_0.Remove(tr);
	}

	// Token: 0x04006FCC RID: 28620
	[NonSerialized]
	public const int Int_0 = 50;

	// Token: 0x04006FCD RID: 28621
	[NonSerialized]
	public Vector3 Vector3_0 = new Vector3(-0.2f, -0.45f, 0f);

	// Token: 0x04006FCE RID: 28622
	[NonSerialized]
	public Vector3 Vector3_1 = new Vector3(0.2f, 0.2f, 0.2f);

	// Token: 0x04006FCF RID: 28623
	[NonSerialized]
	public Vector3 Vector3_2 = new Vector3(-0.2f, 0.2f, 0.2f);

	// Token: 0x04006FD0 RID: 28624
	[NonSerialized]
	public Vector3 Vector3_3 = new Vector3(10f, -3f, 0f);

	// Token: 0x04006FD1 RID: 28625
	[NonSerialized]
	public Vector3 Vector3_4 = new Vector3(10f, 3f, 0f);

	// Token: 0x04006FD2 RID: 28626
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04006FD3 RID: 28627
	[TupleElementNames(new string[]
	{
		"position",
		"rotation",
		"isRight"
	})]
	[NonSerialized]
	public Dictionary<Transform, ValueTuple<Vector3, Vector3, bool>> Dictionary_0 = new Dictionary<Transform, ValueTuple<Vector3, Vector3, bool>>();

	// Token: 0x020029F0 RID: 10736
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct331
	{
		// Token: 0x0400EF1F RID: 61215
		public GClass2073 gclass2073_0;

		// Token: 0x0400EF20 RID: 61216
		public Transform camTr;
	}
}
