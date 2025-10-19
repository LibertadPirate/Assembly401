using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DD8 RID: 3544
	[Serializable]
	public class IKSolverFullBody : IKSolver
	{
		// Token: 0x06006D3C RID: 27964 RVA: 0x0043C774 File Offset: 0x0043A974
		public IKEffector GetEffector(Transform t)
		{
			for (int i = 0; i < this.effectors.Length; i++)
			{
				if (this.effectors[i].bone == t)
				{
					return this.effectors[i];
				}
			}
			return null;
		}

		// Token: 0x06006D3D RID: 27965 RVA: 0x0043C7B4 File Offset: 0x0043A9B4
		public FBIKChain GetChain(Transform transform)
		{
			int chainIndex = this.GetChainIndex(transform);
			if (chainIndex == -1)
			{
				return null;
			}
			return this.chain[chainIndex];
		}

		// Token: 0x06006D3E RID: 27966 RVA: 0x0043C7D8 File Offset: 0x0043A9D8
		public int GetChainIndex(Transform transform)
		{
			for (int i = 0; i < this.chain.Length; i++)
			{
				for (int j = 0; j < this.chain[i].nodes.Length; j++)
				{
					if (this.chain[i].nodes[j].transform == transform)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06006D3F RID: 27967 RVA: 0x001C0D9F File Offset: 0x001BEF9F
		public IKSolver.Node GetNode(int chainIndex, int nodeIndex)
		{
			return this.chain[chainIndex].nodes[nodeIndex];
		}

		// Token: 0x06006D40 RID: 27968 RVA: 0x001C0DB0 File Offset: 0x001BEFB0
		public void GetChainAndNodeIndexes(Transform transform, out int chainIndex, out int nodeIndex)
		{
			chainIndex = this.GetChainIndex(transform);
			if (chainIndex == -1)
			{
				nodeIndex = -1;
				return;
			}
			nodeIndex = this.chain[chainIndex].GetNodeIndex(transform);
		}

		// Token: 0x06006D41 RID: 27969 RVA: 0x0043C834 File Offset: 0x0043AA34
		public override IKSolver.Point[] GetPoints()
		{
			int num = 0;
			for (int i = 0; i < this.chain.Length; i++)
			{
				num += this.chain[i].nodes.Length;
			}
			IKSolver.Point[] array = new IKSolver.Point[num];
			int num2 = 0;
			for (int j = 0; j < this.chain.Length; j++)
			{
				for (int k = 0; k < this.chain[j].nodes.Length; k++)
				{
					array[num2] = this.chain[j].nodes[k];
				}
			}
			return array;
		}

		// Token: 0x06006D42 RID: 27970 RVA: 0x0043C8BC File Offset: 0x0043AABC
		public override IKSolver.Point GetPoint(Transform transform)
		{
			for (int i = 0; i < this.chain.Length; i++)
			{
				for (int j = 0; j < this.chain[i].nodes.Length; j++)
				{
					if (this.chain[i].nodes[j].transform == transform)
					{
						return this.chain[i].nodes[j];
					}
				}
			}
			return null;
		}

		// Token: 0x06006D43 RID: 27971 RVA: 0x0043C924 File Offset: 0x0043AB24
		public override bool IsValid(ref string message)
		{
			if (this.chain == null)
			{
				message = "FBIK chain is null, can't initiate solver.";
				return false;
			}
			if (this.chain.Length == 0)
			{
				message = "FBIK chain length is 0, can't initiate solver.";
				return false;
			}
			for (int i = 0; i < this.chain.Length; i++)
			{
				if (!this.chain[i].IsValid(ref message))
				{
					return false;
				}
			}
			IKEffector[] array = this.effectors;
			for (int j = 0; j < array.Length; j++)
			{
				if (!array[j].IsValid(this, ref message))
				{
					return false;
				}
			}
			if (!this.spineMapping.IsValid(this, ref message))
			{
				return false;
			}
			IKMappingLimb[] array2 = this.limbMappings;
			for (int j = 0; j < array2.Length; j++)
			{
				if (!array2[j].IsValid(this, ref message))
				{
					return false;
				}
			}
			IKMappingBone[] array3 = this.boneMappings;
			for (int j = 0; j < array3.Length; j++)
			{
				if (!array3[j].IsValid(this, ref message))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06006D44 RID: 27972 RVA: 0x0043C9FC File Offset: 0x0043ABFC
		public override void StoreDefaultLocalState()
		{
			this.spineMapping.StoreDefaultLocalState();
			for (int i = 0; i < this.limbMappings.Length; i++)
			{
				this.limbMappings[i].StoreDefaultLocalState();
			}
			for (int j = 0; j < this.boneMappings.Length; j++)
			{
				this.boneMappings[j].StoreDefaultLocalState();
			}
			if (this.OnStoreDefaultLocalState != null)
			{
				this.OnStoreDefaultLocalState();
			}
		}

		// Token: 0x06006D45 RID: 27973 RVA: 0x0043CA68 File Offset: 0x0043AC68
		public override void FixTransforms()
		{
			if (this.IKPositionWeight <= 0f)
			{
				return;
			}
			this.spineMapping.FixTransforms();
			for (int i = 0; i < this.limbMappings.Length; i++)
			{
				this.limbMappings[i].FixTransforms();
			}
			for (int j = 0; j < this.boneMappings.Length; j++)
			{
				this.boneMappings[j].FixTransforms();
			}
			if (this.OnFixTransforms != null)
			{
				this.OnFixTransforms();
			}
		}

		// Token: 0x06006D46 RID: 27974 RVA: 0x0043CAE4 File Offset: 0x0043ACE4
		public override void OnInitiate()
		{
			for (int i = 0; i < this.chain.Length; i++)
			{
				this.chain[i].Initiate(this);
			}
			IKEffector[] array = this.effectors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].Initiate(this);
			}
			this.spineMapping.Initiate(this);
			IKMappingBone[] array2 = this.boneMappings;
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j].Initiate(this);
			}
			IKMappingLimb[] array3 = this.limbMappings;
			for (int j = 0; j < array3.Length; j++)
			{
				array3[j].Initiate(this);
			}
		}

		// Token: 0x06006D47 RID: 27975 RVA: 0x0043CB7C File Offset: 0x0043AD7C
		public override void OnUpdate()
		{
			if (this.IKPositionWeight <= 0f)
			{
				for (int i = 0; i < this.effectors.Length; i++)
				{
					this.effectors[i].positionOffset = Vector3.zero;
				}
				return;
			}
			if (this.chain.Length == 0)
			{
				return;
			}
			this.IKPositionWeight = Mathf.Clamp(this.IKPositionWeight, 0f, 1f);
			if (this.OnPreRead != null)
			{
				this.OnPreRead();
			}
			this.ReadPose();
			if (this.OnPreSolve != null)
			{
				this.OnPreSolve();
			}
			this.Solve();
			if (this.OnPostSolve != null)
			{
				this.OnPostSolve();
			}
			this.WritePose();
			for (int j = 0; j < this.effectors.Length; j++)
			{
				this.effectors[j].OnPostWrite();
			}
		}

		// Token: 0x06006D48 RID: 27976 RVA: 0x0043CC4C File Offset: 0x0043AE4C
		public virtual void ReadPose()
		{
			for (int i = this.Quick ? 2 : 0; i < this.chain.Length; i++)
			{
				if (this.chain[i].bendConstraint.initiated)
				{
					this.chain[i].bendConstraint.LimitBend(this.IKPositionWeight, this.GetEffector(this.chain[i].nodes[2].transform).positionWeight);
				}
			}
			for (int j = 0; j < this.effectors.Length; j++)
			{
				this.effectors[j].ResetOffset(this);
			}
			for (int k = 0; k < this.effectors.Length; k++)
			{
				this.effectors[k].OnPreSolve(this);
			}
			for (int l = 0; l < this.chain.Length; l++)
			{
				this.chain[l].ReadPose(this, this.iterations > 0);
			}
			if (this.iterations > 0 && !this.Quick)
			{
				this.spineMapping.ReadPose();
				for (int m = 0; m < this.boneMappings.Length; m++)
				{
					this.boneMappings[m].ReadPose();
				}
			}
			for (int n = 0; n < this.limbMappings.Length; n++)
			{
				this.limbMappings[n].ReadPose();
			}
		}

		// Token: 0x06006D49 RID: 27977 RVA: 0x0043CD94 File Offset: 0x0043AF94
		public virtual void Solve()
		{
			if (this.iterations > 0)
			{
				for (int i = 0; i < this.iterations; i++)
				{
					if (this.OnPreIteration != null)
					{
						this.OnPreIteration(i);
					}
					if (!this.Quick)
					{
						for (int j = 0; j < this.effectors.Length; j++)
						{
							if (this.effectors[j].isEndEffector)
							{
								this.effectors[j].Update(this);
							}
						}
						this.chain[0].Push(this);
						this.chain[0].Reach(this);
						for (int k = 0; k < this.effectors.Length; k++)
						{
							if (!this.effectors[k].isEndEffector)
							{
								this.effectors[k].Update(this);
							}
						}
					}
					this.chain[0].SolveTrigonometric(this, false);
					this.chain[0].Stage1(this);
					if (!this.Quick)
					{
						for (int l = 0; l < this.effectors.Length; l++)
						{
							if (!this.effectors[l].isEndEffector)
							{
								this.effectors[l].Update(this);
							}
						}
					}
					this.chain[0].Stage2(this, this.chain[0].nodes[0].solverPosition);
					if (this.OnPostIteration != null)
					{
						this.OnPostIteration(i);
					}
				}
			}
			if (this.OnPreBend != null)
			{
				this.OnPreBend();
			}
			for (int m = 0; m < this.effectors.Length; m++)
			{
				if (this.effectors[m].isEndEffector)
				{
					this.effectors[m].Update(this);
				}
			}
			if (!this.Quick)
			{
				this.ApplyBendConstraints();
			}
		}

		// Token: 0x06006D4A RID: 27978 RVA: 0x001C0DD5 File Offset: 0x001BEFD5
		public virtual void ApplyBendConstraints()
		{
			this.chain[0].SolveTrigonometric(this, true);
		}

		// Token: 0x06006D4B RID: 27979 RVA: 0x0043CF40 File Offset: 0x0043B140
		public virtual void WritePose()
		{
			if (this.IKPositionWeight <= 0f)
			{
				return;
			}
			if (this.iterations > 0 && !this.Quick)
			{
				this.spineMapping.WritePose(this);
				for (int i = 0; i < this.boneMappings.Length; i++)
				{
					this.boneMappings[i].WritePose(this.IKPositionWeight);
				}
			}
			for (int j = this.Quick ? 2 : 0; j < this.limbMappings.Length; j++)
			{
				this.limbMappings[j].WritePose(this, this.iterations > 0);
			}
		}

		// Token: 0x04005FC8 RID: 24520
		[Range(0f, 10f)]
		public int iterations = 4;

		// Token: 0x04005FC9 RID: 24521
		public FBIKChain[] chain = new FBIKChain[0];

		// Token: 0x04005FCA RID: 24522
		public IKEffector[] effectors = new IKEffector[0];

		// Token: 0x04005FCB RID: 24523
		public IKMappingSpine spineMapping = new IKMappingSpine();

		// Token: 0x04005FCC RID: 24524
		public IKMappingBone[] boneMappings = new IKMappingBone[0];

		// Token: 0x04005FCD RID: 24525
		public IKMappingLimb[] limbMappings = new IKMappingLimb[0];

		// Token: 0x04005FCE RID: 24526
		public IKSolver.GDelegate47 OnPreRead;

		// Token: 0x04005FCF RID: 24527
		public IKSolver.GDelegate47 OnPreSolve;

		// Token: 0x04005FD0 RID: 24528
		public IKSolver.GDelegate48 OnPreIteration;

		// Token: 0x04005FD1 RID: 24529
		public IKSolver.GDelegate48 OnPostIteration;

		// Token: 0x04005FD2 RID: 24530
		public IKSolver.GDelegate47 OnPreBend;

		// Token: 0x04005FD3 RID: 24531
		public IKSolver.GDelegate47 OnPostSolve;

		// Token: 0x04005FD4 RID: 24532
		public IKSolver.GDelegate47 OnStoreDefaultLocalState;

		// Token: 0x04005FD5 RID: 24533
		public IKSolver.GDelegate47 OnFixTransforms;
	}
}
