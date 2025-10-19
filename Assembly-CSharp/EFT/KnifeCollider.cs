using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT.Ballistics;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200110B RID: 4363
	public class KnifeCollider : MonoBehaviour
	{
		// Token: 0x060087B5 RID: 34741 RVA: 0x001D2573 File Offset: 0x001D0773
		public void Awake()
		{
			this.Collider.enabled = false;
		}

		// Token: 0x060087B6 RID: 34742 RVA: 0x001D2581 File Offset: 0x001D0781
		public void OnFire()
		{
		}

		// Token: 0x060087B7 RID: 34743 RVA: 0x001D2583 File Offset: 0x001D0783
		public void OnFireEnd()
		{
			this.hashSet_0.Clear();
			this.hashSet_1.Clear();
		}

		// Token: 0x060087B8 RID: 34744 RVA: 0x001D259B File Offset: 0x001D079B
		public void SetBotParameters(Vector3 colliderScaleMultiplier)
		{
			this.vector3_2 = colliderScaleMultiplier;
		}

		// Token: 0x060087B9 RID: 34745 RVA: 0x001D25A4 File Offset: 0x001D07A4
		public void ManualUpdate()
		{
			if (this.OnHit != null)
			{
				if (this.player_0 != null && this.player_0.IsAI)
				{
					this.method_2();
					return;
				}
				this.method_0();
			}
		}

		// Token: 0x060087BA RID: 34746 RVA: 0x00491618 File Offset: 0x0048F818
		public void method_0()
		{
			this.hits = new RaycastHit[2];
			Vector3 vector = this.GetPlayerOrientation();
			Vector3 size = this.Collider.size;
			Quaternion rotation = base.transform.rotation;
			Vector3 position = base.transform.position;
			Vector3 center = position + rotation * this.Collider.center - vector * size.y;
			Vector3 halfExtents = new Vector3(size.x / 2f, size.y / 4f, size.z / 2f);
			Vector3 direction = vector;
			Quaternion orientation = rotation;
			float maxDistance = (this.MaxDistance >= float.Epsilon) ? this.MaxDistance : (this.Collider.size.y * 2.5f);
			int i = this._hitMask;
			Physics.BoxCastNonAlloc(center, halfExtents, direction, this.hits, orientation, maxDistance, i, QueryTriggerInteraction.Collide);
			GClass1457.DrawBox(position + rotation * this.Collider.center - vector * this.Collider.size.y, size / 2f, rotation, Color.cyan);
			GClass1457.DrawBox(position + rotation * this.Collider.center - vector * this.Collider.size.y + vector * (size.y * 2f), size / 2f, rotation, Color.red);
			foreach (RaycastHit hit in this.hits)
			{
				if (!(hit.collider == null) && this.method_1(hit.collider))
				{
					this.OnHit(new Player.GStruct182(hit));
					return;
				}
			}
		}

		// Token: 0x060087BB RID: 34747 RVA: 0x004917F8 File Offset: 0x0048F9F8
		public bool method_1(Collider hitCollider)
		{
			BodyPartCollider[] bodyPartColliders = this.GetPlayerBones().BodyPartColliders;
			for (int i = 0; i < bodyPartColliders.Length; i++)
			{
				if (bodyPartColliders[i].gameObject == hitCollider.gameObject)
				{
					return false;
				}
			}
			ArmorPlateCollider[] armorPlateColliders = this.GetPlayerBones().ArmorPlateColliders;
			for (int i = 0; i < armorPlateColliders.Length; i++)
			{
				if (armorPlateColliders[i].gameObject == hitCollider.gameObject)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060087BC RID: 34748 RVA: 0x00491874 File Offset: 0x0048FA74
		public void method_2()
		{
			if (this.player_0.IsAI && this.OnHit != null)
			{
				Vector3 position = this.player_0.WeaponRoot.position;
				Vector3 lookDirection = this.player_0.LookDirection;
				Vector3 size = GClass842.GetColliderBoundsWithoutRotation(this.Collider).size;
				size.x *= this.vector3_2.x;
				size.z *= this.vector3_2.z;
				size.y += this._weaponRootExtension;
				this.method_3(position, lookDirection, size);
				return;
			}
		}

		// Token: 0x060087BD RID: 34749 RVA: 0x00491914 File Offset: 0x0048FB14
		public void method_3(Vector3 startPoint, Vector3 direction, Vector3 castSize)
		{
			castSize.y = this.method_7(startPoint, direction, castSize.y) * this.vector3_2.y;
			Vector3 vector = castSize * 0.5f;
			Vector3 center = startPoint + direction * vector.y;
			Quaternion orientation = Quaternion.LookRotation(direction) * Quaternion.AngleAxis(90f, Vector3.left);
			Physics.OverlapBoxNonAlloc(center, vector, this.collider_0, orientation, this._hitMask, QueryTriggerInteraction.Collide);
			Collider collider = null;
			foreach (Collider collider2 in this.collider_0)
			{
				BallisticCollider ballisticCollider;
				if (!(collider2 == null) && collider2.TryGetComponent<BallisticCollider>(out ballisticCollider) && !(ballisticCollider is ArmorPlateCollider) && !this.player_0.HasBodyPartCollider(collider2))
				{
					BodyPartCollider bodyPartCollider = ballisticCollider as BodyPartCollider;
					if (bodyPartCollider != null)
					{
						if ((this.isInfectedPlayer && bodyPartCollider.playerBridge.UsingSimplifiedSkeleton) || this.hashSet_1.Contains(bodyPartCollider.Player))
						{
							goto IL_E7;
						}
						this.hashSet_1.Add(bodyPartCollider.Player);
					}
					collider = collider2;
					IL_10C:
					if (collider == null)
					{
						return;
					}
					this.OnHit(new Player.GStruct182
					{
						collider = collider,
						point = collider.bounds.center,
						normal = Vector3.zero
					});
					return;
				}
				IL_E7:;
			}
			goto IL_10C;
		}

		// Token: 0x060087BE RID: 34750 RVA: 0x001D25D6 File Offset: 0x001D07D6
		public void method_4(PlayerSpirit victimSpirit)
		{
			if (!this.hashSet_0.Contains(victimSpirit._player))
			{
				this.hashSet_0.Add(victimSpirit._player);
			}
		}

		// Token: 0x060087BF RID: 34751 RVA: 0x00491A78 File Offset: 0x0048FC78
		public void method_5(Vector3 startPoint, Vector3 direction, Player victimPlayer, Vector3 castSize)
		{
			int num = this.method_8(startPoint, direction, LayerMasksDataAbstractClass.SpiritHitMaskSecondPass, this.collider_0, castSize);
			Collider collider = null;
			for (int i = 0; i < num; i++)
			{
				Collider collider2 = this.collider_0[i];
				BodyPartCollider component = collider2.GetComponent<BodyPartCollider>();
				if (component != null && component.playerBridge.iPlayer == victimPlayer)
				{
					collider = collider2;
					IL_59:
					if (collider != null)
					{
						this.OnHit(new Player.GStruct182
						{
							collider = collider,
							point = collider.bounds.center,
							normal = Vector3.zero
						});
					}
					return;
				}
			}
			goto IL_59;
		}

		// Token: 0x060087C0 RID: 34752 RVA: 0x00491B28 File Offset: 0x0048FD28
		public PlayerSpirit method_6(Vector3 startPoint, Vector3 direction, Vector3 castSize)
		{
			int num = this.method_8(startPoint, direction, LayerMasksDataAbstractClass.PlayerSpiritAuraLayerMask, this.collider_0, castSize);
			if (num > 0)
			{
				Collider collider = null;
				Collider collider2 = this.player_0.Spirit.PlayerSpiritAura.GetCollider();
				for (int i = 0; i < num; i++)
				{
					Collider collider3 = this.collider_0[i];
					if (collider3 != collider2)
					{
						Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(collider3);
						if (!(playerByCollider != null) || !this.isInfectedPlayer || !playerByCollider.UsedSimplifiedSkeleton)
						{
							collider = collider3;
							IL_87:
							if (!(collider != null))
							{
								goto IL_CE;
							}
							Player playerByCollider2 = Singleton<GameWorld>.Instance.GetPlayerByCollider(collider);
							if (!(playerByCollider2 == null) && !(playerByCollider2.Spirit == null) && playerByCollider2.Spirit.IsActive)
							{
								return playerByCollider2.Spirit;
							}
							return null;
						}
					}
				}
				goto IL_87;
			}
			IL_CE:
			return null;
		}

		// Token: 0x060087C1 RID: 34753 RVA: 0x00491C04 File Offset: 0x0048FE04
		public float method_7(Vector3 startPoint, Vector3 direction, float maxDistance)
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(new Ray(startPoint, direction), out raycastHit, maxDistance, LayerMasksDataAbstractClass.StaticObjectsHitMask, QueryTriggerInteraction.Ignore))
			{
				return raycastHit.distance;
			}
			return maxDistance;
		}

		// Token: 0x060087C2 RID: 34754 RVA: 0x00491C38 File Offset: 0x0048FE38
		public int method_8(Vector3 startPoint, Vector3 direction, int mask, Collider[] colliders, Vector3 castSize)
		{
			Vector3 vector = castSize * 0.5f;
			Vector3 center = startPoint + direction * vector.y;
			Quaternion orientation = Quaternion.LookRotation(direction) * Quaternion.AngleAxis(90f, Vector3.left);
			int result = Physics.OverlapBoxNonAlloc(center, vector, colliders, orientation, mask, QueryTriggerInteraction.Ignore);
			this.bool_0 = true;
			this.vector3_0 = center;
			this.vector3_1 = castSize;
			this.quaternion_0 = orientation;
			return result;
		}

		// Token: 0x060087C3 RID: 34755 RVA: 0x00491CAC File Offset: 0x0048FEAC
		public void OnDrawGizmos()
		{
			if (!this.bool_0)
			{
				return;
			}
			Gizmos.matrix = Matrix4x4.TRS(this.vector3_0, this.quaternion_0, Vector3.one);
			Gizmos.color = Color.red;
			Gizmos.DrawCube(Vector3.zero, this.vector3_1);
			this.bool_0 = false;
		}

		// Token: 0x04007122 RID: 28962
		public BoxCollider Collider;

		// Token: 0x04007123 RID: 28963
		public Vector3 CastDirection;

		// Token: 0x04007124 RID: 28964
		public RaycastHit[] hits = new RaycastHit[2];

		// Token: 0x04007125 RID: 28965
		public Action<Player.GStruct182> OnHit;

		// Token: 0x04007126 RID: 28966
		public float MaxDistance = 1f;

		// Token: 0x04007127 RID: 28967
		internal Player.BaseKnifeController baseKnifeController_0;

		// Token: 0x04007128 RID: 28968
		internal Player player_0;

		// Token: 0x04007129 RID: 28969
		public int _hitMask;

		// Token: 0x0400712A RID: 28970
		public int _spiritMask;

		// Token: 0x0400712B RID: 28971
		private Collider[] collider_0 = new Collider[16];

		// Token: 0x0400712C RID: 28972
		private bool bool_0;

		// Token: 0x0400712D RID: 28973
		private Vector3 vector3_0;

		// Token: 0x0400712E RID: 28974
		private Vector3 vector3_1;

		// Token: 0x0400712F RID: 28975
		private Quaternion quaternion_0;

		// Token: 0x04007130 RID: 28976
		private HashSet<Player> hashSet_0 = new HashSet<Player>();

		// Token: 0x04007131 RID: 28977
		private Vector3 vector3_2 = Vector3.one;

		// Token: 0x04007132 RID: 28978
		public Func<Vector3> GetPlayerOrientation;

		// Token: 0x04007133 RID: 28979
		public Func<PlayerBones> GetPlayerBones;

		// Token: 0x04007134 RID: 28980
		public bool isInfectedPlayer;

		// Token: 0x04007135 RID: 28981
		private HashSet<IPlayer> hashSet_1 = new HashSet<IPlayer>();

		// Token: 0x04007136 RID: 28982
		[Header("Server setting")]
		[SerializeField]
		private float _weaponRootExtension = 0.7f;
	}
}
