using System;
using Newtonsoft.Json;
using UnityEngine;

namespace CommonAssets.Scripts.ArtilleryShelling
{
	// Token: 0x02000E5D RID: 3677
	[Serializable]
	public struct ArtilleryShellingMapConfiguration
	{
		// Token: 0x040062C9 RID: 25289
		public bool PlanedShellingOn;

		// Token: 0x040062CA RID: 25290
		public float InitShellingTimer;

		// Token: 0x040062CB RID: 25291
		public float InitCalledShellingTime;

		// Token: 0x040062CC RID: 25292
		public float BeforeShellingSignalTime;

		// Token: 0x040062CD RID: 25293
		public int ShellingCount;

		// Token: 0x040062CE RID: 25294
		public int ZonesInShelling;

		// Token: 0x040062CF RID: 25295
		public bool NewZonesForEachShelling;

		// Token: 0x040062D0 RID: 25296
		public ArtilleryShellingZone[] ShellingZones;

		// Token: 0x040062D1 RID: 25297
		public ArtilleryBrigade[] Brigades;

		// Token: 0x040062D2 RID: 25298
		public Vector2 PauseBetweenShellings;

		// Token: 0x040062D3 RID: 25299
		[JsonProperty("ArtilleryShellingAirDropSettings")]
		public BackendConfigSettingsClass.ArtilleryShellingAirDropSettings ArtilleryShellingAirDropSettings;
	}
}
