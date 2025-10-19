using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Audio.SpatialSystem
{
	// Token: 0x02000A99 RID: 2713
	[RequireComponent(typeof(GuidComponent))]
	public class SpatialAudioCrossSceneGroup : MonoBehaviour
	{
		// Token: 0x06005716 RID: 22294 RVA: 0x001B2528 File Offset: 0x001B0728
		public void Awake()
		{
			this.method_0();
			SpatialAudioCrossSceneGroup.AllCrossGroups.Add(this);
		}

		// Token: 0x06005717 RID: 22295 RVA: 0x001B253B File Offset: 0x001B073B
		public void OnDestroy()
		{
			SpatialAudioCrossSceneGroup.AllCrossGroups.Clear();
		}

		// Token: 0x06005718 RID: 22296 RVA: 0x001B2547 File Offset: 0x001B0747
		public void OnValidate()
		{
			this.method_0();
		}

		// Token: 0x06005719 RID: 22297 RVA: 0x001B254F File Offset: 0x001B074F
		public void method_0()
		{
			this.AudioRooms = base.GetComponentsInChildren<SpatialAudioRoom>().ToList<SpatialAudioRoom>();
			this.AudioPortals = base.GetComponentsInChildren<BaseSpatialAudioPortal>().ToList<BaseSpatialAudioPortal>();
		}

		// Token: 0x04004CC1 RID: 19649
		public static readonly List<SpatialAudioCrossSceneGroup> AllCrossGroups = new List<SpatialAudioCrossSceneGroup>();

		// Token: 0x04004CC2 RID: 19650
		[HideInInspector]
		public GuidReference crossSceneGroup;

		// Token: 0x04004CC3 RID: 19651
		public List<SpatialAudioRoom> AudioRooms;

		// Token: 0x04004CC4 RID: 19652
		public List<BaseSpatialAudioPortal> AudioPortals;
	}
}
