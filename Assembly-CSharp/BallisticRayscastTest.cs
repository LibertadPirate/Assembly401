using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020005E0 RID: 1504
[ExecuteInEditMode]
public class BallisticRayscastTest : MonoBehaviour
{
	// Token: 0x06003107 RID: 12551 RVA: 0x00197457 File Offset: 0x00195657
	public void Update()
	{
		if (!(this._point1 == null) && !(this._point2 == null))
		{
			this.method_2();
			return;
		}
	}

	// Token: 0x06003108 RID: 12552 RVA: 0x0033518C File Offset: 0x0033338C
	public void method_0()
	{
		this._forwardCount = this.method_3(this._point1.position, this._point2.position, this.raycastHit_0);
		this._backwardCount = this.method_3(this._point2.position, this._point1.position, this.raycastHit_1);
	}

	// Token: 0x06003109 RID: 12553 RVA: 0x0019747C File Offset: 0x0019567C
	public void method_1()
	{
		Physics.queriesHitBackfaces = true;
		this._forwardCount = this.method_3(this._point1.position, this._point2.position, this.raycastHit_0);
		Physics.queriesHitBackfaces = false;
	}

	// Token: 0x0600310A RID: 12554 RVA: 0x003351EC File Offset: 0x003333EC
	public void method_2()
	{
		this._hitFound = EFTPhysicsClass.LinecastPrecise(this._point2.position, this._point1.position, out this.raycastHit_2, LayerMasksDataAbstractClass.HitMask, true, this.raycastHit_1, new Func<RaycastHit, bool>(BallisticRayscastTest.Class416.class416_0.method_0));
	}

	// Token: 0x0600310B RID: 12555 RVA: 0x0033524C File Offset: 0x0033344C
	public int method_3(Vector3 point1, Vector3 point2, RaycastHit[] hits)
	{
		Vector3 vector = point2 - point1;
		return Physics.RaycastNonAlloc(new Ray(point1, vector.normalized), hits, vector.magnitude, LayerMasksDataAbstractClass.HitMask);
	}

	// Token: 0x0600310C RID: 12556 RVA: 0x00335288 File Offset: 0x00333488
	public void OnDrawGizmos()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawSphere(this._point1.position, 0.05f);
		this.method_4(this.raycastHit_0, this._forwardCount, this._forwardRadius, Color.blue);
		this.method_4(this.raycastHit_1, this._backwardCount, this._backwardRadius, Color.red);
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(this._point2.position, 0.05f);
		Gizmos.color = Color.white;
		Gizmos.DrawLine(this._point1.position, this._point2.position);
		if (this._hitFound)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(this.raycastHit_2.point, this._backwardRadius * 1.25f);
		}
	}

	// Token: 0x0600310D RID: 12557 RVA: 0x00335360 File Offset: 0x00333560
	public void method_4(RaycastHit[] hits, int count, float radius, Color color)
	{
		for (int i = 0; i < count; i++)
		{
			RaycastHit raycastHit = hits[i];
			Gizmos.color = color;
			Gizmos.DrawSphere(raycastHit.point, radius);
		}
	}

	// Token: 0x040026A7 RID: 9895
	[SerializeField]
	private Transform _point1;

	// Token: 0x040026A8 RID: 9896
	[SerializeField]
	private Transform _point2;

	// Token: 0x040026A9 RID: 9897
	[SerializeField]
	private float _forwardRadius = 0.005f;

	// Token: 0x040026AA RID: 9898
	[SerializeField]
	private float _backwardRadius = 0.005f;

	// Token: 0x040026AB RID: 9899
	[SerializeField]
	private int _forwardCount;

	// Token: 0x040026AC RID: 9900
	private RaycastHit[] raycastHit_0 = new RaycastHit[32];

	// Token: 0x040026AD RID: 9901
	[SerializeField]
	private int _backwardCount;

	// Token: 0x040026AE RID: 9902
	private RaycastHit[] raycastHit_1 = new RaycastHit[32];

	// Token: 0x040026AF RID: 9903
	[SerializeField]
	private bool _hitFound;

	// Token: 0x040026B0 RID: 9904
	private RaycastHit raycastHit_2;

	// Token: 0x020023B3 RID: 9139
	[CompilerGenerated]
	[Serializable]
	public class Class416
	{
		// Token: 0x060111D9 RID: 70105 RVA: 0x00231EA9 File Offset: 0x002300A9
		public bool method_0(RaycastHit hit)
		{
			return false;
		}

		// Token: 0x0400D50D RID: 54541
		public static readonly BallisticRayscastTest.Class416 class416_0 = new BallisticRayscastTest.Class416();

		// Token: 0x0400D50E RID: 54542
		public static Func<RaycastHit, bool> func_0;
	}
}
