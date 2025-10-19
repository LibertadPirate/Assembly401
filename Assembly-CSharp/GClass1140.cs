using System;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000AA1 RID: 2721
public class GClass1140 : IDisposable
{
	// Token: 0x0600576B RID: 22379 RVA: 0x001B27DC File Offset: 0x001B09DC
	public GClass1140(SpatialAudioSystem audioSystem)
	{
		this.SpatialAudioSystem_0 = audioSystem;
	}

	// Token: 0x0600576C RID: 22380 RVA: 0x003E4510 File Offset: 0x003E2710
	public void method_0(GClass3567 requestEvent)
	{
		string id = requestEvent.ID;
		if (string.IsNullOrEmpty(id) || requestEvent.Source == null)
		{
			return;
		}
		GClass1138 gclass;
		if (!GClass3670.TryGetData<GClass1138>(out gclass))
		{
			return;
		}
		ISpatialAudioRoom listenerCurrentRoom = this.SpatialAudioSystem_0.ListenerCurrentRoom;
		if (!listenerCurrentRoom.IsValid)
		{
			return;
		}
		BaseSpatialAudioPortal baseSpatialAudioPortal;
		if (!gclass.TryGetInteractivePortalById(id, out baseSpatialAudioPortal))
		{
			return;
		}
		if (baseSpatialAudioPortal.FrontRoom.ID != listenerCurrentRoom.ID)
		{
			if (baseSpatialAudioPortal.BackRoom.ID != listenerCurrentRoom.ID)
			{
				RoomPair roomPair;
				bool flag = this.SpatialAudioSystem_0.TryGetMatchingRoomPair(baseSpatialAudioPortal.FrontRoom, out roomPair);
				RoomPair roomPair2;
				bool flag2 = this.SpatialAudioSystem_0.TryGetMatchingRoomPair(baseSpatialAudioPortal.BackRoom, out roomPair2);
				if (!flag && !flag2)
				{
					this.SpatialAudioSystem_0.ProcessSourceOcclusion(requestEvent.Source, requestEvent.OcclusionTest, default(Vector3));
					return;
				}
				Vector3 normalized = (((!flag || (flag2 && roomPair.ShortestRouteLength > roomPair2.ShortestRouteLength)) ? baseSpatialAudioPortal.BackRoom : baseSpatialAudioPortal.FrontRoom).Position - requestEvent.PlayingPosition).normalized;
				this.SpatialAudioSystem_0.ProcessSourceOcclusion(requestEvent.Source, requestEvent.OcclusionTest, normalized);
				return;
			}
		}
	}

	// Token: 0x0600576D RID: 22381 RVA: 0x003E464C File Offset: 0x003E284C
	public bool CheckOcclusion(string targetID, BetterSource source, Vector3 position, EOcclusionTest test)
	{
		if (string.IsNullOrEmpty(targetID) || source == null)
		{
			return false;
		}
		GClass1138 gclass;
		if (!GClass3670.TryGetData<GClass1138>(out gclass))
		{
			return false;
		}
		ISpatialAudioRoom listenerCurrentRoom = this.SpatialAudioSystem_0.ListenerCurrentRoom;
		if (!listenerCurrentRoom.IsValid)
		{
			return false;
		}
		BaseSpatialAudioPortal baseSpatialAudioPortal;
		if (!gclass.TryGetInteractivePortalById(targetID, out baseSpatialAudioPortal))
		{
			this.SpatialAudioSystem_0.ProcessSourceOcclusion(source, test, default(Vector3));
			return false;
		}
		if (baseSpatialAudioPortal.FrontRoom.ID != listenerCurrentRoom.ID)
		{
			if (baseSpatialAudioPortal.BackRoom.ID != listenerCurrentRoom.ID)
			{
				RoomPair roomPair;
				bool flag = this.SpatialAudioSystem_0.TryGetMatchingRoomPair(baseSpatialAudioPortal.FrontRoom, out roomPair);
				RoomPair roomPair2;
				bool flag2 = this.SpatialAudioSystem_0.TryGetMatchingRoomPair(baseSpatialAudioPortal.BackRoom, out roomPair2);
				if (!flag && !flag2)
				{
					this.SpatialAudioSystem_0.ProcessSourceOcclusion(source, test, default(Vector3));
					return false;
				}
				Vector3 normalized = (((!flag || (flag2 && roomPair.ShortestRouteLength > roomPair2.ShortestRouteLength)) ? baseSpatialAudioPortal.BackRoom : baseSpatialAudioPortal.FrontRoom).Position - position).normalized;
				this.SpatialAudioSystem_0.ProcessSourceOcclusion(source, test, normalized);
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600576E RID: 22382 RVA: 0x001B27EB File Offset: 0x001B09EB
	public void Dispose()
	{
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		this.Action_0 = null;
	}

	// Token: 0x04004CFC RID: 19708
	[NonSerialized]
	public SpatialAudioSystem SpatialAudioSystem_0;

	// Token: 0x04004CFD RID: 19709
	[NonSerialized]
	public Action Action_0;
}
