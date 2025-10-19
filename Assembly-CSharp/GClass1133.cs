using System;
using System.Collections.Generic;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000A93 RID: 2707
public class GClass1133 : GClass1128
{
	// Token: 0x060056EE RID: 22254 RVA: 0x001B2444 File Offset: 0x001B0644
	public GClass1133(uint maxPropagationDepths, SpatialAudioSystem audioSystem) : base(audioSystem)
	{
		this.Uint_0 = maxPropagationDepths;
	}

	// Token: 0x060056EF RID: 22255 RVA: 0x001B246A File Offset: 0x001B066A
	public override float GetScore()
	{
		return this.Float_3;
	}

	// Token: 0x060056F0 RID: 22256 RVA: 0x003E120C File Offset: 0x003DF40C
	public override float CalculateScore(Vector3 listenerPosition, SourceContainerClass sourceContainer)
	{
		SpatialAudioSystem instance = MonoBehaviourSingleton<SpatialAudioSystem>.Instance;
		Vector3 currentPosition = sourceContainer.CurrentPosition;
		bool flag = instance.IsSourceInListenerRoom(sourceContainer);
		if (instance.IsSourceAndListenerInCommonOutdoor(sourceContainer.CurrentAudioRoom))
		{
			return 0f;
		}
		if (flag)
		{
			return 0f;
		}
		if (Vector3.SqrMagnitude(listenerPosition - currentPosition) > sourceContainer.SqrMaxDistance)
		{
			return 1f;
		}
		RoomPair roomPair;
		if (instance.TryGetMatchingRoomPair(sourceContainer.CurrentAudioRoom, out roomPair) && roomPair.Routes.Length != 0)
		{
			this.Dictionary_0.Clear();
			this.Float_3 = float.MaxValue;
			float num = float.MaxValue;
			foreach (RoomPair.Route route in roomPair.Routes)
			{
				if (this.Float_3 >= route.HeuristicCost)
				{
					float num2;
					float num3;
					this.method_3(out num2, out num3);
					if (num2 < this.Float_3 - 0.01f || (Mathf.Abs(num2 - this.Float_3) <= 0.01f && num3 < num))
					{
						this.Float_3 = num2;
						num = num3;
					}
				}
			}
			return this.Float_3;
		}
		return 1f;
	}

	// Token: 0x060056F1 RID: 22257 RVA: 0x003E1324 File Offset: 0x003DF524
	public void method_0(Vector3 listenerPosition, Vector3 sourcePosition, BaseSpatialAudioPortal portal)
	{
		short id = portal.ID;
		if (!this.Dictionary_0.ContainsKey((int)id))
		{
			Vector3 point = (sourcePosition + listenerPosition) / 2f;
			Vector3 v = portal.portalCollider.bounds.ClosestPoint(point);
			GStruct88 value = new GStruct88(GStruct88.ENodeType.Portal, v, portal.PortalClosureLevel, portal.traversalMaxCost, portal.Depth, portal.FrontRoom.WallOcclusion, portal.BackRoom.WallOcclusion, portal.FrontRoom.Type.IsOutdoor(), portal.BackRoom.Type.IsOutdoor());
			this.Dictionary_0[(int)id] = value;
		}
	}

	// Token: 0x060056F2 RID: 22258 RVA: 0x003E13D4 File Offset: 0x003DF5D4
	public Vector3 method_1(Vector3 point, Collider portalCollider)
	{
		if (!portalCollider.bounds.Contains(point))
		{
			return portalCollider.ClosestPointOnBounds(point);
		}
		return point;
	}

