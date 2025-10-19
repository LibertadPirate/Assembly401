using System;
using EFT.Interactive;
using EFT.MovingPlatforms;
using UnityEngine;

namespace EFT.WeaponMounting
{
	// Token: 0x020015E0 RID: 5600
	public class PlayerMountingPointData
	{
		// Token: 0x0600B167 RID: 45415 RVA: 0x00515C2C File Offset: 0x00513E2C
		public void SetData(MountPointData mountPointData, Vector3 playerTargetPos, float targetPoseLevel, float targetHandsRotation, float currentApproachTime, Quaternion targetBodyRotation, Vector2 poseLimit, Vector2 pitchLimit, Vector2 yawLimit)
		{
			this.MountPointData = mountPointData;
			this.PlayerTargetPos = playerTargetPos;
			this.TargetPoseLevel = targetPoseLevel;
			this.TargetHandsRotation = targetHandsRotation;
			this.TargetBodyRotation = targetBodyRotation;
			this.PoseLimit = poseLimit;
			this.PitchLimit = pitchLimit;
			this.YawLimit = yawLimit;
			this.CurrentApproachTime = currentApproachTime;
			this.CurrentMountingPointVerticalOffset = 0f;
			Action onMountedStateChanged = this.OnMountedStateChanged;
			if (onMountedStateChanged == null)
			{
				return;
			}
			onMountedStateChanged();
		}

		// Token: 0x0600B168 RID: 45416 RVA: 0x00515C9C File Offset: 0x00513E9C
		public void ClearData()
		{
			this.MountPointData = null;
			this.PlayerTargetPos = Vector3.zero;
			this.TargetHandsRotation = 0f;
			this.TargetBodyRotation = Quaternion.identity;
			this.PoseLimit = Vector2.zero;
			this.PitchLimit = Vector2.zero;
			this.YawLimit = Vector2.zero;
			this.TargetPoseLevel = 0f;
			this.CurrentApproachTime = 0f;
			this.CurrentMountingPointVerticalOffset = 0f;
			this.TransitionMounting = false;
			Action onMountedStateChanged = this.OnMountedStateChanged;
			if (onMountedStateChanged != null)
			{
				onMountedStateChanged();
			}
			this.method_1();
		}

		// Token: 0x17001B64 RID: 7012
		// (get) Token: 0x0600B169 RID: 45417 RVA: 0x001EDDB9 File Offset: 0x001EBFB9
		// (set) Token: 0x0600B16A RID: 45418 RVA: 0x001EDDC1 File Offset: 0x001EBFC1
		public MountPointData MountPointData { get; set; }

		// Token: 0x17001B65 RID: 7013
		// (get) Token: 0x0600B16B RID: 45419 RVA: 0x001EDDCA File Offset: 0x001EBFCA
		// (set) Token: 0x0600B16C RID: 45420 RVA: 0x001EDDD2 File Offset: 0x001EBFD2
		public Vector3 PlayerTargetPos { get; set; }

		// Token: 0x17001B66 RID: 7014
		// (get) Token: 0x0600B16D RID: 45421 RVA: 0x001EDDDB File Offset: 0x001EBFDB
		// (set) Token: 0x0600B16E RID: 45422 RVA: 0x001EDDE3 File Offset: 0x001EBFE3
		public float TargetHandsRotation { get; set; }

		// Token: 0x17001B67 RID: 7015
		// (get) Token: 0x0600B16F RID: 45423 RVA: 0x001EDDEC File Offset: 0x001EBFEC
		// (set) Token: 0x0600B170 RID: 45424 RVA: 0x001EDDF4 File Offset: 0x001EBFF4
		public Quaternion TargetBodyRotation { get; set; }

		// Token: 0x17001B68 RID: 7016
		// (get) Token: 0x0600B171 RID: 45425 RVA: 0x001EDDFD File Offset: 0x001EBFFD
		// (set) Token: 0x0600B172 RID: 45426 RVA: 0x001EDE05 File Offset: 0x001EC005
		public Vector2 PoseLimit { get; set; }

		// Token: 0x17001B69 RID: 7017
		// (get) Token: 0x0600B173 RID: 45427 RVA: 0x001EDE0E File Offset: 0x001EC00E
		// (set) Token: 0x0600B174 RID: 45428 RVA: 0x001EDE16 File Offset: 0x001EC016
		public Vector2 PitchLimit { get; set; }

		// Token: 0x17001B6A RID: 7018
		// (get) Token: 0x0600B175 RID: 45429 RVA: 0x001EDE1F File Offset: 0x001EC01F
		// (set) Token: 0x0600B176 RID: 45430 RVA: 0x001EDE27 File Offset: 0x001EC027
		public Vector2 YawLimit { get; set; }

