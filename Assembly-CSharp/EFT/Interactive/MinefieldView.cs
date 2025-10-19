using System;
using Comfort.Common;
using Systems.Effects;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D1D RID: 7453
	public class MinefieldView : MonoBehaviour
	{
		// Token: 0x0600E44A RID: 58442 RVA: 0x0020FC8E File Offset: 0x0020DE8E
		public void Awake()
		{
			this._minefield.PlayerShotEvent += this.method_0;
		}

		// Token: 0x0600E44B RID: 58443 RVA: 0x0020FCA7 File Offset: 0x0020DEA7
		public void OnDestroy()
		{
			this._minefield.PlayerShotEvent -= this.method_0;
		}

		// Token: 0x0600E44C RID: 58444 RVA: 0x005A3ED4 File Offset: 0x005A20D4
		public void method_0(IPlayerOwner player, BorderZone zone, float arg3, bool willHit)
		{
			BifacialTransform transform = player.iPlayer.Transform;
			Vector3 vector = (transform != null) ? transform.TransformPoint(this._explosionLocalPosition) : player.iPlayer.Position;
			RaycastHit raycastHit;
			if (this._raycastToTheGround && Physics.Raycast(vector + Vector3.up, Vector3.down, out raycastHit, 3f, this._raycastMask))
			{
				vector = raycastHit.point;
			}
			Singleton<Effects>.Instance.EmitGrenade(this._effectName, vector, Vector3.up, 1f);
			foreach (IPlayer player2 in zone.GetAllPlayersInArea)
			{
				if (player2.IsYourPlayer)
				{
					Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player2.ProfileId);
					base.StartCoroutine(alivePlayerByProfileID.ProceduralWeaponAnimation.ForceReact.GrenadeShake_CO(1f - Vector3.Distance(vector, player2.Position) / this._cameraShakeRange));
				}
				else
				{
					BodyPartCollider bodyPartCollider = player.iPlayer.PlayerBones.BodyPartCollidersDictionary[EBodyPartColliderType.RibcageLow];
					Transform transform2 = bodyPartCollider.transform;
					Vector3 normalized = (transform2.position - vector).normalized;
					Vector3 point = bodyPartCollider.Collider.ClosestPoint(transform2.position + normalized);
					player.HitReaction.Hit(bodyPartCollider.BodyPartColliderType, bodyPartCollider.BodyPartType, normalized, point, false);
				}
			}
		}

		// Token: 0x0400AC65 RID: 44133
		private const float float_0 = 3f;

		// Token: 0x0400AC66 RID: 44134
		[SerializeField]
		private Minefield _minefield;

		// Token: 0x0400AC67 RID: 44135
		[SerializeField]
		private string _effectName;

		// Token: 0x0400AC68 RID: 44136
		[SerializeField]
		private float _cameraShakeRange = 30f;

		// Token: 0x0400AC69 RID: 44137
		[SerializeField]
		private Vector3 _explosionLocalPosition;

		// Token: 0x0400AC6A RID: 44138
		[SerializeField]
		private bool _raycastToTheGround;

		// Token: 0x0400AC6B RID: 44139
		[SerializeField]
		private LayerMask _raycastMask;
	}
}
