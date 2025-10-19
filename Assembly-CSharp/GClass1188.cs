using System;
using Audio.AmbientSubsystem;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000B4C RID: 2892
public class GClass1188 : IDisposable
{
	// Token: 0x17000D3D RID: 3389
	// (get) Token: 0x06005B90 RID: 23440 RVA: 0x001B55D7 File Offset: 0x001B37D7
	public Vector3 Vector3_0
	{
		get
		{
			if (!(this.Transform_0 == null))
			{
				return this.Transform_0.position;
			}
			return Vector3.zero;
		}
	}

	// Token: 0x06005B91 RID: 23441 RVA: 0x003F1320 File Offset: 0x003EF520
	public GClass1188()
	{
		AudioListenerConsistencyManager instance = Singleton<AudioListenerConsistencyManager>.Instance;
		if (instance != null)
		{
			this.Transform_0 = instance.transform;
		}
	}

	// Token: 0x06005B92 RID: 23442 RVA: 0x001B55F8 File Offset: 0x001B37F8
	public void UpdateRoom(ISpatialAudioRoom room)
	{
		if (room == null)
		{
			this.Dispose();
			return;
		}
		this.Bounds_0 = room.Bounds;
		this.RoomAmbientData_0 = room.RoomAmbientData;
	}

	// Token: 0x06005B93 RID: 23443 RVA: 0x003F135C File Offset: 0x003EF55C
	public float CalculateNormalizedVolumeByRange()
	{
		float num = GClass2313.CalculateHeightPercentageRelativeToBounds(this.Vector3_0, this.Bounds_0);
		Vector2 precipitationVolumeRange = this.RoomAmbientData_0.PrecipitationVolumeRange;
		return Mathf.Lerp(precipitationVolumeRange.x, precipitationVolumeRange.y, num / 100f);
	}

	// Token: 0x06005B94 RID: 23444 RVA: 0x001B561C File Offset: 0x001B381C
	public void Dispose()
	{
		this.Bounds_0 = default(Bounds);
		this.RoomAmbientData_0 = new RoomAmbientData();
	}

	// Token: 0x040050EF RID: 20719
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x040050F0 RID: 20720
	[NonSerialized]
	public Bounds Bounds_0;

	// Token: 0x040050F1 RID: 20721
	[NonSerialized]
	public RoomAmbientData RoomAmbientData_0 = new RoomAmbientData();
}