		// Token: 0x17001B6B RID: 7019
		// (get) Token: 0x0600B177 RID: 45431 RVA: 0x001EDE30 File Offset: 0x001EC030
		// (set) Token: 0x0600B178 RID: 45432 RVA: 0x001EDE38 File Offset: 0x001EC038
		public float TargetPoseLevel { get; set; }

		// Token: 0x17001B6C RID: 7020
		// (get) Token: 0x0600B179 RID: 45433 RVA: 0x001EDE41 File Offset: 0x001EC041
		// (set) Token: 0x0600B17A RID: 45434 RVA: 0x001EDE49 File Offset: 0x001EC049
		public float CurrentApproachTime { get; set; }

		// Token: 0x17001B6D RID: 7021
		// (get) Token: 0x0600B17B RID: 45435 RVA: 0x001EDE52 File Offset: 0x001EC052
		// (set) Token: 0x0600B17C RID: 45436 RVA: 0x001EDE5A File Offset: 0x001EC05A
		public float CurrentMountingPointVerticalOffset { get; set; }

		// Token: 0x17001B6E RID: 7022
		// (get) Token: 0x0600B17D RID: 45437 RVA: 0x001EDE63 File Offset: 0x001EC063
		// (set) Token: 0x0600B17E RID: 45438 RVA: 0x001EDE6B File Offset: 0x001EC06B
		public bool TransitionMounting { get; set; }

		// Token: 0x17001B6F RID: 7023
		// (get) Token: 0x0600B17F RID: 45439 RVA: 0x001EDE74 File Offset: 0x001EC074
		// (set) Token: 0x0600B180 RID: 45440 RVA: 0x001EDE7C File Offset: 0x001EC07C
		public float TransitionProgress { get; set; }

		// Token: 0x17001B70 RID: 7024
		// (get) Token: 0x0600B181 RID: 45441 RVA: 0x001EDE85 File Offset: 0x001EC085
		// (set) Token: 0x0600B182 RID: 45442 RVA: 0x001EDE8D File Offset: 0x001EC08D
		public Vector3 WeaponMountingPos { get; set; }

		// Token: 0x140002B3 RID: 691
		// (add) Token: 0x0600B183 RID: 45443 RVA: 0x00515D34 File Offset: 0x00513F34
		// (remove) Token: 0x0600B184 RID: 45444 RVA: 0x00515D6C File Offset: 0x00513F6C
		public event Action OnMountedStateChanged;

		// Token: 0x140002B4 RID: 692
		// (add) Token: 0x0600B185 RID: 45445 RVA: 0x00515DA4 File Offset: 0x00513FA4
		// (remove) Token: 0x0600B186 RID: 45446 RVA: 0x00515DDC File Offset: 0x00513FDC
		public event Action OnStartExitMountedState;

		// Token: 0x0600B187 RID: 45447 RVA: 0x001EDE96 File Offset: 0x001EC096
		public void SetCurrentInteractive(WorldInteractiveObject interactive)
		{
			this.Interactive = interactive;
			this.Interactive.OnDoorStateChanged += this.method_0;
		}

		// Token: 0x0600B188 RID: 45448 RVA: 0x001EDEB6 File Offset: 0x001EC0B6
		public void method_0(WorldInteractiveObject obj, EDoorState prevState, EDoorState nextState)
		{
			if (prevState == nextState)
			{
				return;
			}
			Action onStartExitMountedState = this.OnStartExitMountedState;
			if (onStartExitMountedState == null)
			{
				return;
			}
			onStartExitMountedState();
		}

		// Token: 0x0600B189 RID: 45449 RVA: 0x001EDECD File Offset: 0x001EC0CD
		public void SetMovingPlatform(MovingPlatform movingPlatform)
		{
			this.MovingPlatform = movingPlatform;
			this.MovingPlatform.OnPlatformMoving += this.OnStartExitMountedState;
		}

		// Token: 0x0600B18A RID: 45450 RVA: 0x00515E14 File Offset: 0x00514014
		public void method_1()
		{
			if (this.MovingPlatform != null)
			{
				this.MovingPlatform.OnPlatformMoving -= this.OnStartExitMountedState;
			}
			this.MovingPlatform = null;
			if (this.Interactive != null)
			{
				this.Interactive.OnDoorStateChanged -= this.method_0;
			}
			this.Interactive = null;
		}

		// Token: 0x04008F75 RID: 36725
		public Action<float> OnEnterMountedState;

		// Token: 0x04008F76 RID: 36726
		public Action<float> OnExitMountedState;

		// Token: 0x04008F77 RID: 36727
		[NonSerialized]
		public WorldInteractiveObject Interactive;

		// Token: 0x04008F78 RID: 36728
		[NonSerialized]
		public MovingPlatform MovingPlatform;
	}
}
