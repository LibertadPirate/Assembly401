using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005E5 RID: 1509
public class ColliderExtrusion : MonoBehaviour
{
	// Token: 0x1700082B RID: 2091
	// (get) Token: 0x06003120 RID: 12576 RVA: 0x00197603 File Offset: 0x00195803
	public Collider Collider
	{
		get
		{
			return this._collider;
		}
	}

	// Token: 0x06003121 RID: 12577 RVA: 0x0019760B File Offset: 0x0019580B
	public void Init(LayerMask castMask)
	{
		this._castMask = castMask;
		if (this._collider != null)
		{
			this.AddIgnoredCollider(this._collider);
		}
	}

	// Token: 0x06003122 RID: 12578 RVA: 0x0019762E File Offset: 0x0019582E
	public void SetCollider(Collider newCollider)
	{
		if (newCollider != null)
		{
			if (this._collider != null)
			{
				this.RemoveIgnoredCollider(this._collider);
			}
			this._collider = newCollider;
			this.AddIgnoredCollider(this._collider);
		}
	}

	// Token: 0x06003123 RID: 12579 RVA: 0x0033580C File Offset: 0x00333A0C
	public void method_0()
	{
		Bounds bounds = this._collider.bounds;
		this.float_0 = Mathf.Max(Mathf.Max(bounds.extents.x, bounds.extents.y), bounds.extents.z) + this._castHalo;
	}

	// Token: 0x06003124 RID: 12580 RVA: 0x00197666 File Offset: 0x00195866
	public void AddIgnoredCollider(Collider collider)
	{
		this.hashSet_0.Add(collider.GetHashCode());
	}

	// Token: 0x06003125 RID: 12581 RVA: 0x0019767A File Offset: 0x0019587A
	public void RemoveIgnoredCollider(Collider collider)
	{
		this.hashSet_0.Remove(collider.GetHashCode());
	}

	// Token: 0x06003126 RID: 12582 RVA: 0x0019768E File Offset: 0x0019588E
	public bool method_1(Collider collider)
	{
		return this.hashSet_0.Contains(collider.GetHashCode());
	}

	// Token: 0x06003127 RID: 12583 RVA: 0x00335860 File Offset: 0x00333A60
	public void Calculate()
	{
		Transform transform = this._collider.transform;
		this.Calculate(transform.position, transform.rotation, 0.001f);
	}

	// Token: 0x06003128 RID: 12584 RVA: 0x00335890 File Offset: 0x00333A90
	public void CalculateThroughMotion(Vector3 motion)
	{
		Transform transform = this._collider.transform;
		this.Calculate(transform.position + motion, transform.rotation, 0.001f);
	}

	// Token: 0x06003129 RID: 12585 RVA: 0x001976A1 File Offset: 0x001958A1
	public IEnumerator CalculateCoroutine(Vector3 position)
	{
		ColliderExtrusion.Class417 @class = new ColliderExtrusion.Class417(0);
		@class.colliderExtrusion_0 = this;
		@class.position = position;
		return @class;
	}

	// Token: 0x0600312A RID: 12586 RVA: 0x001976B7 File Offset: 0x001958B7
	public void Calculate(Vector3 position, Quaternion rotation, float depenetrationModification = 0.001f)
	{
		this.RefreshNeighbours(position, Vector3.zero);
		this.vector3_0 = this.CalculateDepenetration(position, rotation, depenetrationModification);
	}

	// Token: 0x0600312B RID: 12587 RVA: 0x003358C8 File Offset: 0x00333AC8
	public void RefreshNeighbours(Vector3 position, Vector3 motion)
	{
		this.method_0();
		Vector3 position2 = position + (this._collider.bounds.center - this._collider.transform.position) + motion / 2f;
		this.int_1 = Physics.OverlapSphereNonAlloc(position2, this.float_0 + motion.magnitude / 2f, this.collider_0, this._castMask, QueryTriggerInteraction.Ignore);
	}

	// Token: 0x0600312C RID: 12588 RVA: 0x0033594C File Offset: 0x00333B4C
	public Vector3 CalculateDepenetration(Vector3 position, Quaternion rotation, float depenetrationModification = 0.001f)
	{
		Vector3 vector = Vector3.zero;
		for (int i = 0; i < this.int_1; i++)
		{
			Collider collider = this.collider_0[i];
			Vector3 a;
			float num;
			if (!this.method_1(collider) && Physics.ComputePenetration(this._collider, position, rotation, collider, collider.transform.position, collider.transform.rotation, out a, out num))
			{
				vector += a * (num + depenetrationModification);
			}
		}
		return vector;
	}

	// Token: 0x0600312D RID: 12589 RVA: 0x001976D4 File Offset: 0x001958D4
	public Vector3 GetDepenetration()
	{
		return this.vector3_0;
	}

	// Token: 0x040026D1 RID: 9937
	[SerializeField]
	private Collider _collider;

	// Token: 0x040026D2 RID: 9938
	[SerializeField]
	private float _castHalo;

	// Token: 0x040026D3 RID: 9939
	[SerializeField]
	private LayerMask _castMask;

	// Token: 0x040026D4 RID: 9940
	private const int int_0 = 16;

	// Token: 0x040026D5 RID: 9941
	private Collider[] collider_0 = new Collider[16];

	// Token: 0x040026D6 RID: 9942
	private int int_1;

	// Token: 0x040026D7 RID: 9943
	private float float_0;

	// Token: 0x040026D8 RID: 9944
	private Vector3 vector3_0;

	// Token: 0x040026D9 RID: 9945
	private WaitForEndOfFrame waitForEndOfFrame_0 = new WaitForEndOfFrame();

	// Token: 0x040026DA RID: 9946
	private HashSet<int> hashSet_0 = new HashSet<int>();
}
