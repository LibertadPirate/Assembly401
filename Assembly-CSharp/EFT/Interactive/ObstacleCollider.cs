using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CBB RID: 7355
	public class ObstacleCollider : MonoBehaviour, IPhysicsTrigger
	{
		// Token: 0x170026BA RID: 9914
		// (get) Token: 0x0600E0C8 RID: 57544 RVA: 0x0020D8AC File Offset: 0x0020BAAC
		public string Description
		{
			get
			{
				return "ObstacleCollider";
			}
		}

		// Token: 0x170026BB RID: 9915
		// (get) Token: 0x0600E0C9 RID: 57545 RVA: 0x0020D8B3 File Offset: 0x0020BAB3
		public bool HasSwampSpeedLimit
		{
			get
			{
				return this._hasSwampSpeedLimit;
			}
		}

		// Token: 0x170026BC RID: 9916
		// (get) Token: 0x0600E0CA RID: 57546 RVA: 0x00598140 File Offset: 0x00596340
		public EPhysicalCondition ConditionsMask
		{
			get
			{
				EPhysicalCondition ephysicalCondition = EPhysicalCondition.None;
				if (this._disablesProne)
				{
					ephysicalCondition |= EPhysicalCondition.ProneDisabled;
				}
				if (this._disablesProneMove)
				{
					ephysicalCondition |= EPhysicalCondition.ProneMovementDisabled;
				}
				if (this._disablesJump)
				{
					ephysicalCondition |= EPhysicalCondition.JumpDisabled;
				}
				if (this._disablesSprint)
				{
					ephysicalCondition |= EPhysicalCondition.SprintDisabled;
				}
				return ephysicalCondition;
			}
		}

		// Token: 0x0600E0CB RID: 57547 RVA: 0x0059818C File Offset: 0x0059638C
		public void OnTriggerEnter(Collider col)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider == null)
			{
				return;
			}
			if (this._botPolitic == ObstacleCollider.EBotPolitic.Ignore && playerByCollider.IsAI)
			{
				return;
			}
			playerByCollider.MovementContext.OnEnterObstacle(this);
		}

		// Token: 0x0600E0CC RID: 57548 RVA: 0x005981D0 File Offset: 0x005963D0
		public void OnTriggerExit(Collider col)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider == null)
			{
				return;
			}
			if (this._botPolitic == ObstacleCollider.EBotPolitic.Ignore && playerByCollider.IsAI)
			{
				return;
			}
			playerByCollider.MovementContext.OnExitObstacle(this);
		}

		// Token: 0x0600E0CD RID: 57549 RVA: 0x00598214 File Offset: 0x00596414
		public void BreakInToPieces()
		{
			ObstacleCollider.Class2662 @class = new ObstacleCollider.Class2662();
			@class.parentCollider = base.gameObject.GetComponentInParent<Collider>();
			float num = @class.parentCollider.bounds.min.x;
			float num2 = @class.parentCollider.bounds.min.z;
			while (num < @class.parentCollider.bounds.max.x)
			{
				while (num2 < @class.parentCollider.bounds.max.z)
				{
					RaycastHit[] array = Physics.RaycastAll(new Ray(new Vector3(num, 100f, num2), Vector3.down), 300f);
					if (array.Length != 0 && array.Any(new Func<RaycastHit, bool>(@class.method_0)))
					{
						BoxCollider boxCollider = base.gameObject.AddComponent<BoxCollider>();
						boxCollider.isTrigger = true;
						boxCollider.center = base.transform.InverseTransformPoint(num, 0f, num2);
						boxCollider.size = Vector3.one;
					}
					num2 += 1f;
				}
				num += 1f;
				num2 = @class.parentCollider.bounds.min.z;
			}
		}

		// Token: 0x170026BD RID: 9917
		// (get) Token: 0x0600E0CF RID: 57551 RVA: 0x0020D8E6 File Offset: 0x0020BAE6
		// (set) Token: 0x0600E0D0 RID: 57552 RVA: 0x0020D8EE File Offset: 0x0020BAEE
		public bool enabled
		{
			get
			{
				return base.enabled;
			}
			set
			{
				base.enabled = value;
			}
		}

		// Token: 0x0400A9CC RID: 43468
		[Tooltip("Запрещено ложиться")]
		[SerializeField]
		private bool _disablesProne = true;

		// Token: 0x0400A9CD RID: 43469
		[Tooltip("Запрещено ползать")]
		[SerializeField]
		private bool _disablesProneMove = true;

		// Token: 0x0400A9CE RID: 43470
		[Tooltip("Запрещено прыгать")]
		[SerializeField]
		private bool _disablesJump = true;

		// Token: 0x0400A9CF RID: 43471
		[Tooltip("Запрещено спринтовать")]
		[SerializeField]
		private bool _disablesSprint = true;

		// Token: 0x0400A9D0 RID: 43472
		[Tooltip("Ограничение скорости (болото)")]
		[SerializeField]
		private bool _hasSwampSpeedLimit = true;

		// Token: 0x0400A9D1 RID: 43473
		[Tooltip("Работает ли на ботов")]
		[SerializeField]
		private ObstacleCollider.EBotPolitic _botPolitic;

		// Token: 0x0200333D RID: 13117
		public enum EBotPolitic
		{
			// Token: 0x040111F8 RID: 70136
			Default,
			// Token: 0x040111F9 RID: 70137
			Ignore
		}

		// Token: 0x0200333E RID: 13118
		[CompilerGenerated]
		public class Class2662
		{
			// Token: 0x06014770 RID: 83824 RVA: 0x00256539 File Offset: 0x00254739
			public bool method_0(RaycastHit c)
			{
				return c.collider == this.parentCollider;
			}

			// Token: 0x040111FA RID: 70138
			public Collider parentCollider;
		}
	}
}
