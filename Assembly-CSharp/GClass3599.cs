using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001C1A RID: 7194
public abstract class GClass3599
{
	// Token: 0x0600DA41 RID: 55873 RVA: 0x005801D0 File Offset: 0x0057E3D0
	public static void RebindAnimatorWithStateRcovering(Animator animator)
	{
		GClass3599.List_0.Clear();
		GClass3599.List_1.Clear();
		int layerCount = animator.layerCount;
		AnimatorControllerParameter[] parameters = animator.parameters;
		int num = parameters.Length;
		for (int i = 0; i < layerCount; i++)
		{
			GClass3599.List_0.Add(animator.GetCurrentAnimatorStateInfo(i));
		}
		for (int j = 0; j < num; j++)
		{
			GClass3599.List_1.Add(new GClass3599.Struct951(animator, parameters[j]));
		}
		animator.Rebind();
		for (int k = 0; k < num; k++)
		{
			GClass3599.List_1[k].SetParam(animator);
		}
		for (int l = 0; l < layerCount; l++)
		{
			AnimatorStateInfo animatorStateInfo = GClass3599.List_0[l];
			animator.Play(animatorStateInfo.shortNameHash, l, animatorStateInfo.normalizedTime);
		}
	}

	// Token: 0x0400A70F RID: 42767
	[NonSerialized]
	public static List<AnimatorStateInfo> List_0 = new List<AnimatorStateInfo>(7);

	// Token: 0x0400A710 RID: 42768
	[NonSerialized]
	public static List<GClass3599.Struct951> List_1 = new List<GClass3599.Struct951>(45);

	// Token: 0x020032EB RID: 13035
	public struct Struct951
	{
		// Token: 0x0601465A RID: 83546 RVA: 0x00255A31 File Offset: 0x00253C31
		public static void smethod_0(Animator animator, GClass3599.Struct951 paramData)
		{
			animator.SetBool(paramData.Int_0, paramData.Bool_0);
		}

		// Token: 0x0601465B RID: 83547 RVA: 0x00255A45 File Offset: 0x00253C45
		public static void smethod_1(Animator animator, GClass3599.Struct951 paramData)
		{
			animator.SetInteger(paramData.Int_0, paramData.Int_1);
		}

		// Token: 0x0601465C RID: 83548 RVA: 0x00255A59 File Offset: 0x00253C59
		public static void smethod_2(Animator animator, GClass3599.Struct951 paramData)
		{
			animator.SetFloat(paramData.Int_0, paramData.Float_0);
		}

		// Token: 0x0601465D RID: 83549 RVA: 0x00255A6D File Offset: 0x00253C6D
		public static void smethod_3(Animator animator, GClass3599.Struct951 paramData)
		{
			animator.SetTrigger(paramData.Int_0);
		}

		// Token: 0x0601465E RID: 83550 RVA: 0x006EBB4C File Offset: 0x006E9D4C
		static Struct951()
		{
			GClass3599.Struct951.Delegate11_0[0] = new GClass3599.Struct951.Delegate11(GClass3599.Struct951.smethod_0);
			GClass3599.Struct951.Delegate11_0[1] = new GClass3599.Struct951.Delegate11(GClass3599.Struct951.smethod_1);
			GClass3599.Struct951.Delegate11_0[2] = new GClass3599.Struct951.Delegate11(GClass3599.Struct951.smethod_2);
			GClass3599.Struct951.Delegate11_0[3] = new GClass3599.Struct951.Delegate11(GClass3599.Struct951.smethod_3);
		}

		// Token: 0x0601465F RID: 83551 RVA: 0x006EBBB0 File Offset: 0x006E9DB0
		public Struct951(Animator animator, AnimatorControllerParameter parameter)
		{
			this.Int_0 = parameter.nameHash;
			this.EvalueType_0 = GClass3599.Struct951.EValueType.None;
			this.Bool_0 = false;
			this.Int_1 = 0;
			this.Float_0 = 0f;
			if (animator.IsParameterControlledByCurve(this.Int_0))
			{
				this.EvalueType_0 = GClass3599.Struct951.EValueType.None;
				return;
			}
			AnimatorControllerParameterType type = parameter.type;
			switch (type)
			{
			case AnimatorControllerParameterType.Float:
				this.Float_0 = animator.GetFloat(this.Int_0);
				this.EvalueType_0 = GClass3599.Struct951.EValueType.Float;
				return;
			case (AnimatorControllerParameterType)2:
				break;
			case AnimatorControllerParameterType.Int:
				this.Int_1 = animator.GetInteger(this.Int_0);
				this.EvalueType_0 = GClass3599.Struct951.EValueType.Int;
				return;
			case AnimatorControllerParameterType.Bool:
				this.Bool_0 = animator.GetBool(this.Int_0);
				this.EvalueType_0 = GClass3599.Struct951.EValueType.Bool;
				return;
			default:
				if (type != AnimatorControllerParameterType.Trigger)
				{
					return;
				}
				this.EvalueType_0 = (animator.GetBool(this.Int_0) ? GClass3599.Struct951.EValueType.Trigger : GClass3599.Struct951.EValueType.None);
				break;
			}
		}

		// Token: 0x06014660 RID: 83552 RVA: 0x00255A7B File Offset: 0x00253C7B
		public void SetParam(Animator animator)
		{
			if (this.EvalueType_0 != GClass3599.Struct951.EValueType.None)
			{
				GClass3599.Struct951.Delegate11_0[(int)this.EvalueType_0](animator, this);
			}
		}

		// Token: 0x040110A4 RID: 69796
		[NonSerialized]
		public static GClass3599.Struct951.Delegate11[] Delegate11_0 = new GClass3599.Struct951.Delegate11[4];

		// Token: 0x040110A5 RID: 69797
		[NonSerialized]
		public int Int_0;

		// Token: 0x040110A6 RID: 69798
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x040110A7 RID: 69799
		[NonSerialized]
		public int Int_1;

		// Token: 0x040110A8 RID: 69800
		[NonSerialized]
		public float Float_0;

		// Token: 0x040110A9 RID: 69801
		[NonSerialized]
		public GClass3599.Struct951.EValueType EvalueType_0;

		// Token: 0x02003AB3 RID: 15027
		public enum EValueType
		{
			// Token: 0x04012BFD RID: 76797
			None = -1,
			// Token: 0x04012BFE RID: 76798
			Bool,
			// Token: 0x04012BFF RID: 76799
			Int,
			// Token: 0x04012C00 RID: 76800
			Float,
			// Token: 0x04012C01 RID: 76801
			Trigger,
			// Token: 0x04012C02 RID: 76802
			EValueTypeValuesCount
		}

		// Token: 0x02003AB4 RID: 15028
		// (Invoke) Token: 0x060161A3 RID: 90531
		public delegate void Delegate11(Animator animator, GClass3599.Struct951 paramData);
	}
}
