using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DCC RID: 3532
	[Serializable]
	public class FBIKChain
	{
		// Token: 0x06006C9B RID: 27803 RVA: 0x0043791C File Offset: 0x00435B1C
		public FBIKChain()
		{
		}

		// Token: 0x06006C9C RID: 27804 RVA: 0x00437984 File Offset: 0x00435B84
		public FBIKChain(float pin, float pull, params Transform[] nodeTransforms)
		{
			this.pin = pin;
			this.pull = pull;
			this.SetNodes(nodeTransforms);
			this.children = new int[0];
		}

		// Token: 0x06006C9D RID: 27805 RVA: 0x00437A0C File Offset: 0x00435C0C
		public void SetNodes(params Transform[] boneTransforms)
		{
			this.nodes = new IKSolver.Node[boneTransforms.Length];
			for (int i = 0; i < boneTransforms.Length; i++)
			{
				this.nodes[i] = new IKSolver.Node(boneTransforms[i]);
			}
		}

		// Token: 0x06006C9E RID: 27806 RVA: 0x00437A48 File Offset: 0x00435C48
		public int GetNodeIndex(Transform boneTransform)
		{
			for (int i = 0; i < this.nodes.Length; i++)
			{
				if (this.nodes[i].transform == boneTransform)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06006C9F RID: 27807 RVA: 0x00437A80 File Offset: 0x00435C80
		public bool IsValid(ref string message)
		{
			if (this.nodes.Length == 0)
			{
				message = "FBIK chain contains no nodes.";
				return false;
			}
			IKSolver.Node[] array = this.nodes;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].transform == null)
				{
					message = "Node transform is null in FBIK chain.";
					return false;
				}
			}
			return true;
		}

		// Token: 0x06006CA0 RID: 27808 RVA: 0x00437AD0 File Offset: 0x00435CD0
		public void Initiate(IKSolverFullBody solver)
		{
			this.Initiated = false;
			foreach (IKSolver.Node node in this.nodes)
			{
				node.solverPosition = node.transform.position;
			}
			this.method_0(solver);
			FBIKChain.ChildConstraint[] array2 = this.childConstraints;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].Initiate(solver);
			}
			if (this.nodes.Length == 3)
			{
				this.bendConstraint.SetBones(this.nodes[0].transform, this.nodes[1].transform, this.nodes[2].transform);
				this.bendConstraint.Initiate(solver);
			}
			this.CrossFades = new float[this.children.Length];
			this.Initiated = true;
		}

		// Token: 0x06006CA1 RID: 27809 RVA: 0x00437B94 File Offset: 0x00435D94
		public void ReadPose(IKSolverFullBody solver, bool fullBody)
		{
			if (!this.Initiated)
			{
				return;
			}
			for (int i = 0; i < this.nodes.Length; i++)
			{
				this.nodes[i].solverPosition = this.nodes[i].transform.position + this.nodes[i].offset;
			}
			this.method_0(solver);
			if (fullBody)
			{
				for (int j = 0; j < this.childConstraints.Length; j++)
				{
					this.childConstraints[j].OnPreSolve(solver);
				}
				if (this.children.Length != 0)
				{
					float num = this.nodes[this.nodes.Length - 1].effectorPositionWeight;
					for (int k = 0; k < this.children.Length; k++)
					{
						num += solver.chain[this.children[k]].nodes[0].effectorPositionWeight * solver.chain[this.children[k]].pull;
					}
					num = Mathf.Clamp(num, 1f, float.PositiveInfinity);
					for (int l = 0; l < this.children.Length; l++)
					{
						this.CrossFades[l] = solver.chain[this.children[l]].nodes[0].effectorPositionWeight * solver.chain[this.children[l]].pull / num;
					}
				}
				this.PullParentSum = 0f;
				for (int m = 0; m < this.children.Length; m++)
				{
					this.PullParentSum += solver.chain[this.children[m]].pull;
				}
				this.PullParentSum = Mathf.Clamp(this.PullParentSum, 1f, float.PositiveInfinity);
				if (this.nodes.Length == 3)
				{
					this.ReachForce = this.reach * Mathf.Clamp(this.nodes[2].effectorPositionWeight, 0f, 1f);
				}
				else
				{
					this.ReachForce = 0f;
				}
				if (this.push > 0f && this.nodes.Length > 1)
				{
					this.Distance = Vector3.Distance(this.nodes[0].transform.position, this.nodes[this.nodes.Length - 1].transform.position);
				}
			}
		}

		// Token: 0x06006CA2 RID: 27810 RVA: 0x00437DDC File Offset: 0x00435FDC
		public void method_0(IKSolverFullBody solver)
		{
			this.Length = 0f;
			for (int i = 0; i < this.nodes.Length - 1; i++)
			{
				this.nodes[i].length = Vector3.Distance(this.nodes[i].transform.position, this.nodes[i + 1].transform.position);
				this.Length += this.nodes[i].length;
				if (this.nodes[i].length == 0f)
				{
					GClass1465.Log(string.Concat(new string[]
					{
						"Bone ",
						this.nodes[i].transform.name,
						" - ",
						this.nodes[i + 1].transform.name,
						" length is zero, can not solve."
					}), this.nodes[i].transform, false);
					return;
				}
			}
			for (int j = 0; j < this.children.Length; j++)
			{
				solver.chain[this.children[j]].RootLength = (solver.chain[this.children[j]].nodes[0].transform.position - this.nodes[this.nodes.Length - 1].transform.position).magnitude;
				if (solver.chain[this.children[j]].RootLength == 0f)
				{
					return;
				}
			}
			if (this.nodes.Length == 3)
			{
				this.SqrMag1 = this.nodes[0].length * this.nodes[0].length;
				this.SqrMag2 = this.nodes[1].length * this.nodes[1].length;
				this.SqrMagDif = this.SqrMag1 - this.SqrMag2;
			}
		}

		// Token: 0x06006CA3 RID: 27811 RVA: 0x00437FC8 File Offset: 0x004361C8
		public void Reach(IKSolverFullBody solver)
		{
			if (!this.Initiated)
			{
				return;
			}
			for (int i = 0; i < this.children.Length; i++)
			{
				solver.chain[this.children[i]].Reach(solver);
			}
			if (this.ReachForce <= 0f)
			{
				return;
			}
			Vector3 vector = this.nodes[2].solverPosition - this.nodes[0].solverPosition;
			if (vector == Vector3.zero)
			{
				return;
			}
			float magnitude = vector.magnitude;
			Vector3 a = vector / magnitude * this.Length;
			float num = Mathf.Clamp(magnitude / this.Length, 1f - this.ReachForce, 1f + this.ReachForce) - 1f;
			num = Mathf.Clamp(num + this.ReachForce, -1f, 1f);
			FBIKChain.Smoothing smoothing = this.reachSmoothing;
			if (smoothing != FBIKChain.Smoothing.Exponential)
			{
				if (smoothing == FBIKChain.Smoothing.Cubic)
				{
					num *= num * num;
				}
			}
			else
			{
				num *= num;
			}
			Vector3 vector2 = a * Mathf.Clamp(num, 0f, magnitude);
			this.nodes[0].solverPosition += vector2 * (1f - this.nodes[0].effectorPositionWeight);
			this.nodes[2].solverPosition += vector2;
		}

		// Token: 0x06006CA4 RID: 27812 RVA: 0x00438128 File Offset: 0x00436328
		public Vector3 Push(IKSolverFullBody solver)
		{
			Vector3 vector = Vector3.zero;
			for (int i = 0; i < this.children.Length; i++)
			{
				vector += solver.chain[this.children[i]].Push(solver) * solver.chain[this.children[i]].pushParent;
			}
			this.nodes[this.nodes.Length - 1].solverPosition += vector;
			if (this.nodes.Length < 2)
			{
				return Vector3.zero;
			}
			if (this.push <= 0f)
			{
				return Vector3.zero;
			}
			Vector3 a = this.nodes[2].solverPosition - this.nodes[0].solverPosition;
			float magnitude = a.magnitude;
			if (magnitude == 0f)
			{
				return Vector3.zero;
			}
			float num = 1f - magnitude / this.Distance;
			if (num <= 0f)
			{
				return Vector3.zero;
			}
			FBIKChain.Smoothing smoothing = this.pushSmoothing;
			if (smoothing != FBIKChain.Smoothing.Exponential)
			{
				if (smoothing == FBIKChain.Smoothing.Cubic)
				{
					num *= num * num;
				}
			}
			else
			{
				num *= num;
			}
			Vector3 vector2 = -a * num * this.push;
			this.nodes[0].solverPosition += vector2;
			return vector2;
		}

		// Token: 0x06006CA5 RID: 27813 RVA: 0x00438278 File Offset: 0x00436478
		public void SolveTrigonometric(IKSolverFullBody solver, bool calculateBendDirection = false)
		{
			if (!this.Initiated)
			{
				return;
			}
			for (int i = 0; i < this.children.Length; i++)
			{
				solver.chain[this.children[i]].SolveTrigonometric(solver, calculateBendDirection);
			}
			if (this.nodes.Length != 3)
			{
				return;
			}
			Vector3 a = this.nodes[2].solverPosition - this.nodes[0].solverPosition;
			float magnitude = a.magnitude;
			if (magnitude == 0f)
			{
				return;
			}
			float num = Mathf.Clamp(magnitude, 0f, this.Length * 0.99999f);
			Vector3 direction = a / magnitude * num;
			Vector3 bendDirection = (!calculateBendDirection || !this.bendConstraint.initiated) ? (this.nodes[1].solverPosition - this.nodes[0].solverPosition) : this.bendConstraint.GetDir(solver);
			Vector3 dirToBendPoint = this.GetDirToBendPoint(direction, bendDirection, num);
			this.nodes[1].solverPosition = this.nodes[0].solverPosition + dirToBendPoint;
		}

		// Token: 0x06006CA6 RID: 27814 RVA: 0x0043838C File Offset: 0x0043658C
		public void Stage1(IKSolverFullBody solver)
		{
			for (int i = 0; i < this.children.Length; i++)
			{
				solver.chain[this.children[i]].Stage1(solver);
			}
			if (this.children.Length == 0)
			{
				this.ForwardReach(this.nodes[this.nodes.Length - 1].solverPosition);
				return;
			}
			Vector3 a = this.nodes[this.nodes.Length - 1].solverPosition;
			this.method_2(solver);
			for (int j = 0; j < this.children.Length; j++)
			{
				Vector3 a2 = solver.chain[this.children[j]].nodes[0].solverPosition;
				if (solver.chain[this.children[j]].RootLength > 0f)
				{
					a2 = this.method_1(this.nodes[this.nodes.Length - 1].solverPosition, solver.chain[this.children[j]].nodes[0].solverPosition, solver.chain[this.children[j]].RootLength);
				}
				if (this.PullParentSum > 0f)
				{
					a += (a2 - this.nodes[this.nodes.Length - 1].solverPosition) * (solver.chain[this.children[j]].pull / this.PullParentSum);
				}
			}
			this.ForwardReach(Vector3.Lerp(a, this.nodes[this.nodes.Length - 1].solverPosition, this.pin));
		}

		// Token: 0x06006CA7 RID: 27815 RVA: 0x0043851C File Offset: 0x0043671C
		public void Stage2(IKSolverFullBody solver, Vector3 position)
		{
			this.method_4(position);
			int num = Mathf.Clamp(solver.iterations, 2, 4);
			if (this.childConstraints.Length != 0)
			{
				for (int i = 0; i < num; i++)
				{
					this.SolveConstraintSystems(solver);
				}
			}
			for (int j = 0; j < this.children.Length; j++)
			{
				solver.chain[this.children[j]].Stage2(solver, this.nodes[this.nodes.Length - 1].solverPosition);
			}
		}

		// Token: 0x06006CA8 RID: 27816 RVA: 0x00438598 File Offset: 0x00436798
		public void SolveConstraintSystems(IKSolverFullBody solver)
		{
			this.method_2(solver);
			for (int i = 0; i < this.children.Length; i++)
			{
				this.method_3(this.nodes[this.nodes.Length - 1], solver.chain[this.children[i]].nodes[0], this.CrossFades[i], solver.chain[this.children[i]].RootLength);
			}
		}

		// Token: 0x06006CA9 RID: 27817 RVA: 0x00438608 File Offset: 0x00436808
		public Vector3 method_1(Vector3 pos1, Vector3 pos2, float length)
		{
			return pos2 + (pos1 - pos2).normalized * length;
		}

		// Token: 0x06006CAA RID: 27818 RVA: 0x00438630 File Offset: 0x00436830
		public Vector3 GetDirToBendPoint(Vector3 direction, Vector3 bendDirection, float directionMagnitude)
		{
			float num = (directionMagnitude * directionMagnitude + this.SqrMagDif) / 2f / directionMagnitude;
			float y = (float)Math.Sqrt((double)Mathf.Clamp(this.SqrMag1 - num * num, 0f, float.PositiveInfinity));
			if (direction == Vector3.zero)
			{
				return Vector3.zero;
			}
			return Quaternion.LookRotation(direction, bendDirection) * new Vector3(0f, y, num);
		}

		// Token: 0x06006CAB RID: 27819 RVA: 0x0043869C File Offset: 0x0043689C
		public void method_2(IKSolverFullBody solver)
		{
			for (int i = 0; i < this.childConstraints.Length; i++)
			{
				this.childConstraints[i].Solve(solver);
			}
		}

		// Token: 0x06006CAC RID: 27820 RVA: 0x004386CC File Offset: 0x004368CC
		public void method_3(IKSolver.Node node1, IKSolver.Node node2, float crossFade, float distance)
		{
			Vector3 a = node2.solverPosition - node1.solverPosition;
			float magnitude = a.magnitude;
			if (distance == magnitude)
			{
				return;
			}
			if (magnitude == 0f)
			{
				return;
			}
			Vector3 a2 = a * (1f - distance / magnitude);
			node1.solverPosition += a2 * crossFade;
			node2.solverPosition -= a2 * (1f - crossFade);
		}

		// Token: 0x06006CAD RID: 27821 RVA: 0x0043874C File Offset: 0x0043694C
		public void ForwardReach(Vector3 position)
		{
			this.nodes[this.nodes.Length - 1].solverPosition = position;
			for (int i = this.nodes.Length - 2; i > -1; i--)
			{
				this.nodes[i].solverPosition = this.method_1(this.nodes[i].solverPosition, this.nodes[i + 1].solverPosition, this.nodes[i].length);
			}
		}

		// Token: 0x06006CAE RID: 27822 RVA: 0x004387C4 File Offset: 0x004369C4
		public void method_4(Vector3 position)
		{
			if (this.RootLength > 0f)
			{
				position = this.method_1(this.nodes[0].solverPosition, position, this.RootLength);
			}
			this.nodes[0].solverPosition = position;
			for (int i = 1; i < this.nodes.Length; i++)
			{
				this.nodes[i].solverPosition = this.method_1(this.nodes[i].solverPosition, this.nodes[i - 1].solverPosition, this.nodes[i - 1].length);
			}
		}

		// Token: 0x04005F44 RID: 24388
		[Range(0f, 1f)]
		public float pin;

		// Token: 0x04005F45 RID: 24389
		[Range(0f, 1f)]
		public float pull = 1f;

		// Token: 0x04005F46 RID: 24390
		[Range(0f, 1f)]
		public float push;

		// Token: 0x04005F47 RID: 24391
		[Range(-1f, 1f)]
		public float pushParent;

		// Token: 0x04005F48 RID: 24392
		[Range(0f, 1f)]
		public float reach = 0.1f;

		// Token: 0x04005F49 RID: 24393
		public FBIKChain.Smoothing reachSmoothing = FBIKChain.Smoothing.Exponential;

		// Token: 0x04005F4A RID: 24394
		public FBIKChain.Smoothing pushSmoothing = FBIKChain.Smoothing.Exponential;

		// Token: 0x04005F4B RID: 24395
		public IKSolver.Node[] nodes = new IKSolver.Node[0];

		// Token: 0x04005F4C RID: 24396
		public int[] children = new int[0];

		// Token: 0x04005F4D RID: 24397
		public FBIKChain.ChildConstraint[] childConstraints = new FBIKChain.ChildConstraint[0];

		// Token: 0x04005F4E RID: 24398
		public IKConstraintBend bendConstraint = new IKConstraintBend();

		// Token: 0x04005F4F RID: 24399
		[NonSerialized]
		public float RootLength;

		// Token: 0x04005F50 RID: 24400
		[NonSerialized]
		public bool Initiated;

		// Token: 0x04005F51 RID: 24401
		[NonSerialized]
		public float Length;

		// Token: 0x04005F52 RID: 24402
		[NonSerialized]
		public float Distance;

		// Token: 0x04005F53 RID: 24403
		[NonSerialized]
		public IKSolver.Point p;

		// Token: 0x04005F54 RID: 24404
		[NonSerialized]
		public float ReachForce;

		// Token: 0x04005F55 RID: 24405
		[NonSerialized]
		public float PullParentSum;

		// Token: 0x04005F56 RID: 24406
		[NonSerialized]
		public float[] CrossFades;

		// Token: 0x04005F57 RID: 24407
		[NonSerialized]
		public float SqrMag1;

		// Token: 0x04005F58 RID: 24408
		[NonSerialized]
		public float SqrMag2;

		// Token: 0x04005F59 RID: 24409
		[NonSerialized]
		public float SqrMagDif;

		// Token: 0x04005F5A RID: 24410
		[NonSerialized]
		public const float MaxLimbLength = 0.99999f;

		// Token: 0x020027A8 RID: 10152
		[Serializable]
		public class ChildConstraint
		{
			// Token: 0x17002E94 RID: 11924
			// (get) Token: 0x06011D32 RID: 73010 RVA: 0x00239A39 File Offset: 0x00237C39
			// (set) Token: 0x06011D33 RID: 73011 RVA: 0x00239A41 File Offset: 0x00237C41
			public float nominalDistance { get; set; }

			// Token: 0x17002E95 RID: 11925
			// (get) Token: 0x06011D34 RID: 73012 RVA: 0x00239A4A File Offset: 0x00237C4A
			// (set) Token: 0x06011D35 RID: 73013 RVA: 0x00239A52 File Offset: 0x00237C52
			public bool isRigid { get; set; }

			// Token: 0x06011D36 RID: 73014 RVA: 0x00239A5B File Offset: 0x00237C5B
			public ChildConstraint(Transform bone1, Transform bone2, float pushElasticity = 0f, float pullElasticity = 0f)
			{
				this.bone1 = bone1;
				this.bone2 = bone2;
				this.pushElasticity = pushElasticity;
				this.pullElasticity = pullElasticity;
			}

			// Token: 0x06011D37 RID: 73015 RVA: 0x00239A80 File Offset: 0x00237C80
			public void Initiate(IKSolverFullBody solver)
			{
				this.Chain1Index = solver.GetChainIndex(this.bone1);
				this.Chain2Index = solver.GetChainIndex(this.bone2);
				this.OnPreSolve(solver);
			}

			// Token: 0x06011D38 RID: 73016 RVA: 0x00674770 File Offset: 0x00672970
			public void OnPreSolve(IKSolverFullBody solver)
			{
				this.nominalDistance = Vector3.Distance(solver.chain[this.Chain1Index].nodes[0].transform.position, solver.chain[this.Chain2Index].nodes[0].transform.position);
				this.isRigid = (this.pushElasticity <= 0f && this.pullElasticity <= 0f);
				if (this.isRigid)
				{
					float num = solver.chain[this.Chain1Index].pull - solver.chain[this.Chain2Index].pull;
					this.CrossFade = 1f - (0.5f + num * 0.5f);
				}
				else
				{
					this.CrossFade = 0.5f;
				}
				this.InverseCrossFade = 1f - this.CrossFade;
			}

			// Token: 0x06011D39 RID: 73017 RVA: 0x00674850 File Offset: 0x00672A50
			public void Solve(IKSolverFullBody solver)
			{
				if (this.pushElasticity >= 1f && this.pullElasticity >= 1f)
				{
					return;
				}
				Vector3 a = solver.chain[this.Chain2Index].nodes[0].solverPosition - solver.chain[this.Chain1Index].nodes[0].solverPosition;
				float magnitude = a.magnitude;
				if (magnitude == this.nominalDistance)
				{
					return;
				}
				if (magnitude == 0f)
				{
					return;
				}
				float num = 1f;
				if (!this.isRigid)
				{
					float num2 = (magnitude > this.nominalDistance) ? this.pullElasticity : this.pushElasticity;
					num = 1f - num2;
				}
				num *= 1f - this.nominalDistance / magnitude;
				Vector3 a2 = a * num;
				solver.chain[this.Chain1Index].nodes[0].solverPosition += a2 * this.CrossFade;
				solver.chain[this.Chain2Index].nodes[0].solverPosition -= a2 * this.InverseCrossFade;
			}

			// Token: 0x0400E607 RID: 58887
			public float pushElasticity;

			// Token: 0x0400E608 RID: 58888
			public float pullElasticity;

			// Token: 0x0400E609 RID: 58889
			[SerializeField]
			public Transform bone1;

			// Token: 0x0400E60A RID: 58890
			[SerializeField]
			public Transform bone2;

			// Token: 0x0400E60D RID: 58893
			[NonSerialized]
			public float CrossFade;

			// Token: 0x0400E60E RID: 58894
			[NonSerialized]
			public float InverseCrossFade;

			// Token: 0x0400E60F RID: 58895
			[NonSerialized]
			public int Chain1Index;

			// Token: 0x0400E610 RID: 58896
			[NonSerialized]
			public int Chain2Index;
		}

		// Token: 0x020027A9 RID: 10153
		[Serializable]
		public enum Smoothing
		{
			// Token: 0x0400E612 RID: 58898
			None,
			// Token: 0x0400E613 RID: 58899
			Exponential,
			// Token: 0x0400E614 RID: 58900
			Cubic
		}
	}
}
