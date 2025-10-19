using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.NetworkPackets;
using UnityEngine;

namespace EFT.Ballistics
{
	// Token: 0x02001D39 RID: 7481
	public class BallisticCollider : BaseBallistic
	{
		// Token: 0x140003B7 RID: 951
		// (add) Token: 0x0600E4EE RID: 58606 RVA: 0x005A6D34 File Offset: 0x005A4F34
		// (remove) Token: 0x0600E4EF RID: 58607 RVA: 0x005A6D6C File Offset: 0x005A4F6C
		public event Action<DamageInfoStruct> OnHitAction
		{
			[CompilerGenerated]
			add
			{
				Action<DamageInfoStruct> action = this.action_0;
				Action<DamageInfoStruct> action2;
				do
				{
					action2 = action;
					Action<DamageInfoStruct> value2 = (Action<DamageInfoStruct>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<DamageInfoStruct>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<DamageInfoStruct> action = this.action_0;
				Action<DamageInfoStruct> action2;
				do
				{
					action2 = action;
					Action<DamageInfoStruct> value2 = (Action<DamageInfoStruct>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<DamageInfoStruct>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600E4F0 RID: 58608 RVA: 0x002103EF File Offset: 0x0020E5EF
		public virtual void Awake()
		{
			base.Associate(this.TypeOfMaterial);
		}

		// Token: 0x0600E4F1 RID: 58609 RVA: 0x002103FD File Offset: 0x0020E5FD
		public override BallisticCollider Get(Vector3 pos)
		{
			return this;
		}

		// Token: 0x17002784 RID: 10116
		// (get) Token: 0x0600E4F2 RID: 58610 RVA: 0x00210400 File Offset: 0x0020E600
		// (set) Token: 0x0600E4F3 RID: 58611 RVA: 0x00210408 File Offset: 0x0020E608
		public MaterialType TypeOfMaterial
		{
			get
			{
				return this._typeOfMaterial;
			}
			set
			{
				this._typeOfMaterial = value;
			}
		}

		// Token: 0x0600E4F4 RID: 58612 RVA: 0x00210411 File Offset: 0x0020E611
		public virtual ShotInfoClass ApplyHit(DamageInfoStruct damageInfo, ShotIdStruct shotID)
		{
			Action<DamageInfoStruct> action = this.action_0;
			if (action != null)
			{
				action(damageInfo);
			}
			return null;
		}

		// Token: 0x0600E4F5 RID: 58613 RVA: 0x005A6DA4 File Offset: 0x005A4FA4
		public bool IsUnsetup()
		{
			return Mathf.Approximately(this.PenetrationLevel, 0f) && Mathf.Approximately(this.PenetrationChance, 0f) && Mathf.Approximately(this.RicochetChance, 0f) && Mathf.Approximately(this.FragmentationChance, 0f) && Mathf.Approximately(this.TrajectoryDeviationChance, 0f) && Mathf.Approximately(this.TrajectoryDeviation, 0f);
		}

		// Token: 0x0600E4F6 RID: 58614 RVA: 0x005A6E20 File Offset: 0x005A5020
		public virtual bool Deflects(float _hitCosDirectionToNormal, EftBulletClass shot, Vector3 hitPoint, Vector3 shotNormal, Vector3 shotDirection)
		{
			float num = Vector3.Angle(-shotDirection, shotNormal);
			return this.RicochetChance >= float.Epsilon && num > 42.5f && num < 80f && shot.RicochetChance > 0f && (this.RicochetChance + shot.RicochetChance) * (1f - Mathf.Abs(_hitCosDirectionToNormal)) > shot.Randoms.GetRandomFloat(shot.RandomSeed);
		}

		// Token: 0x0600E4F7 RID: 58615 RVA: 0x00210426 File Offset: 0x0020E626
		public virtual bool IsPenetrated(EftBulletClass shot, Vector3 hitPoint)
		{
			return this.PenetrationChance >= float.Epsilon && shot.PenetrationPower > this.PenetrationLevel && shot.PenetrationChance + this.PenetrationChance > shot.Randoms.GetRandomFloat(shot.RandomSeed);
		}

		// Token: 0x0600E4F8 RID: 58616 RVA: 0x005A6E98 File Offset: 0x005A5098
		public override void TakeSettingsFrom(BaseBallistic collider)
		{
			base.TakeSettingsFrom(collider);
			BallisticCollider ballisticCollider = collider as BallisticCollider;
			if (ballisticCollider != null)
			{
				this.TypeOfMaterial = ballisticCollider.TypeOfMaterial;
				this.PenetrationLevel = ballisticCollider.PenetrationLevel;
				this.PenetrationChance = ballisticCollider.PenetrationChance;
				this.RicochetChance = ballisticCollider.RicochetChance;
				this.FragmentationChance = ballisticCollider.FragmentationChance;
				this.TrajectoryDeviationChance = ballisticCollider.TrajectoryDeviationChance;
				this.TrajectoryDeviation = ballisticCollider.TrajectoryDeviation;
			}
		}

		// Token: 0x0600E4F9 RID: 58617 RVA: 0x00210465 File Offset: 0x0020E665
		public virtual void UnsubscribeHitAction()
		{
			this.action_0 = null;
		}

		// Token: 0x0600E4FA RID: 58618 RVA: 0x0021046E File Offset: 0x0020E66E
		public int FindPresetIndex()
		{
			return BallisticCollider.FindPresetIndex(this);
		}

		// Token: 0x0600E4FB RID: 58619 RVA: 0x005A6F0C File Offset: 0x005A510C
		public static int FindPresetIndex(BallisticCollider collider)
		{
			if (collider._presetId != -900)
			{
				return collider._presetId;
			}
			BallisticPreset[] colliderPresets = EFTHardSettings.Instance.ColliderPresets;
			for (int i = 0; i < colliderPresets.Length; i++)
			{
				if (colliderPresets[i].MaterialType == collider.TypeOfMaterial)
				{
					return i;
				}
			}
			return 0;
		}

		// Token: 0x0400ACD7 RID: 44247
		public const int OLD_PRESET_ID = -900;

		// Token: 0x0400ACD8 RID: 44248
		[SerializeField]
		[HideInInspector]
		private int _presetId = -900;

		// Token: 0x0400ACD9 RID: 44249
		public int NetId;

		// Token: 0x0400ACDA RID: 44250
		public EHitType HitType;

		// Token: 0x0400ACDB RID: 44251
		[SerializeField]
		private MaterialType _typeOfMaterial;

		// Token: 0x0400ACDC RID: 44252
		[CompilerGenerated]
		private Action<DamageInfoStruct> action_0;

		// Token: 0x0400ACDD RID: 44253
		public float PenetrationLevel;

		// Token: 0x0400ACDE RID: 44254
		[Range(0f, 1f)]
		public float PenetrationChance;

		// Token: 0x0400ACDF RID: 44255
		[Range(0f, 1f)]
		public float RicochetChance;

		// Token: 0x0400ACE0 RID: 44256
		[Range(0f, 1f)]
		public float FragmentationChance;

		// Token: 0x0400ACE1 RID: 44257
		[Range(0f, 1f)]
		public float TrajectoryDeviationChance;

		// Token: 0x0400ACE2 RID: 44258
		[Range(0f, 1f)]
		public float TrajectoryDeviation;
	}
}
