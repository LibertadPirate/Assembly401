using System;
using Newtonsoft.Json;

namespace EFT.WeaponMounting
{
	// Token: 0x020015DC RID: 5596
	[Serializable]
	public class MountingPointDetectionSettings : IMountingPointDetectionSettings
	{
		// Token: 0x17001B37 RID: 6967
		// (get) Token: 0x0600B101 RID: 45313 RVA: 0x001EDB58 File Offset: 0x001EBD58
		// (set) Token: 0x0600B102 RID: 45314 RVA: 0x001EDB60 File Offset: 0x001EBD60
		[JsonProperty("EdgeDetectionDistance")]
		public float EdgeDetectionDistance { get; set; } = 1.2f;

		// Token: 0x17001B38 RID: 6968
		// (get) Token: 0x0600B103 RID: 45315 RVA: 0x001EDB69 File Offset: 0x001EBD69
		// (set) Token: 0x0600B104 RID: 45316 RVA: 0x001EDB71 File Offset: 0x001EBD71
		[JsonProperty("RaycastDistance")]
		public float RaycastDistance { get; set; } = 1.6f;

		// Token: 0x17001B39 RID: 6969
		// (get) Token: 0x0600B105 RID: 45317 RVA: 0x001EDB7A File Offset: 0x001EBD7A
		// (set) Token: 0x0600B106 RID: 45318 RVA: 0x001EDB82 File Offset: 0x001EBD82
		[JsonProperty("MaxHorizontalMountAngleDotDelta")]
		public float MaxHorizontalMountAngleDotDelta { get; set; } = 0.707f;

		// Token: 0x17001B3A RID: 6970
		// (get) Token: 0x0600B107 RID: 45319 RVA: 0x001EDB8B File Offset: 0x001EBD8B
		// (set) Token: 0x0600B108 RID: 45320 RVA: 0x001EDB93 File Offset: 0x001EBD93
		[JsonProperty("MaxProneMountAngleDotDelta")]
		public float MaxProneMountAngleDotDelta { get; set; } = 0.939f;

		// Token: 0x17001B3B RID: 6971
		// (get) Token: 0x0600B109 RID: 45321 RVA: 0x001EDB9C File Offset: 0x001EBD9C
		// (set) Token: 0x0600B10A RID: 45322 RVA: 0x001EDBA4 File Offset: 0x001EBDA4
		[JsonProperty("MaxVerticalMountAngleDotDelta")]
		public float MaxVerticalMountAngleDotDelta { get; set; } = 0.707f;

		// Token: 0x17001B3C RID: 6972
		// (get) Token: 0x0600B10B RID: 45323 RVA: 0x001EDBAD File Offset: 0x001EBDAD
		// (set) Token: 0x0600B10C RID: 45324 RVA: 0x001EDBB5 File Offset: 0x001EBDB5
		[JsonProperty("GridMaxHeight")]
		public float GridMaxHeight { get; set; } = 1.4f;

		// Token: 0x17001B3D RID: 6973
		// (get) Token: 0x0600B10D RID: 45325 RVA: 0x001EDBBE File Offset: 0x001EBDBE
		// (set) Token: 0x0600B10E RID: 45326 RVA: 0x001EDBC6 File Offset: 0x001EBDC6
		[JsonProperty("GridMinHeight")]
		public float GridMinHeight { get; set; } = 0.81f;

		// Token: 0x17001B3E RID: 6974
		// (get) Token: 0x0600B10F RID: 45327 RVA: 0x001EDBCF File Offset: 0x001EBDCF
		// (set) Token: 0x0600B110 RID: 45328 RVA: 0x001EDBD7 File Offset: 0x001EBDD7
		[JsonProperty("HorizontalGridFromTopOffset")]
		public float HorizontalGridFromTopOffset { get; set; } = 0.15f;

		// Token: 0x17001B3F RID: 6975
		// (get) Token: 0x0600B111 RID: 45329 RVA: 0x001EDBE0 File Offset: 0x001EBDE0
		// (set) Token: 0x0600B112 RID: 45330 RVA: 0x001EDBE8 File Offset: 0x001EBDE8
		[JsonProperty("VerticalGridSize")]
		public float VerticalGridSize { get; set; } = 0.5f;

		// Token: 0x17001B40 RID: 6976
		// (get) Token: 0x0600B113 RID: 45331 RVA: 0x001EDBF1 File Offset: 0x001EBDF1
		// (set) Token: 0x0600B114 RID: 45332 RVA: 0x001EDBF9 File Offset: 0x001EBDF9
		[JsonProperty("HorizontalGridSize")]
		public float HorizontalGridSize { get; set; } = 0.5f;

