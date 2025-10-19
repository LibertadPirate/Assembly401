using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012CC RID: 4812
	[UsedImplicitly]
	public class NarratePlayer : LocalPlayer
	{
		// Token: 0x06009B1E RID: 39710 RVA: 0x004D08C0 File Offset: 0x004CEAC0
		public static Task<NarratePlayer> Create(GameWorld gameWorld, int playerId, Vector3 position, Quaternion rotation, string layerName, string prefix, EPointOfView pointOfView, Profile profile, bool aiControl, EUpdateQueue updateQueue, Player.EUpdateMode armsUpdateMode, Player.EUpdateMode bodyUpdateMode, CharacterControllerSpawner.Mode characterControllerMode, Func<float> getSensitivity, Func<float> getAimingSensitivity, IStatisticsManager statisticsManager, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, AbstractPrestigeControllerClass prestigeController, GClass3617 dialogController, HealthControllerClass healthController)
		{
			NarratePlayer.Struct572 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<NarratePlayer>.Create();
			@struct.gameWorld = gameWorld;
			@struct.playerId = playerId;
			@struct.position = position;
			@struct.rotation = rotation;
			@struct.layerName = layerName;
			@struct.prefix = prefix;
			@struct.pointOfView = pointOfView;
			@struct.profile = profile;
			@struct.aiControl = aiControl;
			@struct.updateQueue = updateQueue;
			@struct.armsUpdateMode = armsUpdateMode;
			@struct.bodyUpdateMode = bodyUpdateMode;
			@struct.characterControllerMode = characterControllerMode;
			@struct.getSensitivity = getSensitivity;
			@struct.getAimingSensitivity = getAimingSensitivity;
			@struct.statisticsManager = statisticsManager;
			@struct.questController = questController;
			@struct.achievementsController = achievementsController;
			@struct.prestigeController = prestigeController;
			@struct.dialogController = dialogController;
			@struct.healthController = healthController;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<NarratePlayer.Struct572>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009B1F RID: 39711 RVA: 0x004D09B4 File Offset: 0x004CEBB4
		public override void OnGameSessionEnd(ExitStatus exitStatus, float pastTime, string locationId, string exitName)
		{
			base.MovementContext.PhysicalConditionChanged -= base.ProceduralWeaponAnimation.PhysicalConditionUpdated;
			this._healthController.DiedEvent -= this.OnDead;
			this.ExfilUnsubscribe();
			Player.GClass2059<NightVisionComponent> nightVisionObserver = base.NightVisionObserver;
			if (nightVisionObserver != null)
			{
				nightVisionObserver.Dispose();
			}
			Player.GClass2059<ThermalVisionComponent> thermalVisionObserver = base.ThermalVisionObserver;
			if (thermalVisionObserver != null)
			{
				thermalVisionObserver.Dispose();
			}
			Player.GClass2059<FaceShieldComponent> faceShieldObserver = base.FaceShieldObserver;
			if (faceShieldObserver != null)
			{
				faceShieldObserver.Dispose();
			}
			Player.GClass2059<FaceShieldComponent> faceCoverObserver = base.FaceCoverObserver;
			if (faceCoverObserver != null)
			{
				faceCoverObserver.Dispose();
			}
			base.OnGameSessionEnd(exitStatus, pastTime, locationId, exitName);
		}

		// Token: 0x06009B20 RID: 39712 RVA: 0x001DEEB4 File Offset: 0x001DD0B4
		public override void ExecuteSkill(Action action)
		{
		}

		// Token: 0x06009B21 RID: 39713 RVA: 0x001DEEB6 File Offset: 0x001DD0B6
		public override void ExecuteShotSkill(Item weapon)
		{
		}

		// Token: 0x06009B22 RID: 39714 RVA: 0x001DEEB8 File Offset: 0x001DD0B8
		public override void OnSkillLevelChanged(AbstractSkillClass skill)
		{
		}

		// Token: 0x06009B23 RID: 39715 RVA: 0x001DEEBA File Offset: 0x001DD0BA
		public override void OnWeaponMastered(MasterSkillClass masterSkill)
		{
		}

		// Token: 0x06009B24 RID: 39716 RVA: 0x001DEEBC File Offset: 0x001DD0BC
		public override void InitVaultingComponent(bool aiControlled)
		{
		}

		// Token: 0x02002C89 RID: 11401
		[CompilerGenerated]
		[Serializable]
		public class Class1785
		{
			// Token: 0x06013123 RID: 78115 RVA: 0x00247311 File Offset: 0x00245511
			public void method_0()
			{
			}

			// Token: 0x0400FA9F RID: 64159
			public static readonly NarratePlayer.Class1785 class1785_0 = new NarratePlayer.Class1785();

			// Token: 0x0400FAA0 RID: 64160
			public static Action action_0;
		}
	}
}
