using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DD7 RID: 3543
	[Serializable]
	public class IKSolverFABRIKRoot : IKSolver
	{
		// Token: 0x06006D31 RID: 27953 RVA: 0x0043C094 File Offset: 0x0043A294
		public override bool IsValid(ref string message)
		{
			if (this.chains.Length == 0)
			{
				message = "IKSolverFABRIKRoot contains no chains.";
				return false;
			}
			FABRIKChain[] array = this.chains;
			for (int i = 0; i < array.Length; i++)
			{
				if (!array[i].IsValid(ref message))
				{
					return false;
				}
			}
			for (int j = 0; j < this.chains.Length; j++)
			{
				for (int k = 0; k < this.chains.Length; k++)
				{
					if (j != k && this.chains[j].ik == this.chains[k].ik)
					{
						message = this.chains[j].ik.name + " is represented more than once in IKSolverFABRIKRoot chain.";
						return false;
					}
				}
			}
			for (int l = 0; l < this.chains.Length; l++)
			{
				for (int m = 0; m < this.chains[l].children.Length; m++)
				{
					int num = this.chains[l].children[m];
					if (num < 0)
					{
						message = this.chains[l].ik.name + "IKSolverFABRIKRoot chain at index " + l.ToString() + " has invalid children array. Child index is < 0.";
						return false;
					}
					if (num == l)
					{
						message = this.chains[l].ik.name + "IKSolverFABRIKRoot chain at index " + l.ToString() + " has invalid children array. Child index is referencing to itself.";
						return false;
					}
					if (num >= this.chains.Length)
					{
						message = this.chains[l].ik.name + "IKSolverFABRIKRoot chain at index " + l.ToString() + " has invalid children array. Child index > number of chains";
						return false;
					}
					for (int n = 0; n < this.chains.Length; n++)
					{
						if (num == n)
						{
							for (int num2 = 0; num2 < this.chains[n].children.Length; num2++)
							{
								if (this.chains[n].children[num2] == l)
								{
									message = string.Concat(new string[]
									{
										"Circular parenting. ",
										this.chains[n].ik.name,
										" already has ",
										this.chains[l].ik.name,
										" listed as it's child."
									});
									return false;
								}
							}
						}
					}
					for (int num3 = 0; num3 < this.chains[l].children.Length; num3++)
					{
						if (m != num3 && this.chains[l].children[num3] == num)
						{
							message = "Chain number " + num.ToString() + " is represented more than once in the children of " + this.chains[l].ik.name;
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06006D32 RID: 27954 RVA: 0x0043C35C File Offset: 0x0043A55C
		public override void StoreDefaultLocalState()
		{
			this.RootDefaultPosition = this.root.localPosition;
			for (int i = 0; i < this.chains.Length; i++)
			{
				this.chains[i].ik.solver.StoreDefaultLocalState();
			}
		}

		// Token: 0x06006D33 RID: 27955 RVA: 0x0043C3A4 File Offset: 0x0043A5A4
		public override void FixTransforms()
		{
			this.root.localPosition = this.RootDefaultPosition;
			for (int i = 0; i < this.chains.Length; i++)
			{
				this.chains[i].ik.solver.FixTransforms();
			}
		}

		// Token: 0x06006D34 RID: 27956 RVA: 0x0043C3EC File Offset: 0x0043A5EC
		public override void OnInitiate()
		{
			for (int i = 0; i < this.chains.Length; i++)
			{
				this.chains[i].Initiate();
			}
			this.IsRoot = new bool[this.chains.Length];
			for (int j = 0; j < this.chains.Length; j++)
			{
				this.IsRoot[j] = this.method_0(j);
			}
		}

		// Token: 0x06006D35 RID: 27957 RVA: 0x0043C450 File Offset: 0x0043A650
		public bool method_0(int index)
		{
			for (int i = 0; i < this.chains.Length; i++)
			{
				for (int j = 0; j < this.chains[i].children.Length; j++)
				{
					if (this.chains[i].children[j] == index)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06006D36 RID: 27958 RVA: 0x0043C4A4 File Offset: 0x0043A6A4
		public override void OnUpdate()
		{
			if (this.IKPositionWeight <= 0f && this.ZeroWeightApplied)
			{
				return;
			}
			this.IKPositionWeight = Mathf.Clamp(this.IKPositionWeight, 0f, 1f);
			for (int i = 0; i < this.chains.Length; i++)
			{
				this.chains[i].ik.solver.IKPositionWeight = this.IKPositionWeight;
			}
			if (this.IKPositionWeight <= 0f)
			{
				this.ZeroWeightApplied = true;
				return;
			}
			this.ZeroWeightApplied = false;
			for (int j = 0; j < this.iterations; j++)
			{
				for (int k = 0; k < this.chains.Length; k++)
				{
					if (this.IsRoot[k])
					{
						this.chains[k].Stage1(this.chains);
					}
				}
				Vector3 vector = this.method_2();
				this.root.position = vector;
				for (int l = 0; l < this.chains.Length; l++)
				{
					if (this.IsRoot[l])
					{
						this.chains[l].Stage2(vector, this.chains);
					}
				}
			}
		}

		// Token: 0x06006D37 RID: 27959 RVA: 0x0043C5BC File Offset: 0x0043A7BC
		public override IKSolver.Point[] GetPoints()
		{
			IKSolver.Point[] result = new IKSolver.Point[0];
			for (int i = 0; i < this.chains.Length; i++)
			{
				this.method_1(ref result, this.chains[i]);
			}
			return result;
		}

		// Token: 0x06006D38 RID: 27960 RVA: 0x0043C5F4 File Offset: 0x0043A7F4
		public override IKSolver.Point GetPoint(Transform transform)
		{
			for (int i = 0; i < this.chains.Length; i++)
			{
				IKSolver.Point point = this.chains[i].ik.solver.GetPoint(transform);
				if (point != null)
				{
					return point;
				}
			}
			return null;
		}

		// Token: 0x06006D39 RID: 27961 RVA: 0x0043C638 File Offset: 0x0043A838
		public void method_1(ref IKSolver.Point[] array, FABRIKChain chain)
		{
			IKSolver.Point[] points = chain.ik.solver.GetPoints();
			Array.Resize<IKSolver.Point>(ref array, array.Length + points.Length);
			int num = 0;
			for (int i = array.Length - points.Length; i < array.Length; i++)
			{
				array[i] = points[num];
				num++;
			}
		}

		// Token: 0x06006D3A RID: 27962 RVA: 0x0043C688 File Offset: 0x0043A888
		public Vector3 method_2()
		{
			Vector3 vector = this.root.position;
			if (this.rootPin >= 1f)
			{
				return vector;
			}
			float num = 0f;
			for (int i = 0; i < this.chains.Length; i++)
			{
				if (this.IsRoot[i])
				{
					num += this.chains[i].pull;
				}
			}
			for (int j = 0; j < this.chains.Length; j++)
			{
				if (this.IsRoot[j] && num > 0f)
				{
					vector += (this.chains[j].ik.solver.bones[0].solverPosition - this.root.position) * (this.chains[j].pull / Mathf.Clamp(num, 1f, num));
				}
			}
			return Vector3.Lerp(vector, this.root.position, this.rootPin);
		}

		// Token: 0x04005FC2 RID: 24514
		public int iterations = 4;

		// Token: 0x04005FC3 RID: 24515
		[Range(0f, 1f)]
		public float rootPin;

		// Token: 0x04005FC4 RID: 24516
		public FABRIKChain[] chains = new FABRIKChain[0];

		// Token: 0x04005FC5 RID: 24517
		[NonSerialized]
		public bool ZeroWeightApplied;

		// Token: 0x04005FC6 RID: 24518
		[NonSerialized]
		public bool[] IsRoot;

		// Token: 0x04005FC7 RID: 24519
		[NonSerialized]
		public Vector3 RootDefaultPosition;
	}
}
