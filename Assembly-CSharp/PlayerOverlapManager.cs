using System;
using UnityEngine;

// Token: 0x02000630 RID: 1584
public class PlayerOverlapManager : MonoBehaviour
{
	// Token: 0x170008A8 RID: 2216
	// (get) Token: 0x06003563 RID: 13667 RVA: 0x0019A616 File Offset: 0x00198816
	public Collider Collider
	{
		get
		{
			return this._headColliderExtrusion.Collider;
		}
	}

	// Token: 0x170008A9 RID: 2217
	// (get) Token: 0x06003564 RID: 13668 RVA: 0x0019A623 File Offset: 0x00198823
	public Collider CameraCollider
	{
		get
		{
			return this._cameraColliderExtrusion.Collider;
		}
	}

	// Token: 0x06003565 RID: 13669 RVA: 0x0019A630 File Offset: 0x00198830
	public void Init(Collider playerCollider)
	{
		this._headColliderExtrusion.Init(LayerMaskClass.PlayerCollisionTestMask);
		this._headColliderExtrusion.AddIgnoredCollider(playerCollider);
		this._cameraColliderExtrusion.Init(LayerMaskClass.PlayerCollisionTestMask);
		this._cameraColliderExtrusion.AddIgnoredCollider(playerCollider);
		this.Off();
	}

	// Token: 0x06003566 RID: 13670 RVA: 0x0019A670 File Offset: 0x00198870
	public void IgnoreCollider(Collider collider, bool ignore = true)
	{
		if (ignore)
		{
			this._headColliderExtrusion.AddIgnoredCollider(collider);
		}
		else
		{
			this._headColliderExtrusion.RemoveIgnoredCollider(collider);
		}
		if (ignore)
		{
			this._cameraColliderExtrusion.AddIgnoredCollider(collider);
			return;
		}
		this._cameraColliderExtrusion.RemoveIgnoredCollider(collider);
	}

	// Token: 0x06003567 RID: 13671 RVA: 0x00343030 File Offset: 0x00341230
	public bool IsHeadCollider(Collider colliderForCheck)
	{
		for (int i = 0; i < this._headColliders.Length; i++)
		{
			if (colliderForCheck == this._headColliders[i])
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003568 RID: 13672 RVA: 0x0019A6AB File Offset: 0x001988AB
	public void SetCollider(PlayerOverlapManager.EExtrusionCollider colliderIndex)
	{
		this._headColliderExtrusion.SetCollider(this._headColliders[(int)colliderIndex]);
		this.eextrusionCollider_0 = colliderIndex;
	}

	// Token: 0x06003569 RID: 13673 RVA: 0x00343064 File Offset: 0x00341264
	public void On()
	{
		Collider[] headColliders = this._headColliders;
		for (int i = 0; i < headColliders.Length; i++)
		{
			headColliders[i].enabled = true;
		}
		this._cameraColliderExtrusion.Collider.enabled = true;
		TransformHelperClass.SetLayersRecursively(this._cameraColliderExtrusion.gameObject, LayerMaskClass.PlayerCollisionTestLayer);
		headColliders = this._headColliders;
		for (int i = 0; i < headColliders.Length; i++)
		{
			TransformHelperClass.SetLayersRecursively(headColliders[i].gameObject, LayerMaskClass.PlayerCollisionTestLayer);
		}
		this._headColliderExtrusion.gameObject.SetActive(true);
	}

	// Token: 0x0600356A RID: 13674 RVA: 0x0019A6C7 File Offset: 0x001988C7
	public Vector3 GetOffsetXZ()
	{
		return new Vector3(this.vector3_0.x, 0f, this.vector3_0.z);
	}

	// Token: 0x0600356B RID: 13675 RVA: 0x0019A6E9 File Offset: 0x001988E9
	public Vector3 GetOffset()
	{
		return this.vector3_0;
	}

	// Token: 0x0600356C RID: 13676 RVA: 0x003430F0 File Offset: 0x003412F0
	public void Off()
	{
		Collider[] headColliders = this._headColliders;
		for (int i = 0; i < headColliders.Length; i++)
		{
			headColliders[i].enabled = false;
		}
		this._cameraColliderExtrusion.Collider.enabled = false;
	}

	// Token: 0x0600356D RID: 13677 RVA: 0x0019A6F1 File Offset: 0x001988F1
	public void Calculate(Vector3 motion)
	{
		if (this.eextrusionCollider_0 == PlayerOverlapManager.EExtrusionCollider.Prone)
		{
			this.method_0();
		}
		this._headColliderExtrusion.CalculateThroughMotion(motion);
		this.vector3_0 = this._headColliderExtrusion.GetDepenetration();
	}

	// Token: 0x0600356E RID: 13678 RVA: 0x0034312C File Offset: 0x0034132C
	public void method_0()
	{
		Vector3 vector = this._headColliderExtrusion.Collider.transform.parent.InverseTransformPoint(this._proneColliderPivot.position);
		vector.y = Mathf.Min(vector.y, 0.2f);
		this._headColliderExtrusion.Collider.transform.localPosition = vector;
	}

	// Token: 0x0600356F RID: 13679 RVA: 0x0034318C File Offset: 0x0034138C
	public void Calculate(Vector3 motion, Quaternion rotation)
	{
		if (this.eextrusionCollider_0 == PlayerOverlapManager.EExtrusionCollider.Prone)
		{
			this.method_0();
		}
		Transform transform = this.Collider.transform;
		this._headColliderExtrusion.Calculate(transform.position + motion, rotation, 0.001f);
		this.vector3_0 = this._headColliderExtrusion.GetDepenetration();
	}

	// Token: 0x06003570 RID: 13680 RVA: 0x003431E4 File Offset: 0x003413E4
	public void ExtrudeCamera()
	{
		this._cameraColliderExtrusion.Calculate();
		Vector3 depenetration = this._cameraColliderExtrusion.GetDepenetration();
		this._cameraColliderExtrusion.transform.position += depenetration;
	}

	// Token: 0x0400296A RID: 10602
	[SerializeField]
	private ColliderExtrusion _headColliderExtrusion;

	// Token: 0x0400296B RID: 10603
	[SerializeField]
	private ColliderExtrusion _cameraColliderExtrusion;

	// Token: 0x0400296C RID: 10604
	[SerializeField]
	private Collider[] _headColliders;

	// Token: 0x0400296D RID: 10605
	[SerializeField]
	private Transform _proneColliderPivot;

	// Token: 0x0400296E RID: 10606
	private Vector3 vector3_0;

	// Token: 0x0400296F RID: 10607
	private PlayerOverlapManager.EExtrusionCollider eextrusionCollider_0;

	// Token: 0x020023E8 RID: 9192
	public enum EExtrusionCollider
	{
		// Token: 0x0400D5ED RID: 54765
		Default,
		// Token: 0x0400D5EE RID: 54766
		Prone
	}
}
