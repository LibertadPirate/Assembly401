using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using UnityEngine;

namespace Systems.Effects
{
	// Token: 0x02000995 RID: 2453
	public class EffectsCommutator : MonoBehaviour
	{
		// Token: 0x0600506C RID: 20588 RVA: 0x001AD820 File Offset: 0x001ABA20
		public void PlayerMeshesHit(List<BodyRendererDataStruct> renderers, Vector3 point, Vector3 direction)
		{
			Singleton<Effects>.Instance.PlayerMeshesHit(renderers, point, direction);
		}

		// Token: 0x0600506D RID: 20589 RVA: 0x003C8838 File Offset: 0x003C6A38
		public void PlayHitEffect(EftBulletClass info, ShotInfoClass playerHitInfo)
		{
			if (this.IsHitPointAlreadyProcessed(info.HitPoint))
			{
				return;
			}
			this.list_0.Add(info.HitPoint);
			float num = (info.FragmentIndex > 0) ? (0.5f / (float)info.FragmentIndex) : 1f;
			if (info.HittedBallisticCollider == null)
			{
				return;
			}
			Vector3 position = info.HitPoint + info.HitNormal * EFTHardSettings.Instance.DECAL_SHIFT;
			float num2 = Mathf.InverseLerp(64f, 256f, info.VelocitySqrMagnitude);
			MaterialType material = info.HittedBallisticCollider.TypeOfMaterial;
			EPointOfView pov = EPointOfView.ThirdPerson;
			if (playerHitInfo != null)
			{
				material = playerHitInfo.Material;
				pov = playerHitInfo.PoV;
				if (playerHitInfo.Penetrated)
				{
					EffectsCommutator.CheckEnvironmentHitAfterBodyHit(info);
				}
				else if (playerHitInfo.Silent)
				{
					num2 = 0f;
				}
			}
			else if (info.BulletState == EftBulletClass.EBulletState.RicochetHit)
			{
				Singleton<BetterAudio>.Instance.PlayAtPoint(position, Singleton<Effects>.Instance.AdditionalSoundEffects[0], CameraClass.Instance.Distance(position), 1f, -1f, EnvironmentType.Outdoor, EOcclusionTest.OneShotPropagation, true, false);
			}
			bool isHitPointVisible;
			if (!(isHitPointVisible = (info.FragmentIndex == 0 && info.Player != null && info.Player.iPlayer.IsYourPlayer)))
			{
				Vector3 vector = CameraClass.Instance.Camera.WorldToViewportPoint(info.HitPoint);
				isHitPointVisible = (vector.z > 0f && (vector.x > -0.01f && vector.x < 1.01f && vector.y > -0.01f) && vector.y < 1.01f);
			}
			Singleton<Effects>.Instance.Emit(material, info.HittedBallisticCollider, position, info.HitNormal, info.IsForwardHit ? (num * num2) : 0f, false, isHitPointVisible, pov);
		}

		// Token: 0x0600506E RID: 20590 RVA: 0x003C8A00 File Offset: 0x003C6C00
		public bool IsHitPointAlreadyProcessed(Vector3 hitPoint)
		{
			for (int i = 0; i < this.list_0.Count; i++)
			{
				Vector3 vector = this.list_0[i];
				if (Mathf.Abs(hitPoint.x - vector.x) < 0.025f && Mathf.Abs(hitPoint.y - vector.y) < 0.025f && Mathf.Abs(hitPoint.z - vector.z) < 0.025f)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600506F RID: 20591 RVA: 0x001AD82F File Offset: 0x001ABA2F
		public void Update()
		{
			this.UpdatePlayersBleedings();
		}

		// Token: 0x06005070 RID: 20592 RVA: 0x001AD837 File Offset: 0x001ABA37
		public void LateUpdate()
		{
			this.list_0.Clear();
		}

		// Token: 0x06005071 RID: 20593 RVA: 0x003C8A80 File Offset: 0x003C6C80
		public static void CheckEnvironmentHitAfterBodyHit(EftBulletClass fragment)
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(fragment.HitPoint, fragment.Direction, out raycastHit, EFTHardSettings.Instance.DRAW_BLOOD_ON_WALLS_MAX_DISTANCE, EFTHardSettings.Instance.ENVIRONMENT_HIT_MASK))
			{
				BallisticCollider component = raycastHit.collider.gameObject.GetComponent<BallisticCollider>();
				if (component != null && !(component is BodyPartCollider))
				{
					Singleton<Effects>.Instance.EmitBloodOnEnvironment(raycastHit.point, raycastHit.normal);
				}
			}
		}

