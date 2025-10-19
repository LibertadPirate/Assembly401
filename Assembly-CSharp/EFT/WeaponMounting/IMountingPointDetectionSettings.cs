using System;

namespace EFT.WeaponMounting
{
	// Token: 0x020015DD RID: 5597
	public interface IMountingPointDetectionSettings
	{
		// Token: 0x17001B4C RID: 6988
		// (get) Token: 0x0600B12C RID: 45356
		// (set) Token: 0x0600B12D RID: 45357
		float EdgeDetectionDistance { get; set; }

		// Token: 0x17001B4D RID: 6989
		// (get) Token: 0x0600B12E RID: 45358
		// (set) Token: 0x0600B12F RID: 45359
		float RaycastDistance { get; set; }

		// Token: 0x17001B4E RID: 6990
		// (get) Token: 0x0600B130 RID: 45360
		// (set) Token: 0x0600B131 RID: 45361
		float GridMaxHeight { get; set; }

		// Token: 0x17001B4F RID: 6991
		// (get) Token: 0x0600B132 RID: 45362
		// (set) Token: 0x0600B133 RID: 45363
		float GridMinHeight { get; set; }

		// Token: 0x17001B50 RID: 6992
		// (get) Token: 0x0600B134 RID: 45364
		// (set) Token: 0x0600B135 RID: 45365
		float HorizontalGridFromTopOffset { get; set; }

		// Token: 0x17001B51 RID: 6993
		// (get) Token: 0x0600B136 RID: 45366
		// (set) Token: 0x0600B137 RID: 45367
		float MaxHorizontalMountAngleDotDelta { get; set; }

		// Token: 0x17001B52 RID: 6994
		// (get) Token: 0x0600B138 RID: 45368
		// (set) Token: 0x0600B139 RID: 45369
		float MaxProneMountAngleDotDelta { get; set; }

		// Token: 0x17001B53 RID: 6995
		// (get) Token: 0x0600B13A RID: 45370
		// (set) Token: 0x0600B13B RID: 45371
		float MaxVerticalMountAngleDotDelta { get; set; }

		// Token: 0x17001B54 RID: 6996
		// (get) Token: 0x0600B13C RID: 45372
		// (set) Token: 0x0600B13D RID: 45373
		float VerticalGridSize { get; set; }

		// Token: 0x17001B55 RID: 6997
		// (get) Token: 0x0600B13E RID: 45374
		// (set) Token: 0x0600B13F RID: 45375
		float HorizontalGridSize { get; set; }

		// Token: 0x17001B56 RID: 6998
		// (get) Token: 0x0600B140 RID: 45376
		// (set) Token: 0x0600B141 RID: 45377
		int VerticalGridStepsAmount { get; set; }

		// Token: 0x17001B57 RID: 6999
		// (get) Token: 0x0600B142 RID: 45378
		// (set) Token: 0x0600B143 RID: 45379
		int HorizontalGridStepsAmount { get; set; }

		// Token: 0x17001B58 RID: 7000
		// (get) Token: 0x0600B144 RID: 45380
		// (set) Token: 0x0600B145 RID: 45381
		float SecondCheckVerticalDistance { get; set; }

		// Token: 0x17001B59 RID: 7001
		// (get) Token: 0x0600B146 RID: 45382
		// (set) Token: 0x0600B147 RID: 45383
		float SecondCheckVerticalGridSize { get; set; }

		// Token: 0x17001B5A RID: 7002
		// (get) Token: 0x0600B148 RID: 45384
		// (set) Token: 0x0600B149 RID: 45385
		int SecondCheckVerticalGridSizeStepsAmount { get; set; }

		// Token: 0x17001B5B RID: 7003
		// (get) Token: 0x0600B14A RID: 45386
		// (set) Token: 0x0600B14B RID: 45387
		float SecondCheckVerticalGridOffset { get; set; }

		// Token: 0x17001B5C RID: 7004
		// (get) Token: 0x0600B14C RID: 45388
		// (set) Token: 0x0600B14D RID: 45389
		float CheckWallOffset { get; set; }

		// Token: 0x17001B5D RID: 7005
		// (get) Token: 0x0600B14E RID: 45390
		// (set) Token: 0x0600B14F RID: 45391
		float CheckHorizontalSecondaryOffset { get; set; }

		// Token: 0x17001B5E RID: 7006
		// (get) Token: 0x0600B150 RID: 45392
		// (set) Token: 0x0600B151 RID: 45393
		int MaxFramesForRaycast { get; set; }

		// Token: 0x17001B5F RID: 7007
		// (get) Token: 0x0600B152 RID: 45394
		// (set) Token: 0x0600B153 RID: 45395
		float PointVerticalMountOffset { get; set; }

		// Token: 0x17001B60 RID: 7008
		// (get) Token: 0x0600B154 RID: 45396
		// (set) Token: 0x0600B155 RID: 45397
		float PointHorizontalMountOffset { get; set; }
	}
}
