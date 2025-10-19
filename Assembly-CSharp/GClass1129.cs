using System;
using System.Collections.Generic;
using System.Linq;
using Audio.SpatialSystem;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000A91 RID: 2705
public class GClass1129 : GClass1128
{
	// Token: 0x17000C79 RID: 3193
	// (get) Token: 0x060056E2 RID: 22242 RVA: 0x001B23DC File Offset: 0x001B05DC
	public JobHandle LastHandle
	{
		get
		{
			return this.Gclass1137_0.LastHandle;
		}
	}

	// Token: 0x060056E3 RID: 22243 RVA: 0x003E0E10 File Offset: 0x003DF010
	public GClass1129(SpatialAudioSystem system) : base(system)
	{
		this.Gclass1137_0 = new GClass1137(system.LocationInfo, system.OcclusionSettings.propagationSettings);
		this.Gclass1160_0 = new GClass1160();
		this.Gclass1160_0.SetThreshold(1f);
		this.Float_4 = system.OcclusionSettings.propagationSettings.GetCompressionFactorByQuality();
		this.Gclass1180_0 = new GClass1180(256, 128, 64);
	}

	// Token: 0x060056E4 RID: 22244 RVA: 0x003E0E9C File Offset: 0x003DF09C
	public override void OnWarmUp()
	{
		GClass1138 data = GClass3670.GetData<GClass1138>();
		RoomPair value = data.RoomPairsByID.FirstOrDefault<KeyValuePair<uint, RoomPair>>().Value;
		SpatialAudioRoom spatialAudioRoom;
		SpatialAudioRoom spatialAudioRoom2;
		if (value != null && data.RoomsByID.TryGetValue(value.FirstRoomID, out spatialAudioRoom) && data.RoomsByID.TryGetValue(value.SecondRoomID, out spatialAudioRoom2))
		{
			this.Gclass1137_0.PrepareData(value, true);
			GClass1137 gclass1137_ = this.Gclass1137_0;
			Vector3 position = spatialAudioRoom.Position;
			Vector3 position2 = spatialAudioRoom2.Position;
			gclass1137_.Schedule(position, position2, false, 1f);
			this.Gclass1137_0.Complete();
		}
		base.OnWarmUp();
	}

	// Token: 0x060056E5 RID: 22245 RVA: 0x003E0F38 File Offset: 0x003DF138
	public override void OnUpdate(SourceContainerClass sourceContainer, Vector3 listenerPosition, bool forceUpdate = false)
	{
		this.Bool_3 = false;
		this.Bool_2 = forceUpdate;
		this.Bool_1 = this.Gclass1160_0.IsPositionChanged(sourceContainer.CurrentPosition, listenerPosition);
		if (!this.Bool_1 && !forceUpdate)
		{
			return;
		}
		if (sourceContainer.UseQualityCompression)
		{
			float currentDistanceSquared = Vector3.SqrMagnitude(sourceContainer.CurrentPosition - listenerPosition);
			this.Float_2 = this.Gclass1180_0.CalculateQualityFactorSq(currentDistanceSquared, sourceContainer.SqrMaxDistance);
			this.Float_2 = Mathf.Min(this.Float_2, sourceContainer.MaxOcclusionQualityFactor);
		}
		else
		{
			this.Float_2 = 1f;
		}
		this.Float_2 = Mathf.Min(this.Float_4, this.Float_2);
		Vector3 currentPosition = sourceContainer.CurrentPosition;
		bool flag = this.SpatialAudioSystem_0.IsSourceInListenerRoom(sourceContainer);
		if (this.SpatialAudioSystem_0.IsSourceAndListenerInCommonOutdoor(sourceContainer.CurrentAudioRoom))
		{
			this.Float_3 = 0f;
			this.Bool_3 = true;
			return;
		}
		if (flag)
		{
			this.Float_3 = 0f;
			this.Bool_3 = true;
			return;
		}
		if (Vector3.SqrMagnitude(listenerPosition - currentPosition) > sourceContainer.SqrMaxDistance)
		{
			this.Float_3 = 1f;
			this.Bool_3 = true;
			return;
		}
		RoomPair roomPair;
		bool isReversed;
		if (this.SpatialAudioSystem_0.TryGetMatchingRoomPair(sourceContainer.CurrentAudioRoom, out roomPair, out isReversed) && roomPair.Routes.Length != 0)
		{
			bool isGlobalDataNeedUpdate;
			if ((isGlobalDataNeedUpdate = (this.Uint_0 != roomPair.ID || this.Gclass1137_0.DataDisposed)) || forceUpdate)
			{
				this.Uint_0 = roomPair.ID;
				this.Gclass1137_0.PrepareData(roomPair, isGlobalDataNeedUpdate);
			}
			this.Gclass1137_0.Schedule(currentPosition, listenerPosition, isReversed, this.Float_2);
			base.OnUpdate(sourceContainer, listenerPosition, forceUpdate);
			return;
		}
		this.Float_3 = 1f;
		this.Bool_3 = true;
	}

	// Token: 0x060056E6 RID: 22246 RVA: 0x003E10F0 File Offset: 0x003DF2F0
	public override void OnLateUpdate()
	{
		if (!this.Bool_1 && !this.Bool_2)
		{
			return;
		}
		this.Bool_2 = false;
		if (this.Bool_3)
		{
			return;
		}
		if (!this.Gclass1137_0.LastHandle.IsCompleted)
		{
			return;
		}
		this.Gclass1137_0.Complete();
		this.Float_3 = this.Gclass1137_0.PropagationScore;
		base.OnLateUpdate();
	}

	// Token: 0x060056E7 RID: 22247 RVA: 0x001B23E9 File Offset: 0x001B05E9
	public override float GetScore()
	{
		return this.Float_3;
	}

	// Token: 0x060056E8 RID: 22248 RVA: 0x001B23F1 File Offset: 0x001B05F1
	public override void OnReset()
	{
		base.OnReset();
		this.Uint_0 = uint.MaxValue;
		this.Bool_3 = true;
	}

	// Token: 0x060056E9 RID: 22249 RVA: 0x001B2407 File Offset: 0x001B0607
	public override void OnDispose()
	{
		GClass1137 gclass1137_ = this.Gclass1137_0;
		if (gclass1137_ != null)
		{
			gclass1137_.Dispose();
		}
		this.Gclass1137_0 = null;
		base.OnDispose();
	}

	// Token: 0x04004C66 RID: 19558
	[NonSerialized]
	public GClass1180 Gclass1180_0;

	// Token: 0x04004C67 RID: 19559
	[NonSerialized]
	public float Float_2 = 1f;

	// Token: 0x04004C68 RID: 19560
	[NonSerialized]
	public float Float_3;

	// Token: 0x04004C69 RID: 19561
	[NonSerialized]
	public uint Uint_0;

	// Token: 0x04004C6A RID: 19562
	[NonSerialized]
	public bool Bool_1 = true;

	// Token: 0x04004C6B RID: 19563
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04004C6C RID: 19564
	[NonSerialized]
	public GClass1160 Gclass1160_0;

	// Token: 0x04004C6D RID: 19565
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04004C6E RID: 19566
	[NonSerialized]
	public float Float_4;

	// Token: 0x04004C6F RID: 19567
	[NonSerialized]
	public GClass1137 Gclass1137_0;
}
