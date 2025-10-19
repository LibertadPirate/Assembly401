using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.EnvironmentEffect
{
	// Token: 0x02001C0F RID: 7183
	public class EnvironmentManager : EnvironmentManagerBase
	{
		// Token: 0x17002567 RID: 9575
		// (get) Token: 0x0600D9CE RID: 55758 RVA: 0x00208419 File Offset: 0x00206619
		// (set) Token: 0x0600D9CF RID: 55759 RVA: 0x00208421 File Offset: 0x00206621
		public EnvironmentType Environment { get; set; }

		// Token: 0x17002568 RID: 9576
		// (get) Token: 0x0600D9D0 RID: 55760 RVA: 0x0020842A File Offset: 0x0020662A
		// (set) Token: 0x0600D9D1 RID: 55761 RVA: 0x00208432 File Offset: 0x00206632
		public bool InBunker { get; set; }

		// Token: 0x17002569 RID: 9577
		// (get) Token: 0x0600D9D2 RID: 55762 RVA: 0x0020843B File Offset: 0x0020663B
		// (set) Token: 0x0600D9D3 RID: 55763 RVA: 0x00208443 File Offset: 0x00206643
		public float PrismExposureSpeed { get; set; }

		// Token: 0x1700256A RID: 9578
		// (get) Token: 0x0600D9D4 RID: 55764 RVA: 0x0020844C File Offset: 0x0020664C
		// (set) Token: 0x0600D9D5 RID: 55765 RVA: 0x00208454 File Offset: 0x00206654
		public float PrismExposureOffset { get; set; }

		// Token: 0x14000394 RID: 916
		// (add) Token: 0x0600D9D6 RID: 55766 RVA: 0x0057E4A8 File Offset: 0x0057C6A8
		// (remove) Token: 0x0600D9D7 RID: 55767 RVA: 0x0057E4E0 File Offset: 0x0057C6E0
		public event Action<string, EnvironmentType> OnPlayerEnvironmentChanged
		{
			[CompilerGenerated]
			add
			{
				Action<string, EnvironmentType> action = this.action_0;
				Action<string, EnvironmentType> action2;
				do
				{
					action2 = action;
					Action<string, EnvironmentType> value2 = (Action<string, EnvironmentType>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<string, EnvironmentType>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string, EnvironmentType> action = this.action_0;
				Action<string, EnvironmentType> action2;
				do
				{
					action2 = action;
					Action<string, EnvironmentType> value2 = (Action<string, EnvironmentType>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<string, EnvironmentType>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1700256B RID: 9579
		// (get) Token: 0x0600D9D8 RID: 55768 RVA: 0x0020845D File Offset: 0x0020665D
		public new static EnvironmentManager Instance
		{
			get
			{
				return EnvironmentManagerBase._instance as EnvironmentManager;
			}
		}

		// Token: 0x1700256C RID: 9580
		// (get) Token: 0x0600D9D9 RID: 55769 RVA: 0x0057E518 File Offset: 0x0057C718
		public float Single_0
		{
			get
			{
				float b = 30f;
				if (Singleton<SharedGameSettingsClass>.Instantiated)
				{
					b = Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.ShadowDistance;
				}
				return Mathf.Max(this.ShadowMinDistance, b);
			}
		}

		// Token: 0x1700256D RID: 9581
		// (get) Token: 0x0600D9DA RID: 55770 RVA: 0x0057E558 File Offset: 0x0057C758
		public bool Boolean_0
		{
			get
			{
				if (this.thermalVision_0 == null)
				{
					if (CameraClass.Instance == null)
					{
						return false;
					}
					this.thermalVision_0 = CameraClass.Instance.ThermalVision;
					if (this.thermalVision_0 == null)
					{
						return false;
					}
				}
				return this.thermalVision_0.On;
			}
		}

		// Token: 0x0600D9DB RID: 55771 RVA: 0x0057E5A8 File Offset: 0x0057C7A8
		public override void Init()
		{
			if (EnvironmentManagerBase._instance != null)
			{
				base.gameObject.SetActive(false);
				return;
			}
			if (Singleton<BetterAudio>.Instantiated)
			{
				Singleton<BetterAudio>.Instance.TransitToEnvironment(this.Environment);
			}
			this.float_4 = this.OutdoorFadeTime;
			this.float_2 = this.OutdoorExposureSpeed;
			this.float_3 = this.OutdoorExposureOffset;
			QualitySettings.shadowDistance = this.Single_0;
			base.Init();
		}

		// Token: 0x0600D9DC RID: 55772 RVA: 0x0057E61C File Offset: 0x0057C81C
		public EnvironmentType GetPlayerCurrentEnvironmentType(string profileID)
		{
			EnvironmentType result;
			if (this.dictionary_0.TryGetValue(profileID, out result))
			{
				return result;
			}
			return EnvironmentType.Outdoor;
		}

		// Token: 0x0600D9DD RID: 55773 RVA: 0x00208469 File Offset: 0x00206669
		public EnvironmentType GetEnvironmentByPos(Vector3 pos)
		{
			if (!(this.TryFindTriggerByPos(pos) == null))
			{
				return EnvironmentType.Indoor;
			}
			return EnvironmentType.Outdoor;
		}

		// Token: 0x0600D9DE RID: 55774 RVA: 0x0057E63C File Offset: 0x0057C83C
		public void UpdateEnvironmentForPlayer(IPlayer player)
		{
			IndoorTrigger trigger = this.TryFindTriggerByPos(player.Transform.position);
			this.SetTriggerForPlayer(player, trigger);
		}

		// Token: 0x0600D9DF RID: 55775 RVA: 0x0057E664 File Offset: 0x0057C864
		public override void SetTriggerForPlayer(IPlayer player, IndoorTrigger trigger)
		{
			EnvironmentType environmentType = (trigger == null) ? EnvironmentType.Outdoor : EnvironmentType.Indoor;
			environmentType = ((player.BtrState == EPlayerBtrState.GoIn || player.BtrState == EPlayerBtrState.Inside) ? EnvironmentType.Indoor : environmentType);
			if ((player.IsYourPlayer ? this.Environment : this.GetPlayerCurrentEnvironmentType(player.ProfileId)) == environmentType && (trigger == null || !trigger.IsBunker))
			{
				return;
			}
			this.dictionary_0[player.ProfileId] = environmentType;
			Action<string, EnvironmentType> action = this.action_0;
			if (action != null)
			{
				action(player.ProfileId, environmentType);
			}
			IAIData aidata = player.AIData;
			if (aidata != null)
			{
				aidata.SetEnvironment(trigger);
			}
			if (!player.IsYourPlayer)
			{
				return;
			}
			this.Environment = environmentType;
			if (trigger == null)
			{
				this.float_4 = this.OutdoorFadeTime;
				this.float_2 = this.OutdoorExposureSpeed;
				this.float_3 = this.OutdoorExposureOffset;
				this.float_6 = 0f;
				this.float_5 = 0f;
				this.InBunker = false;
			}
			else
			{
				this.float_4 = trigger.FadeTime;
				this.float_2 = trigger.ExposureSpeed;
				this.float_3 = trigger.ExposureOffset;
				this.float_6 = 0f;
				this.float_5 = 0f;
				this.InBunker = trigger.IsBunker;
			}
			Singleton<BetterAudio>.Instance.TransitToEnvironment(this.Environment);
		}

		// Token: 0x0600D9E0 RID: 55776 RVA: 0x0020847D File Offset: 0x0020667D
		[CanBeNull]
		public IndoorTrigger TryFindTriggerByPos(Vector3 pos)
		{
			if (this._rootTriggerGroup == null)
			{
				return null;
			}
			return this._rootTriggerGroup.Check(pos);
		}

		// Token: 0x0600D9E1 RID: 55777 RVA: 0x0057E7B8 File Offset: 0x0057C9B8
		public void Update()
		{
			if (this.EnableLongShadowsCorrection)
			{
				QualitySettings.shadowDistance = this.method_2() * this.Single_0;
			}
			this.PrismExposureOffset = (this.Boolean_0 ? this.OutdoorExposureOffset : Mathf.SmoothDamp(this.PrismExposureOffset, this.float_3, ref this.float_5, this.float_4));
			this.PrismExposureSpeed = Mathf.SmoothDamp(this.PrismExposureSpeed, this.float_2, ref this.float_6, this.float_4);
		}

		// Token: 0x0600D9E2 RID: 55778 RVA: 0x0057E838 File Offset: 0x0057CA38
		public float method_2()
		{
			if (this.Environment == EnvironmentType.Indoor)
			{
				return 1f;
			}
			if (!GClass4.IsAvailable || !Singleton<SharedGameSettingsClass>.Instantiated)
			{
				return 1f;
			}
			float hour = GClass4.Instance.Cycle.Hour;
			if (hour > this.ShadowInterval1.x && hour < this.ShadowInterval1.y)
			{
				float t = (hour - this.ShadowInterval1.x) / (this.ShadowInterval1.y - this.ShadowInterval1.x);
				return Mathf.Lerp(1f / this.ShadowDecreaseFactor, 1f, t);
			}
			if (hour > this.ShadowInterval2.x && hour < this.ShadowInterval2.y)
			{
				float num = (hour - this.ShadowInterval2.x) / (this.ShadowInterval2.y - this.ShadowInterval2.x);
				return Mathf.Lerp(1f / this.ShadowDecreaseFactor, 1f, 1f - num);
			}
			return 1f;
		}

		// Token: 0x0600D9E3 RID: 55779 RVA: 0x0020849B File Offset: 0x0020669B
		public override void OnDestroy()
		{
			this.action_0 = null;
			QualitySettings.shadowDistance = this.Single_0;
			EnvironmentManagerBase._instance = null;
			base.OnDestroy();
		}

		// Token: 0x0400A69E RID: 42654
		[Header("Outdoor")]
		[SerializeField]
		private float OutdoorFadeTime = 0.25f;

		// Token: 0x0400A69F RID: 42655
		[SerializeField]
		private float OutdoorExposureSpeed = 2f;

		// Token: 0x0400A6A0 RID: 42656
		[SerializeField]
		private float OutdoorExposureOffset = 0.23f;

		// Token: 0x0400A6A1 RID: 42657
		[Header("Long Shadow Reduising")]
		public bool EnableLongShadowsCorrection = true;

		// Token: 0x0400A6A2 RID: 42658
		[GAttribute6(0f, 24f, -1f)]
		[SerializeField]
		private Vector2 ShadowInterval1 = new Vector2(5f, 10f);

		// Token: 0x0400A6A3 RID: 42659
		[GAttribute6(0f, 24f, -1f)]
		[SerializeField]
		private Vector2 ShadowInterval2 = new Vector2(17f, 23f);

		// Token: 0x0400A6A4 RID: 42660
		[SerializeField]
		private float ShadowDecreaseFactor = 3f;

		// Token: 0x0400A6A5 RID: 42661
		[SerializeField]
		private float ShadowMinDistance = 30f;

		// Token: 0x0400A6A6 RID: 42662
		[CompilerGenerated]
		private EnvironmentType environmentType_0;

		// Token: 0x0400A6A7 RID: 42663
		[CompilerGenerated]
		private bool bool_2;

		// Token: 0x0400A6A8 RID: 42664
		[CompilerGenerated]
		private float float_0;

		// Token: 0x0400A6A9 RID: 42665
		[CompilerGenerated]
		private float float_1;

		// Token: 0x0400A6AA RID: 42666
		[CompilerGenerated]
		private Action<string, EnvironmentType> action_0;

		// Token: 0x0400A6AB RID: 42667
		private float float_2;

		// Token: 0x0400A6AC RID: 42668
		private float float_3;

		// Token: 0x0400A6AD RID: 42669
		private Dictionary<string, EnvironmentType> dictionary_0 = new Dictionary<string, EnvironmentType>();

		// Token: 0x0400A6AE RID: 42670
		private float float_4 = 0.25f;

		// Token: 0x0400A6AF RID: 42671
		private float float_5;

		// Token: 0x0400A6B0 RID: 42672
		private float float_6;

		// Token: 0x0400A6B1 RID: 42673
		private ThermalVision thermalVision_0;

		// Token: 0x0400A6B2 RID: 42674
		private int int_0;
	}
}