		// Token: 0x06005072 RID: 20594 RVA: 0x003C8AF8 File Offset: 0x003C6CF8
		public void PlayKnifeHitEffect(DamageInfoStruct info)
		{
			if (info.HittedBallisticCollider == null)
			{
				return;
			}
			float volume = 1f;
			Vector3 position = info.HitPoint + info.HitNormal * EFTHardSettings.Instance.DECAL_SHIFT;
			KnifeItemClass knifeItemClass = info.Weapon as KnifeItemClass;
			if (knifeItemClass != null && knifeItemClass.KnifeComponent.Template.DisplayOnModel)
			{
				volume = 0f;
				int num = 4;
				if (info.HittedBallisticCollider.TypeOfMaterial == MaterialType.Body || info.HittedBallisticCollider.TypeOfMaterial == MaterialType.BodyArmor)
				{
					num = 3;
				}
				Singleton<BetterAudio>.Instance.PlayAtPoint(position, Singleton<Effects>.Instance.AdditionalSoundEffects[num], CameraClass.Instance.Distance(position), 1f, -1f, EnvironmentType.Outdoor, EOcclusionTest.OneShotPropagation, true, false);
			}
			Singleton<Effects>.Instance.Emit(info.HittedBallisticCollider.TypeOfMaterial, info.HittedBallisticCollider, position, info.HitNormal, volume, true, true, EPointOfView.ThirdPerson);
		}

		// Token: 0x06005073 RID: 20595 RVA: 0x003C8BDC File Offset: 0x003C6DDC
		public void PlayKnifeHitEffect(BallisticCollider collider, Vector3 hitPoint, Vector3 hitNormal, KnifeItemClass knife)
		{
			if (collider == null)
			{
				return;
			}
			float volume = 1f;
			Vector3 position = hitPoint + hitNormal * EFTHardSettings.Instance.DECAL_SHIFT;
			if (knife != null && knife.KnifeComponent.Template.DisplayOnModel)
			{
				volume = 0f;
				int num = 4;
				if (collider.TypeOfMaterial == MaterialType.Body || collider.TypeOfMaterial == MaterialType.BodyArmor)
				{
					num = 3;
				}
				Singleton<BetterAudio>.Instance.PlayAtPoint(position, Singleton<Effects>.Instance.AdditionalSoundEffects[num], CameraClass.Instance.Distance(position), 1f, -1f, EnvironmentType.Outdoor, EOcclusionTest.OneShotPropagation, true, false);
			}
			Singleton<Effects>.Instance.Emit(collider.TypeOfMaterial, collider, position, hitNormal, volume, true, true, EPointOfView.ThirdPerson);
		}

		// Token: 0x06005074 RID: 20596 RVA: 0x003C8C8C File Offset: 0x003C6E8C
		public void StartBleedingForPlayer(IPlayer player)
		{
			bool flag = false;
			foreach (KeyValuePair<IPlayer, float> keyValuePair in this.list_1)
			{
				if (flag = (keyValuePair.Key == player))
				{
					break;
				}
			}
			if (!flag)
			{
				this.list_1.Add(new KeyValuePair<IPlayer, float>(player, 0f));
			}
		}

		// Token: 0x06005075 RID: 20597 RVA: 0x003C8D04 File Offset: 0x003C6F04
		public void StopBleedingForPlayer(IPlayer player)
		{
			int num = -1;
			for (int i = 0; i < this.list_1.Count; i++)
			{
				if (this.list_1[i].Key == player)
				{
					num = i;
					IL_35:
					if (num >= 0)
					{
						this.list_1.RemoveAt(num);
					}
					return;
				}
			}
			goto IL_35;
		}

		// Token: 0x06005076 RID: 20598 RVA: 0x003C8D58 File Offset: 0x003C6F58
		public void UpdatePlayersBleedings()
		{
			float time = Time.time;
			for (int i = 0; i < this.list_1.Count; i++)
			{
				KeyValuePair<IPlayer, float> keyValuePair = this.list_1[i];
				float value = keyValuePair.Value;
				RaycastHit raycastHit;
				if (time > value && Physics.Raycast(keyValuePair.Key.Position, Vector3.down, out raycastHit, EFTHardSettings.Instance.DRAW_BLEEDING_MAX_DISTANCE, EFTHardSettings.Instance.ENVIRONMENT_HIT_MASK))
				{
					Singleton<Effects>.Instance.EmitBleeding(raycastHit.point, raycastHit.normal);
					float value2 = time + UnityEngine.Random.Range(this._minMaxBleedingSpawnDelta.x, this._minMaxBleedingSpawnDelta.y);
					this.list_1[i] = new KeyValuePair<IPlayer, float>(keyValuePair.Key, value2);
				}
			}
		}

		// Token: 0x04004708 RID: 18184
		[SerializeField]
		private Vector2 _minMaxBleedingSpawnDelta = new Vector2(1f, 3f);

		// Token: 0x04004709 RID: 18185
		private Effects.Effect[] effect_0;

		// Token: 0x0400470A RID: 18186
		private List<Vector3> list_0 = new List<Vector3>(16);

		// Token: 0x0400470B RID: 18187
		private readonly List<KeyValuePair<IPlayer, float>> list_1 = new List<KeyValuePair<IPlayer, float>>(3);

		// Token: 0x0400470C RID: 18188
		private const int int_0 = 3;

		// Token: 0x0400470D RID: 18189
		private const int int_1 = 4;
	}
}
