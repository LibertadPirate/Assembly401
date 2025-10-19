using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.AmbientSubsystem;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000AAE RID: 2734
public class GClass1149 : ISpatialAudioRoom, ISpatialRoom
{
	// Token: 0x17000CC1 RID: 3265
	// (get) Token: 0x06005861 RID: 22625 RVA: 0x001B325B File Offset: 0x001B145B
	public EAudioRoomTypeMask Type
	{
		get
		{
			return EAudioRoomTypeMask.Outdoor;
		}
	}

	// Token: 0x17000CC2 RID: 3266
	// (get) Token: 0x06005862 RID: 22626 RVA: 0x001B325F File Offset: 0x001B145F
	public string Name
	{
		get
		{
			return "Empty Audio Room";
		}
	}

	// Token: 0x17000CC3 RID: 3267
	// (get) Token: 0x06005863 RID: 22627 RVA: 0x001B3266 File Offset: 0x001B1466
	public short ID
	{
		get
		{
			return -1;
		}
	}

	// Token: 0x17000CC4 RID: 3268
	// (get) Token: 0x06005864 RID: 22628 RVA: 0x001B3269 File Offset: 0x001B1469
	public BoxCollider[] Colliders { get; } = Array.Empty<BoxCollider>();

	// Token: 0x17000CC5 RID: 3269
	// (get) Token: 0x06005865 RID: 22629 RVA: 0x001B3271 File Offset: 0x001B1471
	public bool IsOutdoor
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000CC6 RID: 3270
	// (get) Token: 0x06005866 RID: 22630 RVA: 0x001B3274 File Offset: 0x001B1474
	public bool IsIsolated
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000CC7 RID: 3271
	// (get) Token: 0x06005867 RID: 22631 RVA: 0x001B3277 File Offset: 0x001B1477
	public float RoomSize
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x17000CC8 RID: 3272
	// (get) Token: 0x06005868 RID: 22632 RVA: 0x001B327E File Offset: 0x001B147E
	public RoomAmbientData RoomAmbientData { get; } = new RoomAmbientData();

	// Token: 0x17000CC9 RID: 3273
	// (get) Token: 0x06005869 RID: 22633 RVA: 0x001B3286 File Offset: 0x001B1486
	public Bounds Bounds { get; }

	// Token: 0x17000CCA RID: 3274
	// (get) Token: 0x0600586A RID: 22634 RVA: 0x001B328E File Offset: 0x001B148E
	public bool IsValid
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600586B RID: 22635 RVA: 0x001B3291 File Offset: 0x001B1491
	public bool CheckIsolationRelation(ISpatialAudioRoom roomToCheck)
	{
		return false;
	}

	// Token: 0x0600586C RID: 22636 RVA: 0x001B3294 File Offset: 0x001B1494
	public void PlayRoomToneSound()
	{
	}

	// Token: 0x0600586D RID: 22637 RVA: 0x001B3296 File Offset: 0x001B1496
	public void StopRoomToneSound()
	{
	}

	// Token: 0x0600586E RID: 22638 RVA: 0x001B3298 File Offset: 0x001B1498
	public List<ISpatialPortal> GetPortals()
	{
		return GClass1149.List_0;
	}

	// Token: 0x04004D62 RID: 19810
	[NonSerialized]
	public static List<ISpatialPortal> List_0 = new List<ISpatialPortal>();

	// Token: 0x04004D63 RID: 19811
	[CompilerGenerated]
	[NonSerialized]
	public BoxCollider[] BoxCollider_0;

	// Token: 0x04004D64 RID: 19812
	[CompilerGenerated]
	[NonSerialized]
	public RoomAmbientData RoomAmbientData_0;

	// Token: 0x04004D65 RID: 19813
	[CompilerGenerated]
	[NonSerialized]
	public Bounds Bounds_0;
}