	// Token: 0x060056F3 RID: 22259 RVA: 0x003E13FC File Offset: 0x003DF5FC
	public void method_2(Vector3 sourcePosition, Vector3 listenerPosition, BaseSpatialAudioPortal[] portals)
	{
		this.List_0.Clear();
		this.List_0.Add(new GStruct88(GStruct88.ENodeType.Emitter, sourcePosition, 0f, 0f, 0f, 1f, 1f, false, false));
		foreach (BaseSpatialAudioPortal baseSpatialAudioPortal in portals)
		{
			GStruct88 gstruct;
			if (this.Dictionary_0.TryGetValue((int)baseSpatialAudioPortal.ID, out gstruct))
			{
				GStruct88 item = gstruct.Clone();
				this.List_0.Add(item);
			}
		}
		this.List_0.Add(new GStruct88(GStruct88.ENodeType.Listener, listenerPosition, 0f, 0f, 0f, 1f, 1f, false, false));
	}

	// Token: 0x060056F4 RID: 22260 RVA: 0x003E14B8 File Offset: 0x003DF6B8
	public void method_3(out float cost, out float distance)
	{
		float num = 0f;
		distance = 0f;
		for (int i = 0; i < this.List_0.Count - 2; i++)
		{
			GStruct88 gstruct = this.List_0[i];
			GStruct88 gstruct2 = this.List_0[i + 1];
			ref GStruct88 ptr = this.List_0[i + 2];
			Vector3 from = gstruct2.Position - gstruct.Position;
			Vector3 to = ptr.Position - gstruct2.Position;
			float magnitude = from.magnitude;
			float magnitude2 = to.magnitude;
			if (i == this.List_0.Count - 3)
			{
				distance += magnitude + magnitude2;
			}
			else
			{
				distance += magnitude;
			}
			float num2;
			if (magnitude >= 0.05f && magnitude2 >= 0.05f)
			{
				num2 = Vector3.Angle(from, to);
			}
			else
			{
				num2 = 0f;
			}
			float num3 = Mathf.Clamp01(num2 / 180f);
			num3 = Mathf.Pow(num3, 0.5f);
			float num4;
			if (magnitude < magnitude2)
			{
				num4 = magnitude / this.Uint_0;
			}
			else
			{
				num4 = magnitude2 / this.Uint_0;
			}
			num4 = Mathf.Clamp01(num4);
			float num5 = num4 * (num3 + gstruct2.PortalTraversalMaxCost) + gstruct2.PortalClosureLevel;
			float num6;
			if ((gstruct2.IsFrontRoomOutdoor && !gstruct2.IsBackRoomOutdoor) || (!gstruct2.IsFrontRoomOutdoor && gstruct2.IsBackRoomOutdoor))
			{
				num6 = (gstruct2.IsFrontRoomOutdoor ? gstruct2.BackRoomWallOcclusion : gstruct2.FrontRoomWallOcclusion);
			}
			else
			{
				num6 = (gstruct2.FrontRoomWallOcclusion + gstruct2.BackRoomWallOcclusion) * 0.5f;
			}
			num5 *= num6;
			num += num5;
		}
		num = Mathf.Clamp01(num);
		Vector3 a = this.List_0[0].Position;
		Vector3 b = this.List_0[this.List_0.Count - 1].Position;
		float num7 = Vector3.Distance(a, b);
		float num8 = (distance > 0f) ? Mathf.Clamp01(num7 / distance) : 0f;
		float num9 = 1f - num8;
		cost = Mathf.Clamp01(num + num9 * 0.3f);
	}

	// Token: 0x04004C73 RID: 19571
	[NonSerialized]
	public const int Int_0 = 0;

	// Token: 0x04004C74 RID: 19572
	[NonSerialized]
	public const int Int_1 = 1;

	// Token: 0x04004C75 RID: 19573
	[NonSerialized]
	public const float Float_2 = 0.05f;

	// Token: 0x04004C76 RID: 19574
	[NonSerialized]
	public Dictionary<int, GStruct88> Dictionary_0 = new Dictionary<int, GStruct88>();

	// Token: 0x04004C77 RID: 19575
	[NonSerialized]
	public List<GStruct88> List_0 = new List<GStruct88>();

	// Token: 0x04004C78 RID: 19576
	[NonSerialized]
	public uint Uint_0;

	// Token: 0x04004C79 RID: 19577
	[NonSerialized]
	public float Float_3;
}
