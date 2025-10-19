using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DD3 RID: 3539
	[Serializable]
	public abstract class IKSolver
	{
		// Token: 0x06006CEF RID: 27887 RVA: 0x0043A6B0 File Offset: 0x004388B0
		public bool IsValid()
		{
			string empty = string.Empty;
			return this.IsValid(ref empty);
		}

		// Token: 0x06006CF0 RID: 27888
		public abstract bool IsValid(ref string message);

		// Token: 0x06006CF1 RID: 27889 RVA: 0x0043A6CC File Offset: 0x004388CC
		public void Initiate(Transform root)
		{
			if (this.OnPreInitiate != null)
			{
				this.OnPreInitiate();
			}
			if (root == null)
			{
				Debug.LogError("Initiating IKSolver with null root Transform.");
			}
			this.root = root;
			this.initiated = false;
			string empty = string.Empty;
			if (!this.IsValid(ref empty))
			{
				GClass1465.Log(empty, root, false);
				return;
			}
			this.OnInitiate();
			this.StoreDefaultLocalState();
			this.initiated = true;
			this.FirstInitiation = false;
			if (this.OnPostInitiate != null)
			{
				this.OnPostInitiate();
			}
		}

		// Token: 0x06006CF2 RID: 27890 RVA: 0x0043A754 File Offset: 0x00438954
		public void Update()
		{
			if (this.OnPreUpdate != null)
			{
				this.OnPreUpdate();
			}
			if (this.FirstInitiation)
			{
				this.Initiate(this.root);
			}
			if (!this.initiated)
			{
				return;
			}
			this.OnUpdate();
			if (this.OnPostUpdate != null)
			{
				this.OnPostUpdate();
			}
		}

		// Token: 0x06006CF3 RID: 27891 RVA: 0x001C0B25 File Offset: 0x001BED25
		public virtual Vector3 GetIKPosition()
		{
			return this.IKPosition;
		}

		// Token: 0x06006CF4 RID: 27892 RVA: 0x001C0B2D File Offset: 0x001BED2D
		public void SetIKPosition(Vector3 position)
		{
			this.IKPosition = position;
		}

		// Token: 0x06006CF5 RID: 27893 RVA: 0x001C0B36 File Offset: 0x001BED36
		public float GetIKPositionWeight()
		{
			return this.IKPositionWeight;
		}

		// Token: 0x06006CF6 RID: 27894 RVA: 0x001C0B3E File Offset: 0x001BED3E
		public void SetIKPositionWeight(float weight)
		{
			this.IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
		}

		// Token: 0x06006CF7 RID: 27895 RVA: 0x001C0B56 File Offset: 0x001BED56
		public Transform GetRoot()
		{
			return this.root;
		}

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x06006CF8 RID: 27896 RVA: 0x001C0B5E File Offset: 0x001BED5E
		// (set) Token: 0x06006CF9 RID: 27897 RVA: 0x001C0B66 File Offset: 0x001BED66
		public bool initiated { get; set; }

		// Token: 0x06006CFA RID: 27898
		public abstract IKSolver.Point[] GetPoints();

		// Token: 0x06006CFB RID: 27899
		public abstract IKSolver.Point GetPoint(Transform transform);

		// Token: 0x06006CFC RID: 27900
		public abstract void FixTransforms();

		// Token: 0x06006CFD RID: 27901
		public abstract void StoreDefaultLocalState();

		// Token: 0x06006CFE RID: 27902
		public abstract void OnInitiate();

		// Token: 0x06006CFF RID: 27903
		public abstract void OnUpdate();

		// Token: 0x06006D00 RID: 27904 RVA: 0x001C0B6F File Offset: 0x001BED6F
		public void LogWarning(string message)
		{
			GClass1465.Log(message, this.root, true);
		}

		// Token: 0x06006D01 RID: 27905 RVA: 0x0043A7AC File Offset: 0x004389AC
		public static Transform ContainsDuplicateBone(IKSolver.Bone[] bones)
		{
			for (int i = 0; i < bones.Length; i++)
			{
				for (int j = 0; j < bones.Length; j++)
				{
					if (i != j && bones[i].transform == bones[j].transform)
					{
						return bones[i].transform;
					}
				}
			}
			return null;
		}

		// Token: 0x06006D02 RID: 27906 RVA: 0x0043A7FC File Offset: 0x004389FC
		public static bool HierarchyIsValid(IKSolver.Bone[] bones)
		{
			for (int i = 1; i < bones.Length; i++)
			{
				if (!GClass1461.IsAncestor(bones[i].transform, bones[i - 1].transform))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06006D03 RID: 27907 RVA: 0x0043A834 File Offset: 0x00438A34
		public static float PreSolveBones(ref IKSolver.Bone[] bones)
		{
			float num = 0f;
			for (int i = 0; i < bones.Length; i++)
			{
				bones[i].solverPosition = bones[i].transform.position;
				bones[i].solverRotation = bones[i].transform.rotation;
			}
			for (int j = 0; j < bones.Length; j++)
			{
				if (j < bones.Length - 1)
				{
					bones[j].sqrMag = (bones[j + 1].solverPosition - bones[j].solverPosition).sqrMagnitude;
					bones[j].length = Mathf.Sqrt(bones[j].sqrMag);
					num += bones[j].length;
					bones[j].axis = Quaternion.Inverse(bones[j].solverRotation) * (bones[j + 1].solverPosition - bones[j].solverPosition);
				}
				else
				{
					bones[j].sqrMag = 0f;
					bones[j].length = 0f;
				}
			}
			return num;
		}

		// Token: 0x06006D04 RID: 27908 RVA: 0x0043A948 File Offset: 0x00438B48
		public static void SolverRotateBonesAroundPoint(IKSolver.Bone[] bones, int index, Vector3 point, Quaternion rotation)
		{
			for (int i = index; i < bones.Length; i++)
			{
				if (bones[i] != null)
				{
					Vector3 point2 = bones[i].solverPosition - point;
					bones[i].solverPosition = point + rotation * point2;
					bones[i].solverRotation = rotation * bones[i].solverRotation;
				}
			}
		}

		// Token: 0x06006D05 RID: 27909 RVA: 0x0043A9A4 File Offset: 0x00438BA4
		public static void SolverRotate(IKSolver.Bone[] bones, int index, Quaternion rotation)
		{
			Quaternion rotation2 = GClass1463.FromToRotation(bones[index].solverRotation, rotation);
			IKSolver.SolverRotateBonesAroundPoint(bones, index, bones[index].solverPosition, rotation2);
		}

		// Token: 0x06006D06 RID: 27910 RVA: 0x001C0B7E File Offset: 0x001BED7E
		public IKSolver()
		{
		}

		// Token: 0x04005FA7 RID: 24487
		public bool Quick;

		// Token: 0x04005FA8 RID: 24488
		[HideInInspector]
		public Vector3 IKPosition;

		// Token: 0x04005FA9 RID: 24489
		[Range(0f, 1f)]
		public float IKPositionWeight = 1f;

		// Token: 0x04005FAB RID: 24491
		public IKSolver.GDelegate47 OnPreInitiate;

		// Token: 0x04005FAC RID: 24492
		public IKSolver.GDelegate47 OnPostInitiate;

		// Token: 0x04005FAD RID: 24493
		public IKSolver.GDelegate47 OnPreUpdate;

		// Token: 0x04005FAE RID: 24494
		public IKSolver.GDelegate47 OnPostUpdate;

		// Token: 0x04005FAF RID: 24495
		[NonSerialized]
		public bool FirstInitiation = true;

		// Token: 0x04005FB0 RID: 24496
		[SerializeField]
		[HideInInspector]
		public Transform root;

		// Token: 0x020027AC RID: 10156
		[Serializable]
		public class Point
		{
			// Token: 0x06011D54 RID: 73044 RVA: 0x00239CC5 File Offset: 0x00237EC5
			public void StoreDefaultLocalState()
			{
				this.defaultLocalPosition = this.transform.localPosition;
				this.defaultLocalRotation = this.transform.localRotation;
			}

			// Token: 0x06011D55 RID: 73045 RVA: 0x00674D5C File Offset: 0x00672F5C
			public void FixTransform()
			{
				if (this.transform.localPosition != this.defaultLocalPosition)
				{
					this.transform.localPosition = this.defaultLocalPosition;
				}
				if (this.transform.localRotation != this.defaultLocalRotation)
				{
					this.transform.localRotation = this.defaultLocalRotation;
				}
			}

			// Token: 0x06011D56 RID: 73046 RVA: 0x00239CE9 File Offset: 0x00237EE9
			public void UpdateSolverPosition()
			{
				this.solverPosition = this.transform.position;
			}

			// Token: 0x06011D57 RID: 73047 RVA: 0x00239CFC File Offset: 0x00237EFC
			public void UpdateSolverLocalPosition()
			{
				this.solverPosition = this.transform.localPosition;
			}

			// Token: 0x06011D58 RID: 73048 RVA: 0x00239D0F File Offset: 0x00237F0F
			public void UpdateSolverState()
			{
				this.solverPosition = this.transform.position;
				this.solverRotation = this.transform.rotation;
			}

			// Token: 0x06011D59 RID: 73049 RVA: 0x00239D33 File Offset: 0x00237F33
			public void UpdateSolverLocalState()
			{
				this.solverPosition = this.transform.localPosition;
				this.solverRotation = this.transform.localRotation;
			}

			// Token: 0x0400E630 RID: 58928
			public Transform transform;

			// Token: 0x0400E631 RID: 58929
			[Range(0f, 1f)]
			public float weight = 1f;

			// Token: 0x0400E632 RID: 58930
			public Vector3 solverPosition;

			// Token: 0x0400E633 RID: 58931
			public Quaternion solverRotation = Quaternion.identity;

			// Token: 0x0400E634 RID: 58932
			public Vector3 defaultLocalPosition;

			// Token: 0x0400E635 RID: 58933
			public Quaternion defaultLocalRotation;
		}

		// Token: 0x020027AD RID: 10157
		[Serializable]
		public class Bone : IKSolver.Point
		{
			// Token: 0x17002E99 RID: 11929
			// (get) Token: 0x06011D5B RID: 73051 RVA: 0x00674DBC File Offset: 0x00672FBC
			// (set) Token: 0x06011D5C RID: 73052 RVA: 0x00239D75 File Offset: 0x00237F75
			public RotationLimit rotationLimit
			{
				get
				{
					if (!this.IsLimited)
					{
						return null;
					}
					if (this.RotationLimit == null)
					{
						this.RotationLimit = this.transform.GetComponent<RotationLimit>();
					}
					this.IsLimited = (this.RotationLimit != null);
					return this.RotationLimit;
				}
				set
				{
					this.RotationLimit = value;
					this.IsLimited = (value != null);
				}
			}

			// Token: 0x06011D5D RID: 73053 RVA: 0x00674E0C File Offset: 0x0067300C
			public void Swing(Vector3 swingTarget, float weight = 1f)
			{
				if (weight <= 0f)
				{
					return;
				}
				Quaternion quaternion = Quaternion.FromToRotation(this.transform.rotation * this.axis, swingTarget - this.transform.position);
				if (weight >= 1f)
				{
					this.transform.rotation = quaternion * this.transform.rotation;
					return;
				}
				this.transform.rotation = Quaternion.Lerp(Quaternion.identity, quaternion, weight) * this.transform.rotation;
			}

			// Token: 0x06011D5E RID: 73054 RVA: 0x00674E9C File Offset: 0x0067309C
			public void SolverSwing(IKSolver.Bone[] bones, int index, Vector3 swingTarget, float weight = 1f)
			{
				if (weight <= 0f)
				{
					return;
				}
				Quaternion quaternion = Quaternion.FromToRotation(this.solverRotation * this.axis, swingTarget - this.solverPosition);
				if (weight >= 1f)
				{
					for (int i = index; i < bones.Length; i++)
					{
						bones[i].solverRotation = quaternion * bones[i].solverRotation;
					}
					return;
				}
				for (int j = index; j < bones.Length; j++)
				{
					bones[j].solverRotation = Quaternion.Lerp(Quaternion.identity, quaternion, weight) * bones[j].solverRotation;
				}
			}

			// Token: 0x06011D5F RID: 73055 RVA: 0x00674F34 File Offset: 0x00673134
			public void Swing2D(Vector3 swingTarget, float weight = 1f)
			{
				if (weight <= 0f)
				{
					return;
				}
				Vector3 vector = this.transform.rotation * this.axis;
				Vector3 vector2 = swingTarget - this.transform.position;
				float current = Mathf.Atan2(vector.x, vector.y) * 57.29578f;
				float target = Mathf.Atan2(vector2.x, vector2.y) * 57.29578f;
				this.transform.rotation = Quaternion.AngleAxis(Mathf.DeltaAngle(current, target) * weight, Vector3.back) * this.transform.rotation;
			}

			// Token: 0x06011D60 RID: 73056 RVA: 0x00674FD4 File Offset: 0x006731D4
			public Quaternion GetSolverSwing(Vector3 swingTarget, float weight = 1f)
			{
				if (weight <= 0f)
				{
					return Quaternion.identity;
				}
				Quaternion quaternion = Quaternion.FromToRotation(this.solverRotation * this.axis, swingTarget - this.solverPosition);
				if (weight >= 1f)
				{
					return quaternion;
				}
				return Quaternion.Lerp(Quaternion.identity, quaternion, weight);
			}

			// Token: 0x06011D61 RID: 73057 RVA: 0x00239D8B File Offset: 0x00237F8B
			public void SetToSolverPosition()
			{
				this.transform.position = this.solverPosition;
			}

			// Token: 0x06011D62 RID: 73058 RVA: 0x00239D9E File Offset: 0x00237F9E
			public Bone()
			{
			}

			// Token: 0x06011D63 RID: 73059 RVA: 0x00239DBD File Offset: 0x00237FBD
			public Bone(Transform transform)
			{
				this.transform = transform;
			}

			// Token: 0x06011D64 RID: 73060 RVA: 0x00239DE3 File Offset: 0x00237FE3
			public Bone(Transform transform, float weight)
			{
				this.transform = transform;
				this.weight = weight;
			}

			// Token: 0x0400E636 RID: 58934
			public float length;

			// Token: 0x0400E637 RID: 58935
			public float sqrMag;

			// Token: 0x0400E638 RID: 58936
			public Vector3 axis = -Vector3.right;

			// Token: 0x0400E639 RID: 58937
			[NonSerialized]
			public RotationLimit RotationLimit;

			// Token: 0x0400E63A RID: 58938
			[NonSerialized]
			public bool IsLimited = true;
		}

		// Token: 0x020027AE RID: 10158
		[Serializable]
		public class Node : IKSolver.Point
		{
			// Token: 0x06011D65 RID: 73061 RVA: 0x00239E10 File Offset: 0x00238010
			public Node()
			{
			}

			// Token: 0x06011D66 RID: 73062 RVA: 0x00239E18 File Offset: 0x00238018
			public Node(Transform transform)
			{
				this.transform = transform;
			}

			// Token: 0x06011D67 RID: 73063 RVA: 0x00239E27 File Offset: 0x00238027
			public Node(Transform transform, float weight)
			{
				this.transform = transform;
				this.weight = weight;
			}

			// Token: 0x0400E63B RID: 58939
			public float length;

			// Token: 0x0400E63C RID: 58940
			public float effectorPositionWeight;

			// Token: 0x0400E63D RID: 58941
			public float effectorRotationWeight;

			// Token: 0x0400E63E RID: 58942
			public Vector3 offset;
		}

		// Token: 0x020027AF RID: 10159
		// (Invoke) Token: 0x06011D69 RID: 73065
		public delegate void GDelegate47();

		// Token: 0x020027B0 RID: 10160
		// (Invoke) Token: 0x06011D6D RID: 73069
		public delegate void GDelegate48(int i);
	}
}
