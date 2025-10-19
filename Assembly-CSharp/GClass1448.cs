using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using AnimationSystem.RootMotionTable;
using UnityEngine;

// Token: 0x02000D6F RID: 3439
public abstract class GClass1448 : GInterface133
{
	// Token: 0x06006989 RID: 27017 RVA: 0x0042A710 File Offset: 0x00428910
	public static void ProcessParameterRec(GClass1448 node, Action<int> paramProcessor)
	{
		if (node.ParameterXHash != 0)
		{
			paramProcessor(node.ParameterXHash);
		}
		if (node.ParameterYHash != 0)
		{
			paramProcessor(node.ParameterYHash);
		}
		for (int i = 0; i < node.Childs.Count; i++)
		{
			GClass1448.ProcessParameterRec(node.Childs[i], paramProcessor);
		}
	}

	// Token: 0x0600698A RID: 27018 RVA: 0x0042A770 File Offset: 0x00428970
	public static Vector3 ComputeRootMotion(Animator animator, float deltaTime, float stateNormalizedTime, GInterface134 allParameters, Dictionary<int, GClass1448> _cachedNodes)
	{
		bool flag = animator.IsInTransition(0);
		int fullPathHash = animator.GetCurrentAnimatorStateInfo(0).fullPathHash;
		GClass1448 gclass = _cachedNodes.ContainsKey(fullPathHash) ? _cachedNodes[fullPathHash] : null;
		if (gclass == null)
		{
			return Vector3.zero;
		}
		Vector3 vector = gclass.ComputeRootPosition(deltaTime, stateNormalizedTime, allParameters);
		if (!flag)
		{
			return animator.targetRotation * vector;
		}
		int fullPathHash2 = animator.GetNextAnimatorStateInfo(0).fullPathHash;
		AnimatorTransitionInfo animatorTransitionInfo = animator.GetAnimatorTransitionInfo(0);
		Vector3 b = ((!flag || !_cachedNodes.ContainsKey(fullPathHash2)) ? null : _cachedNodes[fullPathHash2]).ComputeRootPosition(deltaTime, stateNormalizedTime, allParameters);
		return animator.targetRotation * Vector3.Lerp(vector, b, animatorTransitionInfo.normalizedTime);
	}

	// Token: 0x17000EE7 RID: 3815
	// (get) Token: 0x0600698B RID: 27019 RVA: 0x001BE59D File Offset: 0x001BC79D
	public string Name
	{
		get
		{
			return this.String_0;
		}
	}

	// Token: 0x17000EE8 RID: 3816
	// (get) Token: 0x0600698C RID: 27020 RVA: 0x001BE5A5 File Offset: 0x001BC7A5
	public Vector3 PosMotion
	{
		get
		{
			return Vector3.zero;
		}
	}

	// Token: 0x17000EE9 RID: 3817
	// (get) Token: 0x0600698D RID: 27021 RVA: 0x001BE5AC File Offset: 0x001BC7AC
	public Quaternion PosRotation
	{
		get
		{
			return Quaternion.identity;
		}
	}

	// Token: 0x17000EEA RID: 3818
	// (get) Token: 0x0600698E RID: 27022 RVA: 0x001BE5B3 File Offset: 0x001BC7B3
	public virtual int ParameterXHash { get; }

	// Token: 0x17000EEB RID: 3819
	// (get) Token: 0x0600698F RID: 27023 RVA: 0x001BE5BB File Offset: 0x001BC7BB
	public virtual int ParameterYHash { get; }

	// Token: 0x17000EEC RID: 3820
	// (get) Token: 0x06006990 RID: 27024 RVA: 0x001BE5C3 File Offset: 0x001BC7C3
	public float MaxClipTime { get; }

	// Token: 0x17000EED RID: 3821
	// (get) Token: 0x06006991 RID: 27025 RVA: 0x001BE5CB File Offset: 0x001BC7CB
	// (set) Token: 0x06006992 RID: 27026 RVA: 0x001BE5D3 File Offset: 0x001BC7D3
	public bool IsLooping { get; set; }

	// Token: 0x17000EEE RID: 3822
	// (get) Token: 0x06006993 RID: 27027 RVA: 0x001BE5DC File Offset: 0x001BC7DC
	public virtual GClass1448.EComputedNodeType NodeType
	{
		get
		{
			return GClass1448.EComputedNodeType.None;
		}
	}

	// Token: 0x06006994 RID: 27028 RVA: 0x001BE5DF File Offset: 0x001BC7DF
	public GClass1448(GInterface135 blendParamsKeeper)
	{
		this.Ginterface135_0 = blendParamsKeeper;
	}

	// Token: 0x06006995 RID: 27029 RVA: 0x001BE604 File Offset: 0x001BC804
	public GClass1448(GInterface133 originalNode)
	{
		this.Ginterface133_0 = originalNode;
	}

	// Token: 0x06006996 RID: 27030 RVA: 0x001BE629 File Offset: 0x001BC829
	public virtual void StoreAllVariants(RootMotionBlendTable rootMotionTable)
	{
	}

	// Token: 0x06006997 RID: 27031 RVA: 0x001BE62B File Offset: 0x001BC82B
	public virtual void ChildrensInitialized()
	{
	}

	// Token: 0x06006998 RID: 27032 RVA: 0x001BE62D File Offset: 0x001BC82D
	public virtual void Serialize(BinaryWriter writer)
	{
		writer.Write(this.String_0);
		writer.Write(this.IsLooping);
	}

	// Token: 0x06006999 RID: 27033 RVA: 0x001BE647 File Offset: 0x001BC847
	public virtual void Deserialize(BinaryReader reader)
	{
		this.String_0 = reader.ReadString();
		this.IsLooping = reader.ReadBoolean();
	}

	// Token: 0x0600699A RID: 27034 RVA: 0x001BE661 File Offset: 0x001BC861
	public virtual Vector3 ComputeRootPosition(float deltaTime, float stateNormalizedTime, GInterface134 parametersCache)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600699B RID: 27035 RVA: 0x001BE668 File Offset: 0x001BC868
	public virtual Quaternion ComputeDeltaRotation(float deltaTime, GInterface134 parametersCache)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600699C RID: 27036 RVA: 0x001BE66F File Offset: 0x001BC86F
	public virtual float ComputeClipTime(GInterface134 parametersCache)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600699D RID: 27037 RVA: 0x001BE676 File Offset: 0x001BC876
	public virtual void ComputeActiveClips(List<GStruct141> nodes, GInterface134 parametersCache)
	{
		throw new NotImplementedException();
	}

	// Token: 0x04005D01 RID: 23809
	public List<GClass1448> Childs = new List<GClass1448>();

	// Token: 0x04005D02 RID: 23810
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04005D03 RID: 23811
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x04005D04 RID: 23812
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04005D05 RID: 23813
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04005D06 RID: 23814
	[NonSerialized]
	public GInterface133 Ginterface133_0;

	// Token: 0x04005D07 RID: 23815
	[NonSerialized]
	public GInterface135 Ginterface135_0;

	// Token: 0x04005D08 RID: 23816
	[NonSerialized]
	public string String_0 = string.Empty;

	// Token: 0x02002785 RID: 10117
	public enum EComputedNodeType : byte
	{
		// Token: 0x0400E579 RID: 58745
		None,
		// Token: 0x0400E57A RID: 58746
		Clip,
		// Token: 0x0400E57B RID: 58747
		Tree
	}
}
