using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.MovingPlatforms;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001168 RID: 4456
	public class PlayerSpiritBones : MonoBehaviour, MovingPlatform.GInterface459
	{
		// Token: 0x17001575 RID: 5493
		// (get) Token: 0x06008D4A RID: 36170 RVA: 0x001D6BD9 File Offset: 0x001D4DD9
		public Vector3 Center
		{
			get
			{
				return this.icharacterController_0.center;
			}
		}

		// Token: 0x17001576 RID: 5494
		// (get) Token: 0x06008D4B RID: 36171 RVA: 0x001D6BE6 File Offset: 0x001D4DE6
		public float Height
		{
			get
			{
				return this.icharacterController_0.height;
			}
		}

		// Token: 0x17001577 RID: 5495
		// (get) Token: 0x06008D4C RID: 36172 RVA: 0x001D6BF3 File Offset: 0x001D4DF3
		public float Tilt
		{
			get
			{
				return this.playerSpiritBase_0._player.MovementContext.Tilt;
			}
		}

		// Token: 0x17001578 RID: 5496
		// (get) Token: 0x06008D4D RID: 36173 RVA: 0x001D6C0A File Offset: 0x001D4E0A
		public float Step
		{
			get
			{
				return (float)this.playerSpiritBase_0._player.MovementContext.Step;
			}
		}

		// Token: 0x17001579 RID: 5497
		// (get) Token: 0x06008D4E RID: 36174 RVA: 0x001D6C22 File Offset: 0x001D4E22
		public float Radius
		{
			get
			{
				return this.icharacterController_0.radius;
			}
		}

		// Token: 0x1700157A RID: 5498
		// (get) Token: 0x06008D4F RID: 36175 RVA: 0x001D6C2F File Offset: 0x001D4E2F
		public float SkinWidth
		{
			get
			{
				return this.icharacterController_0.skinWidth;
			}
		}

		// Token: 0x1700157B RID: 5499
		// (get) Token: 0x06008D50 RID: 36176 RVA: 0x001D6C3C File Offset: 0x001D4E3C
		public PlayerSpiritBones.PoseType Pose
		{
			get
			{
				return this._currentPose;
			}
		}

		// Token: 0x1700157C RID: 5500
		// (get) Token: 0x06008D51 RID: 36177 RVA: 0x001D6C44 File Offset: 0x001D4E44
		public Transform VaultingGridRoot
		{
			get
			{
				return this._vaultingGridRoot;
			}
		}

		// Token: 0x1700157D RID: 5501
		// (get) Token: 0x06008D52 RID: 36178 RVA: 0x001D6C4C File Offset: 0x001D4E4C
		public PlayerSpiritBones.PoseType CurrentPose
		{
			get
			{
				return this._currentPose;
			}
		}

		// Token: 0x06008D53 RID: 36179 RVA: 0x001D6C54 File Offset: 0x001D4E54
		[ContextMenu("AWAKE")]
		public void Awake()
		{
			this._currentPose = PlayerSpiritBones.PoseType.None;
			this.method_0();
		}

		// Token: 0x06008D54 RID: 36180 RVA: 0x004A21D4 File Offset: 0x004A03D4
		public void method_0()
		{
			this.dictionary_0 = new Dictionary<PlayerBoneType, Vector3>[GClass866<PlayerBoneType>.Count];
			foreach (PlayerSpiritBones.PoseSkeleton poseSkeleton in this._posesConfig)
			{
				Dictionary<PlayerBoneType, Vector3> dictWith = GClass866<PlayerBoneType>.GetDictWith<Vector3>();
				foreach (PlayerSpiritBones.BonePosition bonePosition in poseSkeleton.bones)
				{
					dictWith.Add(bonePosition.type, bonePosition.position);
				}
				this.dictionary_0[(int)poseSkeleton.type] = dictWith;
			}
		}

		// Token: 0x06008D55 RID: 36181 RVA: 0x001D6C63 File Offset: 0x001D4E63
		public void Init(PlayerSpiritBase spirit)
		{
			this.icharacterController_0 = spirit.CharacterController;
			this.playerSpiritBase_0 = spirit;
		}

		// Token: 0x06008D56 RID: 36182 RVA: 0x004A225C File Offset: 0x004A045C
		public void SetupSimpleBones(Dictionary<PlayerBoneType, BifacialTransform> originalBones)
		{
			foreach (PlayerBoneType playerBoneType in this.SimpleBones)
			{
				this.SetupBone(originalBones[playerBoneType], playerBoneType);
			}
		}

		// Token: 0x06008D57 RID: 36183 RVA: 0x004A22B8 File Offset: 0x004A04B8
		public void SetupBone(BifacialTransform bone, PlayerBoneType boneType)
		{
			PlayerSpiritBones.Class1407 @class = new PlayerSpiritBones.Class1407();
			@class.playerSpiritBones_0 = this;
			@class.boneType = boneType;
			bone.SetImitators(new Func<Vector3>(@class.method_0), new Action<Vector3>(PlayerSpiritBones.Class1406.class1406_0.method_0), new Func<Quaternion>(@class.method_1), new Action<Quaternion>(PlayerSpiritBones.Class1406.class1406_0.method_1), new Action<Vector3, Quaternion>(PlayerSpiritBones.Class1406.class1406_0.method_2), new Func<Vector3>(@class.method_2), new Action<Vector3>(PlayerSpiritBones.Class1406.class1406_0.method_3), new Func<Quaternion>(@class.method_3), new Action<Quaternion>(PlayerSpiritBones.Class1406.class1406_0.method_4), new Func<Vector3>(@class.method_4), new Func<Vector3>(@class.method_5), new Func<Vector3>(@class.method_6), new Func<Vector3>(@class.method_7), new Func<Vector3, Vector3>(@class.method_8), new Func<Vector3, Vector3>(@class.method_9), new Func<Vector3, Vector3>(@class.method_10), new Func<Vector3, Vector3>(@class.method_11), new Action<Vector3, Vector3>(PlayerSpiritBones.Class1406.class1406_0.method_5));
			this.dictionary_1[@class.boneType] = bone;
		}

		// Token: 0x06008D58 RID: 36184 RVA: 0x004A243C File Offset: 0x004A063C
		public Vector3 method_1(PlayerBoneType boneType)
		{
			int pose = (int)this.Pose;
			Vector3 relativePoint = this.dictionary_0[pose][boneType];
			this.method_3(boneType, ref relativePoint);
			Vector3 vector = this.GetImitatorPositionLocal(relativePoint);
			if (this._isAiming && boneType == PlayerBoneType.Head)
			{
				vector += this.aimingOffsetLocal;
			}
			Vector3 result = base.transform.TransformPoint(vector);
			this.method_4(ref result);
			return result;
		}

		// Token: 0x06008D59 RID: 36185 RVA: 0x001D6C78 File Offset: 0x001D4E78
		public Quaternion method_2(PlayerBoneType boneType)
		{
			if (this._isAiming && boneType == PlayerBoneType.Head)
			{
				return base.transform.rotation * this.aimingRotationLocal;
			}
			return base.transform.rotation;
		}

		// Token: 0x06008D5A RID: 36186 RVA: 0x004A24A0 File Offset: 0x004A06A0
		public Vector3 GetImitatorPositionLocal(Vector3 relativePoint)
		{
			Vector3 center = this.Center;
			float num = this.Height + this.SkinWidth;
			float radius = this.Radius;
			return new Vector3(center.x + radius * relativePoint.x, center.y + num * 0.5f * relativePoint.y, center.z + radius * relativePoint.z);
		}

		// Token: 0x06008D5B RID: 36187 RVA: 0x004A2504 File Offset: 0x004A0704
		public void method_3(PlayerBoneType boneType, ref Vector3 relativePoint)
		{
			if (!this.Pose.IsTilt())
			{
				if (this.Tilt != 0f)
				{
					PlayerSpiritBones.PoseType poseType;
					switch (this.Pose)
					{
					case PlayerSpiritBones.PoseType.Stand:
						poseType = ((this.Tilt > 0f) ? PlayerSpiritBones.PoseType.TiltRight : PlayerSpiritBones.PoseType.TiltLeft);
						break;
					case PlayerSpiritBones.PoseType.Crouch:
						poseType = ((this.Tilt > 0f) ? PlayerSpiritBones.PoseType.CrouchTiltRight : PlayerSpiritBones.PoseType.CrouchTiltLeft);
						break;
					case PlayerSpiritBones.PoseType.Prone:
						poseType = ((this.Tilt > 0f) ? PlayerSpiritBones.PoseType.ProneTiltRight : PlayerSpiritBones.PoseType.ProneTiltLeft);
						break;
					default:
						return;
					}
					Vector3 b = this.dictionary_0[(int)poseType][boneType];
					relativePoint = Vector3.Lerp(relativePoint, b, this.Tilt / (poseType.IsTiltRight() ? 5f : -5f));
					return;
				}
			}
		}

		// Token: 0x06008D5C RID: 36188 RVA: 0x004A25CC File Offset: 0x004A07CC
		public void method_4(ref Vector3 relativePoint)
		{
			if (!this._currentPose.IsProne())
			{
				return;
			}
			Vector3 point = relativePoint - base.transform.position;
			Quaternion rotation;
			if (Time.frameCount == this.int_0)
			{
				rotation = this.quaternion_0;
			}
			else
			{
				rotation = Quaternion.FromToRotation(Vector3.up, this.playerSpiritBase_0._player.MovementContext.PlayerSurfaceUpAlignNormal);
				this.quaternion_0 = rotation;
				this.int_0 = Time.frameCount;
			}
			relativePoint = rotation * point + base.transform.position;
		}

		// Token: 0x06008D5D RID: 36189 RVA: 0x001D6CA7 File Offset: 0x001D4EA7
		public void SetPose(PlayerSpiritBones.PoseType poseType)
		{
			this._currentPose = poseType;
		}

		// Token: 0x06008D5E RID: 36190 RVA: 0x001D6CB0 File Offset: 0x001D4EB0
		public void SetAimingState(bool aiming)
		{
			this._isAiming = aiming;
		}

		// Token: 0x06008D5F RID: 36191 RVA: 0x001D6CB9 File Offset: 0x001D4EB9
		public BifacialTransform GetBone(PlayerBoneType boneType)
		{
			return this.dictionary_1[boneType];
		}

		// Token: 0x06008D60 RID: 36192 RVA: 0x004A2664 File Offset: 0x004A0864
		public void SetPoseConfig(PlayerSpiritBones.PoseSkeleton poseSkeleton)
		{
			for (int i = 0; i < this._posesConfig.Length; i++)
			{
				if (this._posesConfig[i].type == poseSkeleton.type)
				{
					this._posesConfig[i] = poseSkeleton;
					return;
				}
			}
			Array.Resize<PlayerSpiritBones.PoseSkeleton>(ref this._posesConfig, this._posesConfig.Length + 1);
			this._posesConfig[this._posesConfig.Length - 1] = poseSkeleton;
		}

		// Token: 0x06008D61 RID: 36193 RVA: 0x004A26D8 File Offset: 0x004A08D8
		public Bounds GetLocalBounds()
		{
			Bounds result = default(Bounds);
			for (int i = 0; i < this.SimpleBones.Count; i++)
			{
				PlayerBoneType key = this.SimpleBones[i];
				BifacialTransform bifacialTransform = this.dictionary_1[key];
				Vector3 vector = base.transform.InverseTransformPoint(bifacialTransform.position);
				if (i == 0)
				{
					result = new Bounds(vector, Vector3.zero);
				}
				else
				{
					result.Encapsulate(vector);
				}
			}
			return result;
		}

		// Token: 0x06008D62 RID: 36194 RVA: 0x001D6CC7 File Offset: 0x001D4EC7
		public void Board(MovingPlatform platform)
		{
			this.playerSpiritBase_0._player.Board(platform);
		}

		// Token: 0x06008D63 RID: 36195 RVA: 0x001D6CDA File Offset: 0x001D4EDA
		public void GetOff(MovingPlatform platform)
		{
			this.playerSpiritBase_0._player.GetOff(platform);
		}

		// Token: 0x0400746B RID: 29803
		private ICharacterController icharacterController_0;

		// Token: 0x0400746C RID: 29804
		public List<PlayerBoneType> SimpleBones = new List<PlayerBoneType>();

		// Token: 0x0400746D RID: 29805
		[SerializeField]
		private PlayerSpiritBones.PoseType _currentPose;

		// Token: 0x0400746E RID: 29806
		[SerializeField]
		private Transform _vaultingGridRoot;

		// Token: 0x0400746F RID: 29807
		[SerializeField]
		private bool _isAiming;

		// Token: 0x04007470 RID: 29808
		[SerializeField]
		private Vector3 aimingOffsetLocal;

		// Token: 0x04007471 RID: 29809
		[SerializeField]
		private Quaternion aimingRotationLocal;

		// Token: 0x04007472 RID: 29810
		[SerializeField]
		private PlayerSpiritBones.PoseSkeleton[] _posesConfig;

		// Token: 0x04007473 RID: 29811
		private Dictionary<PlayerBoneType, Vector3>[] dictionary_0;

		// Token: 0x04007474 RID: 29812
		private PlayerSpiritBase playerSpiritBase_0;

		// Token: 0x04007475 RID: 29813
		private Quaternion quaternion_0;

		// Token: 0x04007476 RID: 29814
		private int int_0;

		// Token: 0x04007477 RID: 29815
		private readonly Dictionary<PlayerBoneType, BifacialTransform> dictionary_1 = GClass866<PlayerBoneType>.GetDictWith<BifacialTransform>();

		// Token: 0x02002A2B RID: 10795
		public enum PoseType : byte
		{
			// Token: 0x0400EFCF RID: 61391
			None,
			// Token: 0x0400EFD0 RID: 61392
			Stand,
			// Token: 0x0400EFD1 RID: 61393
			Crouch,
			// Token: 0x0400EFD2 RID: 61394
			Prone,
			// Token: 0x0400EFD3 RID: 61395
			TiltLeft,
			// Token: 0x0400EFD4 RID: 61396
			TiltRight,
			// Token: 0x0400EFD5 RID: 61397
			SideStepLeft,
			// Token: 0x0400EFD6 RID: 61398
			SideStepRight,
			// Token: 0x0400EFD7 RID: 61399
			ProneSideStepLeft,
			// Token: 0x0400EFD8 RID: 61400
			ProneSideStepRight,
			// Token: 0x0400EFD9 RID: 61401
			ProneTiltLeft,
			// Token: 0x0400EFDA RID: 61402
			ProneTiltRight,
			// Token: 0x0400EFDB RID: 61403
			CrouchTiltLeft,
			// Token: 0x0400EFDC RID: 61404
			CrouchTiltRight,
			// Token: 0x0400EFDD RID: 61405
			CrouchSideStepLeft,
			// Token: 0x0400EFDE RID: 61406
			CrouchSideStepRight
		}

		// Token: 0x02002A2C RID: 10796
		[Serializable]
		public struct BonePosition
		{
			// Token: 0x0400EFDF RID: 61407
			public PlayerBoneType type;

			// Token: 0x0400EFE0 RID: 61408
			public Vector3 position;
		}

		// Token: 0x02002A2D RID: 10797
		[Serializable]
		public struct PoseSkeleton
		{
			// Token: 0x0400EFE1 RID: 61409
			public PlayerSpiritBones.PoseType type;

			// Token: 0x0400EFE2 RID: 61410
			public PlayerSpiritBones.BonePosition[] bones;
		}

		// Token: 0x02002A2E RID: 10798
		[CompilerGenerated]
		[Serializable]
		public class Class1406
		{
			// Token: 0x060128D7 RID: 75991 RVA: 0x00241D03 File Offset: 0x0023FF03
			public void method_0(Vector3 value)
			{
			}

			// Token: 0x060128D8 RID: 75992 RVA: 0x00241D05 File Offset: 0x0023FF05
			public void method_1(Quaternion value)
			{
			}

			// Token: 0x060128D9 RID: 75993 RVA: 0x00241D07 File Offset: 0x0023FF07
			public void method_2(Vector3 pos, Quaternion rot)
			{
			}

			// Token: 0x060128DA RID: 75994 RVA: 0x00241D09 File Offset: 0x0023FF09
			public void method_3(Vector3 value)
			{
			}

			// Token: 0x060128DB RID: 75995 RVA: 0x00241D0B File Offset: 0x0023FF0B
			public void method_4(Quaternion value)
			{
			}

			// Token: 0x060128DC RID: 75996 RVA: 0x00241D0D File Offset: 0x0023FF0D
			public void method_5(Vector3 v1, Vector3 v2)
			{
			}

			// Token: 0x0400EFE3 RID: 61411
			public static readonly PlayerSpiritBones.Class1406 class1406_0 = new PlayerSpiritBones.Class1406();

			// Token: 0x0400EFE4 RID: 61412
			public static Action<Vector3> action_0;

			// Token: 0x0400EFE5 RID: 61413
			public static Action<Quaternion> action_1;

			// Token: 0x0400EFE6 RID: 61414
			public static Action<Vector3, Quaternion> action_2;

			// Token: 0x0400EFE7 RID: 61415
			public static Action<Vector3> action_3;

			// Token: 0x0400EFE8 RID: 61416
			public static Action<Quaternion> action_4;

			// Token: 0x0400EFE9 RID: 61417
			public static Action<Vector3, Vector3> action_5;
		}

		// Token: 0x02002A2F RID: 10799
		[CompilerGenerated]
		public class Class1407
		{
			// Token: 0x060128DE RID: 75998 RVA: 0x00241D17 File Offset: 0x0023FF17
			public Vector3 method_0()
			{
				return this.playerSpiritBones_0.method_1(this.boneType);
			}

			// Token: 0x060128DF RID: 75999 RVA: 0x00241D2A File Offset: 0x0023FF2A
			public Quaternion method_1()
			{
				return this.playerSpiritBones_0.method_2(this.boneType);
			}

			// Token: 0x060128E0 RID: 76000 RVA: 0x00241D3D File Offset: 0x0023FF3D
			public Vector3 method_2()
			{
				return this.playerSpiritBones_0.method_1(this.boneType);
			}

			// Token: 0x060128E1 RID: 76001 RVA: 0x00241D50 File Offset: 0x0023FF50
			public Quaternion method_3()
			{
				return this.playerSpiritBones_0.transform.rotation;
			}

			// Token: 0x060128E2 RID: 76002 RVA: 0x00241D62 File Offset: 0x0023FF62
			public Vector3 method_4()
			{
				return this.playerSpiritBones_0.transform.forward;
			}

			// Token: 0x060128E3 RID: 76003 RVA: 0x00241D74 File Offset: 0x0023FF74
			public Vector3 method_5()
			{
				return this.playerSpiritBones_0.transform.up;
			}

			// Token: 0x060128E4 RID: 76004 RVA: 0x00241D86 File Offset: 0x0023FF86
			public Vector3 method_6()
			{
				return this.playerSpiritBones_0.transform.right;
			}

			// Token: 0x060128E5 RID: 76005 RVA: 0x00241D98 File Offset: 0x0023FF98
			public Vector3 method_7()
			{
				return this.playerSpiritBones_0.transform.eulerAngles;
			}

			// Token: 0x060128E6 RID: 76006 RVA: 0x00241DAA File Offset: 0x0023FFAA
			public Vector3 method_8(Vector3 value)
			{
				return this.playerSpiritBones_0.transform.TransformPoint(value);
			}

			// Token: 0x060128E7 RID: 76007 RVA: 0x00241DBD File Offset: 0x0023FFBD
			public Vector3 method_9(Vector3 value)
			{
				return this.playerSpiritBones_0.transform.InverseTransformPoint(value);
			}

			// Token: 0x060128E8 RID: 76008 RVA: 0x00241DD0 File Offset: 0x0023FFD0
			public Vector3 method_10(Vector3 value)
			{
				return this.playerSpiritBones_0.transform.TransformVector(value);
			}

			// Token: 0x060128E9 RID: 76009 RVA: 0x00241DE3 File Offset: 0x0023FFE3
			public Vector3 method_11(Vector3 value)
			{
				return this.playerSpiritBones_0.transform.InverseTransformVector(value);
			}

			// Token: 0x0400EFEA RID: 61418
			public PlayerSpiritBones playerSpiritBones_0;

			// Token: 0x0400EFEB RID: 61419
			public PlayerBoneType boneType;
		}
	}
}
