using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DCF RID: 3535
	[Serializable]
	public class IKMapping
	{
		// Token: 0x06006CCA RID: 27850 RVA: 0x001C092F File Offset: 0x001BEB2F
		public virtual bool IsValid(IKSolver solver, ref string message)
		{
			return true;
		}

		// Token: 0x06006CCB RID: 27851 RVA: 0x001C0932 File Offset: 0x001BEB32
		public virtual void Initiate(IKSolverFullBody solver)
		{
		}

		// Token: 0x06006CCC RID: 27852 RVA: 0x0043988C File Offset: 0x00437A8C
		public bool BoneIsValid(Transform bone, IKSolver solver, ref string message, GClass1465.GDelegate45 logger = null)
		{
			if (bone == null)
			{
				message = "IKMappingLimb contains a null reference.";
				if (logger != null)
				{
					logger(message);
				}
				return false;
			}
			if (solver.GetPoint(bone) == null)
			{
				message = "IKMappingLimb is referencing to a bone '" + bone.name + "' that does not excist in the Node Chain.";
				if (logger != null)
				{
					logger(message);
				}
				return false;
			}
			return true;
		}

		// Token: 0x06006CCD RID: 27853 RVA: 0x004398E8 File Offset: 0x00437AE8
		public Vector3 SolveFABRIKJoint(Vector3 pos1, Vector3 pos2, float length)
		{
			return pos2 + (pos1 - pos2).normalized * length;
		}

		// Token: 0x020027AA RID: 10154
		[Serializable]
		public class BoneMap
		{
			// Token: 0x06011D3A RID: 73018 RVA: 0x00239AAD File Offset: 0x00237CAD
			public void Initiate(Transform transform, IKSolverFullBody solver)
			{
				this.transform = transform;
				solver.GetChainAndNodeIndexes(transform, out this.chainIndex, out this.nodeIndex);
			}

			// Token: 0x17002E96 RID: 11926
			// (get) Token: 0x06011D3B RID: 73019 RVA: 0x00239AC9 File Offset: 0x00237CC9
			public Vector3 swingDirection
			{
				get
				{
					return this.transform.rotation * this.localSwingAxis;
				}
			}

			// Token: 0x06011D3C RID: 73020 RVA: 0x00239AE1 File Offset: 0x00237CE1
			public void StoreDefaultLocalState()
			{
				this.defaultLocalPosition = this.transform.localPosition;
				this.defaultLocalRotation = this.transform.localRotation;
			}

			// Token: 0x06011D3D RID: 73021 RVA: 0x00239B05 File Offset: 0x00237D05
			public void FixTransform(bool position)
			{
				if (position)
				{
					this.transform.localPosition = this.defaultLocalPosition;
				}
				this.transform.localRotation = this.defaultLocalRotation;
			}

			// Token: 0x17002E97 RID: 11927
			// (get) Token: 0x06011D3E RID: 73022 RVA: 0x00239B2C File Offset: 0x00237D2C
			public bool isNodeBone
			{
				get
				{
					return this.nodeIndex != -1;
				}
			}

			// Token: 0x06011D3F RID: 73023 RVA: 0x00239B3A File Offset: 0x00237D3A
			public void SetLength(IKMapping.BoneMap nextBone)
			{
				this.length = Vector3.Distance(this.transform.position, nextBone.transform.position);
			}

			// Token: 0x06011D40 RID: 73024 RVA: 0x00239B5D File Offset: 0x00237D5D
			public void SetLocalSwingAxis(IKMapping.BoneMap swingTarget)
			{
				this.SetLocalSwingAxis(swingTarget, this);
			}

			// Token: 0x06011D41 RID: 73025 RVA: 0x00239B67 File Offset: 0x00237D67
			public void SetLocalSwingAxis(IKMapping.BoneMap bone1, IKMapping.BoneMap bone2)
			{
				this.localSwingAxis = Quaternion.Inverse(this.transform.rotation) * (bone1.transform.position - bone2.transform.position);
			}

			// Token: 0x06011D42 RID: 73026 RVA: 0x00239B9F File Offset: 0x00237D9F
			public void SetLocalTwistAxis(Vector3 twistDirection, Vector3 normalDirection)
			{
				Vector3.OrthoNormalize(ref normalDirection, ref twistDirection);
				this.localTwistAxis = Quaternion.Inverse(this.transform.rotation) * twistDirection;
			}

			// Token: 0x06011D43 RID: 73027 RVA: 0x00674974 File Offset: 0x00672B74
			public void SetPlane(IKSolverFullBody solver, Transform planeBone1, Transform planeBone2, Transform planeBone3)
			{
				this.PlaneBone1 = planeBone1;
				this.PlaneBone2 = planeBone2;
				this.PlaneBone3 = planeBone3;
				solver.GetChainAndNodeIndexes(planeBone1, out this.Plane1ChainIndex, out this.Plane1NodeIndex);
				solver.GetChainAndNodeIndexes(planeBone2, out this.Plane2ChainIndex, out this.Plane2NodeIndex);
				solver.GetChainAndNodeIndexes(planeBone3, out this.Plane3ChainIndex, out this.Plane3NodeIndex);
				this.UpdatePlane(true, true);
			}

			// Token: 0x06011D44 RID: 73028 RVA: 0x006749DC File Offset: 0x00672BDC
			public void UpdatePlane(bool rotation, bool position)
			{
				Quaternion quaternion_ = this.Quaternion_0;
				if (rotation)
				{
					this.defaultLocalTargetRotation = GClass1463.RotationToLocalSpace(this.transform.rotation, quaternion_);
				}
				if (position)
				{
					this.planePosition = Quaternion.Inverse(quaternion_) * (this.transform.position - this.PlaneBone1.position);
				}
			}

			// Token: 0x06011D45 RID: 73029 RVA: 0x00239BC6 File Offset: 0x00237DC6
			public void SetIKPosition()
			{
				this.ikPosition = this.transform.position;
			}

			// Token: 0x06011D46 RID: 73030 RVA: 0x00239BD9 File Offset: 0x00237DD9
			public void MaintainRotation()
			{
				this.MaintainRotation = this.transform.rotation;
			}

			// Token: 0x06011D47 RID: 73031 RVA: 0x00239BEC File Offset: 0x00237DEC
			public void SetToIKPosition()
			{
				this.transform.position = this.ikPosition;
			}

			// Token: 0x06011D48 RID: 73032 RVA: 0x00674A3C File Offset: 0x00672C3C
			public void FixToNode(IKSolverFullBody solver, float weight, IKSolver.Node fixNode = null)
			{
				if (fixNode == null)
				{
					fixNode = solver.GetNode(this.chainIndex, this.nodeIndex);
				}
				if (weight >= 1f)
				{
					this.transform.position = fixNode.solverPosition;
					return;
				}
				this.transform.position = Vector3.Lerp(this.transform.position, fixNode.solverPosition, weight);
			}

			// Token: 0x06011D49 RID: 73033 RVA: 0x00239BFF File Offset: 0x00237DFF
			public Vector3 GetPlanePosition(IKSolverFullBody solver)
			{
				return solver.GetNode(this.Plane1ChainIndex, this.Plane1NodeIndex).solverPosition + this.method_0(solver) * this.planePosition;
			}

			// Token: 0x06011D4A RID: 73034 RVA: 0x00239C2F File Offset: 0x00237E2F
			public void PositionToPlane(IKSolverFullBody solver)
			{
				this.transform.position = this.GetPlanePosition(solver);
			}

			// Token: 0x06011D4B RID: 73035 RVA: 0x00674AA0 File Offset: 0x00672CA0
			public void RotateToPlane(IKSolverFullBody solver, float weight)
			{
				Quaternion quaternion = this.method_0(solver) * this.defaultLocalTargetRotation;
				if (weight >= 1f)
				{
					this.transform.rotation = quaternion;
					return;
				}
				this.transform.rotation = Quaternion.Lerp(this.transform.rotation, quaternion, weight);
			}

			// Token: 0x06011D4C RID: 73036 RVA: 0x00239C43 File Offset: 0x00237E43
			public void Swing(Vector3 swingTarget, float weight)
			{
				this.Swing(swingTarget, this.transform.position, weight);
			}

			// Token: 0x06011D4D RID: 73037 RVA: 0x00674AF4 File Offset: 0x00672CF4
			public void Swing(Vector3 pos1, Vector3 pos2, float weight)
			{
				Quaternion quaternion = Quaternion.FromToRotation(this.transform.rotation * this.localSwingAxis, pos1 - pos2) * this.transform.rotation;
				if (weight >= 1f)
				{
					this.transform.rotation = quaternion;
					return;
				}
				this.transform.rotation = Quaternion.Lerp(this.transform.rotation, quaternion, weight);
			}

			// Token: 0x06011D4E RID: 73038 RVA: 0x00674B68 File Offset: 0x00672D68
			public void Twist(Vector3 twistDirection, Vector3 normalDirection, float weight)
			{
				Vector3.OrthoNormalize(ref normalDirection, ref twistDirection);
				Quaternion quaternion = Quaternion.FromToRotation(this.transform.rotation * this.localTwistAxis, twistDirection) * this.transform.rotation;
				if (weight >= 1f)
				{
					this.transform.rotation = quaternion;
					return;
				}
				this.transform.rotation = Quaternion.Lerp(this.transform.rotation, quaternion, weight);
			}

			// Token: 0x06011D4F RID: 73039 RVA: 0x00239C58 File Offset: 0x00237E58
			public void RotateToMaintain(float weight)
			{
				if (weight <= 0f)
				{
					return;
				}
				this.transform.rotation = Quaternion.Lerp(this.transform.rotation, this.MaintainRotation, weight);
			}

			// Token: 0x06011D50 RID: 73040 RVA: 0x00674BE0 File Offset: 0x00672DE0
			public void RotateToEffector(IKSolverFullBody solver, float weight)
			{
				if (!this.isNodeBone)
				{
					return;
				}
				float num = weight * solver.GetNode(this.chainIndex, this.nodeIndex).effectorRotationWeight;
				if (num <= 0f)
				{
					return;
				}
				if (num >= 1f)
				{
					this.transform.rotation = solver.GetNode(this.chainIndex, this.nodeIndex).solverRotation;
					return;
				}
				this.transform.rotation = Quaternion.Lerp(this.transform.rotation, solver.GetNode(this.chainIndex, this.nodeIndex).solverRotation, num);
			}

			// Token: 0x06011D51 RID: 73041 RVA: 0x00674C78 File Offset: 0x00672E78
			public Quaternion method_0(IKSolverFullBody solver)
			{
				Vector3 solverPosition = solver.GetNode(this.Plane1ChainIndex, this.Plane1NodeIndex).solverPosition;
				Vector3 solverPosition2 = solver.GetNode(this.Plane2ChainIndex, this.Plane2NodeIndex).solverPosition;
				Vector3 solverPosition3 = solver.GetNode(this.Plane3ChainIndex, this.Plane3NodeIndex).solverPosition;
				if (solverPosition == solverPosition3)
				{
					return Quaternion.identity;
				}
				return Quaternion.LookRotation(solverPosition2 - solverPosition, solverPosition3 - solverPosition);
			}

			// Token: 0x17002E98 RID: 11928
			// (get) Token: 0x06011D52 RID: 73042 RVA: 0x00674CF0 File Offset: 0x00672EF0
			public Quaternion Quaternion_0
			{
				get
				{
					if (this.PlaneBone1.position == this.PlaneBone3.position)
					{
						return Quaternion.identity;
					}
					return Quaternion.LookRotation(this.PlaneBone2.position - this.PlaneBone1.position, this.PlaneBone3.position - this.PlaneBone1.position);
				}
			}

			// Token: 0x0400E615 RID: 58901
			public Transform transform;

			// Token: 0x0400E616 RID: 58902
			public int chainIndex = -1;

			// Token: 0x0400E617 RID: 58903
			public int nodeIndex = -1;

			// Token: 0x0400E618 RID: 58904
			public Vector3 defaultLocalPosition;

			// Token: 0x0400E619 RID: 58905
			public Quaternion defaultLocalRotation;

			// Token: 0x0400E61A RID: 58906
			public Vector3 localSwingAxis;

			// Token: 0x0400E61B RID: 58907
			public Vector3 localTwistAxis;

			// Token: 0x0400E61C RID: 58908
			public Vector3 planePosition;

			// Token: 0x0400E61D RID: 58909
			public Vector3 ikPosition;

			// Token: 0x0400E61E RID: 58910
			public Quaternion defaultLocalTargetRotation;

			// Token: 0x0400E61F RID: 58911
			[NonSerialized]
			public Quaternion MaintainRotation;

			// Token: 0x0400E620 RID: 58912
			public float length;

			// Token: 0x0400E621 RID: 58913
			public Quaternion animatedRotation;

			// Token: 0x0400E622 RID: 58914
			[NonSerialized]
			public Transform PlaneBone1;

			// Token: 0x0400E623 RID: 58915
			[NonSerialized]
			public Transform PlaneBone2;

			// Token: 0x0400E624 RID: 58916
			[NonSerialized]
			public Transform PlaneBone3;

			// Token: 0x0400E625 RID: 58917
			[NonSerialized]
			public int Plane1ChainIndex = -1;

			// Token: 0x0400E626 RID: 58918
			[NonSerialized]
			public int Plane1NodeIndex = -1;

			// Token: 0x0400E627 RID: 58919
			[NonSerialized]
			public int Plane2ChainIndex = -1;

			// Token: 0x0400E628 RID: 58920
			[NonSerialized]
			public int Plane2NodeIndex = -1;

			// Token: 0x0400E629 RID: 58921
			[NonSerialized]
			public int Plane3ChainIndex = -1;

			// Token: 0x0400E62A RID: 58922
			[NonSerialized]
			public int Plane3NodeIndex = -1;
		}
	}
}
