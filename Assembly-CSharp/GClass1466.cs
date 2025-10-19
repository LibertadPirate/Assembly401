using System;
using RootMotion.FinalIK;
using UnityEngine;

// Token: 0x02000704 RID: 1796
public class GClass1466 : IKSolverTrigonometric
{
	// Token: 0x06003B53 RID: 15187 RVA: 0x0035DE5C File Offset: 0x0035C05C
	public override void SetBendGoalPosition(Vector3 goalPosition, float weight)
	{
		if (!base.initiated)
		{
			return;
		}
		Vector3 vector = Vector3.Cross(goalPosition - this.bone1.transform.position, this.IKPosition - this.bone1.transform.position);
		if (vector != Vector3.zero)
		{
			this.bendNormal = vector;
		}
	}

	// Token: 0x06003B54 RID: 15188 RVA: 0x0035DEC0 File Offset: 0x0035C0C0
	public override void OnUpdate()
	{
		if (this.target != null)
		{
			this.IKPosition = this.target.position;
			this.IKRotation = this.target.rotation;
		}
		this.OnUpdateVirtual();
		if (!this.DirectHierarchy)
		{
			this.bone1.Initiate(this.bone2.transform.position, this.bendNormal);
			this.bone2.Initiate(this.bone3.transform.position, this.bendNormal);
		}
		this.bone1.sqrMag = (this.bone2.transform.position - this.bone1.transform.position).sqrMagnitude;
		this.bone2.sqrMag = (this.bone3.transform.position - this.bone2.transform.position).sqrMagnitude;
		if (this.bendNormal == Vector3.zero && !GClass1465.logged)
		{
			base.LogWarning("IKSolverTrigonometric Bend Normal is Vector3.zero.");
		}
		this.WeightIKPosition = this.IKPosition;
		Vector3 bendNormal = this.bendNormal;
		Vector3 vector = base.GetBendDirection(this.WeightIKPosition, bendNormal);
		if (vector == Vector3.zero)
		{
			vector = this.bone2.transform.position - this.bone1.transform.position;
		}
		this.bone1.transform.rotation = this.bone1.GetRotation(vector, bendNormal);
		this.bone2.transform.rotation = this.bone2.GetRotation(this.WeightIKPosition - this.bone2.transform.position, this.bone2.GetBendNormalFromCurrentRotation());
		this.bone3.transform.rotation = this.IKRotation;
		this.OnPostSolveVirtual();
	}
}
