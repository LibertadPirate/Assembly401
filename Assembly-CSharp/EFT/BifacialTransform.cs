using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001164 RID: 4452
	[Serializable]
	public class BifacialTransform
	{
		// Token: 0x17001566 RID: 5478
		// (get) Token: 0x06008CBD RID: 36029 RVA: 0x001D62B9 File Offset: 0x001D44B9
		// (set) Token: 0x06008CBE RID: 36030 RVA: 0x001D62C1 File Offset: 0x001D44C1
		public bool UseImitation
		{
			get
			{
				return this.UseImitation_1;
			}
			set
			{
				this.UseImitation_1 = value;
			}
		}

		// Token: 0x17001567 RID: 5479
		// (get) Token: 0x06008CBF RID: 36031 RVA: 0x001D62CA File Offset: 0x001D44CA
		// (set) Token: 0x06008CC0 RID: 36032 RVA: 0x001D62D2 File Offset: 0x001D44D2
		public bool AccumulatePositionAndRotation
		{
			get
			{
				return this.AccumulatePositionAndRotation_1;
			}
			set
			{
				this.AccumulatePositionAndRotation_1 = value;
				if (this.AccumulatePositionAndRotation_1)
				{
					this.AccumulatedPosition = this.position;
					this.AccumulatedRotation = this.rotation;
				}
			}
		}

		// Token: 0x06008CC1 RID: 36033 RVA: 0x004A0D78 File Offset: 0x0049EF78
		public void SetImitators(Func<Vector3> positionImitator, Action<Vector3> positionSetImitator, Func<Quaternion> rotationImitator, Action<Quaternion> rotationSetImitator, Action<Vector3, Quaternion> positionAndRotationSetImitator, Func<Vector3> localPositionImitator, Action<Vector3> localPositionSetImitator, Func<Quaternion> localRotationImitator, Action<Quaternion> localRotationSetImitator, Func<Vector3> forwardImitator, Func<Vector3> upImitator, Func<Vector3> rightImitator, Func<Vector3> eulerAnglesImitator, Func<Vector3, Vector3> transformPointImitator, Func<Vector3, Vector3> inverseTransformPointImitator, Func<Vector3, Vector3> transformVectorImitator, Func<Vector3, Vector3> inverseTransformVectorImitator, Action<Vector3, Vector3> lookAtImitator)
		{
			this.PositionImitator = positionImitator;
			this.PositionSetImitator = positionSetImitator;
			this.RotationImitator = rotationImitator;
			this.RotationSetImitator = rotationSetImitator;
			this.PositionAndRotationSetImitator = positionAndRotationSetImitator;
			this.LocalPositionImitator = localPositionImitator;
			this.LocalPositionSetImitator = localPositionSetImitator;
			this.LocalRotationImitator = localRotationImitator;
			this.LocalRotationSetImitator = localRotationSetImitator;
			this.ForwardImitator = forwardImitator;
			this.UpImitator = upImitator;
			this.RightImitator = rightImitator;
			this.EulerAnglesImitator = eulerAnglesImitator;
			this.TransformPointImitator = transformPointImitator;
			this.InverseTransformPointImitator = inverseTransformPointImitator;
			this.TransformVectorImitator = transformVectorImitator;
			this.InverseTransformVectorImitator = inverseTransformVectorImitator;
			this.LookAtImitator = lookAtImitator;
		}

		// Token: 0x17001568 RID: 5480
		// (get) Token: 0x06008CC2 RID: 36034 RVA: 0x001D62FB File Offset: 0x001D44FB
		// (set) Token: 0x06008CC3 RID: 36035 RVA: 0x001D632B File Offset: 0x001D452B
		public Vector3 position
		{
			get
			{
				if (this.AccumulatePositionAndRotation_1)
				{
					return this.AccumulatedPosition;
				}
				if (this.UseImitation_1)
				{
					return this.PositionImitator();
				}
				return this.Original.position;
			}
			set
			{
				if (this.AccumulatePositionAndRotation_1)
				{
					this.AccumulatedPosition = value;
					return;
				}
				if (this.UseImitation_1)
				{
					this.PositionSetImitator(value);
					return;
				}
				this.Original.position = value;
			}
		}

		// Token: 0x17001569 RID: 5481
		// (get) Token: 0x06008CC4 RID: 36036 RVA: 0x001D635E File Offset: 0x001D455E
		// (set) Token: 0x06008CC5 RID: 36037 RVA: 0x001D638E File Offset: 0x001D458E
		public Quaternion rotation
		{
			get
			{
				if (this.AccumulatePositionAndRotation_1)
				{
					return this.AccumulatedRotation;
				}
				if (this.UseImitation_1)
				{
					return this.RotationImitator();
				}
				return this.Original.rotation;
			}
			set
			{
				if (this.AccumulatePositionAndRotation_1)
				{
					this.AccumulatedRotation = value;
					return;
				}
				if (this.UseImitation_1)
				{
					this.RotationSetImitator(value);
					return;
				}
				this.Original.rotation = value;
			}
		}

		// Token: 0x06008CC6 RID: 36038 RVA: 0x001D63C1 File Offset: 0x001D45C1
		public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
		{
			if (this.AccumulatePositionAndRotation_1)
			{
				this.AccumulatedPosition = position;
				this.AccumulatedRotation = rotation;
				return;
			}
			this.method_0(position, rotation);
		}

		// Token: 0x06008CC7 RID: 36039 RVA: 0x001D63E2 File Offset: 0x001D45E2
		public void method_0(Vector3 position, Quaternion rotation)
		{
			if (this.UseImitation_1)
			{
				this.PositionAndRotationSetImitator(position, rotation);
				return;
			}
			this.Original.SetPositionAndRotation(position, rotation);
		}

		// Token: 0x06008CC8 RID: 36040 RVA: 0x001D6407 File Offset: 0x001D4607
		public void ApplyAccumulatedPositionAndRotation()
		{
			this.method_0(this.AccumulatedPosition, this.AccumulatedRotation);
		}

		// Token: 0x1700156A RID: 5482
		// (get) Token: 0x06008CC9 RID: 36041 RVA: 0x001D641B File Offset: 0x001D461B
		// (set) Token: 0x06008CCA RID: 36042 RVA: 0x001D643C File Offset: 0x001D463C
		public Vector3 localPosition
		{
			get
			{
				if (this.UseImitation_1)
				{
					return this.LocalPositionImitator();
				}
				return this.Original.localPosition;
			}
			set
			{
				if (this.UseImitation_1)
				{
					this.LocalPositionSetImitator(value);
					return;
				}
				this.Original.localPosition = value;
			}
		}

		// Token: 0x1700156B RID: 5483
		// (get) Token: 0x06008CCB RID: 36043 RVA: 0x001D645F File Offset: 0x001D465F
		// (set) Token: 0x06008CCC RID: 36044 RVA: 0x001D6480 File Offset: 0x001D4680
		public Quaternion localRotation
		{
			get
			{
				if (this.UseImitation_1)
				{
					return this.LocalRotationImitator();
				}
				return this.Original.localRotation;
			}
			set
			{
				if (this.UseImitation_1)
				{
					this.LocalRotationSetImitator(value);
					return;
				}
				this.Original.localRotation = value;
			}
		}

		// Token: 0x1700156C RID: 5484
		// (get) Token: 0x06008CCD RID: 36045 RVA: 0x001D64A3 File Offset: 0x001D46A3
		public Vector3 forward
		{
			get
			{
				if (this.UseImitation_1)
				{
					return this.ForwardImitator();
				}
				return this.Original.forward;
			}
		}

		// Token: 0x1700156D RID: 5485
		// (get) Token: 0x06008CCE RID: 36046 RVA: 0x001D64C4 File Offset: 0x001D46C4
		public Vector3 up
		{
			get
			{
				if (this.UseImitation_1)
				{
					return this.UpImitator();
				}
				return this.Original.up;
			}
		}

		// Token: 0x1700156E RID: 5486
		// (get) Token: 0x06008CCF RID: 36047 RVA: 0x001D64E5 File Offset: 0x001D46E5
		public Vector3 right
		{
			get
			{
				if (this.UseImitation_1)
				{
					return this.RightImitator();
				}
				return this.Original.right;
			}
		}

		// Token: 0x1700156F RID: 5487
		// (get) Token: 0x06008CD0 RID: 36048 RVA: 0x001D6506 File Offset: 0x001D4706
		public Vector3 eulerAngles
		{
			get
			{
				if (this.AccumulatePositionAndRotation_1)
				{
					return this.AccumulatedRotation.eulerAngles;
				}
				if (this.UseImitation_1)
				{
					return this.EulerAnglesImitator();
				}
				return this.Original.eulerAngles;
			}
		}

		// Token: 0x06008CD1 RID: 36049 RVA: 0x001D653B File Offset: 0x001D473B
		public Vector3 TransformPoint(Vector3 position)
		{
			if (this.UseImitation_1)
			{
				return this.TransformPointImitator(position);
			}
			return this.Original.TransformPoint(position);
		}

		// Token: 0x06008CD2 RID: 36050 RVA: 0x001D655E File Offset: 0x001D475E
		public Vector3 InverseTransformPoint(Vector3 point)
		{
			if (this.UseImitation_1)
			{
				return this.InverseTransformPointImitator(point);
			}
			return this.Original.InverseTransformPoint(point);
		}

		// Token: 0x06008CD3 RID: 36051 RVA: 0x001D6581 File Offset: 0x001D4781
		public Vector3 InverseTransformVector(Vector3 vector)
		{
			if (this.UseImitation_1)
			{
				return this.InverseTransformVectorImitator(vector);
			}
			return this.Original.InverseTransformVector(vector);
		}

		// Token: 0x06008CD4 RID: 36052 RVA: 0x001D65A4 File Offset: 0x001D47A4
		public Vector3 TransformVector(Vector3 vector)
		{
			if (this.UseImitation_1)
			{
				return this.TransformVectorImitator(vector);
			}
			return this.Original.TransformVector(vector);
		}

		// Token: 0x06008CD5 RID: 36053 RVA: 0x001D65C7 File Offset: 0x001D47C7
		public void LookAt(Vector3 worldPosition, Vector3 worldUp)
		{
			if (this.UseImitation_1)
			{
				this.LookAtImitator(worldPosition, worldUp);
				return;
			}
			this.Original.LookAt(worldPosition, worldUp);
		}

		// Token: 0x06008CD6 RID: 36054 RVA: 0x004A0E14 File Offset: 0x0049F014
		public void CopyImitators(BifacialTransform donor)
		{
			this.PositionImitator = donor.PositionImitator;
			this.PositionSetImitator = donor.PositionSetImitator;
			this.RotationImitator = donor.RotationImitator;
			this.RotationSetImitator = donor.RotationSetImitator;
			this.LocalPositionImitator = donor.LocalPositionImitator;
			this.LocalPositionSetImitator = donor.LocalPositionSetImitator;
			this.LocalRotationImitator = donor.LocalRotationImitator;
			this.LocalRotationSetImitator = donor.LocalRotationSetImitator;
			this.ForwardImitator = donor.ForwardImitator;
			this.UpImitator = donor.UpImitator;
			this.RightImitator = donor.RightImitator;
			this.EulerAnglesImitator = donor.EulerAnglesImitator;
			this.TransformPointImitator = donor.TransformPointImitator;
			this.InverseTransformVectorImitator = donor.InverseTransformVectorImitator;
			this.TransformVectorImitator = donor.TransformVectorImitator;
			this.InverseTransformPointImitator = donor.InverseTransformPointImitator;
			this.LookAtImitator = donor.LookAtImitator;
		}

		// Token: 0x06008CD7 RID: 36055 RVA: 0x001D65EC File Offset: 0x001D47EC
		public void SyncOriginal()
		{
			if (!this.UseImitation_1)
			{
				return;
			}
			this.Original.localPosition = this.PositionImitator();
			this.Original.localRotation = this.RotationImitator();
		}

		// Token: 0x06008CD8 RID: 36056 RVA: 0x001D6623 File Offset: 0x001D4823
		public void SyncImitators()
		{
			if (!this.UseImitation_1)
			{
				return;
			}
			this.PositionSetImitator(this.Original.localPosition);
			this.RotationSetImitator(this.Original.localRotation);
		}

		// Token: 0x04007430 RID: 29744
		[SerializeField]
		public Transform Original;

		// Token: 0x04007431 RID: 29745
		[NonSerialized]
		public Func<Vector3> PositionImitator;

		// Token: 0x04007432 RID: 29746
		[NonSerialized]
		public Action<Vector3> PositionSetImitator;

		// Token: 0x04007433 RID: 29747
		[NonSerialized]
		public Func<Quaternion> RotationImitator;

		// Token: 0x04007434 RID: 29748
		[NonSerialized]
		public Action<Quaternion> RotationSetImitator;

		// Token: 0x04007435 RID: 29749
		[NonSerialized]
		public Action<Vector3, Quaternion> PositionAndRotationSetImitator;

		// Token: 0x04007436 RID: 29750
		[NonSerialized]
		public Func<Vector3> LocalPositionImitator;

		// Token: 0x04007437 RID: 29751
		[NonSerialized]
		public Action<Vector3> LocalPositionSetImitator;

		// Token: 0x04007438 RID: 29752
		[NonSerialized]
		public Func<Quaternion> LocalRotationImitator;

		// Token: 0x04007439 RID: 29753
		[NonSerialized]
		public Action<Quaternion> LocalRotationSetImitator;

		// Token: 0x0400743A RID: 29754
		[NonSerialized]
		public Func<Vector3> ForwardImitator;

		// Token: 0x0400743B RID: 29755
		[NonSerialized]
		public Func<Vector3> UpImitator;

		// Token: 0x0400743C RID: 29756
		[NonSerialized]
		public Func<Vector3> RightImitator;

		// Token: 0x0400743D RID: 29757
		[NonSerialized]
		public Func<Vector3> EulerAnglesImitator;

		// Token: 0x0400743E RID: 29758
		[NonSerialized]
		public Func<Vector3, Vector3> TransformPointImitator;

		// Token: 0x0400743F RID: 29759
		[NonSerialized]
		public Func<Vector3, Vector3> InverseTransformVectorImitator;

		// Token: 0x04007440 RID: 29760
		[NonSerialized]
		public Func<Vector3, Vector3> TransformVectorImitator;

		// Token: 0x04007441 RID: 29761
		[NonSerialized]
		public Func<Vector3, Vector3> InverseTransformPointImitator;

		// Token: 0x04007442 RID: 29762
		[NonSerialized]
		public Action<Vector3, Vector3> LookAtImitator;

		// Token: 0x04007443 RID: 29763
		[NonSerialized]
		public bool UseImitation_1;

		// Token: 0x04007444 RID: 29764
		[NonSerialized]
		public bool AccumulatePositionAndRotation_1;

		// Token: 0x04007445 RID: 29765
		[NonSerialized]
		public Vector3 AccumulatedPosition;

		// Token: 0x04007446 RID: 29766
		[NonSerialized]
		public Quaternion AccumulatedRotation;
	}
}
