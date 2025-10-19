using System;
using UnityEngine;

// Token: 0x0200075A RID: 1882
public class TwistRelax : MonoBehaviour
{
	// Token: 0x06003E73 RID: 15987 RVA: 0x003667DC File Offset: 0x003649DC
	[ContextMenu("Store values")]
	public void method_0()
	{
		Vector3 point = base.transform.rotation * this.axis;
		this._axisRelativeToParentDefault = Quaternion.Inverse(this.parent.rotation) * point;
		this._axisRelativeToChildDefault = Quaternion.Inverse(this.child.rotation) * point;
	}

	// Token: 0x06003E74 RID: 15988 RVA: 0x00366838 File Offset: 0x00364A38
	[ContextMenu("Relax")]
	public void Relax()
	{
		if (this.weight <= 0f)
		{
			return;
		}
		Vector3 a = this.parent.rotation * this._axisRelativeToParentDefault;
		Vector3 b = this.child.rotation * this._axisRelativeToChildDefault;
		Vector3 vector = Vector3.Slerp(a, b, this.parentChildCrossfade);
		vector = Quaternion.Inverse(Quaternion.LookRotation(base.transform.rotation * this.axis, base.transform.rotation * this.twistAxis)) * vector;
		float num = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		Quaternion rotation = this.child.rotation;
		base.transform.rotation = Quaternion.AngleAxis(num * this.weight, base.transform.rotation * this.twistAxis) * base.transform.rotation;
		this.child.rotation = rotation;
	}

	// Token: 0x040032CF RID: 13007
	[Tooltip("The weight of relaxing the twist of this Transform")]
	[Range(0f, 1f)]
	public float weight = 1f;

	// Token: 0x040032D0 RID: 13008
	[Tooltip("If 0.5, this Transform will be twisted half way from parent to child. If 1, the twist angle will be locked to the child and will rotate with along with it.")]
	[Range(0f, 1f)]
	public float parentChildCrossfade = 0.5f;

	// Token: 0x040032D1 RID: 13009
	[Tooltip("The parent Transform, does not need to be the actual transform.parent.")]
	public Transform parent;

	// Token: 0x040032D2 RID: 13010
	[Tooltip("The child Transform, does not need to be the direct child, you can skip bones in the hierarchy.")]
	public Transform child;

	// Token: 0x040032D3 RID: 13011
	[Tooltip("The local axis of this Transform that it will be twisted around (the axis pointing towards the parent).")]
	public Vector3 twistAxis = Vector3.right;

	// Token: 0x040032D4 RID: 13012
	[Tooltip("Another axis, orthogonal to twistAxis.")]
	public Vector3 axis = Vector3.forward;

	// Token: 0x040032D5 RID: 13013
	[SerializeField]
	private Vector3 _axisRelativeToParentDefault;

	// Token: 0x040032D6 RID: 13014
	[SerializeField]
	private Vector3 _axisRelativeToChildDefault;
}