		// Token: 0x17001B41 RID: 6977
		// (get) Token: 0x0600B115 RID: 45333 RVA: 0x001EDC02 File Offset: 0x001EBE02
		// (set) Token: 0x0600B116 RID: 45334 RVA: 0x001EDC0A File Offset: 0x001EBE0A
		[JsonProperty("VerticalGridStepsAmount")]
		public int VerticalGridStepsAmount { get; set; } = 20;

		// Token: 0x17001B42 RID: 6978
		// (get) Token: 0x0600B117 RID: 45335 RVA: 0x001EDC13 File Offset: 0x001EBE13
		// (set) Token: 0x0600B118 RID: 45336 RVA: 0x001EDC1B File Offset: 0x001EBE1B
		[JsonProperty("HorizontalGridStepsAmount")]
		public int HorizontalGridStepsAmount { get; set; } = 15;

		// Token: 0x17001B43 RID: 6979
		// (get) Token: 0x0600B119 RID: 45337 RVA: 0x001EDC24 File Offset: 0x001EBE24
		// (set) Token: 0x0600B11A RID: 45338 RVA: 0x001EDC2C File Offset: 0x001EBE2C
		[JsonProperty("SecondCheckVerticalDistance")]
		public float SecondCheckVerticalDistance { get; set; } = 0.07f;

		// Token: 0x17001B44 RID: 6980
		// (get) Token: 0x0600B11B RID: 45339 RVA: 0x001EDC35 File Offset: 0x001EBE35
		// (set) Token: 0x0600B11C RID: 45340 RVA: 0x001EDC3D File Offset: 0x001EBE3D
		[JsonProperty("SecondCheckVerticalGridSize")]
		public float SecondCheckVerticalGridSize { get; set; } = 0.15f;

		// Token: 0x17001B45 RID: 6981
		// (get) Token: 0x0600B11D RID: 45341 RVA: 0x001EDC46 File Offset: 0x001EBE46
		// (set) Token: 0x0600B11E RID: 45342 RVA: 0x001EDC4E File Offset: 0x001EBE4E
		[JsonProperty("SecondCheckVerticalGridSizeStepsAmount")]
		public int SecondCheckVerticalGridSizeStepsAmount { get; set; } = 5;

		// Token: 0x17001B46 RID: 6982
		// (get) Token: 0x0600B11F RID: 45343 RVA: 0x001EDC57 File Offset: 0x001EBE57
		// (set) Token: 0x0600B120 RID: 45344 RVA: 0x001EDC5F File Offset: 0x001EBE5F
		[JsonProperty("SecondCheckVerticalGridOffset")]
		public float SecondCheckVerticalGridOffset { get; set; } = 0.02f;

		// Token: 0x17001B47 RID: 6983
		// (get) Token: 0x0600B121 RID: 45345 RVA: 0x001EDC68 File Offset: 0x001EBE68
		// (set) Token: 0x0600B122 RID: 45346 RVA: 0x001EDC70 File Offset: 0x001EBE70
		[JsonProperty("CheckWallOffset")]
		public float CheckWallOffset { get; set; } = 0.1f;

		// Token: 0x17001B48 RID: 6984
		// (get) Token: 0x0600B123 RID: 45347 RVA: 0x001EDC79 File Offset: 0x001EBE79
		// (set) Token: 0x0600B124 RID: 45348 RVA: 0x001EDC81 File Offset: 0x001EBE81
		[JsonProperty("CheckHorizontalSecondaryOffset")]
		public float CheckHorizontalSecondaryOffset { get; set; } = 0.02f;

		// Token: 0x17001B49 RID: 6985
		// (get) Token: 0x0600B125 RID: 45349 RVA: 0x001EDC8A File Offset: 0x001EBE8A
		// (set) Token: 0x0600B126 RID: 45350 RVA: 0x001EDC92 File Offset: 0x001EBE92
		[JsonProperty("MaxFramesForRaycast")]
		public int MaxFramesForRaycast { get; set; } = 2;

		// Token: 0x17001B4A RID: 6986
		// (get) Token: 0x0600B127 RID: 45351 RVA: 0x001EDC9B File Offset: 0x001EBE9B
		// (set) Token: 0x0600B128 RID: 45352 RVA: 0x001EDCA3 File Offset: 0x001EBEA3
		[JsonProperty("PointVerticalMountOffset")]
		public float PointVerticalMountOffset { get; set; } = 0.05f;

		// Token: 0x17001B4B RID: 6987
		// (get) Token: 0x0600B129 RID: 45353 RVA: 0x001EDCAC File Offset: 0x001EBEAC
		// (set) Token: 0x0600B12A RID: 45354 RVA: 0x001EDCB4 File Offset: 0x001EBEB4
		[JsonProperty("PointHorizontalMountOffset")]
		public float PointHorizontalMountOffset { get; set; } = 0.01f;
	}
}
