using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DB8 RID: 3512
	public class FingerRig : SolverManager
	{
		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06006BDD RID: 27613 RVA: 0x001C008F File Offset: 0x001BE28F
		// (set) Token: 0x06006BDE RID: 27614 RVA: 0x001C0097 File Offset: 0x001BE297
		public bool initiated { get; set; }

		// Token: 0x06006BDF RID: 27615 RVA: 0x00433B20 File Offset: 0x00431D20
		public bool IsValid(ref string errorMessage)
		{
			Finger[] array = this.fingers;
			for (int i = 0; i < array.Length; i++)
			{
				if (!array[i].IsValid(ref errorMessage))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06006BE0 RID: 27616 RVA: 0x00433B50 File Offset: 0x00431D50
		[ContextMenu("Auto-detect")]
		public void AutoDetect()
		{
			this.fingers = new Finger[0];
			for (int i = 0; i < base.transform.childCount; i++)
			{
				Transform[] array = new Transform[0];
				this.method_3(base.transform.GetChild(i), ref array);
				if (array.Length == 3 || array.Length == 4)
				{
					Finger finger = new Finger();
					finger.bone1 = array[0];
					finger.bone2 = array[1];
					if (array.Length == 3)
					{
						finger.tip = array[2];
					}
					else
					{
						finger.bone3 = array[2];
						finger.tip = array[3];
					}
					finger.weight = 1f;
					Array.Resize<Finger>(ref this.fingers, this.fingers.Length + 1);
					this.fingers[this.fingers.Length - 1] = finger;
				}
			}
		}

		// Token: 0x06006BE1 RID: 27617 RVA: 0x00433C1C File Offset: 0x00431E1C
		public void AddFinger(Transform bone1, Transform bone2, Transform bone3, Transform tip, Transform target = null)
		{
			Finger finger = new Finger();
			finger.bone1 = bone1;
			finger.bone2 = bone2;
			finger.bone3 = bone3;
			finger.tip = tip;
			finger.target = target;
			Array.Resize<Finger>(ref this.fingers, this.fingers.Length + 1);
			this.fingers[this.fingers.Length - 1] = finger;
			this.initiated = false;
			finger.Initiate(base.transform, this.fingers.Length - 1);
			if (this.fingers[this.fingers.Length - 1].initiated)
			{
				this.initiated = true;
			}
		}

		// Token: 0x06006BE2 RID: 27618 RVA: 0x00433CB8 File Offset: 0x00431EB8
		public void RemoveFinger(int index)
		{
			if ((float)index < 0f || index >= this.fingers.Length)
			{
				GClass1465.Log("RemoveFinger index out of bounds.", base.transform, false);
				return;
			}
			if (this.fingers.Length == 1)
			{
				this.fingers = new Finger[0];
				return;
			}
			Finger[] array = new Finger[this.fingers.Length - 1];
			int num = 0;
			for (int i = 0; i < this.fingers.Length; i++)
			{
				if (i != index)
				{
					array[num] = this.fingers[i];
					num++;
				}
			}
			this.fingers = array;
		}

		// Token: 0x06006BE3 RID: 27619 RVA: 0x001C00A0 File Offset: 0x001BE2A0
		public void method_3(Transform parent, ref Transform[] array)
		{
			Array.Resize<Transform>(ref array, array.Length + 1);
			array[array.Length - 1] = parent;
			if (parent.childCount != 1)
			{
				return;
			}
			this.method_3(parent.GetChild(0), ref array);
		}

		// Token: 0x06006BE4 RID: 27620 RVA: 0x00433D44 File Offset: 0x00431F44
		public override void InitiateSolver()
		{
			this.initiated = true;
			for (int i = 0; i < this.fingers.Length; i++)
			{
				this.fingers[i].Initiate(base.transform, i);
				if (!this.fingers[i].initiated)
				{
					this.initiated = false;
				}
			}
		}

		// Token: 0x06006BE5 RID: 27621 RVA: 0x00433D98 File Offset: 0x00431F98
		public void UpdateFingerSolvers()
		{
			if (this.weight <= 0f)
			{
				return;
			}
			Finger[] array = this.fingers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Update(this.weight);
			}
		}

		// Token: 0x06006BE6 RID: 27622 RVA: 0x00433DD8 File Offset: 0x00431FD8
		public void FixFingerTransforms()
		{
			Finger[] array = this.fingers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].FixTransforms();
			}
		}

		// Token: 0x06006BE7 RID: 27623 RVA: 0x001C00D0 File Offset: 0x001BE2D0
		public override void UpdateSolver()
		{
			this.UpdateFingerSolvers();
		}

		// Token: 0x06006BE8 RID: 27624 RVA: 0x001C00D8 File Offset: 0x001BE2D8
		public override void FixTransforms()
		{
			this.FixFingerTransforms();
		}

		// Token: 0x04005EAA RID: 24234
		[Tooltip("The master weight for all fingers.")]
		[Range(0f, 1f)]
		public float weight = 1f;

		// Token: 0x04005EAB RID: 24235
		public Finger[] fingers = new Finger[0];

		// Token: 0x04005EAC RID: 24236
		[CompilerGenerated]
		private bool bool_3;
	}
}
