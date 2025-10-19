using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020005EC RID: 1516
public class GClass740
{
	// Token: 0x0600313E RID: 12606 RVA: 0x0019779E File Offset: 0x0019599E
	public GClass740(BoxCollider collider, LayerMask mask, int maxCollidersCount = 20)
	{
		this.Collider_0 = new Collider[maxCollidersCount];
		this.BoxCollider_0 = collider;
		this.LayerMask_0 = mask;
	}

	// Token: 0x0600313F RID: 12607 RVA: 0x00335C68 File Offset: 0x00333E68
	public void OverlapNonAlloc(Action<Collider> colliderCallback)
	{
		int num = this.method_0(this.Collider_0);
		if (num == 0)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			if (colliderCallback != null)
			{
				colliderCallback(this.Collider_0[i]);
			}
		}
	}

	// Token: 0x06003140 RID: 12608 RVA: 0x00335CA4 File Offset: 0x00333EA4
	public int method_0(Collider[] results)
	{
		ValueTuple<Vector3, Vector3, Quaternion> valueTuple = this.method_1();
		Vector3 item = valueTuple.Item1;
		Vector3 item2 = valueTuple.Item2;
		Quaternion item3 = valueTuple.Item3;
		return Physics.OverlapBoxNonAlloc(item, item2, results, item3, this.LayerMask_0);
	}

	// Token: 0x06003141 RID: 12609 RVA: 0x00335CE0 File Offset: 0x00333EE0
	[return: TupleElementNames(new string[]
	{
		"center",
		"halfExtents",
		"orientation"
	})]
	public ValueTuple<Vector3, Vector3, Quaternion> method_1()
	{
		Transform transform = this.BoxCollider_0.transform;
		return new ValueTuple<Vector3, Vector3, Quaternion>(transform.TransformPoint(this.BoxCollider_0.center), Vector3.Scale(this.method_2(transform.lossyScale), this.BoxCollider_0.size) * 0.5f, transform.rotation);
	}

	// Token: 0x06003142 RID: 12610 RVA: 0x001977C0 File Offset: 0x001959C0
	public Vector3 method_2(Vector3 vector)
	{
		return new Vector3(Mathf.Abs(vector.x), Mathf.Abs(vector.y), Mathf.Abs(vector.z));
	}

	// Token: 0x040026F3 RID: 9971
	[NonSerialized]
	public const int Int_0 = 20;

	// Token: 0x040026F4 RID: 9972
	[NonSerialized]
	public Collider[] Collider_0;

	// Token: 0x040026F5 RID: 9973
	[NonSerialized]
	public BoxCollider BoxCollider_0;

	// Token: 0x040026F6 RID: 9974
	[NonSerialized]
	public LayerMask LayerMask_0;
}
